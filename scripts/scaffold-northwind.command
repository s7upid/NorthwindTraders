#!/usr/bin/env bash
# Re-generate EF Core models from the Northwind database (database-first).
# Double-click in Finder (runs in Terminal) or run: ./scaffold-northwind.command
# Prerequisites: SQL Server with Northwind loaded (e.g. docker compose + DatabaseBootstrap on first API run).

pause_if_interactive() {
  if [ -z "${NO_PAUSE:-}" ] && [ -t 1 ]; then
    echo
    read -r -p "Press Enter to close this window..." _
  fi
}

on_exit() {
  rc=$?
  if [ "$rc" -ne 0 ]; then
    echo
    echo "Script failed with exit code $rc."
    pause_if_interactive
  fi
}

trap on_exit EXIT
set -euo pipefail

ROOT="$(cd "$(dirname "$0")/.." && pwd)"
cd "$ROOT"

CONN="${NORTHWIND_CONNECTION_STRING:-Server=127.0.0.1,1433;Database=Northwind;User Id=sa;Password=Docker_Dev_P@ssw0rd;TrustServerCertificate=True;MultipleActiveResultSets=true}"

dotnet tool restore
dotnet dotnet-ef dbcontext scaffold "${CONN}" Microsoft.EntityFrameworkCore.SqlServer \
  --project NorthwindTraders.Data/NorthwindTraders.Data.csproj \
  --startup-project NorthwindTraders.Data/NorthwindTraders.Data.csproj \
  --output-dir Models/Northwind \
  --context NorthwindContext \
  --namespace NorthwindTraders.Data.Models.Northwind \
  --context-namespace NorthwindTraders.Data \
  --context-dir . \
  --data-annotations \
  --force \
  --no-onconfiguring

echo "Scaffold complete. Context: NorthwindTraders.Data/NorthwindContext.cs; entities: NorthwindTraders.Data/Models/Northwind/"
pause_if_interactive
