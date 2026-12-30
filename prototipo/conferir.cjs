// Confere a lógica sem navegador: todo {{campo}} do HTML existe e cada ação leva à tela certa.
const fs = require('fs'), path = require('path'), dir = process.argv[2];
const { Component, JAN } = require(path.join(dir, 'logica.js'));
const html = fs.readFileSync(path.join(dir, 'project/Main.dc.html'), 'utf8'), modelo = html.slice(html.indexOf('</helmet>'), html.indexOf('</x-dc>'));
let falhas = 0; const ok = (n, v) => { if (!v) falhas++; console.log((v ? 'PASSOU ' : 'FALHOU ') + n); };
const novo = (p) => { const c = new Component(p); c.faltam = 0; return c; };
const escopo = {}; for (const m of modelo.matchAll(/<sc-for list="\{\{ ([\w.]+) \}\}" as="(\w+)"/g)) (escopo[m[2]] = escopo[m[2]] || []).push(m[1]);
const c = novo(); for (const id of ['w8', 'w9', 'w1']) c.mostrar(id); const v = c.renderVals(), ruins = new Set();
c.abrirEsfera('tudo'); const ve = c.renderVals(); const listas = (n) => n.includes('.') ? v.grupos.flatMap((g) => g.apps) : [...(v[n] || []), ...(ve[n] || [])];
for (const m of modelo.matchAll(/\{\{ ([\w.]+) \}\}/g)) { const [a, b] = m[1].split('.'); if (a === 'true' || a === 'false') continue; if (escopo[a] && b) { if (!escopo[a].some((l) => listas(l).some((i) => i[b] !== undefined))) ruins.add(m[1]); } else if (v[a] === undefined) ruins.add(m[1]); }
ok('todos os campos do HTML existem ' + [...ruins], !ruins.size);
ok('tags balanceadas', ['div', 'button', 'span', 'svg', 'sc-for', 'sc-if', 'section', 'nav', 'label', 'p', 'path'].every((t) => { const a = (modelo.match(new RegExp(`<${t}[\\s>]`, 'g')) || []).length, b = (modelo.match(new RegExp(`</${t}>`, 'g')) || []).length; if (a !== b) console.log(t, a, b); return a === b; }));
ok('esfera mostra as 14 janelas, sem posições repetidas', ve.cartoes.length === JAN.length && new Set(ve.cartoes.map((x) => x.transform)).size === JAN.length);
ve.espacos[1].usar(); ok('filtro Estok mostra 4', c.renderVals().cartoes.length === 4);
ve.arranjos[1].usar(); ok('arranjo mesa muda as posições', c.renderVals().cartoes[0].transform.startsWith('translate3d'));
c.andou = 0; c.renderVals().cartoes[0].abrir(); ok('clicar em uma janela volta para a mesa com ela aberta', c.state.tela === 'mesa' && c.state.wins.find((w) => w.id === 'w1').vis);
const b = novo(); b.setState({ tela: 'comando', q: 'esto' }); ok('comando acha o projeto', b.renderVals().achados[0].nome.includes('Estok')); b.renderVals().achados[0].fazer(); ok('e abre a esfera dele', b.state.tela === 'esfera' && b.state.esp === 'estok');
b.setState({ q: 'zzzz' }); ok('sem resultado mostra aviso', b.renderVals().nadaAchado);
for (const k of ['steam', 'fc', 'capcut', 'whats', 'discord']) b.abrirApp(k); b.abrirApp('steam'); ok('app fechado abre uma única janela', b.renderVals().janelas.filter((w) => w.app === 'Steam').length === 1);
b.renderVals().janelas.slice(-1)[0].fechar(); ok('fechar tira da lista', !b.state.wins.some((w) => w.app === 'steam'));
b.renderVals().modos[2].usar(); ok('modo jogar troca o dock', b.renderVals().dock[0].nome === 'EA FC 26');
ok('abre no cenário Quadro', b.renderVals().eQuadro); b.renderVals().cenarios[2].usar(); ok('cenário Noite muda o tema', b.renderVals().tema === 'noite' && b.renderVals().eQuadro); b.renderVals().chaves[2].trocar(); ok('não perturbe silencia avisos', b.renderVals().avisos.length === 0);
b.terminal('projetos'); ok('terminal responde', b.renderVals().linhas.some((l) => l.t.includes('Parsec')));
ok('tela inicial vem da propriedade', novo({ inicio: 'nucleo', tema: 'noite' }).renderVals().eNucleo);
const g = novo(); g.depois = (k, ms, fn) => { (g.fila = g.fila || []).push(fn); }; const roda = (n = 80) => { while (n-- && g.fila && g.fila.length) g.fila.shift()(); };
for (const [p, v] of [['abre o Parsec', () => g.state.tela === 'esfera' && g.state.esp === 'parsec'], ['modo jogar', () => g.state.modo === 'jogar' && g.state.tela === 'mesa'], ['me mostra a memória', () => g.state.tela === 'nucleo'], ['cenário pergaminho', () => g.state.tema === 'claro'], ['abre o blender', () => g.state.wins.some((w) => w.app === 'blender' && w.vis)], ['toca uma música', () => g.state.gAtv && g.state.gAtv.som], ['xyz', () => g.state.gFala.startsWith('Ainda não')]]) { g.pedir(p); g.fila.shift()(); ok('Gota entende “' + p + '”', v()); roda(); }
g.pedir('roda os testes'); roda(); ok('tarefa para e pede permissão', g.state.gModo === 'pedido' && g.state.gAtv.pct >= 48); g.renderVals().gPermitir(); roda(60); ok('permitir termina a tarefa', !g.state.gAtv && g.state.gFala.includes('passando'));
g.gTarefa(); roda(); g.renderVals().gNegar(); ok('negar cancela a tarefa', !g.state.gAtv && g.state.gFala.includes('deixei'));
console.log(falhas ? falhas + ' FALHA(S)' : 'TUDO PASSOU'); process.exit(falhas ? 1 : 0);
