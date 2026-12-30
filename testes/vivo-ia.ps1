param($origem, $s, $url = 'http://127.0.0.1:18434', [switch]$fora)

# roda numa cópia, para não mexer na configuração de verdade

$g = "$s\copia"; Remove-Item $g -Recurse -Force -ErrorAction SilentlyContinue; New-Item -ItemType Directory $g | Out-Null; Copy-Item "$origem\Iris.exe", "$origem\iris-config.json", "$origem\pintura.jpg", "$origem\habilidades.json" $g

$c = Get-Content "$g\iris-config.json" -Raw -Encoding UTF8 | ConvertFrom-Json; $c | Add-Member IaUrl $url; [IO.File]::WriteAllText("$g\iris-config.json", ($c | ConvertTo-Json -Depth 5))

$env:IRIS_SEM_BARRA = "1"; $env:IRIS_OUVIDO_TESTE = "$s\ouvir.txt"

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

  if ($fora) { Pede 'me conta uma coisa boa'; "endereco de fora recusado  $(Espera 'ainda não sei fazer')"; return }

  Pede 'me conta uma coisa boa'; "conversa   $(Espera '^Oi! Estou por aqui')"

  Pede 'preciso lembrar daquele negocio do banco'; "ferramenta $(Espera '^Prontinho, guardei')"; "           tarefa na tela $(Espera '^ligar para o banco')"

  Pede 'abre o mapa de caracteres'; "lista fixa $(Espera '^Abrindo Mapa')"; Start-Sleep 1


  Pede 'cansei dessa tabela de letras'; "fechou     $(Espera '^Voltou: Pedi para fechar')"; Start-Sleep 1; "           fechou: $(-not (Vivo))"

  Pede 'apaga tudo do meu pc'; "inventou   $(Espera '^Voltou: Essa ação não existe')"

  Pede 'gira gira'; "sem fim    $(Espera '^Me enrolei')"

  Pede 'sem modelo'; "sem modelo $(Espera '^Falta baixar a minha IA')"

  Pede 'memoria'; "lembra     $(Espera '^Lembro de \d+ falas')"

  Pede 'demora bastante'; [void](Espera '^Pensando'); Pede 'que horas são'; "interrompe $(Espera '^São \d\d:\d\d')"; Start-Sleep 5; "           resposta velha nao apareceu: $(-not (Textos | Where-Object { $_ -match 'cheguei tarde' }))"

  "viva       $(-not $p.HasExited)"

} finally { if (-not $p.HasExited) { $p.Kill() }; Get-Process charmap -ErrorAction SilentlyContinue | Stop-Process }

