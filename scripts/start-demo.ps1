[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$repositoryRoot = Split-Path -Parent $PSScriptRoot
$api = $null
$web = $null

Push-Location $repositoryRoot

try {
    $env:ASPNETCORE_ENVIRONMENT = 'Development'
    $env:Database__Provider = 'InMemory'

    $api = Start-Process `
        -FilePath 'dotnet' `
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

    Write-Host 'RouteBridge demo is running at http://localhost:5173'
    Write-Host 'Swagger is available at http://localhost:5042/swagger'
    Write-Host 'Demo data resets whenever the API restarts.'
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
