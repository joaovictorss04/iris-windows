param($origem, $s)

# roda numa cópia, para não mexer na configuração de verdade

$g = "$s\copia"; Remove-Item $g -Recurse -Force -ErrorAction SilentlyContinue; New-Item -ItemType Directory $g | Out-Null; Copy-Item "$origem\Iris.exe", "$origem\ouvido.py", "$origem\iris-config.json", "$origem\pintura.jpg", "$origem\habilidades.json" $g

$env:IRIS_SEM_IA = "1"; $env:IRIS_SEM_BARRA = "1"; $env:IRIS_OUVIDO_TESTE = "$s\ouvir.txt"

if (Get-Process Iris -ErrorAction SilentlyContinue) { 'ja tem uma Iris aberta; nao mexo nela'; exit 1 }

if (Get-Process charmap -ErrorAction SilentlyContinue) { 'Mapa de Caracteres ja aberto; nao mexo nele'; exit 1 }

Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes, System.Drawing

Add-Type 'using System; using System.Runtime.InteropServices; public static class J { [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l); [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int i); [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow(); }'

$p = Start-Process "$g\Iris.exe" -PassThru

try {

  $A = [Windows.Automation.AutomationElement]; $cP = New-Object Windows.Automation.PropertyCondition($A::ProcessIdProperty, $p.Id); $w = $null

  $fim = (Get-Date).AddSeconds(15); while (-not $w -and (Get-Date) -lt $fim) { $w = $A::RootElement.FindAll('Children', $cP) | Where-Object { $_.Current.Name -eq 'Íris' } | Select-Object -First 1; Start-Sleep -Milliseconds 150 }

  $h = [IntPtr]$w.Current.NativeWindowHandle; $ex = [J]::GetWindowLong($h, -20); "janela: por cima $(($ex -band 8) -ne 0) | fora da barra $(($ex -band 0x80) -ne 0) | nao rouba foco $(($ex -band 0x08000000) -ne 0)"

  function Acha($tipo, $nome) { $c = New-Object Windows.Automation.PropertyCondition($A::ControlTypeProperty, $tipo); foreach ($e in $w.FindAll('Descendants', $c)) { if (-not $e.Current.IsOffscreen -and (-not $nome -or $e.Current.Name -eq $nome)) { return $e } } }

  function Textos { foreach ($e in $w.FindAll('Descendants', (New-Object Windows.Automation.PropertyCondition($A::ControlTypeProperty, [Windows.Automation.ControlType]::Text)))) { if (-not $e.Current.IsOffscreen -and $e.Current.Name) { $e.Current.Name } } }

  function Espera($re, $seg = 10) { $q = (Get-Date).AddSeconds($seg); do { $r = @(Textos | Where-Object { $_ -match $re }); if ($r.Count) { return "OK  $($r[0])" }; Start-Sleep -Milliseconds 100 } while ((Get-Date) -lt $q); "FALHOU  esperava /$re/, tinha: $((Textos) -join ' / ')" }

  function Abre { $q = (Get-Date).AddSeconds(10); while ((Get-Date) -lt $q) { $e = Acha ([Windows.Automation.ControlType]::Edit); if ($e) { return $e }; [void][J]::PostMessage($h, 0x312, [IntPtr]2, [IntPtr]0); Start-Sleep -Milliseconds 700 } }

  function Pede($x, $vez = 0) { $e = Abre; if (-not $e) { "  painel nao abriu"; return }; $e.GetCurrentPattern([Windows.Automation.ValuePattern]::Pattern).SetValue($x); Start-Sleep -Milliseconds 150; if ([J]::GetForegroundWindow() -ne $h -and $vez -lt 4) { '  (voce clicou em outra coisa; tento de novo)'; Start-Sleep -Milliseconds 900; Pede $x ($vez + 1); return }; [void][J]::PostMessage($h, 0x100, [IntPtr]13, [IntPtr]0x1C0001); [void][J]::PostMessage($h, 0x101, [IntPtr]13, [IntPtr]0xC01C0001L) }

  function Clica($n) { $b = Acha ([Windows.Automation.ControlType]::Button) $n; if ($b) { $b.GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke() } else { "  sem botao $n" } }

  function Vivo { [bool](Get-Process charmap -ErrorAction SilentlyContinue) }

  Start-Sleep 3

  Pede 'que horas são'; "hora      $(Espera '^São \d\d:\d\d')"; Start-Sleep 1

  Pede 'aumenta o volume em 0'; "volume    $(Espera '^Volume em \d+')"; Start-Sleep 1

  Pede 'abre o mapa de caracteres'; "abrir     $(Espera '^Abrindo Mapa')"; Start-Sleep 1; "          abriu de verdade: $(Vivo)"

  Pede 'fecha o mapa de caracteres'; "fechar    $(Espera '^(Pedi para fechar|Fechei)')"; Start-Sleep 2; "          fechou direto, sem perguntar: $(-not (Vivo))"

  Start-Sleep 2

  Pede 'formata o meu disco'; "recusa    $(Espera 'ainda não sei fazer')"

  Pede 'anota testar a Iris'; "tarefa    $(Espera '^testar a Iris')"

  Pede 'bebi 300 ml'; "agua      $(Espera '^Hoje você já bebeu 0,3')"; Start-Sleep 1

  Pede 'minha cidade é Brasília'; "tempo     $(Espera '^Brasília: -?\d+°' 20)"; Start-Sleep 1

  Pede 'foco 2'; "foco      $(Espera '^[12]:\d\d$' 8)"; Start-Sleep 1

  $r = New-Object Drawing.Bitmap 400, 60; $d = [Drawing.Graphics]::FromImage($r); $d.CopyFromScreen(760, 0, 0, 0, $r.Size); $r.Save("$s\real.png"); $d.Dispose(); $r.Dispose()

  Pede 'para o foco'; "parar     $(Espera '^Foco encerrado')"; Start-Sleep 1

  Pede 'resumo do dia'; "resumo    $(Espera '°.*[Tt]estar a Iris.*água')"

  $vidros = @($A::RootElement.FindAll('Children', $cP) | Where-Object { $_.Current.Name -eq 'Vidro da Íris' })
  if ($vidros.Count) { throw 'A camada retangular de vidro voltou a aparecer.' }
  'widgets   sem janela extra de fundo'

  Pede 'me recomenda 3 vídeos'; "pergunta  $(Espera '^Posso ver seu hist')"; Clica 'Agora não'; Start-Sleep 1; "          negou, continua sem permissao: $((Get-Content "$g\iris-config.json" -Raw) -notmatch 'PodeVerYoutube":true')"

  Pede 'me recomenda 3 vídeos'; [void](Espera '^Posso ver seu hist'); Clica 'Pode'; "videos    $(Espera '^Vídeos novos dos canais' 40)"; "          $((Textos | Where-Object { $_.Length -gt 12 } | Select-Object -First 9) -join ' | ')"

  Start-Sleep -Milliseconds 600; $m = Acha ([Windows.Automation.ControlType]::Button) '+200 ml'; "          painel inteiro, sem corte: $([bool]$m -and $m.Current.BoundingRectangle.Height -gt 20)"

  Pede 'modo descanso'; Start-Sleep 2; $z = @($A::RootElement.FindAll('Children', $cP) | Where-Object { $_.Current.Name -match 'descanso' }); $b = $z[0].Current.BoundingRectangle; "descanso  abriu: $($z.Count -eq 1), $($b.Width)x$($b.Height)"; [void][J]::PostMessage([IntPtr]$z[0].Current.NativeWindowHandle, 0x201, [IntPtr]1, [IntPtr]0x00640064); Start-Sleep 2; "          clique saiu: $(@($A::RootElement.FindAll('Children', $cP) | Where-Object { $_.Current.Name -match 'descanso' }).Count -eq 0)"

  "guardado  $(((Get-Content "$g\iris-config.json" -Raw -Encoding UTF8) -replace '\s+', ' '))"

  Start-Sleep 5; $p.Refresh(); $c0 = $p.TotalProcessorTime; Start-Sleep 15; $p.Refresh(); "peso      {0:N2}% do processador, {1:N0} MB" -f ((($p.TotalProcessorTime - $c0).TotalSeconds / 15 / [Environment]::ProcessorCount) * 100), ($p.WorkingSet64 / 1MB); "viva      $(-not $p.HasExited)"

} finally { if (-not $p.HasExited) { $p.Kill() }; Get-Process charmap -ErrorAction SilentlyContinue | Stop-Process }

