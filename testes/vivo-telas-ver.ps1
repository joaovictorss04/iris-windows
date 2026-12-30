param($origem, $s, [switch]$todas)

# roda numa cópia, para não mexer na configuração de verdade

$g = "$s\copia"; Remove-Item $g -Recurse -Force -ErrorAction SilentlyContinue; New-Item -ItemType Directory $g | Out-Null; Copy-Item "$origem\Iris.exe", "$origem\iris-config.json", "$origem\pintura.jpg", "$origem\habilidades.json" $g

$env:IRIS_SEM_BARRA = "1"; $env:IRIS_OUVIDO_TESTE = "$s\ouvir.txt"

if (Get-Process Iris -ErrorAction SilentlyContinue) { 'ja tem uma Iris aberta; nao mexo nela'; exit 1 }

if (Get-Process charmap -ErrorAction SilentlyContinue) { 'Mapa de Caracteres ja aberto; nao mexo nele'; exit 1 }

Add-Type -AssemblyName UIAutomationClient, UIAutomationTypes, System.Drawing

Add-Type 'using System; using System.Runtime.InteropServices; public static class J { [DllImport("user32.dll")] public static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l); [DllImport("user32.dll")] public static extern int GetWindowLong(IntPtr h, int i); [DllImport("user32.dll")] public static extern IntPtr GetForegroundWindow(); }'

$env:IRIS_SO_PROCESSO = $null; if (-not $todas) { $k = Start-Process powershell -ArgumentList "-NoProfile -ExecutionPolicy Bypass -File `"$s\cores.ps1`"" -WindowStyle Hidden -PassThru; $env:IRIS_SO_PROCESSO = $k.Id; Start-Sleep 3 }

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

  Start-Sleep 2; $pos0 = $w.Current.BoundingRectangle.Left

  Pede 'mostra para mim que aplicativos estão ativos no momento'; $t = [Diagnostics.Stopwatch]::StartNew()

  while ($t.ElapsedMilliseconds -lt 4000) { $z = Painel 0; $r = if ($z) { $z.Current.BoundingRectangle.ToString() } else { 'sem janela' }; $b = if ($z) { @(Botoes $z) } else { @() }; "$($t.ElapsedMilliseconds) ms | $r | botoes $($b.Count) $(if ($b.Count) { $b[0].Current.BoundingRectangle.ToString() }) | na frente: $(if ($z -and [J]::GetForegroundWindow() -eq [IntPtr]$z.Current.NativeWindowHandle) { 'a tela' } else { 'outra' }) | viva $(-not $p.HasExited)"; Start-Sleep -Milliseconds 250 }

} finally { if ($k -and -not $k.HasExited) { $k.Kill() }; if (-not $p.HasExited) { $p.Kill() }; Get-Process charmap -ErrorAction SilentlyContinue | Stop-Process }

