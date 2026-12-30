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

  function Dizeres($z) { @($z.FindAll('Descendants', (New-Object Windows.Automation.PropertyCondition($A::ControlTypeProperty, [Windows.Automation.ControlType]::Text)))) | Where-Object { $_.Current.Name -match '^\d+ janelas? aberta' } | ForEach-Object { $_.Current.Name } | Select-Object -First 1 }

  function Pixel($x, $y) { $r = New-Object Drawing.Bitmap 1, 1; $d = [Drawing.Graphics]::FromImage($r); $d.CopyFromScreen([int]$x, [int]$y, 0, 0, $r.Size); $c = $r.GetPixel(0, 0); $d.Dispose(); $r.Dispose(); $c }

  function Fala($x) { [IO.File]::WriteAllText("$s\ouvir.txt", $x) }

  function Chama { [void][J]::PostMessage($h, 0x312, [IntPtr]1, [IntPtr]0) }

  function Azul($arq, $de = 50, $ate = 100) { $r = New-Object Drawing.Bitmap 440, 104; $d = [Drawing.Graphics]::FromImage($r); $d.CopyFromScreen(740, 0, 0, 0, $r.Size); $d.Dispose(); $n = 0; for ($x = 80; $x -lt 360; $x += 4) { for ($y = $de; $y -lt $ate; $y += 2) { $c = $r.GetPixel($x, $y); if ($c.B -gt 25 -and $c.B -gt $c.R + 8) { $n++ } } }; if ($arq) { $r.Save($arq) }; $r.Dispose(); $n }

  function Quieto { $q = (Get-Date).AddSeconds(6); while ((Textos | Where-Object { $_ -match 'Pode falar|Não peguei' }) -and (Get-Date) -lt $q) { Start-Sleep -Milliseconds 100 }; -not (Textos | Where-Object { $_ -match 'Pode falar|Não peguei' }) }

  Add-Type 'using System; using System.Text; using System.Runtime.InteropServices; public static class V { [DllImport("user32.dll", CharSet=CharSet.Unicode)] public static extern int GetClassName(IntPtr h, StringBuilder s, int n); }'

  function NaFrente { $b = New-Object Text.StringBuilder 90; [void][V]::GetClassName([J]::GetForegroundWindow(), $b, 90); "$b" }

  Start-Sleep 2; $f0 = [J]::GetForegroundWindow()

  Fala 'mostra pra mim as minhas janelas abertas'; Chama; "chamou    $(Espera '^Pode falar')"; Start-Sleep -Milliseconds 700; "nuvem     azul $(Azul "$s\ouvindo-real.png"), nao roubou o foco: $([J]::GetForegroundWindow() -eq $f0), na frente: $(NaFrente)"; "ouvindo   $(Espera '^mostra pra')"

  $z = Painel; Start-Sleep 1.2; "janelas   $(Dizeres $z)"; [void][J]::PostMessage([IntPtr]$z.Current.NativeWindowHandle, 0x100, [IntPtr]27, [IntPtr]0x10001); [void](Sumiu); Start-Sleep 1

  Fala 'que janelas eu tenho abertas'; Chama; $z = Painel 8; "outro jeito $(Dizeres $z)"; Start-Sleep 1; [void][J]::PostMessage([IntPtr]$z.Current.NativeWindowHandle, 0x100, [IntPtr]27, [IntPtr]0x10001); [void](Sumiu); Start-Sleep 1

  Fala 'abre o mapa de caracteres'; Chama; "abrir     $(Espera '^Abrindo Mapa')"; Start-Sleep 1

  Fala 'fecha o mapa de caracteres'; Chama; "fechou    $(Espera '^Pedi para fechar')"; Start-Sleep 1; "          sem perguntar: $(-not (Vivo))"; Start-Sleep 2

  Fala 'desliga o computador'; Chama; "permissao $(Espera '^Desligar o computador')"; Fala 'agora não'; Start-Sleep 4; "          disse nao, pergunta saiu: $(-not (@(Textos) -match 'Desligar'))"

  Fala 'fecha o mapa de caracteres'; Start-Sleep 2; Remove-Item "$s\ouvir.txt" -ErrorAction SilentlyContinue

  Chama; [void](Espera '^Pode falar'); "silencio  voltou sozinho: $(Quieto)"; Start-Sleep 1

  Fala '???'; Chama; "nao pegou $(Espera '^Não peguei')"; Fala 'que horas são'; "repetiu   $(Espera '^São \d\d:\d\d')"; Start-Sleep 4

  Chama; [void](Espera '^Pode falar'); Chama; Start-Sleep -Milliseconds 500; "chamar de novo cancela: $(Quieto)"; Start-Sleep 1; "nuvem apagada em repouso: $(if ((Azul '' 6 36) -eq 0) { 'OK' } else { 'FALHOU' })"

  $p.Refresh(); $c0 = $p.TotalProcessorTime; Start-Sleep 10; $p.Refresh(); "parada    {0:N2}% do processador, {1:N0} MB" -f ((($p.TotalProcessorTime - $c0).TotalSeconds / 10 / [Environment]::ProcessorCount) * 100), ($p.WorkingSet64 / 1MB); "viva      $(-not $p.HasExited)"

} finally { if ($k -and -not $k.HasExited) { $k.Kill() }; if (-not $p.HasExited) { $p.Kill() }; Get-Process charmap -ErrorAction SilentlyContinue | Stop-Process }

