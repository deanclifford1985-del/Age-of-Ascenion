param([string]$UnityData = 'C:\Program Files\Unity\Hub\Editor\6000.6.9f1\Editor\Data', [switch]$Extended, [switch]$Balance, [switch]$Openings)
$ErrorActionPreference = 'Stop'
$dotnet = Join-Path $UnityData 'DotNetSdk\dotnet.exe'
Push-Location -LiteralPath (Join-Path $PSScriptRoot '..\..')
try {
    $out = Join-Path (Get-Location).Path 'Builds\SettlementChecks'
    $env:DOTNET_CLI_HOME = $out
    $env:DOTNET_NOLOGO = '1'
    $env:DOTNET_CLI_TELEMETRY_OPTOUT = '1'
    & $dotnet build 'Tools/SettlementChecks/SettlementChecks.csproj' "-p:UnityData=$UnityData" --artifacts-path $out -c Release --nologo --disable-build-servers -v quiet
    if ($LASTEXITCODE) { throw 'Check compilation failed' }
    $arguments = @('--normal')
    if ($Openings) {
        $destination = Join-Path $out ('Openings-' + (Get-Date -Format 'yyyyMMdd-HHmmssfff'))
        Write-Output "Trial files under $destination"
        $arguments = @('--openings', $destination)
    }
    elseif ($Balance) { $arguments = @('--balance') }
    elseif ($Extended) { $arguments = @('--long') }
    & $dotnet (Join-Path $out 'bin\SettlementChecks\release\SettlementChecks.dll') @arguments
    if ($LASTEXITCODE) { throw 'Settlement checks failed' }
}
finally { Pop-Location }
