[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$repositoryRoot = Split-Path -Parent $PSScriptRoot
$localDotnet = 'C:\Users\Ehsan\.dotnet\dotnet.exe'
$localDb = 'C:\Program Files\Microsoft SQL Server\160\Tools\Binn\SqlLocalDB.exe'
$dotnet = if (Get-Command dotnet -ErrorAction SilentlyContinue) {
    'dotnet'
} elseif (Test-Path -LiteralPath $localDotnet) {
    $localDotnet
} else {
    throw '.NET 10 SDK was not found. Install it before starting RouteBridge.'
}

Push-Location $repositoryRoot

try {
    $env:Database__Provider = 'SqlServer'

    if (-not (Test-Path -LiteralPath $localDb)) {
        throw 'SQL Server Express LocalDB was not found. See README.md for installation instructions.'
    }

    & $localDb start RouteBridge | Out-Null
    & $dotnet tool restore
    & $dotnet tool run dotnet-ef database update `
        --project src\RouteBridge.Infrastructure `
        --startup-project src\RouteBridge.Api
    & $dotnet run --project src\RouteBridge.Api --no-launch-profile -- --seed

    $api = Start-Process `
        -FilePath $dotnet `
        -ArgumentList 'run', '--project', 'src\RouteBridge.Api', '--no-launch-profile', '--urls', 'http://localhost:5042' `
        -WorkingDirectory $repositoryRoot `
        -PassThru `
        -NoNewWindow

    $web = Start-Process `
        -FilePath 'npm.cmd' `
        -ArgumentList 'run', 'dev' `
        -WorkingDirectory (Join-Path $repositoryRoot 'src\RouteBridge.Web') `
        -PassThru `
        -NoNewWindow

    Write-Host 'RouteBridge is running at http://localhost:5173'
    Write-Host 'Swagger is available at http://localhost:5042/swagger'
    Write-Host 'Press Ctrl+C to stop the API and web processes.'

    Wait-Process -Id $api.Id, $web.Id
}
finally {
    if ($api -and -not $api.HasExited) {
        Stop-Process -Id $api.Id
    }

    if ($web -and -not $web.HasExited) {
        Stop-Process -Id $web.Id
    }

    Pop-Location
}
