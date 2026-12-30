param($origem, $s, [switch]$todas)

# roda numa cópia, para não mexer na configuração de verdade

$g = "$s\copia"; Remove-Item $g -Recurse -Force -ErrorAction SilentlyContinue; New-Item -ItemType Directory $g | Out-Null; Copy-Item "$origem\Iris.exe", "$origem\ouvido.py", "$origem\iris-config.json", "$origem\pintura.jpg", "$origem\habilidades.json" $g

$env:IRIS_SEM_IA = "1"; $env:IRIS_SEM_BARRA = "1"; $env:IRIS_OUVIDO_TESTE = "$s\ouvir.txt"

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

  Add-Type 'using System; using System.Runtime.InteropServices; public static class M { [StructLayout(LayoutKind.Sequential)] public struct U { public uint T, Q; } [DllImport("user32.dll")] public static extern bool GetLastInputInfo(ref U u); public static uint Parado() { var u = new U { T = 8 }; GetLastInputInfo(ref u); return unchecked((uint)Environment.TickCount - u.Q); } }'

  function Calmo { $q = (Get-Date).AddSeconds(60); while ([M]::Parado() -lt 2500 -and (Get-Date) -lt $q) { Start-Sleep -Milliseconds 200 }; $script:calma = (Get-Date).AddMilliseconds(-[M]::Parado()) }

  function Mexeu { if ((Get-Date).AddMilliseconds(-[M]::Parado()) -gt $script:calma.AddMilliseconds(60)) { '(voce mexeu no meio)' } }

  Start-Sleep 2; $pos0 = $w.Current.BoundingRectangle.Left

  Calmo; Pede 'mostra para mim que aplicativos estão ativos no momento'; $z = Painel; if (-not $z) { "FALHOU painel nao abriu $(Mexeu)"; return }; Start-Sleep 1.5

  "painel    $(Dizeres $z), botoes: $((Botoes $z).Count), tela cheia: $($z.Current.BoundingRectangle)"

  if ($todas) { $fora = @($A::RootElement.FindAll('Children', [Windows.Automation.Condition]::TrueCondition) | Where-Object { $_.Current.ProcessId -ne $p.Id -and $_.Current.ClassName -notmatch 'Shell_TrayWnd|Progman|TrayWnd' -and $_.Current.Name }).Count; "          janelas que a acessibilidade do Windows enxerga: $fora"; [void][J]::PostMessage([IntPtr]$z.Current.NativeWindowHandle, 0x100, [IntPtr]27, [IntPtr]0x10001); "esc fecha $(Sumiu)"; return }

  $cor = @{ 'Janela Vermelha' = 'Crimson'; 'Janela Verde' = 'SeaGreen'; 'Janela Azul' = 'RoyalBlue' }

  foreach ($b in Botoes $z) { $r = $b.Current.BoundingRectangle; $c = Pixel ($r.Left + $r.Width / 2) ($r.Top + 70); $n = $b.Current.Name; if ($cor[$n]) { $e = [Drawing.Color]::FromName($cor[$n]); $dif = [Math]::Abs($c.R - $e.R) + [Math]::Abs($c.G - $e.G) + [Math]::Abs($c.B - $e.B); "imagem    $n $(if ($dif -lt 30) { 'OK ao vivo' } else { "FALHOU, vi $c" })" } else { "          $n (sem imagem, minimizada)" } }

  foreach ($b in Botoes $z) { $q = $b.Current.BoundingRectangle; "tamanho   $($b.Current.Name) $($q.Left),$($q.Top) $($q.Width)x$($q.Height)" }

  $r = New-Object Drawing.Bitmap 1920, 1080; $d = [Drawing.Graphics]::FromImage($r); $d.CopyFromScreen(0, 0, 0, 0, $r.Size); $r.Save("$s\telas.png"); $d.Dispose(); $r.Dispose()

  $az = $A::RootElement.FindAll('Children', (New-Object Windows.Automation.PropertyCondition($A::NameProperty, 'Janela Azul')))[0]; $az.GetCurrentPattern([Windows.Automation.WindowPattern]::Pattern).Close(); $q = (Get-Date).AddSeconds(4); while ((Dizeres $z) -notmatch '^3' -and (Get-Date) -lt $q) { Start-Sleep -Milliseconds 150 }; "atualiza  fechei a azul: $(Dizeres $z)"

  (Botoes $z | Where-Object { $_.Current.Name -eq 'Janela Verde' }).GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke(); $f1 = Sumiu; Start-Sleep -Milliseconds 700; "clique    painel saiu: $f1, na frente: $(Frente), barra voltou ao meio: $([Math]::Abs($w.Current.BoundingRectangle.Left - $pos0) -lt 2) $(Mexeu)"

  Calmo; Pede 'o que está rodando no meu computador'; $z = Painel; Start-Sleep 1.2; (Botoes $z | Where-Object { $_.Current.Name -eq 'Janela Amarela' }).GetCurrentPattern([Windows.Automation.InvokePattern]::Pattern).Invoke(); [void](Sumiu); Start-Sleep -Milliseconds 500; "minimizada voltou para a tela: $(Frente) $(Mexeu)"

  Calmo; Pede 'janelas abertas'; $z = Painel; Start-Sleep 1.2; [void][J]::PostMessage([IntPtr]$z.Current.NativeWindowHandle, 0x100, [IntPtr]27, [IntPtr]0x10001); "esc fecha $(Sumiu)"; "viva      $(-not $p.HasExited)"

} finally { if ($k -and -not $k.HasExited) { $k.Kill() }; if (-not $p.HasExited) { $p.Kill() }; Get-Process charmap -ErrorAction SilentlyContinue | Stop-Process }

