@echo off
setlocal EnableExtensions
REM Re-generate EF Core models from the Northwind database (database-first).
REM Prerequisites: SQL Server with Northwind loaded (e.g. docker compose + DatabaseBootstrap on first API run).
set "EXIT_CODE=0"

cd /d "%~dp0.."

if defined NORTHWIND_CONNECTION_STRING (
  set "CONN=%NORTHWIND_CONNECTION_STRING%"
) else (
  set "CONN=Server=127.0.0.1,1433;Database=Northwind;User Id=sa;Password=Docker_Dev_P@ssw0rd;TrustServerCertificate=True;MultipleActiveResultSets=true"
)

dotnet tool restore
if errorlevel 1 (
  set "EXIT_CODE=1"
  goto :end
)

dotnet dotnet-ef dbcontext scaffold "%CONN%" Microsoft.EntityFrameworkCore.SqlServer ^
  --project NorthwindTraders.Data/NorthwindTraders.Data.csproj ^
  --startup-project NorthwindTraders.Data/NorthwindTraders.Data.csproj ^
  --output-dir Models/Northwind ^
  --context NorthwindContext ^
  --namespace NorthwindTraders.Data.Models.Northwind ^
  --context-namespace NorthwindTraders.Data ^
  --context-dir . ^
  --data-annotations ^
  --force ^
  --no-onconfiguring

if errorlevel 1 (
  set "EXIT_CODE=1"
  goto :end
)

echo Scaffold complete. Context: NorthwindTraders.Data/NorthwindContext.cs; entities: NorthwindTraders.Data/Models/Northwind/
goto :end

:end
if not defined NO_PAUSE (
  echo.
  if "%EXIT_CODE%"=="0" (
    echo Script finished successfully.
  ) else (
    echo Script failed with exit code %EXIT_CODE%.
  )
  pause
)
exit /b %EXIT_CODE%
