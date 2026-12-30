import fs from 'node:fs'; import path from 'node:path';
const f = path.join(process.argv[2], 'project/Main.dc.html'); let h = fs.readFileSync(f, 'utf8');
const t = (a, b, n = 1) => { const q = h.split(a).length - 1; if (q !== n) throw new Error(`${q}x em vez de ${n}x: ${a.slice(0, 70)}`); h = h.split(a).join(b); };
// vidro vale também em botões; dock bem mais transparente; seleção visível no escuro
t('\n.vidro{', '\n.so .vidro{');
t('--toque:rgba(16,17,18,.07);', '--toque:rgba(16,17,18,.07);--dock:rgba(255,255,255,.2);--sel:#fff;');
t('--toque:rgba(255,255,255,.1)}', '--toque:rgba(255,255,255,.1);--dock:rgba(255,255,255,.05);--sel:#555a5a}');
t("s.modo === k ? 'var(--cheio)'", "s.modo === k ? 'var(--sel)'");
t('gap: 12px; padding: 11px 14px; border-radius: 28px; z-index: 800"', 'gap: 12px; padding: 11px 14px; border-radius: 28px; z-index: 800; background: var(--dock); box-shadow: none"');
// controles deslizantes próprios
t('.so input[type=range]{width:100%;height:28px;accent-color:var(--acc);cursor:pointer}', '.so input[type=range]{appearance:none;width:100%;height:28px;margin:0;cursor:pointer}.so input[type=range]::-webkit-slider-thumb{appearance:none;width:24px;height:24px;border-radius:50%;background:#fff;box-shadow:0 1px 5px rgba(0,0,0,.4)}');
const trilho = (v) => ` style="background: linear-gradient(var(--acc), var(--acc)) left center / {{ ${v} }}% 6px no-repeat, linear-gradient(var(--linha), var(--linha)) center / 100% 6px no-repeat">`;
t('onChange="{{ mudaVol }}">', 'onChange="{{ mudaVol }}"' + trilho('vol'));
t('onChange="{{ mudaDock }}">', 'onChange="{{ mudaDock }}"' + trilho('dockFill'));
t('dockEscala: s.dockPct / 100,', 'dockEscala: s.dockPct / 100, dockFill: (s.dockPct - 70) * 2,');
// o texto da mesa sai de cena quando um painel abre por cima
t('left: 64px; top: 54px; display: flex', 'opacity: {{ textoOp }}; visibility: {{ textoVis }}; left: 64px; top: 54px; display: flex');
t('left: 52px; top: 330px; width: 372px; display: flex', 'opacity: {{ textoOp }}; visibility: {{ textoVis }}; left: 52px; top: 330px; width: 372px; display: flex');
t('eMesa: base,', "eMesa: base, textoOp: s.tela === 'apps' || s.tela === 'comando' ? 0 : 1, textoVis: s.tela === 'apps' || s.tela === 'comando' ? 'hidden' : 'visible',");
// ponto no dock = app com janela aberta, inclusive as guardadas na Esfera
t('ponto: vis.some((w) => w.app === k)', 'ponto: s.wins.some((w) => w.app === k)');
// esfera maior, com uma janela de frente ao abrir
t('translateZ(${-460 + g.z}px)', 'translateZ(${-370 + g.z}px)');
t('b = topo ? 37 : -37', 'b = topo ? 34 : -34');
t("y: esp === 'tudo' ? 40 : 14", "y: esp === 'tudo' ? 8 : 14");
t('this.giro = { x: -6, y: 18,', 'this.giro = { x: -4, y: 0,');
// bloqueio: hora em cima, Núcleo embaixo
t('bloqueio: [720, 405, 300, 0.5]', 'bloqueio: [720, 525, 185, 1]');
t('top: 296px; font-size: 220px', 'top: 44px; font-size: 190px');
t('left: 0; right: 0; bottom: 74px; font-size: 21px', 'left: 0; right: 0; top: 244px; font-size: 21px');
t('left: 0; right: 0; bottom: 40px; font-size: 15px', 'left: 0; right: 0; bottom: 24px; font-size: 15px');
t('Quanto mais trabalho, mais ele se abre.', 'Quanto mais trabalho, mais ele se abre. Os valores aqui são de exemplo.');
fs.writeFileSync(f, h); console.log('ok');
