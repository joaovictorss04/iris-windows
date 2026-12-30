# Opcional: -Audio com os WAV de cotidiano.ps1.
param([string]$Audio, [string]$Iris = (Join-Path $PSScriptRoot '..\..\Iris'))
$ErrorActionPreference = 'Stop'
$fw = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319'
$tmp = Join-Path ([IO.Path]::GetTempPath()) ('iris-rotina-' + [guid]::NewGuid().ToString('N'))
$null = New-Item -ItemType Directory -Path $tmp
foreach ($nome in 'Iris.exe','habilidades.json','ouvido.py') {
    Copy-Item -LiteralPath (Join-Path $Iris $nome) -Destination $tmp
}
$cfg = @{MinutosDeFoco=25}
if ($Audio) { $cfg.Python = (Get-Command python.exe).Source }
$cfg | ConvertTo-Json | Set-Content -Encoding UTF8 -LiteralPath "$tmp\iris-config.json"
$null = New-Item -ItemType File -Path "$tmp\teste-isolado"
& "$fw\csc.exe" /nologo /codepage:65001 /target:exe /platform:x64 "/out:$tmp\rotina.exe" "/r:$tmp\Iris.exe" "/r:$fw\WPF\PresentationFramework.dll" "/r:$fw\WPF\PresentationCore.dll" "/r:$fw\WPF\WindowsBase.dll" "/r:$fw\System.Xaml.dll" "$PSScriptRoot\Rotina.cs"
if ($LASTEXITCODE -ne 0) { exit $LASTEXITCODE }
if ($Audio) { & "$tmp\rotina.exe" $Audio } else { & "$tmp\rotina.exe" }
exit $LASTEXITCODE
