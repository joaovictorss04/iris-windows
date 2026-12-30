# Testa a transição sem abrir janelas, mover o mouse ou mudar a barra do Windows.
param([string]$pasta = (Join-Path $PSScriptRoot '../Iris'))
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName PresentationFramework
$asm = [Reflection.Assembly]::Load([IO.File]::ReadAllBytes((Resolve-Path (Join-Path $pasta 'Iris.exe'))))
$tipo = $asm.GetType('Doca')
$doca = [Activator]::CreateInstance($tipo)
$menu = $tipo.GetMethod('MenuDoSistema', [Reflection.BindingFlags]'NonPublic,Static')
foreach ($nome in 'StartMenuExperienceHost.exe','SearchHost.exe','ShellExperienceHost.exe') {
  if (!$menu.Invoke($null,@($nome))) { throw "Menu ignorado: $nome" }
}
if ($menu.Invoke($null,@('explorer.exe'))) { throw 'Explorer confundido com Iniciar' }
$mostrar = $tipo.GetMethod('Mostrar', [Reflection.BindingFlags]'NonPublic,Instance')
function Testar-Doca([long]$t,[bool]$ocupada,[bool]$centro,[double]$distancia,[bool]$esperado) {
  if ($mostrar.Invoke($doca,@($t,$ocupada,$centro,$distancia)) -ne $esperado) { throw "Visibilidade em $t ms" }
}
Testar-Doca 0 $false $false 300 $true
Testar-Doca 10 $true $false 10 $false
Testar-Doca 50 $true $true 3 $false
Testar-Doca 200 $true $true 3 $false
Testar-Doca 210 $true $true 40 $false
Testar-Doca 330 $true $true 40 $true
Testar-Doca 930 $true $false 150 $true
Testar-Doca 990 $true $false 150 $false
Testar-Doca 1000 $true $true 12 $false
Testar-Doca 1120 $true $true 12 $true
$tipo.GetMethod('RecolheAgora',[Reflection.BindingFlags]'NonPublic,Instance').Invoke($doca,@(300))
$ate = $tipo.GetField('bloqueadaAte',[Reflection.BindingFlags]'NonPublic,Instance').GetValue($doca)
Testar-Doca ($ate-1) $false $true 12 $false
Testar-Doca ($ate+1) $true $true 12 $false
Testar-Doca ($ate+2) $false $false 300 $true
$doca.MostrarPorInstantes()
$limite = $tipo.GetField('pedidoAte',[Reflection.BindingFlags]'NonPublic,Instance').GetValue($doca)
Testar-Doca ($ate-1) $true $false 300 $false
Testar-Doca ($ate+1) $true $false 300 $true
Testar-Doca ($limite-1) $true $false 300 $true
Testar-Doca $limite $true $false 300 $false
$bloqueada = $tipo.GetMethod('BloqueadaPeloWindows',[Reflection.BindingFlags]'NonPublic,Instance')
if ($bloqueada.Invoke($doca,@(($limite-1),48.0,$false,$false))) { throw 'Pedido explícito bloqueado' }
if (!$bloqueada.Invoke($doca,@($limite,48.0,$false,$false))) { throw 'Duas barras sem pedido explícito' }
if (!$bloqueada.Invoke($doca,@(($limite-1),48.0,$false,$true))) { throw 'Menu Iniciar coberto' }
if (!$bloqueada.Invoke($doca,@(($limite-1),0.0,$true,$false))) { throw 'Borda reservada ao Windows' }
'OK - Iniciar, pesquisa, borda, mouse, abertura manual e recolhimento'

# Simula alterações da lista de janelas sem interagir com os programas abertos.
$cerebro = $asm.GetType('Cerebro')
$cerebro::Dados = [Activator]::CreateInstance($asm.GetType('Config'))
[void]$cerebro::AppsProntos.Set()
$flags = [Reflection.BindingFlags]'NonPublic,Instance'
$monta = $tipo.GetMethod('Monta',$flags)
$relogio = $tipo.GetField('relogioDoca',$flags).GetValue($doca)
$fila = $tipo.GetField('fila',$flags).GetValue($doca)
for ($i=0; $i -lt 50; $i++) {
  $tipo.GetField('mostrados',$flags).SetValue($doca,$null)
  $monta.Invoke($doca,$null)
  if (!$relogio.Parent -or !$fila.IsAncestorOf($relogio)) { throw "Relógio ausente na montagem $i" }
}
'OK - 50 reconstruções da barra com o relógio'
