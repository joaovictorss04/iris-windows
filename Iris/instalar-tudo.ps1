# Instala a Íris do zero, perguntando antes de cada download. É o que o INSTALAR.cmd roda.
#   -SoBasico    só o programa, sem baixar nada (você escreve os pedidos ou usa a fala do Windows)
#   -Tudo        instala tudo sem perguntar (só mostra o aviso de beta): programa, Whisper e IA local (cerca de 8 GB no total)
#   -Conferir    não muda nada: só mostra o que já está pronto e o que falta
param([switch]$SoBasico, [switch]$Tudo, [switch]$Conferir)
$ErrorActionPreference = 'Stop'
try { [Console]::OutputEncoding = [Text.Encoding]::UTF8 } catch { }
$casa = Join-Path $env:USERPROFILE 'Iris'; $config = Join-Path $casa 'iris-config.json'
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
function Titulo($t) { ''; Write-Host "== $t" -ForegroundColor Yellow }
function Sim($pergunta) {
  if ($Tudo) { return $true }
  if ($SoBasico) { return $false }
  return [bool]([string](Read-Host "$pergunta [s/N]") -match '^\s*(s|sim|y)\s*$')
}
function TemNvidia { [bool](Get-CimInstance Win32_VideoController -ErrorAction SilentlyContinue | Where-Object { $_.Name -match 'NVIDIA' }) }
function TemWhisper { [bool](Get-ChildItem -Path (Join-Path $env:LOCALAPPDATA 'Programs\Python\Python3*\Lib\site-packages\faster_whisper') -ErrorAction SilentlyContinue) }
function TemModelo { [bool](Get-ChildItem -Path (Join-Path $env:USERPROFILE '.cache\huggingface\hub\models--*faster-whisper-*\snapshots\*\model.bin') -ErrorAction SilentlyContinue) }
function TemIa { if (-not (Test-Path -LiteralPath $config)) { return $false }; $j = Get-Content -LiteralPath $config -Raw -Encoding UTF8 | ConvertFrom-Json; [bool]($j.IaServidor -and $j.IaArquivo -and (Test-Path -LiteralPath $j.IaServidor) -and (Test-Path -LiteralPath $j.IaArquivo)) }
function Situacao($ok, $texto) { if ($ok) { Write-Host "  [ok]    $texto" -ForegroundColor Green } else { Write-Host "  [falta] $texto" } }

'ÍRIS: instalação'
if (-not [Environment]::Is64BitOperatingSystem -or [Environment]::OSVersion.Version.Major -lt 10) { throw 'A Íris precisa do Windows 10 ou 11 de 64 bits.' }
if (-not (Test-Path -LiteralPath $csc)) { throw 'Não achei o compilador do .NET Framework 4.8, que vem com o Windows. Ative-o em "Ativar ou desativar recursos do Windows".' }

if ($Conferir) {
  Situacao (Test-Path -LiteralPath "$casa\Iris.exe") "programa instalado em $casa"
  Situacao (TemWhisper) 'Whisper (faster-whisper)'
  Situacao (TemModelo) 'modelo de voz'
  Situacao (TemIa) 'IA local (llama.cpp e Qwen3-VL 8B)'
  return
}

Titulo 'Antes de instalar: a Íris está em BETA'
'Ela não é um produto pronto e foi testada num único computador.'
'  - Pode entender errado, clicar no lugar errado, travar ou nem abrir no seu PC.'
'  - Salve o que estiver aberto antes de testar.'
'  - Não use em nada importante por enquanto.'
'Para contar o que quebrou: https://github.com/joaovictorss04/iris-windows/issues'
if (-not $Tudo) {
  ''
  # o [string] importa: sem resposta nenhuma, o -match de um vazio não vale nem sim nem não, e só um sim claro pode instalar
  if (-not ([string](Read-Host 'Entendi que é uma beta e quero instalar [s/N]') -match '^\s*(s|sim|y)\s*$')) { 'Tudo bem. Nada foi instalado.'; return }
}

Titulo '1 de 3: o programa'
'Montando a Íris a partir do código, com o compilador que já vem no Windows...'
$exe = Join-Path $PSScriptRoot 'Iris.exe'; if (Test-Path -LiteralPath $exe) { Remove-Item -LiteralPath $exe -Force }
& "$PSScriptRoot\codigo\montar.ps1"
if ($LASTEXITCODE -ne 0) { throw 'O código não compilou. Abra uma issue com o texto que apareceu acima.' }
Start-Sleep -Seconds 3
if (-not (Test-Path -LiteralPath $exe)) { throw 'O Iris.exe foi montado e sumiu em seguida. Provavelmente o antivírus o colocou em quarentena: veja "O antivírus barrou" no README.' }
'Pronto.'

Titulo '2 de 3: o ouvido (Whisper)'
$partes = @{ Casa = $casa }
if ((TemWhisper) -and (TemModelo)) { 'Já está instalado.' }
elseif (Sim 'Instalar o Whisper, que entende a sua voz sem mandar áudio para a internet? (cerca de 1 GB, com o Python)') {
  $partes.Voz = $true
  if ((TemNvidia) -and (Sim 'Achei uma placa NVIDIA. Usar a placa e o modelo maior, que erra bem menos em português? (mais 2,2 GB)')) { $partes.Acelera = $true; $partes.Turbo = $true }
}
else { 'Pulei. Dá para escrever os pedidos no painel dela.' }

Titulo '3 de 3: a IA local (Qwen3-VL 8B)'
if (TemIa) { 'Já está instalada.' }
elseif (Sim 'Instalar a IA local, para conversa livre e tarefas de vários passos? (cerca de 6 GB; recomendo placa de vídeo com 8 GB ou mais)') { $partes.Ia = $true }
else { 'Pulei. Os pedidos da lista funcionam sem ela.' }

Titulo 'Colocando no lugar'
# Fecha a Íris aberta antes de mexer na configuração: ela regrava o arquivo enquanto roda.
& "$PSScriptRoot\fechar.ps1" -Casa $casa
[void](New-Item -ItemType Directory -Force $casa)
if (-not (Test-Path -LiteralPath $config)) { Copy-Item -LiteralPath "$PSScriptRoot\iris-config.json" $config }
$faltou = $false
if ($partes.Count -gt 1) { & "$PSScriptRoot\baixar-partes.ps1" @partes; $faltou = $LASTEXITCODE -ne 0 }
& "$PSScriptRoot\instalar.ps1"
if ($faltou) { Write-Host "O programa está instalado, mas uma das partes não baixou. O motivo está em $casa\instalacao.log. Rode de novo: ele continua de onde parou." -ForegroundColor Red }
''
Write-Host 'PRONTO. Olhe para o topo da tela: a barrinha com dois olhos é ela.' -ForegroundColor Green
'Aperte Ctrl+Alt+G (ou clique na barrinha) e peça: "que horas são", "abre a calculadora", "me lembra daqui a dez minutos de beber água".'
'Para ela parar de abrir com o Windows: powershell -ExecutionPolicy Bypass -File "' + $casa + '\instalar.ps1" -Tirar'
