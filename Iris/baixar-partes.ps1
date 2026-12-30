# Baixa e liga as partes opcionais da Íris: a voz (Whisper) e a IA local (Qwen3-VL). Não pergunta nada: quem pergunta é o instalador.
# Quem usa: o Instalar-Iris.exe (com -Andamento) e o instalar-tudo.ps1. Pode rodar de novo: o que já está pronto é pulado.
#   -Casa      pasta onde a Íris está instalada
#   -Pare      se este arquivo aparecer, para o que estiver baixando e sai com o código 3
#   -Andamento arquivo onde fica só a situação de agora, "etapa porcentagem" (-1: sem porcentagem), para a janela do instalador mostrar
param([Parameter(Mandatory = $true)][string]$Casa, [switch]$Voz, [switch]$Acelera, [switch]$Turbo, [switch]$Ia, [string]$Pare, [string]$Andamento)
$ErrorActionPreference = 'Stop'; $ProgressPreference = 'SilentlyContinue'
$config = Join-Path $Casa 'iris-config.json'; $pastaIa = Join-Path $Casa 'ia'; $tmp = Join-Path ([IO.Path]::GetTempPath()) 'iris-partes'
[void](New-Item -ItemType Directory -Force $tmp); $log = Join-Path $Casa 'instalacao.log'
$cubo = Join-Path $env:USERPROFILE '.cache\huggingface\hub'
$python = @{ Nome = 'python-3.12.10-amd64.exe'; Bytes = 26964224; Sha = '67b5635e80ea51072b87941312d00ec8927c4db9ba18938f7ad2d27b328b95fb'; De = 'https://www.python.org/ftp/python/3.12.10' }
$hf = 'https://huggingface.co/Qwen/Qwen3-VL-8B-Instruct-GGUF/resolve/main'
$pecas = @(
  @{ Nome = 'Qwen3VL-8B-Instruct-Q4_K_M.gguf'; Bytes = 5027784800; Sha = '67d1659bfe71b89d50b45a4ad1a9e5b997e5bb16ce5da66a6a6167abd569e9e2'; De = $hf },
  @{ Nome = 'mmproj-Qwen3VL-8B-Instruct-Q8_0.gguf'; Bytes = 752289728; Sha = 'c6ba85508d82f42590e6eb77d5340369ab6fecf107a7561d809523d8aa5f3bfd'; De = $hf })
$textos = @{ python = 'Baixando o Python'; pythoninst = 'Instalando o Python, só para o seu usuário'; pacotes = 'Instalando o Whisper'; small = 'Baixando o modelo de voz'; turbo = 'Baixando o modelo de voz maior'; llama = 'Instalando o llama.cpp'; qwen = 'Baixando a IA (Qwen3-VL 8B)'; olhos = 'Baixando a parte da IA que enxerga'; confere = 'Conferindo o arquivo' }
$script:ultimo = ''

function Anota($t) { Add-Content -LiteralPath $log -Value ((Get-Date).ToString('dd/MM HH:mm:ss') + ' ' + $t) -Encoding UTF8 }
function Diz($etapa, $pct) {
  $l = "$etapa $pct"; if ($Andamento) { try { [IO.File]::WriteAllText($Andamento, $l) } catch { }; return } # se o instalador estiver lendo agora, a próxima vai
  if ($l -eq $script:ultimo) { return }; $script:ultimo = $l
  if ($pct -lt 0) { Write-Host "$($textos[$etapa])..." } elseif ($pct % 5 -eq 0) { Write-Host "$($textos[$etapa]): $pct%" }
}
# Roda um programa escondido, esperando de meio em meio segundo: assim dá para mostrar o andamento e parar no meio.
function PediuParar { [bool]($Pare -and (Test-Path -LiteralPath $Pare)) }
function Roda($etapa, $exe, $argumentos, [scriptblock]$medida, [long]$total, [switch]$AteOFim) {
  if (PediuParar) { Anota 'parado a pedido'; exit 3 }
  Anota "$etapa > $(Split-Path $exe -Leaf) $argumentos"; $s = Join-Path $tmp "$etapa.saida"; $e = Join-Path $tmp "$etapa.erro"
  $p = Start-Process -FilePath $exe -ArgumentList $argumentos -WindowStyle Hidden -PassThru -RedirectStandardOutput $s -RedirectStandardError $e; [void]$p.Handle
  while (-not $p.HasExited) {
    if (-not $AteOFim -and (PediuParar)) { & cmd.exe /c "taskkill /PID $($p.Id) /T /F >nul 2>&1"; Anota 'parado a pedido'; exit 3 }
    $pct = -1; if ($medida) { $pct = [int][Math]::Min(99, [Math]::Floor(100 * (& $medida) / $total)) }
    Diz $etapa $pct; Start-Sleep -Milliseconds 500
  }
  $p.WaitForExit(); foreach ($f in $s, $e) { $t = Get-Content -LiteralPath $f -Tail 25 -ErrorAction SilentlyContinue; if ($t) { Anota ($t -join "`r`n") } }
  return $p.ExitCode
}
function Baixa($etapa, $peca, $pasta) {
  $f = Join-Path $pasta $peca.Nome; if ((Test-Path -LiteralPath $f) -and (Get-Item -LiteralPath $f).Length -eq $peca.Bytes) { return $f }
  [void](New-Item -ItemType Directory -Force $pasta); $parte = "$f.parte"
  # curl.exe já vem no Windows 10 e 11; -C - continua de onde parou
  $medida = { if (Test-Path -LiteralPath $parte) { (Get-Item -LiteralPath $parte).Length } else { 0 } }.GetNewClosure()
  if (-not (Test-Path -LiteralPath $parte) -or (Get-Item -LiteralPath $parte).Length -lt $peca.Bytes) {
    $r = Roda $etapa (Join-Path $env:SystemRoot 'System32\curl.exe') "-sS -L --fail --retry 5 -C - -o `"$parte`" $($peca.De)/$($peca.Nome)" $medida $peca.Bytes
    if ($r -ne 0) { throw "o download de $($peca.Nome) parou (curl $r). Rode de novo: ele continua de onde parou." }
  }
  Diz 'confere' -1
  if ((Get-FileHash -LiteralPath $parte -Algorithm SHA256).Hash -ne $peca.Sha) { Remove-Item -LiteralPath $parte; throw "$($peca.Nome) veio diferente do original e foi apagado. Rode de novo." }
  Move-Item -LiteralPath $parte $f -Force; return $f
}
# O mesmo lugar onde a Íris procura (Motor.cs): o Python de python.org, instalado só para o seu usuário. Serve do 3.9 ao 3.13.
function PegaPython([switch]$ComWhisper) {
  $lista = @(); if (Test-Path -LiteralPath $config) { try { $j = Get-Content -LiteralPath $config -Raw -Encoding UTF8 | ConvertFrom-Json; if ($j.Python) { $lista += $j.Python } } catch { } }
  $p = Join-Path $env:LOCALAPPDATA 'Programs\Python'
  if (Test-Path -LiteralPath $p) { $lista += Get-ChildItem -LiteralPath $p -Directory -Filter 'Python3*' | Where-Object { $_.Name -match '^Python3(9|1\d)$' -and ($ComWhisper -or $_.Name -match '^Python3(9|1[0-3])$') } | Sort-Object { [int]($_.Name -replace '\D', '') -replace '^39$', '309' } -Descending | ForEach-Object { Join-Path $_.FullName 'python.exe' } }
  $lista | Where-Object { $_ -and (Test-Path -LiteralPath $_) -and (-not $ComWhisper -or (Test-Path -LiteralPath (Join-Path (Split-Path $_) 'Lib\site-packages\faster_whisper'))) } | Select-Object -First 1
}
function TemModelo($nome) { [bool](Get-ChildItem -Path (Join-Path $cubo "models--$nome\snapshots\*\model.bin") -ErrorAction SilentlyContinue) }
function PegaModelo($etapa, $repo, $bytes) {
  $nome = $repo -replace '/', '--'; if (TemModelo $nome) { return }
  $dir = Join-Path $cubo "models--$nome"; $medida = { $t = (Get-ChildItem -LiteralPath $dir -Recurse -File -ErrorAction SilentlyContinue | Where-Object { $_.FullName -match '\\blobs\\' } | Measure-Object Length -Sum).Sum; if ($t) { $t } else { 0 } }.GetNewClosure()
  $r = Roda $etapa $py "-I -c `"from faster_whisper import download_model; download_model('$repo')`"" $medida $bytes
  if ($r -ne 0 -or -not (TemModelo $nome)) { throw "o download do modelo $repo falhou. Rode de novo: ele continua de onde parou." }
}
function PegaServidor {
  $w = Join-Path $env:LOCALAPPDATA 'Microsoft\WinGet\Packages'; $lista = @()
  if (Test-Path -LiteralPath $w) { $lista += Get-ChildItem -LiteralPath $w -Directory | Where-Object { $_.Name -match 'llama' } | ForEach-Object { Get-ChildItem -LiteralPath $_.FullName -Recurse -Filter 'llama-server.exe' } | ForEach-Object { $_.FullName } }
  $c = Get-Command 'llama-server.exe' -ErrorAction SilentlyContinue; if ($c) { $lista += $c.Source }
  $lista | Select-Object -First 1
}

try {
  Anota "voz=$Voz acelera=$Acelera turbo=$Turbo ia=$Ia"
  if ($Voz) {
    $env:HF_HUB_DISABLE_XET = '1'; $env:HF_HUB_DISABLE_SYMLINKS_WARNING = '1'; $env:PIP_DISABLE_PIP_VERSION_CHECK = '1'
    $py = PegaPython -ComWhisper; if (-not $py) { $py = PegaPython }
    if (-not $py) {
      $inst = Baixa 'python' $python $tmp
      $r = Roda 'pythoninst' $inst '/quiet InstallAllUsers=0 PrependPath=0 Include_launcher=0 Include_test=0 Include_doc=0 Shortcuts=0' -AteOFim # pela metade, ele ficaria sem o pip
      $py = PegaPython; if (-not $py) { throw "o Python não instalou (código $r)." }
    }
    $sp = Join-Path (Split-Path $py) 'Lib\site-packages'; $pacotes = @()
    if (-not (Test-Path -LiteralPath (Join-Path $sp 'faster_whisper'))) { $pacotes += 'faster-whisper' }
    if ($Acelera -and -not (Test-Path -LiteralPath (Join-Path $sp 'nvidia\cublas\bin'))) { $pacotes += '"nvidia-cublas-cu12<13"' }
    if (-not (Test-Path -LiteralPath (Join-Path $sp 'pip'))) { [void](Roda 'pythoninst' $py '-I -m ensurepip --upgrade') }
    # --no-user: a Íris abre o Python isolado (-I), que não enxerga a pasta de pacotes do usuário
    if ($pacotes) { $r = Roda 'pacotes' $py "-m pip install --no-user --only-binary=:all: $($pacotes -join ' ')"; if ($r -ne 0) { throw "o pip falhou (código $r)." } }
    PegaModelo 'small' 'Systran/faster-whisper-small' 486215847
    if ($Turbo) { PegaModelo 'turbo' 'mobiuslabsgmbh/faster-whisper-large-v3-turbo' 1621668947 }
  }
  if ($Ia) {
    if ((Get-Item -LiteralPath $Casa).PSDrive.Free -lt 7GB -and -not (Test-Path -LiteralPath (Join-Path $pastaIa $pecas[0].Nome))) { throw 'falta espaço: a IA precisa de uns 7 GB livres no disco.' }
    $servidor = PegaServidor
    if (-not $servidor) {
      $wg = Get-Command winget.exe -ErrorAction SilentlyContinue; if (-not $wg) { throw 'este Windows não tem o winget. Instale o "Instalador de Aplicativo" pela Microsoft Store e rode de novo.' }
      $r = Roda 'llama' $wg.Source 'install llama.cpp --source winget --accept-source-agreements --accept-package-agreements --disable-interactivity'
      $servidor = PegaServidor; if (-not $servidor) { throw "o llama.cpp não instalou (winget $r)." }
    }
    $modelo = Baixa 'qwen' $pecas[0] $pastaIa; [void](Baixa 'olhos' $pecas[1] $pastaIa)
    $j = Get-Content -LiteralPath $config -Raw -Encoding UTF8 | ConvertFrom-Json
    $novos = @{ IaServidor = $servidor; IaArquivo = $modelo }
    foreach ($k in $novos.Keys) { if (-not $j.$k -or -not (Test-Path -LiteralPath $j.$k)) { $j | Add-Member -NotePropertyName $k -NotePropertyValue $novos[$k] -Force } }
    [IO.File]::WriteAllText($config, (ConvertTo-Json $j -Depth 10), (New-Object Text.UTF8Encoding $false))
  }
  Anota 'pronto'; Remove-Item -LiteralPath $tmp -Recurse -Force -ErrorAction SilentlyContinue; exit 0
}
catch { Anota "ERRO: $_"; if (-not $Andamento) { Write-Host "Não deu: $_" -ForegroundColor Red }; exit 1 }
