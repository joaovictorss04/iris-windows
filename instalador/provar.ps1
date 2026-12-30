# Provas do instalador num Windows de verdade (GitHub Actions). Mexe no computador: não rode no seu.
param([Parameter(Mandatory = $true)][ValidateSet('telas', 'voz', 'ia', 'codigo')][string]$Etapa, [string]$Setup = 'Instalar-Iris.exe', [string]$Fotos = 'fotos')
$ErrorActionPreference = 'Stop'; [Console]::OutputEncoding = [Text.Encoding]::UTF8
if ($env:GITHUB_ACTIONS -ne 'true') { throw 'Só no GitHub Actions.' }
Add-Type -AssemblyName System.Windows.Forms, System.Drawing, UIAutomationClient, UIAutomationTypes
$u = Add-Type -Name U -Namespace P -PassThru -MemberDefinition '[DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);'
$Setup = (Resolve-Path $Setup).Path; [void](New-Item -ItemType Directory -Force $Fotos); $Fotos = (Resolve-Path $Fotos).Path
$casa = Join-Path $env:USERPROFILE 'Iris'; $inicio = Join-Path ([Environment]::GetFolderPath('Startup')) 'Iris.lnk'; $menu = Join-Path ([Environment]::GetFolderPath('Programs')) 'Íris.lnk'
$script:mau = 0
function V($o, $ok) { if ($ok) { "  ok     $o" } else { $script:mau++; "  FALHOU $o" } }
function Foto($n) { $r = [Windows.Forms.Screen]::PrimaryScreen.Bounds; $b = New-Object Drawing.Bitmap $r.Width, $r.Height; $g = [Drawing.Graphics]::FromImage($b); $g.CopyFromScreen(0, 0, 0, 0, $b.Size); $b.Save("$Fotos\$n.png"); $g.Dispose(); $b.Dispose() }
function Tecla($t) { [Windows.Forms.SendKeys]::SendWait($t); Start-Sleep -Milliseconds 900 }
function Instala($extra) { $log = "$Fotos\setup-$Etapa.log"; $p = Start-Process $Setup -ArgumentList "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /LOG=`"$log`" $extra" -PassThru; [void]$p.Handle; $p.WaitForExit(); $p.ExitCode }
function Desinstala { $u = Get-ChildItem "$casa\unins*.exe" | Select-Object -First 1; $p = Start-Process $u.FullName -ArgumentList "/VERYSILENT /SUPPRESSMSGBOXES /NORESTART /LOG=`"$Fotos\tira-$Etapa.log`"" -PassThru; $p.WaitForExit(); Start-Sleep 4 }
function Botao($nome) { $c = New-Object Windows.Automation.PropertyCondition ([Windows.Automation.AutomationElement]::NameProperty), $nome; foreach ($w in [Windows.Automation.AutomationElement]::RootElement.FindAll('Children', [Windows.Automation.Condition]::TrueCondition)) { if ($w.Current.Name -match 'ris - Instalador|Ajudar o projeto') { $b = $w.FindFirst('Descendants', $c); if ($b) { return $b } } } }
function Clica($b) { [void]$u::PostMessage([IntPtr]$b.Current.NativeWindowHandle, 0xF5, [IntPtr]::Zero, [IntPtr]::Zero); Start-Sleep 2 } # BM_CLICK
function Memoria($o, $p) { $p.Refresh(); "  memória, $o`: $([int]($p.PeakWorkingSet64 / 1MB)) MB no pico, $([int]($p.WorkingSet64 / 1MB)) MB agora" }
function Iris { Get-Process Iris -ErrorAction SilentlyContinue | Where-Object { $_.Path -eq "$casa\Iris.exe" } }

if ($Etapa -eq 'telas') {
  'Assistente, tela por tela'
  $p = Start-Process $Setup -PassThru; Start-Sleep 5; Foto '1-boas-vindas'
  Tecla '{ENTER}'; Foto '2-aviso'; Tecla '%e'; Tecla '{ENTER}'; Foto '3-pasta'; Tecla '{ENTER}'; Foto '4-partes'; Tecla '{ENTER}'; Foto '4b-tarefas'; Tecla '{ENTER}'; Foto '4c-resumo'; Tecla '%{F4}'; Start-Sleep 1; Tecla '{ENTER}'; Start-Sleep 1
  Get-Process | Where-Object { $_.Name -like 'Instalar-Iris*' } | Stop-Process -Force; Start-Sleep 2
  V 'cancelar não deixa nada' (-not (Test-Path "$casa\Iris.exe"))
  'Do começo ao fim pela janela, e o Pix'
  $p = Start-Process $Setup -PassThru; Start-Sleep 5; Tecla '{ENTER}'; Tecla '%e'; Tecla '{ENTER}'; Tecla '{ENTER}'; Tecla '{DOWN}{DOWN}'; Foto '4d-basica'; Tecla '{ENTER}'; Tecla '{ENTER}'; Tecla '{ENTER}'
  $b = $null; for ($i = 0; $i -lt 40 -and -not $b; $i++) { Start-Sleep -Milliseconds 500; $b = Botao 'Ajudar o projeto' }; Start-Sleep 1; Foto '7-fim'; V 'tela final, com o botão de ajudar' ([bool]$b)
  if ($b) { Clica $b; Foto '8-pix'; $c = Botao 'Copiar o Pix copia e cola'; V 'abriu o QR Code' ([bool]$c); if ($c) { Clica $c; $area = Get-Clipboard; "  copiou: $area"; V 'copiou o Pix, igual ao do instalador' ($area -ceq ([regex]::Match((Get-Content "$PSScriptRoot\iris.iss" -Raw -Encoding UTF8), '#define Pix "([^"]+)"').Groups[1].Value)) }; Clica (Botao 'Fechar') }
  Clica (Botao 'Concluir'); Start-Sleep 14; V 'concluir fecha o instalador e abre a Íris' ([bool](Iris)); Foto '9-aberta'
  'Instalação básica'
  V 'instalou' ((Instala '/TYPE=basica /TASKS=inicio,mesa') -eq 0)
  foreach ($f in 'Iris.exe', 'ouvido.py', 'habilidades.json', 'pintura.jpg', 'iris-config.json', 'baixar-partes.ps1', 'fechar.ps1') { V $f (Test-Path "$casa\$f") }
  V 'abre com o Windows' (Test-Path $inicio); V 'menu Iniciar' (Test-Path $menu); V 'Área de Trabalho' (Test-Path (Join-Path ([Environment]::GetFolderPath('Desktop')) 'Íris.lnk'))
  'O programa abre'
  Start-Process "$casa\Iris.exe" -WorkingDirectory $casa; Start-Sleep 14; V 'continua aberta depois de 14 s' ([bool](Iris)); Foto '5-iris'; Iris | ForEach-Object { Memoria 'programa' $_ }
  Get-ChildItem $casa -Filter 'por-que-fechou.txt' | ForEach-Object { Get-Content $_.FullName }
  $s = "$Fotos\faz.txt"; [IO.File]::WriteAllText("$Fotos\frases.txt", "que horas são`r`nabre a calculadora`r`nme lembra daqui a dez minutos de beber água`r`n"); $env:IRIS_SEM_IA = '1'; $q = Start-Process "$casa\Iris.exe" -ArgumentList "--sentido `"$Fotos\frases.txt`"" -PassThru; if (-not $q.WaitForExit(40000)) { $q.Kill() }; Get-ChildItem $Fotos -Filter 'frases.txt.*' | ForEach-Object { Get-Content $_.FullName -Encoding UTF8 }; $env:IRIS_SEM_IA = $null
  'Instalar por cima, com ela aberta, sem perder nada'
  & "$casa\fechar.ps1" -Casa $casa; $c = "$casa\iris-config.json"; $j = Get-Content $c -Raw -Encoding UTF8 | ConvertFrom-Json; $j.MinutosDeFoco = 42; [IO.File]::WriteAllText($c, ($j | ConvertTo-Json -Depth 10)); Start-Process "$casa\Iris.exe" -WorkingDirectory $casa; Start-Sleep 6
  V 'instalou por cima' ((Instala '/TYPE=basica /TASKS=""') -eq 0); V 'fechou a que estava aberta' (-not (Iris)); V 'configuração mantida' ((Get-Content $c -Raw) -match '"MinutosDeFoco"\s*:\s*42'); V 'saiu do início do Windows, como pedido' (-not (Test-Path $inicio))
  'Desinstalar, com ela aberta'
  Start-Process "$casa\Iris.exe" -WorkingDirectory $casa; Start-Sleep 6; Desinstala
  V 'fechou' (-not (Iris)); V 'tirou o programa' (-not (Test-Path "$casa\Iris.exe")); V 'tirou do menu' (-not (Test-Path $menu)); V 'guardou os dados da pessoa' (Test-Path $c); "  sobrou: $((Get-ChildItem $casa -ErrorAction SilentlyContinue).Name -join ', ')"
}
if ($Etapa -eq 'voz') {
  Get-ChildItem "$env:LOCALAPPDATA\Programs\Python" -ErrorAction SilentlyContinue | ForEach-Object { "  já havia: $($_.Name)" }
  'Pular no meio, com a janela aberta'
  $p = Start-Process $Setup -ArgumentList "/SILENT /SUPPRESSMSGBOXES /NORESTART /LOG=`"$Fotos\setup-pular.log`" /COMPONENTS=programa,voz /TASKS=`"`"" -PassThru; [void]$p.Handle; $b = $null
  for ($i = 0; $i -lt 60 -and -not $b -and -not $p.HasExited; $i++) { Start-Sleep -Milliseconds 500; $b = Botao 'Pular e baixar depois' }
  V 'mostrou o andamento, com o botão de pular' ([bool]$b); Start-Sleep 3; Foto '6-andamento'
  if ($b) { Clica $b }
  V 'terminou logo depois de pular' $p.WaitForExit(100000); V 'parou o download' ((Get-Content "$casa\instalacao.log" -Raw -Encoding UTF8) -match 'parado a pedido'); V 'o programa ficou instalado' (Test-Path "$casa\Iris.exe")
  if (-not $p.HasExited) { "$script:mau falha(s)"; exit 1 }
  $t = Get-Date; V 'instalou com a voz' ((Instala '/COMPONENTS=programa,voz /TASKS=""') -eq 0); "  levou $([int]((Get-Date) - $t).TotalSeconds) s"
  Get-Content "$casa\instalacao.log" -Encoding UTF8 | Select-Object -Last 40
  $py = Get-ChildItem "$env:LOCALAPPDATA\Programs\Python\Python3*\python.exe" | Where-Object { Test-Path (Join-Path $_.DirectoryName 'Lib\site-packages\faster_whisper') } | Select-Object -First 1
  V 'Python com o Whisper no lugar que a Íris procura' ([bool]$py)
  $o = & $py.FullName -I "$PSScriptRoot\provar-voz.py" "$casa\ouvido.py" "$PSScriptRoot\..\testes\voz" | Out-String; $o; V 'o Whisper entendeu a frase' ($o -match 'capital da Fran')
  "  tamanho da voz: $([int]((Get-ChildItem "$($py.DirectoryName)", "$env:USERPROFILE\.cache\huggingface" -Recurse -File | Measure-Object Length -Sum).Sum / 1MB)) MB"
  $t = Get-Date; V 'de novo: não baixa outra vez' ((Instala '/COMPONENTS=programa,voz /TASKS=""') -eq 0 -and ((Get-Date) - $t).TotalSeconds -lt 60)
}
if ($Etapa -eq 'ia') {
  $t = Get-Date; V 'instalou com a IA' ((Instala '/COMPONENTS=programa,ia /TASKS=""') -eq 0); "  levou $([int]((Get-Date) - $t).TotalSeconds) s"
  Get-Content "$casa\instalacao.log" -Encoding UTF8 | Select-Object -Last 40
  $j = Get-Content "$casa\iris-config.json" -Raw -Encoding UTF8 | ConvertFrom-Json; "  servidor: $($j.IaServidor)"; "  modelo: $($j.IaArquivo)"
  V 'configuração aponta para os dois' ($j.IaServidor -and $j.IaArquivo -and (Test-Path $j.IaServidor) -and (Test-Path $j.IaArquivo))
  if ($j.IaServidor) {
    # os mesmos argumentos do Motor.cs, no processador: esta máquina não tem placa de vídeo
    $olho = Get-ChildItem "$casa\ia\mmproj*.gguf" | Select-Object -First 1
    $p = Start-Process $j.IaServidor -ArgumentList "--host 127.0.0.1 --port 8099 -m `"$($j.IaArquivo)`" -ngl 0 -t 4 -c 4096 -np 1 -fa auto --jinja --no-webui -a iris --mmproj `"$($olho.FullName)`" --image-max-tokens 768" -PassThru -WindowStyle Hidden -RedirectStandardError "$Fotos\llama.log" -RedirectStandardOutput "$Fotos\llama-saida.log"
    $ok = $false; for ($i = 0; $i -lt 240 -and -not $ok -and -not $p.HasExited; $i++) { try { $ok = (Invoke-WebRequest 'http://127.0.0.1:8099/health' -UseBasicParsing -TimeoutSec 2).StatusCode -eq 200 } catch { Start-Sleep 1 } }
    V 'o servidor aceita os argumentos da Íris e abre' $ok
    if ($ok) { $b = [Text.Encoding]::UTF8.GetBytes((@{ messages = @(@{ role = 'user'; content = 'Qual é a capital da França? Responda com uma palavra.' }); max_tokens = 12 } | ConvertTo-Json -Depth 5)); $r = Invoke-RestMethod 'http://127.0.0.1:8099/v1/chat/completions' -Method Post -ContentType 'application/json' -Body $b -TimeoutSec 240; "  resposta: $($r.choices[0].message.content)"; V 'respondeu' ($r.choices[0].message.content -match 'Paris') } else { Get-Content "$Fotos\llama.log" -Tail 20 }
    if (-not $p.HasExited) { Memoria 'IA no processador' $p; $p.Kill(); $p.WaitForExit() }; "  tamanho da IA: $([int]((Get-ChildItem "$casa\ia" -Recurse -File | Measure-Object Length -Sum).Sum / 1MB)) MB"
  }
  Desinstala; V 'a desinstalação tira o modelo' (-not (Test-Path "$casa\ia"))
}
if ($Etapa -eq 'codigo') {
  'O caminho do INSTALAR.cmd, montando a partir do código'
  $raiz = Split-Path $PSScriptRoot
  $log = "$casa\instalacao.log"; $pronto = { (Test-Path $log) -and (Get-Content $log -Raw -Encoding UTF8) -match 'pronto' }
  function Abre($extra) { $p = Start-Process "$raiz\INSTALAR.cmd" -ArgumentList $extra -PassThru; Start-Sleep 6; $p }
  function Espera($s, [scriptblock]$que) { for ($i = 0; $i -lt $s; $i++) { if (& $que) { return $true }; Start-Sleep 1 }; return $false }
  $p = Abre '-SoBasico'; Foto 'c1-aviso'; Tecla 'n{ENTER}'; Start-Sleep 2; Foto 'c2-nao'; Tecla '{ENTER}'; V 'dizer não: termina sem instalar' ((Espera 15 { $p.HasExited }) -and -not (Test-Path "$casa\Iris.exe"))
  cmd.exe /c "`"$raiz\INSTALAR.cmd`" -SoBasico < nul" | Out-Null; V 'sem resposta nenhuma: também não instala' (-not (Test-Path "$casa\Iris.exe"))
  $p = Abre '-SoBasico'; Tecla 's{ENTER}'; V 'básico: instalou e abriu' (Espera 60 { Iris }); Start-Sleep 3; Tecla '{ENTER}'; V 'terminou' (Espera 20 { $p.HasExited })
  & "$casa\fechar.ps1" -Casa $casa; Start-Sleep 2 # aberta, ela pode pegar a primeira tecla
  $p = Abre ' '; Start-Sleep 3; Tecla 's{ENTER}'; Start-Sleep 25; Foto 'c3-voz'; Tecla 's{ENTER}'; Start-Sleep 2; Tecla 'n{ENTER}'; V 'com a voz: baixou' (Espera 200 $pronto); V 'e abriu de novo' (Espera 60 { Iris }); Start-Sleep 3; Foto 'c4-fim'; Tecla '{ENTER}'; V 'terminou' (Espera 20 { $p.HasExited })
  $o = powershell -NoProfile -ExecutionPolicy Bypass -File "$raiz\Iris\instalar-tudo.ps1" -Conferir 6>&1 | Out-String; $o; V 'conferir: três prontos, falta só a IA' (([regex]::Matches($o, '\[ok\]').Count -eq 3) -and ([regex]::Matches($o, '\[falta\]').Count -eq 1))
  'A parte da placa NVIDIA: esta máquina não tem uma, então só confere o que baixa'
  powershell -NoProfile -ExecutionPolicy Bypass -File "$casa\baixar-partes.ps1" -Casa $casa -Voz -Acelera -Turbo; V 'baixou sem erro' ($LASTEXITCODE -eq 0)
  V 'biblioteca da placa' (Test-Path "$env:LOCALAPPDATA\Programs\Python\Python3*\Lib\site-packages\nvidia\cublas\bin\cublas64_12.dll"); V 'modelo maior' (Test-Path "$env:USERPROFILE\.cache\huggingface\hub\models--mobiuslabsgmbh--faster-whisper-large-v3-turbo\snapshots\*\model.bin")
}
"$script:mau falha(s)"; exit [int]($script:mau -gt 0)
