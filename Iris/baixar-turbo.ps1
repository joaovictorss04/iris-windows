# Baixa uma vez o Whisper large-v3-turbo (cerca de 1,6 GB), o ouvido melhor da Iris. Depois disso ela usa sozinha, sem internet.
# Usa o mesmo Python que a Iris ja usa para o Whisper small. Nao muda mais nada no PC.
$ErrorActionPreference = 'Stop'
$lista = @()
foreach ($c in "$env:USERPROFILE\Iris\iris-config.json", "$PSScriptRoot\iris-config.json") { if (Test-Path -LiteralPath $c) { $j = Get-Content -LiteralPath $c -Raw -Encoding UTF8 | ConvertFrom-Json; if ($j.Python) { $lista += $j.Python } } }
$pastas = "$env:LOCALAPPDATA\Programs\Python"; if (Test-Path -LiteralPath $pastas) { $lista += Get-ChildItem -LiteralPath $pastas -Directory -Filter 'Python3*' | Sort-Object Name -Descending | ForEach-Object { "$($_.FullName)\python.exe" } }
$py = $lista | Where-Object { $_ -and (Test-Path -LiteralPath $_) -and (Test-Path -LiteralPath (Join-Path (Split-Path $_) 'Lib\site-packages\faster_whisper')) } | Select-Object -First 1
if (-not $py) { throw 'Nao achei o Python com o faster-whisper que a Iris usa.' }
"Python: $py"
'Baixando o Whisper large-v3-turbo (cerca de 1,6 GB). Pode demorar alguns minutos...'
$env:HF_HUB_OFFLINE = $null
& $py -I -c "from faster_whisper import download_model; print(download_model('mobiuslabsgmbh/faster-whisper-large-v3-turbo'))"
if ($LASTEXITCODE -ne 0) { throw 'O download falhou. Rode de novo: ele continua de onde parou.' }
'PRONTO. Agora rode o instalar.ps1 de novo para a Iris pegar o ouvido novo.'
