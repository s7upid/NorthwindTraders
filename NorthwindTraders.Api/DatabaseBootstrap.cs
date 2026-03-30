namespace NorthwindTraders.Api;

public static partial class DatabaseBootstrap
{
    private static class DbConstants
    {
        public const string ConfigApplyKey = "Northwind:ApplyInstnwndOnStartup";
        public const string ConnectionName = "Northwind";

        public const string DefaultDatabase = "Northwind";
        public const string MasterDatabase = "master";

        public const string Schema = "dbo";
        public const string ProductsTable = "Products";

        public const string ScriptFileName = "instnwnd.sql";
    }

    [GeneratedRegex(@"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
    private static partial Regex GoBatchSeparator();

    /// <summary>
    /// Ensures the database exists and applies instnwnd.sql if needed.
    /// </summary>
    public static async Task ApplyIfNeededAsync(
        IConfiguration configuration,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        if (!configuration.GetValue(DbConstants.ConfigApplyKey, false))
        {
            return;
        }

        string? cs = configuration.GetConnectionString(DbConstants.ConnectionName);
        if (string.IsNullOrWhiteSpace(cs))
        {
            logger.LogWarning("Connection string {Name} is missing; skipping bootstrap", DbConstants.ConnectionName);

            return;
        }

        SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(cs);

        string catalog = string.IsNullOrWhiteSpace(builder.InitialCatalog)
            ? DbConstants.DefaultDatabase
            : builder.InitialCatalog;

        if (!IsSimpleSqlIdentifier(catalog))
        {
            throw new InvalidOperationException("Database name must contain only letters, digits, or underscores.");
        }

        // Ensure DB exists (connect to master)
        builder.InitialCatalog = DbConstants.MasterDatabase;

        try
        {
            await using SqlConnection masterConn = new SqlConnection(builder.ConnectionString);
            await masterConn.OpenAsync(cancellationToken);

            await EnsureDatabaseExistsAsync(masterConn, catalog, cancellationToken);
        }
        catch (Exception ex) when (IsConnectionOrNetworkFailure(ex))
        {
            logger.LogWarning(ex, "Database bootstrap skipped because SQL Server is not reachable.");
            return;
        }

        // Connect to target DB
        builder.InitialCatalog = catalog;

        await using SqlConnection dbConn = new SqlConnection(builder.ConnectionString);

        try
        {
            await dbConn.OpenAsync(cancellationToken);
        }
        catch (Exception ex) when (IsConnectionOrNetworkFailure(ex))
        {
            logger.LogWarning(ex, "Database bootstrap skipped because SQL Server is not reachable.");
            return;
        }

        if (await ProductsTableExistsAsync(dbConn, cancellationToken))
        {
            logger.LogInformation("Database already contains {Schema}.{Table}; skipping seed.", DbConstants.Schema, DbConstants.ProductsTable);
            return;
        }

        string sqlPath = Path.Combine(AppContext.BaseDirectory, DbConstants.ScriptFileName);

        if (!File.Exists(sqlPath))
        {
            logger.LogWarning("SQL script not found at {Path}; skipping seed.", sqlPath);
            return;
        }

        logger.LogInformation("Applying {Script} to database {Database}...", DbConstants.ScriptFileName, catalog);

        string script = await File.ReadAllTextAsync(sqlPath, cancellationToken);

        await ExecuteBatchesAsync(dbConn, script, logger, cancellationToken);

        logger.LogInformation("Database bootstrap finished.");
    }

    private static bool IsConnectionOrNetworkFailure(Exception ex) =>
        ex is not OperationCanceledException && (ex is SqlException or SocketException or TimeoutException or IOException);

    private static bool IsSimpleSqlIdentifier(string value) => value.Length > 0 && value.All(c => char.IsLetterOrDigit(c) || c == '_');

    private static async Task EnsureDatabaseExistsAsync(
        SqlConnection master,
        string databaseName,
        CancellationToken cancellationToken)
    {
        if (!IsSimpleSqlIdentifier(databaseName))
        {
            throw new InvalidOperationException("Invalid database name.");
        }

        string bracketed = $"[{databaseName.Replace("]", "]]", StringComparison.Ordinal)}]";

        const string sql = """
            IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = @dbName)
            BEGIN
                DECLARE @sql NVARCHAR(MAX) = N'CREATE DATABASE ' + @bracketedName;
                EXEC (@sql);
            END
            """;

        await using SqlCommand cmd = new SqlCommand(sql, master);
        cmd.Parameters.Add("@dbName", SqlDbType.NVarChar, 128).Value = databaseName;
        cmd.Parameters.Add("@bracketedName", SqlDbType.NVarChar, 258).Value = bracketed;

        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    private const string ProductsTableExistsSql = """
        SELECT CASE WHEN EXISTS (
            SELECT 1
            FROM INFORMATION_SCHEMA.TABLES
            WHERE TABLE_SCHEMA = @schema AND TABLE_NAME = @table)
        THEN 1 ELSE 0 END
        """;

    private static async Task<bool> ProductsTableExistsAsync(
        SqlConnection connection,
        CancellationToken cancellationToken)
    {
        await using SqlCommand cmd = new SqlCommand(ProductsTableExistsSql, connection);
        cmd.Parameters.Add("@schema", SqlDbType.NVarChar, 128).Value = DbConstants.Schema;
        cmd.Parameters.Add("@table", SqlDbType.NVarChar, 128).Value = DbConstants.ProductsTable;

        object? result = await cmd.ExecuteScalarAsync(cancellationToken);
        return result is not null && Convert.ToInt32(result) != 0;
    }

    private static async Task ExecuteBatchesAsync(
        SqlConnection connection,
        string script,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        string[] batches = GoBatchSeparator()
            .Split(script)
            .Select(b => b.Trim())
            .Where(b => b.Length > 0)
            .ToArray();

        for (int i = 0; i < batches.Length; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();

            try
            {
                await using SqlCommand cmd = new SqlCommand(batches[i], connection)
                {
                    CommandTimeout = 0
                };

                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                string firstLine = batches[i]
                    .Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                    .FirstOrDefault() ?? "(empty)";

                logger.LogError(ex,
                    "SQL script failed at batch {Index}/{Total}. First line: {Line}",
                    i + 1, batches.Length, firstLine);

                throw;
            }
        }
    }
}
