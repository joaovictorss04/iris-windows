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

  Add-Type 'using System; using System.Text; using System.Runtime.InteropServices; public static class V { [DllImport("user32.dll")] public static extern bool IsWindowVisible(IntPtr h); [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder s, int n); }'

  function Estado($q) { $r = New-Object Drawing.Bitmap 300, 42; $d = [Drawing.Graphics]::FromImage($r); $d.CopyFromScreen(810, 0, 0, 0, $r.Size); $d.Dispose(); $p1 = $r.GetPixel(20, 25); $p2 = $r.GetPixel(250, 25); $r.Dispose(); $b = New-Object Text.StringBuilder 90; [void][V]::GetClassName([J]::GetForegroundWindow(), $b, 90); $preta = ($p1.R + $p1.G + $p1.B + $p2.R + $p2.G + $p2.B) -lt 30; "$q | barra na tela: $preta | janela visivel: $([V]::IsWindowVisible($h)) | na frente: $b" }

  $q = (Get-Date).AddSeconds(6); while (-not ((Estado 'x') -match 'tela: True') -and (Get-Date) -lt $q) { Start-Sleep -Milliseconds 150 }; Estado 'antes'

  $sh = New-Object -ComObject Shell.Application; $sh.ToggleDesktop(); try { foreach ($k in 1..5) { Start-Sleep -Milliseconds 450; Estado "area de trabalho $k" }; [void][J]::PostMessage($h, 0x312, [IntPtr]1, [IntPtr]0); Start-Sleep -Milliseconds 700; Estado 'chamei ali' } finally { $sh.ToggleDesktop() }

  Start-Sleep -Milliseconds 1300; Estado 'voltei'

} finally { if (-not $p.HasExited) { $p.Kill() }; Get-Process charmap -ErrorAction SilentlyContinue | Stop-Process }

