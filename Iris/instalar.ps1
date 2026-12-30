# Instala a Íris em %USERPROFILE%\Iris e faz ela abrir junto com o Windows. Para tirar do início: instalar.ps1 -Tirar
param([switch]$Tirar)
$ErrorActionPreference = 'Stop'; $casa = Join-Path $env:USERPROFILE 'Iris'; $atalho = Join-Path ([Environment]::GetFolderPath('Startup')) 'Iris.lnk'
if ($Tirar) { if (Test-Path -LiteralPath $atalho) { Remove-Item -LiteralPath $atalho }; 'A Iris nao abre mais sozinha. O programa continua em ' + $casa; return }
# fecha só a Íris instalada, do jeito normal, para ela devolver a barra do Windows
Get-Process Iris -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq "$casa\Iris.exe" } | ForEach-Object { [void]$_.CloseMainWindow(); if (-not $_.WaitForExit(5000)) { $_.Kill(); $_.WaitForExit() } }
[void](New-Item -ItemType Directory -Force $casa)
foreach ($f in 'Iris.exe', 'ouvido.py', 'habilidades.json', 'pintura.jpg', 'instalar.ps1', 'baixar-partes.ps1', 'fechar.ps1') { if ($PSScriptRoot -ne $casa) { Copy-Item -LiteralPath "$PSScriptRoot\$f" $casa -Force } }
if (-not (Test-Path -LiteralPath "$casa\iris-config.json")) { Copy-Item -LiteralPath "$PSScriptRoot\iris-config.json" $casa }  # nunca passa por cima dos lembretes e tarefas
$s = (New-Object -ComObject WScript.Shell).CreateShortcut($atalho); $s.TargetPath = "$casa\Iris.exe"; $s.WorkingDirectory = $casa; $s.Description = 'Iris'; $s.Save()
# abre pelo Windows, como no início do computador: aberta direto daqui, ela ficaria presa a quem rodou este script (terminal, Claude) e fecharia junto com ele
Start-Process explorer.exe -ArgumentList ('"' + $atalho + '"')
foreach ($i in 1..15) { Start-Sleep 1; if (Get-Process Iris -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq "$casa\Iris.exe" }) { break } }
$p = Get-Process Iris -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq "$casa\Iris.exe" }
"INSTALADA: aberta $([bool]$p) | abre com o Windows $(Test-Path -LiteralPath $atalho)"
