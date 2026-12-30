// Gera o índice do canvas e as telas que reutilizam Main.dc.html em outro estado inicial.
import fs from 'node:fs'; import path from 'node:path';
const raiz = path.join(process.argv[2], 'project');
const telas = [['Main', 'Área de trabalho (comece aqui)'], ['Gota', 'Gota, o assistente', 'gota'], ['Pedido', 'Gota pedindo permissão', 'pedido'], ['Esfera', 'Esfera de janelas', 'esfera'], ['Nucleo', 'Núcleo', 'nucleo'], ['Comando', 'Comando (no lugar da busca)', 'comando'], ['Aplicativos', 'Aplicativos (no lugar do Iniciar)', 'apps'], ['Central', 'Central', 'central'], ['Bloqueio', 'Tela de bloqueio', 'bloqueio'], ['Claro', 'Cenário Pergaminho', 'mesa', 'claro'], ['Noite', 'Cenário Vela', 'mesa', 'noite']];
const boards = {};
telas.forEach(([n, title, inicio, tema], i) => {
  boards[n + '.dc.html'] = { x: (i % 2) * 1520, y: Math.floor(i / 2) * 930, w: 1440, h: 810, title, is_interactive: true };
  if (n === 'Main') return;
  fs.writeFileSync(path.join(raiz, n + '.dc.html'), `<!doctype html>
<html lang="pt-BR">
<head>
<meta charset="utf-8">
<title>${title}</title>
<script src="./support.js"></script>
</head>
<body>
<x-dc>
<helmet>
<style>
body{margin:0}
a{color:#101112}a:hover{color:#545655}
</style>
</helmet>
<div style="width: 1440px; height: 810px; overflow: hidden"><dc-import name="Main" inicio="${inicio}" tema="${tema || 'quadro'}" economico="{{ true }}" hint-size="1440px,810px"></dc-import></div>
</x-dc>
<script type="text/x-dc" data-dc-script data-props='{"$preview":{"width":1440,"height":810}}'>
class Component extends DCLogic { renderVals() { return {}; } }
</script>
</body>
</html>
`);
});
fs.writeFileSync(path.join(raiz, 'canvas.json'), JSON.stringify({ v: 3, createdOnFiles: { v: 1, at: new Date().toISOString() }, title: 'Protótipo do meu computador', launch: { view: 'focused', file: 'Main.dc.html' }, pages: [], boards, order: Object.keys(boards), notes: {}, designSystems: [] }, null, 1));
const js = /<script type="text\/x-dc"[^>]*>([\s\S]*?)<\/script>/.exec(fs.readFileSync(path.join(raiz, 'Main.dc.html'), 'utf8'))[1];
fs.writeFileSync(path.join(process.argv[2], 'logica.js'), 'class DCLogic{constructor(p){this.props=p||{}}setState(f){Object.assign(this.state,typeof f==="function"?f(this.state):f)}}\n' + js + '\nmodule.exports={Component,JAN};');
console.log(Object.keys(boards).join(' '));
