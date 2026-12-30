# Aplica o básico do visual: pintura, cor terracota, barra e menu Iniciar em marrom escuro. Guarda o que havia antes.
$ErrorActionPreference = 'Stop'; . "$PSScriptRoot\comum.ps1"
$casa = Join-Path ([Environment]::GetFolderPath('MyPictures')) 'Visual renascentista'; [void](New-Item -ItemType Directory -Force $casa); $antes = "$casa\antes.json"
if (-not (Test-Path -LiteralPath $antes)) {
  $f = Fundo; $copia = ''; if ($f -and (Test-Path -LiteralPath $f)) { $copia = "$casa\fundo-anterior" + [IO.Path]::GetExtension($f); Copy-Item -LiteralPath $f $copia }
  $v = foreach ($i in $lista) { $x = [Microsoft.Win32.Registry]::GetValue($i[0], $i[1], $null); if ($x -is [byte[]]) { @{ c = $i[0]; n = $i[1]; t = 'Binary'; v = [Convert]::ToBase64String($x) } } elseif ($null -eq $x) { @{ c = $i[0]; n = $i[1]; t = 'Nada'; v = '' } } elseif ($x -is [string]) { @{ c = $i[0]; n = $i[1]; t = 'String'; v = $x } } else { @{ c = $i[0]; n = $i[1]; t = 'DWord'; v = [int]$x } } }
  [IO.File]::WriteAllText($antes, (ConvertTo-Json @{ fundo = $f; copia = $copia; valores = @($v) } -Depth 4)) }
Copy-Item "$PSScriptRoot\comum.ps1", "$PSScriptRoot\desfazer.ps1", "$PSScriptRoot\pintura-1920.jpg", "$PSScriptRoot\Voltar como era.cmd" $casa -Force
function Cor($h) { [BitConverter]::ToInt32([BitConverter]::GetBytes([Convert]::ToUInt32($h, 16)), 0) }
$paleta = [byte[]](0xF2,0xC4,0xAE,0, 0xE8,0xA2,0x83,0, 0xDB,0x80,0x57,0, 0xCC,0x62,0x38,0, 0x3A,0x28,0x1A,0, 0x2A,0x1C,0x11,0, 0x1C,0x13,0x0B,0, 0xC9,0x9B,0x47,0)
$novo = @((Cor '0'), (Cor 'FF3862CC'), (Cor 'C4CC6238'), (Cor 'C4CC6238'), (Cor 'FF3862CC'), (Cor 'FF1A283A'), $paleta, 1, '10', '0')
for ($k = 0; $k -lt $lista.Count; $k++) { $t = if ($novo[$k] -is [byte[]]) { 'Binary' } elseif ($novo[$k] -is [string]) { 'String' } else { 'DWord' }; [Microsoft.Win32.Registry]::SetValue($lista[$k][0], $lista[$k][1], $novo[$k], $t) }
if (-not [Tela]::SystemParametersInfo(20, 0, "$casa\pintura-1920.jpg", 3)) { throw 'nao consegui trocar o papel de parede' }
Avisa; 'APLICADO'; "fundo: $(Split-Path (Fundo) -Leaf)"; foreach ($i in $lista) { $x = [Microsoft.Win32.Registry]::GetValue($i[0], $i[1], $null); "$($i[1]): $(if ($x -is [byte[]]) { [BitConverter]::ToString($x) } else { $x })" }
