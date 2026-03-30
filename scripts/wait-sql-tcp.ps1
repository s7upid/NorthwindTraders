# Waits until SQL Server listens on 127.0.0.1:1433 (matches appsettings.Development.json).
# Use instead of "docker compose wait sql" when that blocks on healthcheck (e.g. first boot).
$deadline = (Get-Date).AddMinutes(10)
while ((Get-Date) -lt $deadline) {
    try {
        $tcp = New-Object System.Net.Sockets.TcpClient
        $tcp.Connect('127.0.0.1', 1433)
        $tcp.Close()
        Write-Host 'SQL Server is accepting connections on 127.0.0.1:1433.'
        exit 0
    }
    catch {
        Start-Sleep -Seconds 2
    }
}

Write-Error 'Timed out waiting for SQL Server on 127.0.0.1:1433.'
exit 1
