$ErrorActionPreference='Stop'
Set-Location $PSScriptRoot
# Re-generation is explicit: existing custom annotations may be overwritten.
dotnet tool restore
dotnet ef dbcontext scaffold 'Name=ConnectionStrings:SchoolDBConnectionString' Microsoft.EntityFrameworkCore.SqlServer --context SchoolContext --context-dir Data --output-dir Models --namespace Lab7Razor.Models --context-namespace Lab7Razor.Data --no-onconfiguring --data-annotations --force
if ($LASTEXITCODE -ne 0) { throw 'Scaffold failed; confirm SQL script and connection string.' }
