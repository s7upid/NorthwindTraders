# Waits until the local API responds on GET /health/live (matches http launch profile).
$uri = 'http://localhost:5249/health/live'
$deadline = (Get-Date).AddMinutes(5)
while ((Get-Date) -lt $deadline) {
    try {
        $r = Invoke-WebRequest -Uri $uri -UseBasicParsing -TimeoutSec 5
        if ($r.StatusCode -eq 200) {
            Write-Host 'API is ready (health/live returned 200).'
            exit 0
        }
    }
    catch {
        Start-Sleep -Seconds 2
    }
}

Write-Error 'Timed out waiting for API at http://localhost:5249/health/live'
exit 1
