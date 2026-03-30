namespace NorthwindTraders.Api;

public static class DatabaseBootstrap
{
    private static readonly Regex GoBatchSeparator = new(
        @"^\s*GO\s*$",
        RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(10));

    /// <summary>
    /// When <c>Northwind:ApplyInstnwndOnStartup</c> is true, ensures the target database
    /// exists and runs instnwnd.sql if dbo.Products doesn't yet exist.
    /// </summary>
    public static async Task ApplyIfNeededAsync(
        IConfiguration configuration,
        ILogger logger,
        CancellationToken cancellationToken = default)
    {
        if (!configuration.GetValue("Northwind:ApplyInstnwndOnStartup", false))
        {
            logger.LogDebug("Catalog bootstrap skipped (Northwind:ApplyInstnwndOnStartup is false)");
            return;
        }

        string? cs = configuration.GetConnectionString("Northwind");
        if (string.IsNullOrWhiteSpace(cs))
        {
            logger.LogWarning("Connection string Northwind is missing; skipping instnwnd.sql bootstrap");
            return;
        }

        var builder = new SqlConnectionStringBuilder(cs);
        string catalog = string.IsNullOrWhiteSpace(builder.InitialCatalog)
            ? "Northwind"
            : builder.InitialCatalog;

        if (!IsSimpleSqlIdentifier(catalog))
        {
            throw new InvalidOperationException(
                "Database name in the Northwind connection string must contain only letters, digits, or underscores.");
        }

        builder.InitialCatalog = "master";

        try
        {
            await using (var masterConn = new SqlConnection(builder.ConnectionString))
            {
                await masterConn.OpenAsync(cancellationToken);
                await EnsureDatabaseExistsAsync(masterConn, catalog, cancellationToken);
            }
        }
        catch (Exception ex) when (IsConnectionOrNetworkFailure(ex))
        {
            logger.LogWarning(ex,
                "Catalog bootstrap skipped because SQL Server is not reachable. " +
                "Start the database (Docker SQL task / compose) or set Northwind:ApplyInstnwndOnStartup=false.");
            return;
        }

        builder.InitialCatalog = catalog;
        await using var dbConn = new SqlConnection(builder.ConnectionString);
        try
        {
            await dbConn.OpenAsync(cancellationToken);
        }
        catch (Exception ex) when (IsConnectionOrNetworkFailure(ex))
        {
            logger.LogWarning(ex,
                "Catalog bootstrap skipped because SQL Server is not reachable. " +
                "Start the database (Docker SQL task / compose) or set Northwind:ApplyInstnwndOnStartup=false.");
            return;
        }

        if (await ProductsTableExistsAsync(dbConn, cancellationToken))
        {
            logger.LogInformation("Catalog already contains dbo.Products; skipping instnwnd.sql");
            return;
        }

        string sqlPath = Path.Combine(AppContext.BaseDirectory, "instnwnd.sql");
        if (!File.Exists(sqlPath))
        {
            logger.LogWarning(
                "instnwnd.sql was not found at {Path}; skipping catalog seed. The API will start without sample data.",
                sqlPath);
            return;
        }

        logger.LogInformation("Applying instnwnd.sql to database {Database}…", catalog);
        string script = await File.ReadAllTextAsync(sqlPath, cancellationToken);
        await ExecuteBatchesAsync(dbConn, script, logger, cancellationToken);
        logger.LogInformation("instnwnd.sql bootstrap finished");
    }

    /// <summary>
    /// SqlClient often throws <see cref="SqlException"/>, but some failures surface as
    /// <see cref="SocketException"/> or <see cref="IOException"/> depending on OS/runtime.
    /// </summary>
    private static bool IsConnectionOrNetworkFailure(Exception ex) =>
        ex is not OperationCanceledException
        && (ex is SqlException
            or SocketException
            or TimeoutException
            or IOException);

    private static bool IsSimpleSqlIdentifier(string value) =>
        value.Length > 0 && value.All(c => char.IsLetterOrDigit(c) || c == '_');

    private static async Task EnsureDatabaseExistsAsync(
        SqlConnection master,
        string databaseName,
        CancellationToken cancellationToken)
    {
        string bracketed = $"[{databaseName.Replace("]", "]]", StringComparison.Ordinal)}]";
        string sql =
            $"""
            IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = N'{databaseName}')
                CREATE DATABASE {bracketed};
            """;

        await using var cmd = new SqlCommand(sql, master) { CommandTimeout = 120 };
        await cmd.ExecuteNonQueryAsync(cancellationToken);
    }

    private static async Task<bool> ProductsTableExistsAsync(SqlConnection connection, CancellationToken cancellationToken)
    {
        const string sql =
            """
            SELECT CASE WHEN EXISTS (
                SELECT 1
                FROM INFORMATION_SCHEMA.TABLES
                WHERE TABLE_SCHEMA = N'dbo' AND TABLE_NAME = N'Products')
            THEN 1 ELSE 0 END
            """;

        await using var cmd = new SqlCommand(sql, connection);
        object? scalar = await cmd.ExecuteScalarAsync(cancellationToken);
        return scalar is not null && Convert.ToInt32(scalar) != 0;
    }

    private static async Task ExecuteBatchesAsync(
        SqlConnection connection,
        string script,
        ILogger logger,
        CancellationToken cancellationToken)
    {
        string[] batches = GoBatchSeparator
            .Split(script)
            .Select(b => b.Trim())
            .Where(b => b.Length > 0)
            .ToArray();

        for (int i = 0; i < batches.Length; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            string batch = batches[i];
            try
            {
                await using var cmd = new SqlCommand(batch, connection) { CommandTimeout = 0 };
                await cmd.ExecuteNonQueryAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex,
                    "instnwnd.sql failed at batch {Index} of {Total}. First line: {FirstLine}",
                    i + 1, batches.Length,
                    batch.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                        .FirstOrDefault() ?? "(empty)");
                throw;
            }
        }
    }
}
