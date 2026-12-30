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

  Add-Type 'using System; using System.Runtime.InteropServices; public static class M { [StructLayout(LayoutKind.Sequential)] public struct P { public int X, Y; } [StructLayout(LayoutKind.Sequential)] public struct U { public uint T, Q; } [DllImport("user32.dll")] public static extern bool GetCursorPos(out P p); [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y); [DllImport("user32.dll")] public static extern void mouse_event(uint f, int x, int y, uint d, UIntPtr e); [DllImport("user32.dll")] public static extern IntPtr WindowFromPoint(P p); [DllImport("user32.dll")] public static extern bool GetLastInputInfo(ref U u); public static uint Parado() { var u = new U { T = 8 }; GetLastInputInfo(ref u); return unchecked((uint)Environment.TickCount - u.Q); } }'

  function Calmo { $q = (Get-Date).AddSeconds(90); while ([M]::Parado() -lt 2500 -and (Get-Date) -lt $q) { Start-Sleep -Milliseconds 200 } }

  function Poe($x, $y) { [void][M]::SetCursorPos($x, $y); [M]::mouse_event(1, 0, 0, 0, [UIntPtr]::Zero) }

  function Centro { $b = $w.Current.BoundingRectangle; $b.Left + $b.Width / 2 }

  function Dono($x, $y) { $q = New-Object M+P; $q.X = $x; $q.Y = $y; [M]::WindowFromPoint($q) -eq $h }

  function Ate($cond, $seg = 4) { $t = [Diagnostics.Stopwatch]::StartNew(); while ($t.Elapsed.TotalSeconds -lt $seg) { if (& $cond) { return [int]$t.ElapsedMilliseconds }; Start-Sleep -Milliseconds 30 }; -1 }

  function Firme { $a = Centro; do { $u = $a; Start-Sleep -Milliseconds 120; $a = Centro } while ([Math]::Abs($a - $u) -gt .5); $a }

  function Diz($nome, $ok, $mais) { "$nome $(if ($ok) { 'OK' } else { 'FALHOU' })  $mais" }

  [void](Ate { Dono 1080 25 } 8); $de = New-Object M+P; Calmo; [void][M]::GetCursorPos([ref]$de)

  try {

    $casa = Firme; Poe 1000 25; Start-Sleep -Milliseconds 200; Diz 'passar rapido nao mexe' ([Math]::Abs((Centro) - $casa) -lt 1) ''

    $ms = Ate { [Math]::Abs((Centro) - $casa) -gt 30 }; $c1 = Firme; Diz 'parou em cima, desviou' ($ms -ge 0 -and $c1 -lt 1000) "centro $casa -> $c1"; Diz 'o lugar do mouse ficou livre' (-not (Dono 1000 25)) ''

    Start-Sleep -Milliseconds 2000; Diz 'nao volta enquanto voce esta ali' ([Math]::Abs((Centro) - $c1) -lt 1) ''

    Poe ([int]$c1 - 40) 25; $ms = Ate { [Math]::Abs((Centro) - $c1) -gt 30 }; $c2 = Firme; Diz 'segui ela, desviou de novo' ($ms -ge 0 -and -not (Dono ([int]$c1 - 40) 25)) "centro $c1 -> $c2"

    Poe 960 600; $ms = Ate { [Math]::Abs((Centro) - $casa) -lt 1 } 6; Diz 'sai de perto, voltou ao meio' ($ms -ge 0) "em $ms ms"

    Poe 900 25; [void](Ate { [Math]::Abs((Centro) - $casa) -gt 30 }); $c3 = Firme; Diz 'do outro lado, foge para a direita' ($c3 -gt 1000) "centro $c3"

    Poe 960 600; $ms = Ate { [Math]::Abs((Centro) - $casa) -lt 1 } 6; Diz 'estava de lado, voltou ao meio' ($ms -gt 500) "de $c3 para $(Centro) em $ms ms"; Start-Sleep -Milliseconds 300

    Poe 1080 25; Start-Sleep -Milliseconds 120; $pt = [IntPtr](((25) -shl 16) -bor (1080 - [int]$w.Current.BoundingRectangle.Left)); [void][J]::PostMessage($h, 0x201, [IntPtr]1, $pt); [void][J]::PostMessage($h, 0x202, [IntPtr]0, $pt); $ms = Ate { [bool](Acha ([Windows.Automation.ControlType]::Edit)) }; Diz 'clicar logo abre o painel' ($ms -ge 0) ''

    Start-Sleep -Milliseconds 1500; Diz 'painel aberto nao foge' ([Math]::Abs((Centro) - $casa) -lt 1) ''

    [void][J]::PostMessage($h, 0x100, [IntPtr]27, [IntPtr]0x10001); [void](Ate { -not (Acha ([Windows.Automation.ControlType]::Edit)) }); Start-Sleep -Milliseconds 300

    Poe 1000 25; [void](Ate { [Math]::Abs((Centro) - $casa) -gt 30 }); [void](Firme); [void][J]::PostMessage($h, 0x312, [IntPtr]1, [IntPtr]0); Diz 'chamei com ela de lado, voltou ao meio' ((Ate { [Math]::Abs((Centro) - $casa) -lt 1 }) -ge 0) ''

  } finally { [void][M]::SetCursorPos($de.X, $de.Y) }

  "viva $(-not $p.HasExited)"

} finally { if (-not $p.HasExited) { $p.Kill() }; Get-Process charmap -ErrorAction SilentlyContinue | Stop-Process }

