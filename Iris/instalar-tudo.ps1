# Instala a Íris do zero, perguntando antes de cada download. É o que o INSTALAR.cmd roda.
#   -SoBasico    só o programa, sem baixar nada (você escreve os pedidos ou usa a fala do Windows)
#   -Tudo        instala tudo sem perguntar (só mostra o aviso de beta): programa, Whisper e IA local (cerca de 8 GB no total)
#   -Conferir    não muda nada: só mostra o que já está pronto e o que falta
param([switch]$SoBasico, [switch]$Tudo, [switch]$Conferir)
$ErrorActionPreference = 'Stop'
try { [Console]::OutputEncoding = [Text.Encoding]::UTF8 } catch { }
$casa = Join-Path $env:USERPROFILE 'Iris'; $config = Join-Path $casa 'iris-config.json'
$csc = 'C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe'
$hf = 'https://huggingface.co/Qwen/Qwen3-VL-8B-Instruct-GGUF/resolve/main'
$pastaIa = Join-Path $casa 'ia'
$pecas = @(
  @{ Nome = 'Qwen3VL-8B-Instruct-Q4_K_M.gguf'; Bytes = 5027784800; Sha = '67d1659bfe71b89d50b45a4ad1a9e5b997e5bb16ce5da66a6a6167abd569e9e2' },
  @{ Nome = 'mmproj-Qwen3VL-8B-Instruct-Q8_0.gguf'; Bytes = 752289728; Sha = 'c6ba85508d82f42590e6eb77d5340369ab6fecf107a7561d809523d8aa5f3bfd' })

function Titulo($t) { ''; Write-Host "== $t" -ForegroundColor Yellow }
function Sim($pergunta) {
  if ($Tudo) { return $true }
  if ($SoBasico) { return $false }
  return ((Read-Host "$pergunta [s/N]") -match '^\s*(s|sim|y)\s*$')
}
# O mesmo lugar onde a Íris procura (Motor.cs): o Python de python.org, instalado só para o seu usuário.
function PegaPython([switch]$ComWhisper) {
  $lista = @()
  if (Test-Path -LiteralPath $config) { try { $j = Get-Content -LiteralPath $config -Raw -Encoding UTF8 | ConvertFrom-Json; if ($j.Python) { $lista += $j.Python } } catch { } }
  $p = Join-Path $env:LOCALAPPDATA 'Programs\Python'
  if (Test-Path -LiteralPath $p) { $lista += Get-ChildItem -LiteralPath $p -Directory -Filter 'Python3*' | Where-Object { $_.Name -notmatch '-(32|arm64)$' } | Sort-Object { [int]($_.Name -replace '\D', '') } -Descending | ForEach-Object { Join-Path $_.FullName 'python.exe' } }
  $lista | Where-Object { $_ -and (Test-Path -LiteralPath $_) -and (-not $ComWhisper -or (Test-Path -LiteralPath (Join-Path (Split-Path $_) 'Lib\site-packages\faster_whisper'))) } | Select-Object -First 1
}
function TemModelo($nome) { Test-Path -LiteralPath (Join-Path $env:USERPROFILE ".cache\huggingface\hub\models--$nome\snapshots") }
function TemNvidia { [bool](Get-CimInstance Win32_VideoController -ErrorAction SilentlyContinue | Where-Object { $_.Name -match 'NVIDIA' }) }
function PegaServidor {
  $lista = @(); $c = Get-Command 'llama-server.exe' -ErrorAction SilentlyContinue; $w = Join-Path $env:LOCALAPPDATA 'Microsoft\WinGet\Packages'
  if (Test-Path -LiteralPath $w) { $lista += Get-ChildItem -LiteralPath $w -Directory | Where-Object { $_.Name -match 'llama' } | ForEach-Object { Get-ChildItem -LiteralPath $_.FullName -Recurse -Filter 'llama-server.exe' } | ForEach-Object { $_.FullName } }
  if ($c) { $lista += $c.Source }
  $lista | Select-Object -First 1
}
function Pronta($peca) { $f = Join-Path $pastaIa $peca.Nome; (Test-Path -LiteralPath $f) -and (Get-Item -LiteralPath $f).Length -eq $peca.Bytes }
function PeloWinget([string[]]$oque) {
  if (-not (Get-Command winget.exe -ErrorAction SilentlyContinue)) { Write-Host 'Este Windows não tem o winget (Instalador de Aplicativo, na Microsoft Store).' -ForegroundColor Red; return $false }
  & winget.exe install @oque --source winget --accept-source-agreements --accept-package-agreements | Out-Host
  return $true
}
function Baixa($peca) {
  $f = Join-Path $pastaIa $peca.Nome; if (Pronta $peca) { return }
  # curl.exe já vem no Windows 10 e 11; -C - continua de onde parou
  & curl.exe -L --fail --retry 5 -C - -o "$f.parte" "$hf/$($peca.Nome)"
  if ($LASTEXITCODE -ne 0) { throw "O download de $($peca.Nome) parou. Rode de novo: ele continua de onde parou." }
  'Conferindo o arquivo...'
  if ((Get-FileHash -LiteralPath "$f.parte" -Algorithm SHA256).Hash -ne $peca.Sha) { Remove-Item -LiteralPath "$f.parte"; throw "$($peca.Nome) veio diferente do original e foi apagado. Rode de novo." }
  Move-Item -LiteralPath "$f.parte" $f -Force
}
function Situacao($ok, $texto) { if ($ok) { Write-Host "  [ok]    $texto" -ForegroundColor Green } else { Write-Host "  [falta] $texto" } }

'ÍRIS: instalação'
if (-not [Environment]::Is64BitOperatingSystem -or [Environment]::OSVersion.Version.Major -lt 10) { throw 'A Íris precisa do Windows 10 ou 11 de 64 bits.' }
if (-not (Test-Path -LiteralPath $csc)) { throw 'Não achei o compilador do .NET Framework 4.8, que vem com o Windows. Ative-o em "Ativar ou desativar recursos do Windows".' }

if ($Conferir) {
  Situacao (Test-Path -LiteralPath "$casa\Iris.exe") "programa instalado em $casa"
  Situacao ([bool](PegaPython -ComWhisper)) 'Python com o faster-whisper'
  Situacao ((TemModelo 'Systran--faster-whisper-small') -or (TemModelo 'mobiuslabsgmbh--faster-whisper-large-v3-turbo')) 'modelo do Whisper'
  Situacao ([bool](PegaServidor)) 'llama.cpp'
  Situacao (-not ($pecas | Where-Object { -not (Pronta $_) })) 'modelo Qwen3-VL 8B'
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
  if ((Read-Host 'Entendi que é uma beta e quero instalar [s/N]') -notmatch '^\s*(s|sim|y)\s*$') { 'Tudo bem. Nada foi instalado.'; return }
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
$py = PegaPython -ComWhisper
if ($py -and ((TemModelo 'Systran--faster-whisper-small') -or (TemModelo 'mobiuslabsgmbh--faster-whisper-large-v3-turbo'))) { "Já está instalado: $py" }
elseif (Sim 'Instalar o Whisper, que entende a sua voz sem mandar áudio para a internet? (cerca de 1 GB, com o Python)') {
  $py = PegaPython
  if (-not $py) { 'Instalando o Python 3.12, só para o seu usuário...'; if (PeloWinget '--id', 'Python.Python.3.12', '--exact') { $py = PegaPython } }
  if (-not $py) { throw 'Não achei o Python em %LOCALAPPDATA%\Programs\Python. Instale o de python.org (opção "só para mim") e rode de novo.' }
  $pacotes = @('faster-whisper'); $placa = TemNvidia
  if ($placa -and (Sim 'Achei uma placa NVIDIA. Baixar também a biblioteca que acelera o Whisper nela? (cerca de 530 MB)')) { $pacotes += 'nvidia-cublas-cu12<13' } else { $placa = $false }
  # --no-user: a Íris abre o Python isolado, que não enxerga a pasta de pacotes do usuário
  & $py -m pip install --no-user --upgrade $pacotes
  if ($LASTEXITCODE -ne 0) { throw 'O pip falhou. Veja a mensagem acima e rode de novo.' }
  'Baixando o modelo small (cerca de 490 MB)...'
  & $py -I -c "from faster_whisper import download_model; print(download_model('Systran/faster-whisper-small'))"
  if ($LASTEXITCODE -ne 0) { throw 'O download do modelo falhou. Rode de novo: ele continua de onde parou.' }
  if ($placa -and (Sim 'Baixar também o large-v3-turbo, que erra bem menos em português? (cerca de 1,6 GB)')) {
    & $py -I -c "from faster_whisper import download_model; print(download_model('mobiuslabsgmbh/faster-whisper-large-v3-turbo'))"
    if ($LASTEXITCODE -ne 0) { Write-Host 'O turbo não baixou. A Íris segue com o small.' -ForegroundColor Red }
  }
}
else { 'Pulei. Dá para escrever os pedidos no painel dela.' }

Titulo '3 de 3: a IA local (Qwen3-VL 8B)'
$servidor = PegaServidor; $falta = @($pecas | Where-Object { -not (Pronta $_) })
if ($servidor -and $falta.Count -eq 0) { 'Já está instalada.' }
elseif (Sim 'Instalar a IA local, para conversa livre e tarefas de vários passos? (cerca de 6 GB; recomendo placa de vídeo com 8 GB ou mais)') {
  if (-not $servidor) { if (PeloWinget 'llama.cpp') { $servidor = PegaServidor } }
  if (-not $servidor) { throw 'Não achei o llama-server.exe. Rode "winget install llama.cpp" num terminal e tente de novo.' }
  [void](New-Item -ItemType Directory -Force $pastaIa); $livre = (Get-PSDrive -Name $pastaIa.Substring(0, 1)).Free
  if ($livre -lt 8GB) { throw 'Falta espaço: a IA precisa de uns 8 GB livres no disco.' }
  foreach ($p in $pecas) { Baixa $p }
}
else { 'Pulei. Os pedidos da lista funcionam sem ela.' }

Titulo 'Colocando no lugar'
# Fecha a Íris aberta antes de mexer na configuração: ela regrava o arquivo enquanto roda.
Get-Process Iris -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq "$casa\Iris.exe" } | ForEach-Object { [void]$_.CloseMainWindow(); if (-not $_.WaitForExit(5000)) { $_.Kill(); $_.WaitForExit() } }
if ($servidor -and -not ($pecas | Where-Object { -not (Pronta $_) })) {
  [void](New-Item -ItemType Directory -Force $casa)
  if (-not (Test-Path -LiteralPath $config)) { Copy-Item -LiteralPath "$PSScriptRoot\iris-config.json" $config }
  $j = Get-Content -LiteralPath $config -Raw -Encoding UTF8 | ConvertFrom-Json
  $novos = @{ IaServidor = $servidor; IaArquivo = (Join-Path $pastaIa $pecas[0].Nome) }
  foreach ($k in $novos.Keys) { if (-not $j.$k) { $j | Add-Member -NotePropertyName $k -NotePropertyValue $novos[$k] -Force } }
  [IO.File]::WriteAllText($config, (ConvertTo-Json $j -Depth 10), (New-Object Text.UTF8Encoding $false))
}
& "$PSScriptRoot\instalar.ps1"
''
Write-Host 'PRONTO. Olhe para o topo da tela: a barrinha com dois olhos é ela.' -ForegroundColor Green
'Aperte Ctrl+Alt+G (ou clique na barrinha) e peça: "que horas são", "abre a calculadora", "me lembra daqui a dez minutos de beber água".'
'Para ela parar de abrir com o Windows: powershell -ExecutionPolicy Bypass -File "' + $casa + '\instalar.ps1" -Tirar'
