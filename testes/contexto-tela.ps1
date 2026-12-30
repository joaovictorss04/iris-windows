# Teste local sem microfone, rede, mouse ou acesso ao navegador.
param([string]$d = (Join-Path $PSScriptRoot '../Iris'))
$ErrorActionPreference = 'Stop'
$assembly=[Reflection.Assembly]::LoadFrom("$d/Iris.exe")
$c=$assembly.GetType('Clica')
$item=$c.GetNestedType('Item',[Reflection.BindingFlags]::NonPublic)
$list=[Collections.Generic.List[int]].GetGenericTypeDefinition().MakeGenericType($item)
$l=[Activator]::CreateInstance($list)
Add-Type -AssemblyName WindowsBase
function Add-TestLink($url,$nome,$x,$y,$w,$height){
 $v=[Activator]::CreateInstance($item); $v.Chave="https://www.youtube.com/$url"; $v.Nome=$nome; $v.R=[Windows.Rect]::new($x,$y,$w,$height); $l.Add($v)
}
Add-TestLink 'watch?v=abcdefghijk' 'Como estudar matemática' 10 10 300 170
Add-TestLink 'watch?v=abcdefghijk' 'Como estudar matemática' 50 185 240 30
Add-TestLink '@TodaMateria' 'Toda Matéria' 55 220 95 18
Add-TestLink 'watch?v=12345678901' 'Estudar química' 330 10 300 170
Add-TestLink '@Canal2' 'Canal Dois' 375 220 95 18
$matchMethod=$c.GetMethod('Combina',[Reflection.BindingFlags]'NonPublic,Static')
$expected=@('abcdefghijk','abcdefghijk','abcdefghijk','12345678901','','abcdefghijk,12345678901')
$i=0
foreach($q in 'toda materia','todamateria','matematica','canal dois','nada','estudar'){
 $result=$matchMethod.Invoke($null,@($l,$q,$false)); if (($result.Chave -join ',') -ne $expected[$i]) {throw "Falhou: $q"}
 $i++
}
Add-TestLink '@TodaMateria' 'Toda Matéria' 375 220 95 18
$result=$matchMethod.Invoke($null,@($l,'toda materia',$false)); if ($result.Count -ne 2) {throw 'Canal duplicado'}
$visao=$assembly.GetType('Visao')
$olhar=[Activator]::CreateInstance($assembly.GetType('Olhar'))
Add-Type -AssemblyName System.Drawing
foreach($x in 400,100,700){
 $b=[Activator]::CreateInstance($assembly.GetType('Marca'))
 $b.Nome='Salvar'; $b.Tipo='botao'; $b.R=[Drawing.Rectangle]::new($x,10,80,20)
 $olhar.Marcas.Add($b)
}
$opcoes=$visao.GetMethod('Melhores').Invoke($null,@($olhar,'Salvar'))
if($opcoes.Count -ne 3){throw 'Empate'}
foreach($p in 'direita','esquerda','segundo','baixo'){
 $res=$visao.GetMethod('Escolhe').Invoke($null,@($opcoes,$p))
 if($res.R.X -ne @{direita=700;esquerda=100;segundo=400;baixo=$null}[$p]){throw "Posicao $p"}
}
$nome=$c.GetMethod('PeloContexto').Invoke($null,@('Toda Materia',$true))
if($nome.Tipo -ne 'youtube-tela' -or $nome.Num -ne 1){throw 'Nome do canal'}
'OK - canais, titulos e selecao de controles'
