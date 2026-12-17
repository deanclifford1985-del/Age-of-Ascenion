param([string]$UnityData = 'C:\Program Files\Unity\Hub\Editor\6000.6.9f1\Editor\Data', [switch]$Extended, [switch]$Balance)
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
    $arguments = if ($Balance) { '--balance' } elseif ($Extended) { '--long' } else { '--normal' }
    & $dotnet (Join-Path $out 'bin\SettlementChecks\release\SettlementChecks.dll') $arguments
    if ($LASTEXITCODE) { throw 'Settlement checks failed' }
}
finally { Pop-Location }
