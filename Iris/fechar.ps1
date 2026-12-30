# Fecha a Íris instalada, do jeito normal, para ela devolver a barra do Windows. Só mexe no programa desta pasta.
param([Parameter(Mandatory = $true)][string]$Casa)
$exe = Join-Path $Casa 'Iris.exe'
Get-Process Iris -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq $exe } | ForEach-Object { [void]$_.CloseMainWindow(); if (-not $_.WaitForExit(5000)) { $_.Kill(); $_.WaitForExit() } }
