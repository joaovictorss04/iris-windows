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

  function Pede($x) { $e = Abre; if (-not $e) { "  painel nao abriu"; return }; $e.GetCurrentPattern([Windows.Automation.ValuePattern]::Pattern).SetValue($x); Start-Sleep -Milliseconds 150; if ([J]::GetForegroundWindow() -ne $h) { '  (sem foco no painel)' }; [void][J]::PostMessage($h, 0x100, [IntPtr]13, [IntPtr]0x1C0001); [void][J]::PostMessage($h, 0x101, [IntPtr]13, [IntPtr]0xC01C0001L) }

  function Clica($n) { $b = Acha ([Windows.Automation.ControlType]::Button) $n; if ($b) { $b.GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke() } else { "  sem botao $n" } }

  function Vivo { [bool](Get-Process charmap -ErrorAction SilentlyContinue) }

  Start-Sleep 3



  Add-Type 'using System; using System.Runtime.InteropServices; public static class Rato { [StructLayout(LayoutKind.Sequential)] public struct P { public int X, Y; } [DllImport("user32.dll")] public static extern bool GetCursorPos(out P p); [DllImport("user32.dll")] public static extern bool SetCursorPos(int x, int y); [DllImport("user32.dll")] public static extern void mouse_event(uint f, int x, int y, uint d, UIntPtr e); }'

  # centro do branco dos olhos e quantos pontos azuis de lagrima ha na barra

  function Olhos($arq) { $r = New-Object Drawing.Bitmap 100, 42; $d = [Drawing.Graphics]::FromImage($r); $d.CopyFromScreen(910, 0, 0, 0, $r.Size); $d.Dispose(); $sx = $sy = $n = $az = 0; for ($x = 0; $x -lt 100; $x++) { for ($y = 0; $y -lt 42; $y++) { $c = $r.GetPixel($x, $y); if ($c.R -gt 200 -and $c.G -gt 200 -and $c.B -gt 200) { $sx += $x; $sy += $y; $n++ } elseif ($c.B -gt 120 -and $c.B - $c.R -gt 40) { $az++ } } }; if ($arq) { $r.Save($arq) }; $r.Dispose(); if (-not $n) { return @{ x = -1; y = -1; n = 0; az = $az } }; @{ x = $sx / $n; y = $sy / $n; n = $n; az = $az } }

  function Vai($x, $y) { [void][Rato]::SetCursorPos($x, $y); [Rato]::mouse_event(1, 1, 0, 0, [UIntPtr]::Zero); Start-Sleep -Milliseconds 900; $m = 1..5 | ForEach-Object { $o = Olhos; Start-Sleep -Milliseconds 60; $o } | Sort-Object { $_.n } -Descending | Select-Object -First 1; $m }

  Start-Sleep 2; $de = New-Object Rato+P; [void][Rato]::GetCursorPos([ref]$de)

  try { $e = Vai 40 700; $d = Vai 1880 700; $c = Vai 960 300; $b = Vai 960 1000 } finally { [void][Rato]::SetCursorPos($de.X, $de.Y) }

  "olhos: mouse na esquerda x={0:N1} | no meio x={1:N1} | na direita x={2:N1} | em cima y={3:N1} | embaixo y={4:N1}" -f $e.x, $c.x, $d.x, $c.y, $b.y

  "seguem o mouse: $(if ($e.x -lt $c.x - 4 -and $d.x -gt $c.x + 4 -and $b.y -gt $c.y + 1) { 'OK' } else { 'FALHOU' })"

  $antes = Olhos; Pede 'kkkkk'; $max = 0; $mi = 999; $ma = 0; $q = (Get-Date).AddSeconds(3.2); while ((Get-Date) -lt $q) { $o = Olhos; if ($o.n -gt 20) { $mi = [Math]::Min($mi, $o.x); $ma = [Math]::Max($ma, $o.x) }; if ($o.az -gt $max) { $max = $o.az }; Start-Sleep -Milliseconds 60 }

  $q = (Get-Date).AddSeconds(6); do { Start-Sleep -Milliseconds 200; $o = Olhos } while ($o.az -gt 0 -and (Get-Date) -lt $q); Start-Sleep -Milliseconds 400; $o = Olhos

  "risada: lagrimas $max, olhos balancaram de $([Math]::Round($mi, 1)) a $([Math]::Round($ma, 1)) -> $(if ($max -eq 0 -and $ma - $mi -gt 2 -and $o.n -gt 0) { 'OK' } else { 'FALHOU' })"

  "viva: $(-not $p.HasExited)"

} finally { if (-not $p.HasExited) { $p.Kill() }; Get-Process charmap -ErrorAction SilentlyContinue | Stop-Process }

