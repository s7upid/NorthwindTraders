@echo off
setlocal EnableExtensions EnableDelayedExpansion
REM Removes build artifacts so the repo is safe to zip: Client node_modules/dist, .NET bin/obj.
set "EXIT_CODE=0"

cd /d "%~dp0.."
set "ROOT=%CD%"
set "CLIENT=%ROOT%\NorthwindTraders.Client"

if exist "%CLIENT%\node_modules" rmdir /s /q "%CLIENT%\node_modules"
if exist "%CLIENT%\dist" rmdir /s /q "%CLIENT%\dist"

for /r "%ROOT%" %%f in (*.csproj) do (
  set "PROJDIR=%%~dpf"
  if exist "!PROJDIR!bin" rmdir /s /q "!PROJDIR!bin"
  if exist "!PROJDIR!obj" rmdir /s /q "!PROJDIR!obj"
)

echo Clean complete. Ready to zip.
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
