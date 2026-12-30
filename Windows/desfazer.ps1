# Devolve o fundo e as cores que estavam antes.
$ErrorActionPreference = 'Stop'; . "$PSScriptRoot\comum.ps1"
$a = Get-Content -LiteralPath "$PSScriptRoot\antes.json" -Raw -Encoding UTF8 | ConvertFrom-Json
foreach ($i in $a.valores) {
  if (-not ($lista | Where-Object { $_[0] -eq $i.c -and $_[1] -eq $i.n })) { continue }
  if ($i.t -eq 'Nada') { $k = [Microsoft.Win32.Registry]::CurrentUser.OpenSubKey($i.c.Substring(18), $true); if ($k) { $k.DeleteValue($i.n, $false); $k.Close() } }
  else { $v = if ($i.t -eq 'Binary') { , [Convert]::FromBase64String($i.v) } elseif ($i.t -eq 'DWord') { [int]$i.v } else { [string]$i.v }; [Microsoft.Win32.Registry]::SetValue($i.c, $i.n, $v, $i.t) } }
$f = if ($a.fundo -and (Test-Path -LiteralPath $a.fundo)) { $a.fundo } else { $a.copia }
[void][Tela]::SystemParametersInfo(20, 0, [string]$f, 3); Avisa; 'Pronto, voltou como era.'
