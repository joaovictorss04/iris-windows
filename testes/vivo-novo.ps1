param($origem, $s, [switch]$todas)

# roda numa cópia, para não mexer na configuração de verdade

$g = "$s\copia"; Remove-Item $g -Recurse -Force -ErrorAction SilentlyContinue; New-Item -ItemType Directory $g | Out-Null; Copy-Item "$origem\Iris.exe", "$origem\ouvido.py", "$origem\iris-config.json", "$origem\pintura.jpg", "$origem\habilidades.json" $g

$env:IRIS_SEM_IA = $null; $env:IRIS_SEM_BARRA = "1"; $env:IRIS_OUVIDO_TESTE = "$s\ouvir.txt"

if (Get-Process Iris -ErrorAction SilentlyContinue) { 'ja tem uma Iris aberta; nao mexo nela'; exit 1 }

if (Get-Process charmap -ErrorAction SilentlyContinue) { 'Mapa de Caracteres ja aberto; nao mexo nele'; exit 1 }

Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes, System.Drawing

Add-Type 'using System; using System.Runtime.InteropServices; public static class J { [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l); [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int i); [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow(); }'

$env:IRIS_SO_PROCESSO = $null; if (-not $todas) { $k = Start-Process powershell -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$s\cores.ps1`"" -WindowStyle Hidden -PassThru; $env:IRIS_SO_PROCESSO = $k.Id; Start-Sleep 3 }

$env:IRIS_SEM_IA = "1"; $env:IRIS_PASTA_TESTE = "$s\falsa"; Remove-Item "$s\falsa" -Recurse -Force -ErrorAction SilentlyContinue; [void](New-Item -ItemType Directory "$s\falsa\temp"); [IO.File]::WriteAllBytes("$s\falsa\temp\velho.bin", (New-Object byte[] 8000000)); $o1 = Get-Item "$s\falsa\temp\velho.bin"; $o1.CreationTime = $o1.LastWriteTime = (Get-Date).AddDays(-30); 'x' > "$s\falsa\temp\novo.txt"; 'a' > "$s\falsa\conta.pdf"; 'a' > "$s\falsa\foto.jpg"; 'a' > "$s\falsa\dados.xlsx"
$p = Start-Process "$g\Iris.exe" -PassThru

try {

  $A = [Windows.Automation.AutomationElement]; $cP = New-Object Windows.Automation.PropertyCondition($A::ProcessIdProperty, $p.Id); $w = $null

  $fim = (Get-Date).AddSeconds(15); while (-not $w -and (Get-Date) -lt $fim) { $w = $A::RootElement.FindAll('Children', $cP) | Where-Object { $_.Current.Name -eq 'Íris' } | Select-Object -First 1; Start-Sleep -Milliseconds 150 }

  $h = [IntPtr]$w.Current.NativeWindowHandle; $ex = [J]::GetWindowLong($h, -20); "janela: por cima $(($ex -band 8) -ne 0) | fora da barra $(($ex -band 0x80) -ne 0) | nao rouba foco $(($ex -band 0x08000000) -ne 0)"

  function Acha($tipo, $nome) { $c = New-Object Windows.Automation.PropertyCondition($A::ControlTypeProperty, $tipo); foreach ($e in $w.FindAll('Descendants', $c)) { if (-not $e.Current.IsOffscreen -and (-not $nome -or $e.Current.Name -eq $nome)) { return $e } } }

  function Textos { foreach ($e in $w.FindAll('Descendants', (New-Object Windows.Automation.PropertyCondition($A::ControlTypeProperty, [Windows.Automation.ControlType]::Text)))) { if (-not $e.Current.IsOffscreen -and $e.Current.Name) { $e.Current.Name } } }

  function Espera($re, $seg = 10) { $q = (Get-Date).AddSeconds($seg); do { $r = @(Textos | Where-Object { $_ -match $re }); if ($r.Count) { return "OK  $($r[0])" }; Start-Sleep -Milliseconds 100 } while ((Get-Date) -lt $q); "FALHOU  esperava /$re/, tinha: $((Textos) -join ' / ')" }

  function Abre { $q = (Get-Date).AddSeconds(10); while ((Get-Date) -lt $q) { $e = Acha ([Windows.Automation.ControlType]::Edit); if ($e) { return $e }; [void][J]::PostMessage($h, 0x312, [IntPtr]2, [IntPtr]0); Start-Sleep -Milliseconds 700 } }

  function Pede($x) { $e = Abre; if (-not $e) { "  painel nao abriu"; return }; $e.GetCurrentPattern([Windows.Automation.ValuePattern]::Pattern).SetValue($x); Start-Sleep -Milliseconds 150; if ([J]::GetForegroundWindow() -ne $h) { '  (sem foco no painel)' }; [void][J]::PostMessage($h, 0x100, [IntPtr]13, [IntPtr]0x1C0001); [void][J]::PostMessage($h, 0x101, [IntPtr]13, [IntPtr]0xC01C0001L) }

  function Clica($n) { $b = Acha ([Windows.Automation.ControlType]::Button) $n; if ($b) { $b.GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke() } else { "  sem botao $n" } }

  function Vivo { [bool](Get-Process charmap -ErrorAction SilentlyContinue) }

  Start-Sleep 3

  Add-Type 'using System; using System.Text; using System.Runtime.InteropServices; public static class K { [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetWindowText(IntPtr h, StringBuilder s, int n); }'

  function Frente { $b = New-Object Text.StringBuilder 200; [void][K]::GetWindowText([J]::GetForegroundWindow(), $b, 200); $b.ToString() }

  function Painel($seg = 6) { $q = (Get-Date).AddSeconds($seg); do { $z = $A::RootElement.FindAll('Children', $cP) | Where-Object { $_.Current.Name -eq 'Janelas abertas' } | Select-Object -First 1; if ($z) { return $z }; Start-Sleep -Milliseconds 100 } while ((Get-Date) -lt $q) }

  function Sumiu { $q = (Get-Date).AddSeconds(4); while ((Painel 0) -and (Get-Date) -lt $q) { Start-Sleep -Milliseconds 100 }; -not (Painel 0) }

  function Botoes($z) { @($z.FindAll('Descendants', (New-Object Windows.Automation.PropertyCondition($A::ControlTypeProperty, [Windows.Automation.ControlType]::Button))) | Where-Object { -not $_.Current.IsOffscreen }) }

  function Dizeres($z) { $n = (Botoes $z).Count; if ($n -eq 1) { "1 janela aberta" } else { "$n janelas abertas" } }

  function Pixel($x, $y) { $r = New-Object Drawing.Bitmap 1, 1; $d = [Drawing.Graphics]::FromImage($r); $d.CopyFromScreen([int]$x, [int]$y, 0, 0, $r.Size); $c = $r.GetPixel(0, 0); $d.Dispose(); $r.Dispose(); $c }

  Add-Type 'using System; using System.Runtime.InteropServices; public static class M { [StructLayout(LayoutKind.Sequential)] public struct U { public uint T, Q; } [DllImport("user32.dll")] public static extern bool GetLastInputInfo(ref U u); public static uint Parado() { var u = new U { T = 8 }; GetLastInputInfo(ref u); return unchecked((uint)Environment.TickCount - u.Q); } }'

  function Calmo { $q = (Get-Date).AddSeconds(60); while ([M]::Parado() -lt 2500 -and (Get-Date) -lt $q) { Start-Sleep -Milliseconds 200 }; $script:calma = (Get-Date).AddMilliseconds(-[M]::Parado()) }

  function Mexeu { if ((Get-Date).AddMilliseconds(-[M]::Parado()) -gt $script:calma.AddMilliseconds(60)) { '(voce mexeu no meio)' } }

  Start-Sleep 2
  Add-Type -ReferencedAssemblies System.Drawing 'using System; using System.Drawing; using System.Runtime.InteropServices; public static class Foto { [DllImport("user32.dll")] static extern bool PrintWindow(IntPtr h, IntPtr d, uint f); public static void Tira(IntPtr h, int w, int a, string p) { using (var b = new Bitmap(w, a)) { using (var g = Graphics.FromImage(b)) { IntPtr d = g.GetHdc(); PrintWindow(h, d, 2); g.ReleaseHdc(d); } b.Save(p); } } }'
  function Doca { $A::RootElement.FindAll('Children', $cP) | Where-Object { $_.Current.Name -eq 'Apps da Íris' } | Select-Object -First 1 }
  $do = Doca; "doca      $((Botoes $do | ForEach-Object { $_.Current.Name }) -join ', ')"; $b0 = $do.Current.BoundingRectangle; [Foto]::Tira([IntPtr]$do.Current.NativeWindowHandle, [int]$b0.Width, [int]$b0.Height, "$s\doca.png")
  Pede 'coloca a calculadora na barrinha'; "          $(Espera 'entrou na barrinha')"; Start-Sleep 2; "          agora: $((Botoes (Doca) | ForEach-Object { $_.Current.Name }) -join ', ')"; Pede 'tira a calculadora da barrinha'; "          $(Espera '^Tirei')"
  Pede 'quanto que está minha internet'; "internet  $(Espera 'MB por segundo' 12)"; "          $(Espera 'envia .* MB/s' 20)"; $r = New-Object Drawing.Bitmap 700, 70; $d = [Drawing.Graphics]::FromImage($r); $d.CopyFromScreen(610, 0, 0, 0, $r.Size); $r.Save("$s\internet.png"); $d.Dispose(); $r.Dispose()
  Pede 'verifica o status da rede'; "rede      $(Espera 'internet|sem rede' 12)"; Pede 'como está o computador'; "pc        $(Espera 'processador em')"
  # pasta de mentira: um temporário velho, um novo e três arquivos soltos
  $d0 = (Get-Date).AddDays(-30); Pede 'faz uma limpa no meu computador'; "limpeza   $(Espera '^Apagar .* tempor')"; Clica 'Agora não'; Start-Sleep 1; "          neguei, velho continua: $(Test-Path "$s\falsa\temp\velho.bin")"
  Pede 'faz uma limpa no meu computador'; [void](Espera '^Apagar'); Clica 'Pode'; "          $(Espera 'liberei')"; "          velho sumiu: $(-not (Test-Path "$s\falsa\temp\velho.bin")), novo ficou: $(Test-Path "$s\falsa\temp\novo.txt")"
  Pede 'organiza minhas pastas'; "pastas    $(Espera '^Organizar 3 arquivos')"; Clica 'Pode'; "          $(Espera '^Organizei 3')"; "          $((Get-ChildItem "$s\falsa" -Recurse -File | ForEach-Object { $_.FullName.Substring("$s\falsa\".Length) }) -join ', ')"; Pede 'desfaz a organização'; "          $(Espera '^Voltei 3')"; "          $((Get-ChildItem "$s\falsa" -Recurse -File | ForEach-Object { $_.FullName.Substring("$s\falsa\".Length) }) -join ', ')"
  Pede 'desinstala o Blender'; "serio     $(Espera '^Desinstalar')"; Clica 'Agora não'; Start-Sleep 1; Pede 'desliga o computador'; "          $(Espera '^Desligar o comp')"; Clica 'Agora não'; Start-Sleep 1
  Pede 'me avisa em 12 segundos para olhar o forno'; "lembrete  $(Espera '^Combinado')"; "          $(Espera 'hora de olhar o forno' 25)"; Start-Sleep 8; "          continua na tela depois de 8 s: $([bool](@(Textos) -match 'olhar o forno'))"
  Pede 'tenho que entregar o projeto do Hackathon até segunda-feira, meia-noite'; "prazo     $(Espera '^Guardei')"; Pede 'quais são meus lembretes'; "          $(Espera 'Hackathon')"
  # a mesma configuração, com o dia do prazo chegado e a Íris aberta de novo
  $p.Kill(); $p.WaitForExit(); Start-Sleep 1; $c0 = Get-Content "$g\iris-config.json" -Raw -Encoding UTF8 | ConvertFrom-Json; $c0.Lembretes[-1].Avisa = (Get-Date).AddMinutes(-1).ToString('yyyy-MM-ddTHH:mm:ss'); $c0.Lembretes[-1].Quando = (Get-Date).Date.AddHours(23).AddMinutes(59).ToString('yyyy-MM-ddTHH:mm:ss'); [IO.File]::WriteAllText("$g\iris-config.json", ($c0 | ConvertTo-Json -Depth 6)); $p = Start-Process "$g\Iris.exe" -PassThru; $cP = New-Object Windows.Automation.PropertyCondition($A::ProcessIdProperty, $p.Id); $w = $null; $fim = (Get-Date).AddSeconds(15); while (-not $w -and (Get-Date) -lt $fim) { $w = $A::RootElement.FindAll('Children', $cP) | Where-Object { $_.Current.Name -eq 'Íris' } | Select-Object -First 1; Start-Sleep -Milliseconds 100 }
  "no dia    $(Espera 'último dia' 15)"; $r = New-Object Drawing.Bitmap 700, 70; $d = [Drawing.Graphics]::FromImage($r); $d.CopyFromScreen(610, 0, 0, 0, $r.Size); $r.Save("$s\aviso.png"); $d.Dispose(); $r.Dispose(); "viva      $(-not $p.HasExited)"
} finally { if ($k -and -not $k.HasExited) { $k.Kill() }; if (-not $p.HasExited) { $p.Kill() }; Get-Process charmap -ErrorAction SilentlyContinue | Stop-Process }

