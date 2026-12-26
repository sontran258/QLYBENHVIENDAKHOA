# Run from Windows PowerShell or PowerShell 7 on the local SQL Server host.
$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    if ($env:ConnectionStrings__Hospital) {
        throw 'Run-Demo uses the default local instance. For custom connections follow README.md.'
    }
    sqlcmd -S . -E -C -b -f 65001 -i Database/QLYBENHVIENDAKHOA.sql
    if ($LASTEXITCODE -ne 0) { throw 'SQL initialization failed.' }
    dotnet build QLYBENHVIENDAKHOA.sln
    if ($LASTEXITCODE -ne 0) { throw 'Build failed.' }
    dotnet run --project QLYBENHVIENDAKHOA.csproj --no-build --launch-profile http -- --seed-demo
    if ($LASTEXITCODE -ne 0) { throw 'Demo initialization failed.' }
    dotnet run --project QLYBENHVIENDAKHOA.csproj --no-build --launch-profile http
} finally {
    Pop-Location
}
