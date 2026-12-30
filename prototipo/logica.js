class DCLogic{constructor(p){this.props=p||{}}setState(f){Object.assign(this.state,typeof f==="function"?f(this.state):f)}}

const D = {
  chrome: 'M12 3a9 9 0 1 0 0 18a9 9 0 0 0 0-18M12 8.500a3.500 3.500 0 1 0 0 7a3.500 3.500 0 0 0 0-7M12 8.500h8.200M9 13.800L4.900 6.700M15 13.800l-4.100 7.100',
  arquivos: 'M3 7a2 2 0 0 1 2-2h4l2 2.500h8a2 2 0 0 1 2 2V17a2 2 0 0 1-2 2H5a2 2 0 0 1-2-2z',
  codigo: 'M8 7l-5 5 5 5M16 7l5 5-5 5M13.500 5l-3 14', terminal: 'M5 7l5 5-5 5M12.500 17H19',
  obsidian: 'M12 3l6 5-1.500 9L11 21l-5-5 1-8zM12 3l-1 8 5.500 6M11 11L6 16', claude: 'M12 3v18M3 12h18M5.600 5.600l12.800 12.800M18.400 5.600L5.600 18.400',
  whats: 'M4 20l1.300-4A8.500 8.500 0 1 1 8.600 19zM9 10c.4 2.500 2.300 4.400 4.800 4.900', spotify: 'M4.500 9c5.200-1.700 10.600-1.200 15 1.200M5.800 13.200c4.200-1.300 8.500-.9 12 1M7 17c3.300-.9 6.500-.6 9.200.8',
  powerbi: 'M5 20v-6h3.500v6zM10.300 20V9h3.500v11zM15.600 20V4H19v16z', excel: 'M4 5h16v14H4zM4 10h16M4 14.500h16M10 5v14',
  blender: 'M13 8.500a5.500 5.500 0 1 0 0 11a5.500 5.500 0 0 0 0-11M13 12a2 2 0 1 0 0 4a2 2 0 0 0 0-4M3 14.500L13 5.500M8 5.500h5', capcut: 'M4 7h10v10H4zM14 11l6-4v10l-6-4',
  discord: 'M7 6c3-1.200 7-1.200 10 0 2 3.500 3 7 2.500 11-1.500 1-3 1.600-4 1.700L14.500 17h-5l-1 1.700c-1-.1-2.500-.7-4-1.700C4 13 5 9.500 7 6zM9.500 11.500V13M14.500 11.500V13',
  steam: 'M15.500 5a3.500 3.500 0 1 0 0 7a3.500 3.500 0 0 0 0-7M8 14a3 3 0 1 0 0 6a3 3 0 0 0 0-6M10.600 15.500l3-3.800M3 13l3 2',
  fc: 'M12 3a9 9 0 1 0 0 18a9 9 0 0 0 0-18M12 8l3.800 2.800-1.500 4.400H9.700L8.200 10.800zM12 3v5M20.500 9.500l-4.700 1.300M17.300 19.300l-3-4.100M6.700 19.300l3-4.100M3.500 9.500l4.700 1.300',
  pgadmin: 'M5 6c0-1.700 3-3 7-3s7 1.300 7 3-3 3-7 3-7-1.300-7-3zM5 6v12c0 1.700 3 3 7 3s7-1.300 7-3V6M5 12c0 1.700 3 3 7 3s7-1.300 7-3',
  grade: 'M5 5h5v5H5zM14 5h5v5h-5zM5 14h5v5H5zM14 14h5v5h-5z', esfera: 'M12 3a9 9 0 1 0 0 18a9 9 0 0 0 0-18M3 12h18M12 3c3.500 3 3.500 15 0 18c-3.500-3-3.500-15 0-18',
  lupa: 'M10.500 4a6.500 6.500 0 1 0 0 13a6.500 6.500 0 0 0 0-13M15.500 15.500L20 20', wifi: 'M3 9.500a13 13 0 0 1 18 0M6.300 13a8.300 8.300 0 0 1 11.400 0M9.600 16.500a3.500 3.500 0 0 1 4.800 0',
  blue: 'M7 7.500l10 9L12 21V3l5 4.500-10 9', lua: 'M19.500 14.500A8 8 0 1 1 9.500 4.500a6.500 6.500 0 0 0 10 10z', sino: 'M6 16V11a6 6 0 0 1 12 0v5l1.500 2h-15zM10 20.500h4M4 4l16 16',
};
const NOMES = { arquivos: 'Arquivos', chrome: 'Chrome', codigo: 'VS Code', terminal: 'Terminal', obsidian: 'Obsidian', claude: 'Claude', whats: 'WhatsApp', spotify: 'Spotify', powerbi: 'Power BI', excel: 'Excel', blender: 'Blender', capcut: 'CapCut', discord: 'Discord', steam: 'Steam', fc: 'EA FC 26', pgadmin: 'pgAdmin' };
const r = (x, y, w, h) => `M${x} ${y}h${w}v${h}h${-w}z`;
const varias = (n, f) => Array.from({ length: n }, (_, i) => f(i)).join('');
let sem = 7; const rnd = () => (sem = (sem * 16807) % 2147483647) / 2147483647;
const pontos = (n, f) => varias(n, (i) => { const [x, y] = f(i); return r(x.toFixed(1), y.toFixed(1), 1.6, 1.6); });
const cerebro = pontos(620, () => { const a = rnd() * 6.283, q = Math.sqrt(0.25 + rnd() * 0.75), x = Math.cos(a) * q; return [150 + x * 72, 72 + Math.sin(a) * q * (Math.sin(a) > 0 ? 38 : 52)]; }) + pontos(90, () => { const a = rnd() * 6.283, q = Math.sqrt(rnd()); return [192 + Math.cos(a) * q * 24, 120 + Math.sin(a) * q * 13]; });
const galaxia = pontos(640, (i) => { const g = [34, 62, 92, 122][i % 4] + (rnd() - 0.5) * 11, a = rnd() * 6.283; return [150 + Math.cos(a) * g, 80 + Math.sin(a) * g * 0.46]; });
const M = {
  codigo: [r(0, 0, 62, 160), varias(11, (i) => r(76 + [0, 10, 20, 20, 10, 0, 0, 10, 20, 10, 0][i], 14 + i * 12, [90, 120, 70, 140, 60, 20, 110, 80, 130, 50, 30][i], 4)), r(76, 62, 46, 4) + r(10, 14, 36, 4)],
  terminal: [r(0, 0, 300, 160), varias(8, (i) => r(16, 18 + i * 14, [120, 180, 90, 210, 150, 70, 190, 110][i], 4)), r(16, 130, 10, 8)],
  excel: [varias(9, (i) => r(0, 16 + i * 16, 300, 1)) + varias(6, (i) => r(40 + i * 48, 0, 1, 160)), varias(21, (i) => r(48 + (i % 3) * 48, 22 + Math.floor(i / 3) * 16, 18 + (i * 7) % 20, 4)), r(192, 48, 48, 16)],
  powerbi: [r(12, 12, 84, 40) + r(106, 12, 84, 40) + r(200, 12, 88, 40) + r(12, 62, 178, 88) + r(200, 62, 88, 88), varias(8, (i) => r(24 + i * 20, 140 - [30, 44, 38, 58, 50, 64, 46, 70][i], 12, [30, 44, 38, 58, 50, 64, 46, 70][i])) + r(22, 24, 34, 8) + r(116, 24, 42, 8), r(164, 70, 12, 70) + r(210, 24, 50, 8)],
  chrome: [r(0, 0, 300, 18) + r(16, 92, 84, 56) + r(108, 92, 84, 56) + r(200, 92, 84, 56), r(16, 34, 150, 10) + r(16, 50, 110, 5) + r(40, 6, 180, 6), r(16, 64, 46, 14)],
  pgadmin: [r(0, 0, 84, 160) + r(92, 82, 208, 1), varias(9, (i) => r(12 + (i % 3) * 8, 14 + i * 15, 44, 4)) + varias(4, (i) => r(98, 96 + i * 14, 180, 4)), r(98, 18, 60, 4) + r(98, 32, 110, 4)],
  claude: [r(56, 100, 188, 42), r(70, 22, 130, 5) + r(70, 34, 160, 5) + r(70, 46, 96, 5) + r(70, 112, 80, 5), r(222, 122, 14, 14)],
  arquivos: [varias(8, (i) => r(22 + (i % 4) * 68, 20 + Math.floor(i / 4) * 68, 46, 34)), varias(8, (i) => r(26 + (i % 4) * 68, 60 + Math.floor(i / 4) * 68, 38, 4)), r(22, 14, 20, 6)],
  spotify: [r(18, 20, 92, 92), varias(5, (i) => r(128, 26 + i * 18, [130, 96, 116, 80, 104][i], 5)) + r(18, 132, 264, 3), r(18, 132, 110, 3) + r(122, 129, 9, 9)],
  blender: [r(0, 0, 300, 14) + r(226, 14, 74, 146) + 'M60 120l70-34 70 34-70 34z', 'M90 96l40-22v40l-40 22zM234 26h50v4h-50zM234 40h36v4h-36zM234 54h44v4h-44z', 'M130 74l40 22v40l-40-22z'],
  cerebro: [r(0, 0, 300, 160), cerebro, r(112, 52, 6, 6) + r(168, 40, 6, 6) + r(190, 116, 6, 6) + r(140, 84, 6, 6)],
  galaxia: [r(0, 0, 300, 160), galaxia, r(144, 74, 12, 12) + r(183, 76, 6, 6) + r(120, 61, 6, 6) + r(128, 98, 6, 6)],
  lista: [r(0, 0, 92, 160), varias(6, (i) => r(14, 16 + i * 24, 58, 5)) + r(108, 26, 110, 22) + r(108, 92, 90, 22), r(186, 58, 96, 22)],
};
const JAN = [['w1', 'codigo', 'estok-web', 'estok'], ['w2', 'chrome', 'Parsec no navegador', 'parsec'], ['w3', 'obsidian', 'Cérebro', 'pessoal', 'cerebro'], ['w4', 'claude', 'agromet_mcp', 'agromet'], ['w5', 'powerbi', 'PowerBI-Estoque', 'estok'], ['w6', 'codigo', 'Parsec_estrutura', 'parsec'], ['w7', 'obsidian', 'Galáxia', 'pessoal', 'galaxia'], ['w8', 'terminal', 'estok-api', 'estok'], ['w9', 'arquivos', 'projetos', 'pessoal'], ['w10', 'pgadmin', 'Banco do Parsec', 'parsec'], ['w11', 'excel', 'Planilhas', 'estok'], ['w12', 'spotify', 'Música', 'pessoal'], ['w13', 'terminal', 'agromet_mcp', 'agromet'], ['w14', 'blender', 'Cena nova', 'pessoal']]
  .map(([id, app, titulo, esp, mini]) => ({ id, app, titulo, esp, mini }));
const ESP = [['tudo', 'Tudo'], ['estok', 'Estok'], ['parsec', 'Parsec'], ['agromet', 'Agromet MCP'], ['pessoal', 'Pessoal']];
const MODOS = { trabalho: ['Trabalho', 'Tudo à mão', 0.55, ['arquivos', 'chrome', 'codigo', 'terminal', 'obsidian', 'claude', 'whats', 'excel', 'powerbi', 'spotify']], criar: ['Criar', 'Vídeo e 3D', 0.8, ['arquivos', 'chrome', 'blender', 'capcut', 'obsidian', 'claude', 'spotify']], jogar: ['Jogar', 'Só o jogo', 1.15, ['fc', 'steam', 'discord', 'spotify']] };
const GRUPOS = [['Código', ['codigo', 'terminal', 'pgadmin', 'claude']], ['Trabalho', ['excel', 'powerbi', 'chrome', 'whats']], ['Criar', ['blender', 'capcut', 'obsidian', 'arquivos']], ['Lazer', ['spotify', 'discord', 'steam', 'fc']]];
const CORES = [['laranja', 'Terracota do manto', '#cc6238'], ['azul', 'Azul do céu', '#6b93a8'], ['verde', 'Verde do manto', '#6d9272'], ['ouro', 'Ocre', '#c99b47']];
const CENAS = [['quadro', 'Quadro'], ['claro', 'Pergaminho'], ['noite', 'Vela']], PINTURA = '/_blob/3da94021f23b5e6aed818dabc3b46edb';
const limpa = (s) => s.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase();

class Component extends DCLogic {
  constructor(p) {
    super(p);
    const ini = (p && p.inicio) || 'mesa';
    const gi = { gota: 'aberta', pedido: 'pedido' }[ini]; this.tm = {};
    this.state = { tela: gi ? 'mesa' : ini, gModo: gi || 'repouso', gAtv: gi === 'pedido' ? { app: 'terminal', nome: 'Testes', pct: 48 } : null, gQuem: 'claude', gTxt: '', gFala: '',  tema: (p && p.tema) || 'quadro', cor: (p && p.cor) || 'laranja', img: '', corQuadro: '', vivo: true, np: [617, 383], modo: 'trabalho', agora: new Date(), wins: JAN.map((w) => ({ ...w })), topo: 1, q: '', idx: 0, esp: 'tudo', arranjo: 'esfera', desl: {}, vol: 42, dockPct: 100, liga: { wifi: true, blue: true, sino: false }, cmd: '', linhas: [['Terminal do protótipo. Nada aqui mexe no seu computador.', '#b1b4b1']] };
    for (const k of ['raiz', 'tela', 'palco', 'globo', 'campo', 'barras', 'pintura', 'gCampo']) { const n = '_' + k; this[k + 'Ref'] = (el) => { this[n] = el; }; }
    this.giro = { x: -4, y: 0, vx: 0, vy: 0, ax: null, ay: null, z: 0 }; this.nuc = this.state.tema !== 'claro' ? { x: 617, y: 383, R: 90, a: 1 } : { x: 985, y: 385, R: 250, a: 1 }; this.olho = [0, 0]; this.par = [0, 0]; this.halo = [0, 0]; this.cam = [0, 0, 1.025]; this.t = 3; this.carga = Array(12).fill(0.3); this.acordado = !(p && p.economico);
  }
  componentDidMount() {
    this.mq = window.matchMedia('(prefers-reduced-motion: reduce)'); this.rel = setInterval(() => this.setState({ agora: new Date() }), 10000);
    if (this.state.tela === 'mesa' && this.state.gModo === 'repouso' && !this.props.economico && !this.props.semdemo) this.depois('demo', 6000, () => { if (this.state.gModo === 'repouso' && !this.state.gAtv) this.gTarefa(); });
    let ant = performance.now();
    const passo = (n) => { this.raf = requestAnimationFrame(passo); const dt = Math.min(0.05, (n - ant) / 1000); ant = n; if (this.acordado || this.faltam > 0) { if (this.faltam > 0) this.faltam--; this.quadro(dt); } };
    this.faltam = 90; this.raf = requestAnimationFrame(passo);
  }
  componentWillUnmount() { cancelAnimationFrame(this.raf); clearInterval(this.rel); Object.values(this.tm).forEach(clearTimeout); }
  componentDidUpdate(_, a) { this.faltam = 90; if (a && a.gModo !== this.state.gModo && this.state.gModo === 'aberta' && this._gCampo) this._gCampo.focus({ preventScroll: true }); if (this._raiz) { if (this.state.cor === 'quadro') this._raiz.style.setProperty('--acc', this.state.corQuadro); else this._raiz.style.removeProperty('--acc'); } if (a && a.tela !== this.state.tela && this.state.tela === 'comando' && this._campo) this._campo.focus(); }

  quadro(dt) {
    const s = this.state, calmo = this.mq && this.mq.matches; if (!calmo) this.t += dt * (s.gModo === 'pensando' || (s.gAtv && !s.gAtv.som) ? 2.4 : 1);
    const forca = MODOS[s.modo][2]; for (let i = 0; i < 12; i++) this.carga[i] += (Math.min(1, forca * (0.35 + 0.65 * (0.5 + 0.5 * Math.sin(this.t * (0.35 + i * 0.053) + i * 1.9)))) - this.carga[i]) * 0.06;
    this.desenhar(dt); if (s.tela === 'esfera') this.girar(dt, calmo);
    if (s.tela === 'nucleo' && this._barras) [...this._barras.children].forEach((b, i) => { if (b.style) b.style.backgroundSize = `100% ${Math.round(this.carga[i] * 100)}%, auto`; });
  }
  desenhar(dt) {
    const c = this._tela, s = this.state; if (!c) return; const g = c.getContext('2d'), n = this.nuc, qd = s.tema !== 'claro', noite = s.tema !== 'claro';
    const perto = qd && s.tela === 'nucleo', lim = (v, a, b) => Math.max(a, Math.min(b, v)), cx = perto ? lim(960 - s.np[0], -0.6 * (1440 - s.np[0]), 0.6 * s.np[0]) : 0, cy = perto ? lim(400 - s.np[1], -0.6 * (810 - s.np[1]), 0.6 * s.np[1]) : 0;
    const al = qd ? (s.tela === 'esfera' ? [s.np[0], s.np[1], 40, 0] : [s.np[0] + cx, s.np[1] + cy, perto ? 140 : 90, s.tela === 'apps' || s.tela === 'comando' || s.tela === 'central' ? 0.8 : 1]) : { bloqueio: [720, 525, 185, 1], nucleo: [430, 400, 285, 1], esfera: [720, 388, 40, 0], mesa: [985, 385, 250, 1] }[s.tela] || [985, 385, 250, 0.55], k = 1 - Math.exp(-dt * (perto ? 4 : 6)); this.cam[0] += (cx - this.cam[0]) * k; this.cam[1] += (cy - this.cam[1]) * k; this.cam[2] += ((perto ? 1.6 : 1.025) - this.cam[2]) * k;
    n.x += (al[0] - n.x) * k; n.y += (al[1] - n.y) * k; n.R += (al[2] - n.R) * k; n.a += (al[3] - n.a) * k;
    const alvo = qd && s.vivo && !(this.mq && this.mq.matches) ? this.olho : [0, 0]; this.par[0] += (alvo[0] - this.par[0]) * k * 0.5; this.par[1] += (alvo[1] - this.par[1]) * k * 0.5;
    if (this._pintura && qd) this._pintura.style.transform = `translate(${(this.par[0] + this.cam[0]).toFixed(2)}px, ${(this.par[1] + this.cam[1]).toFixed(2)}px) scale(${this.cam[2].toFixed(4)})`;
    g.setTransform(1.5, 0, 0, 1.5, 0, 0); g.clearRect(0, 0, 1440, 810); if (qd) g.translate(this.par[0], this.par[1]); if (n.a < 0.02) return;
    const ink = qd ? '255,238,202' : '62,38,16', acc = s.cor === 'quadro' ? s.corQuadro : CORES.find((q) => q[0] === s.cor)[2], R = n.R;
    if (qd) { const md = this.carga.reduce((x, y) => x + y, 0) / 12, rl = R * 3.1, lz = g.createRadialGradient(n.x, n.y, 0, n.x, n.y, rl); lz.addColorStop(0, 'rgba(255,222,160,.55)'); lz.addColorStop(0.3, 'rgba(240,176,96,.2)'); lz.addColorStop(1, 'rgba(255,120,40,0)');
      g.globalCompositeOperation = 'lighter'; g.globalAlpha = n.a * (s.vivo ? 0.3 + md * 0.7 : 0.55) * (noite && s.tema === 'noite' ? 1.5 : 1); g.fillStyle = lz; g.fillRect(n.x - rl, n.y - rl, rl * 2, rl * 2); g.globalAlpha = 1; g.globalCompositeOperation = 'source-over'; }
    const sombra = g.createRadialGradient(0, 0, 0, 0, 0, R * 1.05); sombra.addColorStop(0, `rgba(0,0,0,${(noite ? 0.5 : 0.17) * n.a})`); sombra.addColorStop(1, 'rgba(0,0,0,0)');
    if (!qd) { g.save(); g.translate(n.x, n.y + R * 1.2); g.scale(1, 0.13); g.fillStyle = sombra; g.beginPath(); g.arc(0, 0, R * 1.05, 0, 7); g.fill(); g.restore(); }
    const ativo = s.gModo !== 'repouso' || (s.gAtv && !s.gAtv.som), z = this.cam[2]; [[990, 281, 'claude', 250], [372, 560, 'gpt', 170]].forEach(([x, y, q, r], i) => {
      this.halo[i] += ((qd && !s.img && ativo && s.gQuem === q ? 1 : 0) - this.halo[i]) * k * 0.6; const v = this.halo[i] * (0.82 + 0.18 * Math.sin(this.t * 2.6)); if (v < 0.01 || s.tela === 'esfera') return;
      x = s.np[0] + this.cam[0] + (x - s.np[0]) * z; y = s.np[1] + this.cam[1] + (y - s.np[1]) * z; r *= z; const l = g.createRadialGradient(x, y, 0, x, y, r); l.addColorStop(0, 'rgba(255,206,128,.5)'); l.addColorStop(0.4, 'rgba(255,176,92,.2)'); l.addColorStop(1, 'rgba(255,150,60,0)');
      g.globalCompositeOperation = 'lighter'; g.globalAlpha = v; g.fillStyle = l; g.fillRect(x - r, y - r, r * 2, r * 2); g.fillStyle = 'rgb(255,232,180)';
      if (q === 'claude') for (let j = 0; j < 12; j++) { const an = j * 0.5236 + 0.14 * Math.sin(j * 5); for (let m = 0; m < 22; m++) { const p = (m / 22 + this.t * 0.1) % 1, rr = r * (0.1 + p * (0.62 + 0.2 * Math.sin(j * 3))); g.globalAlpha = v * Math.sin(p * 3.1416) * 0.9; g.fillRect(x + Math.cos(an) * rr - 1.2, y + Math.sin(an) * rr * 0.72 - 1.2, 2.4, 2.4); } }
      else for (let j = 0; j < 6; j++) for (let m = 0; m < 46; m++) { const an = m / 46 * 6.2832 + this.t * 0.25, ex = Math.cos(an) * r * 0.36 + r * 0.3, ey = Math.sin(an) * r * 0.2, gi = j * 1.0472; g.globalAlpha = v * (0.35 + 0.45 * Math.abs(Math.sin(an))); g.fillRect(x + Math.cos(gi) * ex - Math.sin(gi) * ey - 1.1, y + (Math.sin(gi) * ex + Math.cos(gi) * ey) * 0.8 - 1.1, 2.2, 2.2); }
      g.globalCompositeOperation = 'source-over'; g.globalAlpha = 1; });
    if (!qd) { g.strokeStyle = 'rgb(98,62,26)'; g.lineWidth = 1; g.globalAlpha = n.a * 0.34; const traco = (fn) => { g.beginPath(); fn(); g.stroke(); }; for (const q of [0.5, 0.84, 1.18]) traco(() => g.arc(n.x, n.y, R * q, 0, 7)); traco(() => g.rect(n.x - R * 1.18, n.y - R * 1.18, R * 2.36, R * 2.36));
      for (const an of [0, 0.7854, 1.5708, 2.3562]) traco(() => { g.moveTo(n.x - Math.cos(an) * R * 1.4, n.y - Math.sin(an) * R * 1.4); g.lineTo(n.x + Math.cos(an) * R * 1.4, n.y + Math.sin(an) * R * 1.4); }); for (let j = 0; j < 72; j++) { const an = j * 0.08727, q = j % 6 ? 1.21 : 1.25; traco(() => { g.moveTo(n.x + Math.cos(an) * R * 1.18, n.y + Math.sin(an) * R * 1.18); g.lineTo(n.x + Math.cos(an) * R * q, n.y + Math.sin(an) * R * q); }); } g.globalAlpha = 1; }
    let maior = 0; this.carga.forEach((v, i) => { if (v > this.carga[maior]) maior = i; });
    const inc = 0.52, ci = Math.cos(inc), si = Math.sin(inc), frente = [];
    const anel = (i, soFrente) => {
      const giro = i * Math.PI / 12 + this.t * 0.13, cg = Math.cos(giro), sg = Math.sin(giro), v = this.carga[i], quente = i === maior;
      const np = qd ? 108 : 150; for (let q = 0; q < np; q++) {
        const h = q / np * 6.28318, onda = Math.max(0, Math.sin(h * 3 + this.t * 1.1 + i * 1.7)), raio = R * (0.84 + v * 0.34 * onda * onda * onda);
        const x0 = Math.cos(h) * raio, y0 = Math.sin(h) * raio, x = x0 * cg, z = x0 * sg, X = x * ci - y0 * si, Y = x * si + y0 * ci, pf = z / R; if ((pf > 0) !== soFrente) continue;
        const p = 1 + pf * 0.22, t = (1.3 + (pf + 1) * 0.85) * (quente ? 1.5 : 1) * (qd ? 0.86 : 1);
        g.fillStyle = quente ? acc : `rgb(${ink})`; g.globalAlpha = n.a * (quente ? 0.45 + (pf + 1) * 0.28 : (qd ? 0.3 : 0.14) + (pf + 1) * 0.34); g.fillRect(n.x + X * p - t / 2, n.y + Y * p - t / 2, t, t);
      }
    };
    for (let i = 0; i < 12; i++) anel(i, false);
    if (!qd || s.img) { const rn = R * (0.17 + 0.03 * Math.sin(this.t * 2)), bola = g.createRadialGradient(n.x - rn * 0.35, n.y - rn * 0.4, rn * 0.1, n.x, n.y, rn); bola.addColorStop(0, '#fff'); bola.addColorStop(0.28, acc); bola.addColorStop(1, acc);
    g.globalAlpha = n.a; g.fillStyle = bola; g.beginPath(); g.arc(n.x, n.y, rn, 0, 7); g.fill(); }
    for (let i = 0; i < 12; i++) anel(i, true); g.globalAlpha = 1;
  }
  girar(dt, calmo) {
    const g = this.giro, plano = this.state.arranjo === 'mesa'; if (!this._globo) return;
    const perto = (a, b) => a + Math.atan2(Math.sin((b - a) / 57.2958), Math.cos((b - a) / 57.2958)) * 57.2958, k = 1 - Math.exp(-dt * 7);
    if (plano) { g.x += (0 - g.x) * k; g.y += (perto(g.y, 0) - g.y) * k; } else if (g.ay !== null) { g.x += (g.ax - g.x) * k; g.y += (perto(g.y, g.ay) - g.y) * k; }
    else if (!this.pega) { g.y += g.vy; g.x += g.vx; g.vy *= 0.94; g.vx *= 0.94; if (!calmo && Math.abs(g.vy) < 0.05) g.y += dt * 3; }
    g.x = Math.max(-58, Math.min(58, g.x)); this._globo.style.transform = `translateZ(${-370 + g.z}px) rotateX(${g.x}deg) rotateY(${g.y}deg)`;
    const rx = g.x / 57.2958;
    for (const el of this._globo.querySelectorAll('[data-card]')) {
      const p = this.pos && this.pos[el.getAttribute('data-card')]; if (!p) continue;
      const a = (p.a + g.y) / 57.2958, b = p.b / 57.2958, f = plano ? 1 : -Math.sin(b) * Math.sin(rx) + Math.cos(a) * Math.cos(b) * Math.cos(rx);
      el.style.opacity = f > 0.25 ? 1 : Math.max(0.2, 0.2 + (f + 0.05) * 2.6); el.style.pointerEvents = f > 0.12 ? 'auto' : 'none';
    }
  }
  depois(k, ms, fn) { clearTimeout(this.tm[k]); this.tm[k] = setTimeout(fn, ms); }
  gAvisar(fala) { this.setState({ gModo: 'aviso', gFala: fala }); this.depois('aviso', 4200, () => { if (this.state.gModo === 'aviso') this.setState({ gModo: 'repouso' }); }); }
  gTarefa() { this.setState({ gModo: 'repouso', gAtv: { app: 'terminal', nome: 'Testes', pct: 4 }, gResp: false }); this.gPasso(); }
  gPasso() { this.depois('passo', 260, () => { const a = this.state.gAtv; if (!a || a.som) return; const pct = Math.min(100, a.pct + 3); this.setState({ gAtv: { ...a, pct } }); if (pct >= 48 && !this.state.gResp) return this.setState({ gModo: 'pedido' }); if (pct >= 100) { this.setState({ gAtv: null }); return this.gAvisar('Corrigi dois testes. O estok-api está passando.'); } this.gPasso(); }); }
  pedir(txt) {
    const c = limpa(txt.trim()); if (!c) return; const s = this.state, tem = (...l) => l.some((x) => c.includes(x)); let fala, faz = () => {};
    const esp = ESP.slice(1, 4).find(([k]) => c.includes(k)), app = Object.entries(NOMES).find(([k, n]) => c.includes(limpa(n)) || (k.length > 3 && c.includes(k))), cena = CENAS.find(([k, n]) => c.includes(k) || c.includes(limpa(n)));
    const modo = tem('jogar', 'jogo') ? 'jogar' : tem('modo criar', 'editar video') ? 'criar' : tem('trabalh') ? 'trabalho' : '';
    if (tem('teste')) faz = () => this.gTarefa();
    else if (tem('musica', 'toca', 'spotify')) { fala = 'Música no ar.'; faz = () => this.setState({ gAtv: { app: 'spotify', nome: 'Música', pct: 100, som: true } }); }
    else if (esp) { fala = 'Abri só as janelas do ' + esp[1] + '.'; faz = () => this.abrirEsfera(esp[0]); }
    else if (modo) { fala = 'Modo ' + MODOS[modo][0] + ' ligado. Troquei os apps do dock.'; faz = () => { this.setState({ modo }); this.ir('mesa'); }; }
    else if (tem('janela', 'esfera', 'espalh')) { fala = 'Espalhei suas ' + s.wins.length + ' janelas na Esfera.'; faz = () => this.abrirEsfera('tudo'); }
    else if (tem('maquina', 'memoria', 'processador', 'nucleo', 'lento')) { fala = 'Aqui está como a máquina anda.'; faz = () => this.ir('nucleo'); }
    else if (tem('perturb', 'silenci', 'foco')) { fala = 'Silenciei os avisos.'; faz = () => this.setState((x) => ({ liga: { ...x.liga, sino: true } })); }
    else if (cena) { fala = 'Cenário ' + cena[1] + '.'; faz = () => this.setState({ tema: cena[0] }); }
    else if (app) { fala = 'Abri o ' + app[1] + '.'; faz = () => this.abrirApp(app[0]); }
    else fala = 'Ainda não sei fazer isso. Tente “abre o Estok” ou “modo jogar”.';
    this.setState({ gModo: 'pensando', gTxt: '' }); this.depois('pensa', 950, () => { if (this.state.gModo !== 'pensando') return; faz(); if (fala) this.gAvisar(fala); });
  }
  gOuvir() { this.setState({ gModo: 'ouvindo', gFala: 'Ouvindo' }); this.depois('ouve', 1500, () => { if (this.state.gModo !== 'ouvindo') return; this.setState({ gFala: '“Abre o projeto Estok”' }); this.depois('ouve', 1300, () => { if (this.state.gModo === 'ouvindo') this.pedir('abre o projeto estok'); }); }); }
  lerImagem(arq) {
    if (!arq || !arq.type.startsWith('image/')) return; const r = new FileReader();
    r.onload = () => { const im = new Image(); im.onload = () => {
      // cor de destaque: o tom vivo que mais aparece na imagem
      const c = document.createElement('canvas'); c.width = 64; c.height = 36; const g = c.getContext('2d'); g.drawImage(im, 0, 0, 64, 36); const d = g.getImageData(0, 0, 64, 36).data, cx = Array.from({ length: 12 }, () => [0, 0, 0, 0]);
      for (let i = 0; i < d.length; i += 4) { const R = d[i], G = d[i + 1], B = d[i + 2], M = Math.max(R, G, B), m = Math.min(R, G, B), q = M - m; if (q < 30) continue; const t = ((M === R ? (G - B) / q + 6 : M === G ? (B - R) / q + 2 : (R - G) / q + 4) % 6) * 2, w = (q / M) ** 2 * q, b = cx[Math.floor(t) % 12]; b[0] += R * w; b[1] += G * w; b[2] += B * w; b[3] += w; }
      const b = cx.sort((x, y) => y[3] - x[3])[0], k = b[3] ? 235 / (Math.max(b[0], b[1], b[2]) / b[3]) : 0, hex = k ? '#' + b.slice(0, 3).map((v) => Math.min(255, Math.round(v / b[3] * k)).toString(16).padStart(2, '0')).join('') : '#e3a94a';
      this.setState({ img: r.result, tema: 'quadro', corQuadro: hex, cor: 'quadro' }); }; im.src = r.result; };
    r.readAsDataURL(arq);
  }
  escala() { return this._raiz ? this._raiz.getBoundingClientRect().width / 1440 || 1 : 1; }
  ir(tela) { this.setState({ tela, q: '', idx: 0 }); if (this._raiz && tela !== 'comando') this._raiz.focus({ preventScroll: true }); }
  mudarWin(id, m) { this.setState((s) => ({ wins: s.wins.map((w) => (w.id === id ? { ...w, ...m } : w)) })); }
  mostrar(id) {
    this.setState((s) => { const n = s.wins.filter((w) => w.vis && w.id !== id).length; return { tela: 'mesa', topo: s.topo + 1, wins: s.wins.map((w) => (w.id === id ? { ...w, vis: true, z: s.topo + 1, x: w.x ?? 470 + (n % 5) * 34, y: w.y ?? 92 + (n % 5) * 30, w: 720, h: 470 } : w)) }; });
  }
  abrirApp(app) {
    if (app === 'grade') return this.ir(this.state.tela === 'apps' ? 'mesa' : 'apps'); if (app === 'esfera') return this.abrirEsfera('tudo'); if (app === 'lupa') return this.ir('comando');
    const w = this.state.wins.find((x) => x.app === app); if (w) return this.mostrar(w.id);
    const id = 'n' + app; this.setState((s) => ({ wins: [...s.wins, { id, app, titulo: NOMES[app], esp: 'pessoal' }] })); this.mostrar(id);
  }
  abrirEsfera(esp) { Object.assign(this.giro, { x: -6, y: esp === 'tudo' ? 8 : 14, vx: 0, vy: 0, ax: esp === 'tudo' ? null : 0, ay: esp === 'tudo' ? null : 0, z: 0 }); this.setState({ esp, desl: {} }); this.ir('esfera'); }
  posicoes(l) {
    const pos = {}, n = l.length, plano = this.state.arranjo === 'mesa', col = n > 9 ? 5 : n > 4 ? 3 : Math.max(1, n), lin = Math.ceil(n / col), e = n > 9 ? 0.74 : 0.9;
    l.forEach((w, i) => {
      if (plano) { const d = this.state.desl[w.id] || [0, 0], nl = Math.floor(i / col) === lin - 1 ? n - (lin - 1) * col : col; pos[w.id] = { a: 0, b: 0, t: `translate3d(${((i % col) - (nl - 1) / 2) * 330 * e + d[0]}px, ${(Math.floor(i / col) - (lin - 1) / 2) * 216 * e + d[1]}px, 370px) scale(${e})` }; return; }
      let a, b = 0; if (n <= 6) a = (i - (n - 1) / 2) * 44; else if (i < 6) a = i * 60; else { const k = i - 6, cima = Math.ceil((n - 6) / 2), topo = k < cima; a = (topo ? k : k - cima) * 360 / (topo ? cima : n - 6 - cima) + 30; b = topo ? 34 : -34; }
      pos[w.id] = { a, b, t: `rotateY(${a}deg) rotateX(${b}deg) translateZ(460px)` };
    });
    return pos;
  }
  acoes() {
    const s = this.state, l = [];
    for (const [k, n] of ESP.slice(1, 4)) l.push({ nome: 'Abrir projeto ' + n, tipo: 'Projeto', d: D.esfera, fazer: () => this.abrirEsfera(k) });
    for (const [k, n] of Object.entries(NOMES)) l.push({ nome: n, tipo: 'Aplicativo', d: D[k], fazer: () => this.abrirApp(k) });
    for (const [k, nome] of CENAS) l.push({ nome: { quadro: 'Cenário Quadro', claro: 'Pergaminho, para o dia claro', noite: 'Luz de vela, para a noite' }[k], tipo: 'Cenário', d: D.lua, fazer: () => { this.setState({ tema: k }); this.ir('mesa'); } });
    for (const [k, m] of Object.entries(MODOS)) l.push({ nome: 'Modo ' + m[0], tipo: 'Ação', d: D.esfera, fazer: () => { this.setState({ modo: k }); this.ir('mesa'); } });
    l.push({ nome: 'Chamar a Gota', tipo: 'Assistente', d: D.claude, fazer: () => { this.ir('mesa'); this.setState({ gModo: 'aberta' }); } }, { nome: 'Ver todas as janelas', tipo: 'Ação', d: D.esfera, fazer: () => this.abrirEsfera('tudo') }, { nome: 'Bloquear', tipo: 'Ação', d: D.sino, fazer: () => this.ir('bloqueio') });
    const q = limpa(s.q.trim()); return (q ? l.filter((x) => limpa(x.nome + ' ' + x.tipo).includes(q)) : l).slice(0, 7);
  }
  terminal(txt) {
    const c = limpa(txt.trim()), o = { ajuda: 'projetos, esfera, nucleo, quadro, pergaminho, vela, limpar', projetos: 'Estok    4 janelas\nParsec   3 janelas\nAgromet  2 janelas', nucleo: 'Ryzen 5 5600, 12 threads. RTX 3060. 16 GB de memória.' };
    if (c === 'limpar') return this.setState({ linhas: [], cmd: '' }); if (c === 'esfera') { this.setState({ cmd: '' }); return this.abrirEsfera('tudo'); }
    const cn = CENAS.find(([k, n]) => c === k || c === limpa(n)); if (cn) { this.setState({ tema: cn[0] }); o[c] = 'Pronto.'; }
    this.setState((s) => ({ cmd: '', linhas: [...s.linhas, ['joão › ' + txt, '#f2f2ee'], [o[c] || 'Não conheço esse comando. Digite ajuda.', '#b1b4b1']].slice(-14) }));
  }

  renderVals() {
    const s = this.state, vis = s.wins.filter((w) => w.vis).sort((a, b) => a.z - b.z), ativa = vis.length ? vis[vis.length - 1].id : '', mini = (w) => M[w.mini || w.app] || M.lista;
    const ver = s.wins.filter((w) => s.esp === 'tudo' || w.esp === s.esp); this.pos = this.posicoes(ver);
    const conta = (e) => s.wins.filter((w) => e === 'tudo' || w.esp === e).length, sim = (v) => ({ on: v ? '1' : '0', sel: v ? 'true' : 'false' }), g = this.giro, plano = s.arranjo === 'mesa';
    const achados = this.acoes().map((x, i) => ({ ...x, on: i === s.idx ? '1' : '0' })), qd = s.tema !== 'claro';
    const base = s.tela !== 'esfera' && s.tela !== 'nucleo' && s.tela !== 'bloqueio';
    const chave = (k, nome, d, v, trocar, a, b) => ({ nome, d, sel: v ? 'true' : 'false', estado: v ? a : b, trocar, fundo: v ? 'var(--ink)' : 'var(--toque)', texto: v ? 'var(--bg)' : 'var(--ink)' });
    const liga = (k) => () => this.setState((x) => ({ liga: { ...x.liga, [k]: !x.liga[k] } }));
    const gm = s.gModo, atv = s.gAtv, lado = !!atv && (gm === 'repouso' || gm === 'pensando'), [gw, gh] = { aberta: [560, 278], pedido: [440, 142], ouvindo: [400, 66], aviso: [430, 66], pensando: [168, 38], repouso: atv ? [atv.som ? 178 : 150, 38] : [118, 38] }[gm], gx = 320 - gw / 2, gdx = lado ? 320 + gw / 2 + 9 : 320 + gw / 2 - 44;
    return {
      gw, gh, gx, gdx, gr: Math.min(gh / 2, 34), gxTela: gx + 400, gdxTela: gdx + 400, gLado: lado, gPct: atv ? atv.pct : 0, gIcone: atv ? D[atv.app] : D.terminal, gLadoNome: atv ? 'Abrir ' + NOMES[atv.app] : 'Abrir', gAbrirApp: () => { if (atv) this.abrirApp(atv.app); },
      gAtiva: gm !== 'repouso' || (atv && !atv.som) ? '1' : '0', gRepouso: gm === 'repouso' || gm === 'pensando', gAviso: gm === 'aviso', gOuvindo: gm === 'ouvindo', gPedido: gm === 'pedido', gAberta: gm === 'aberta', gMusica: !!(atv && atv.som && gm === 'repouso'), gCurto: gm === 'pensando' ? 'Pensando' : atv ? (atv.som ? atv.nome : atv.nome + ' ' + atv.pct + '%') : 'Gota', gFala: s.gFala,
      gQuemNome: s.gQuem === 'gpt' ? 'ChatGPT' : 'Claude', gQuens: [['claude', 'Claude', D.claude], ['gpt', 'ChatGPT', 'M4 12a8 3.400 0 1 0 16 0a8 3.400 0 1 0-16 0M8 5.070a8 3.400 60 1 0 8 13.860a8 3.400 60 1 0-8-13.860M16 5.070a8 3.400 120 1 0-8 13.860a8 3.400 120 1 0 8-13.860']].map(([k, nome, d]) => ({ nome, d, sel: s.gQuem === k ? 'true' : 'false', fundo: s.gQuem === k ? 'var(--ink)' : 'transparent', cor: s.gQuem === k ? 'var(--bg)' : 'var(--ink)', usar: () => this.setState({ gQuem: k }) })),
      gCampo: this.gCampoRef, gTxt: s.gTxt, gDigitar: (e) => this.setState({ gTxt: e.target.value }), gTecla: (e) => { if (e.key === 'Enter') { e.preventDefault(); this.pedir(s.gTxt); } }, gAbrir: () => this.setState({ gModo: 'aberta' }), gFechar: () => this.setState({ gModo: 'repouso' }), gOuvir: () => this.gOuvir(),
      gPermitir: () => { this.setState({ gModo: 'repouso', gResp: true }); this.gPasso(); }, gNegar: () => { this.setState({ gAtv: null, gResp: true }); this.gAvisar('Certo, deixei como estava.'); },
      gIdeias: [['Abre o Estok'], ['Modo jogar'], ['Roda os testes'], ['Toca música']].map(([nome]) => ({ nome, pedir: () => this.pedir(nome) })), gAgora: atv ? (atv.som ? 'Tocando música' : 'Rodando os testes do estok-api, ' + atv.pct + '%') : 'Nada rodando agora',
      eQuadro: qd, eLista: !qd, relX: qd ? 290 : 64, relT: qd ? 134 : 158, lkT: qd ? 134 : 180, lkD: qd ? 204 : 250, veu: s.img ? 'linear-gradient(90deg, rgba(18,11,5,.8) 0%, rgba(18,11,5,.66) 34%, rgba(18,11,5,0) 56%), linear-gradient(0deg, rgba(18,11,5,.78) 0%, rgba(18,11,5,.5) 24%, rgba(18,11,5,0) 40%)' : 'radial-gradient(ellipse 34% 40% at 33% 17%, rgba(22,17,12,.62) 0%, rgba(22,17,12,.4) 55%, rgba(22,17,12,0) 100%), linear-gradient(0deg, rgba(20,13,7,.82) 0%, rgba(20,13,7,.62) 20%, rgba(20,13,7,0) 38%)', luzQuadro: s.tema === 'noite' ? 'brightness(.42) saturate(.85) sepia(.25)' : 'none', pintura: this.pinturaRef, quadroSrc: s.img || PINTURA, nx: s.np[0], ny: s.np[1], nbd: qd ? 200 : 500, nbx: qd ? s.np[0] - 100 : 735, nby: qd ? s.np[1] - 100 : 135, temaEsfera: s.tema === 'quadro' ? 'gesso' : 'igual', cantoTela: '3px',
      nucX: qd ? 32 : 830, nucY: qd ? 28 : 84, nucW: qd ? 452 : 540, nucP: qd ? 28 : 0, nucF: qd ? 'var(--vidro)' : 'transparent', nucB: qd ? 'blur(22px)' : 'none', nucL: qd ? 'var(--linha)' : 'transparent', lkX: qd ? 290 : 0, lkA: qd ? 'left' : 'center', trocarImagem: (e) => this.lerImagem(e.target.files && e.target.files[0]),
      cenarios: CENAS.map(([k, nome]) => ({ nome, sel: s.tema === k ? 'true' : 'false', fundo: s.tema === k ? 'var(--sel)' : 'transparent', usar: () => this.setState({ tema: k }) })),
      olhar: (e) => { if (!qd || !this._raiz) return; const b = this._raiz.getBoundingClientRect(); this.olho = [((e.clientX - b.left) / b.width - 0.5) * -14, ((e.clientY - b.top) / b.height - 0.5) * -9]; },
      nucPega: (e) => { this.nucAndou = 0; if (qd) { this.nucDrag = [e.clientX, e.clientY, s.np[0], s.np[1]]; e.currentTarget.setPointerCapture(e.pointerId); } }, nucSolta: () => { this.nucDrag = null; },
      nucMove: (e) => { const d = this.nucDrag; if (!d) return; const k = this.escala(), x = (e.clientX - d[0]) / k, y = (e.clientY - d[1]) / k; this.nucAndou = Math.max(this.nucAndou, Math.abs(x) + Math.abs(y)); if (this.nucAndou > 6) { const np = [Math.max(160, Math.min(1280, d[2] + x)), Math.max(160, Math.min(560, d[3] + y))]; this.nuc.x = np[0]; this.nuc.y = np[1]; this.setState({ np }); } },
      raiz: this.raizRef, tela: this.telaRef, palco: this.palcoRef, globo: this.globoRef, campo: this.campoRef, barras: this.barrasRef,
      tema: s.tema, cor: s.cor, hora: s.agora.toLocaleTimeString('pt-BR', { hour: '2-digit', minute: '2-digit' }), data: s.agora.toLocaleDateString('pt-BR', { weekday: 'long', day: 'numeric', month: 'long' }),
      eMesa: base, pilulaVis: s.tela === 'central' ? 'hidden' : 'visible', textoOp: s.tela === 'apps' || s.tela === 'comando' ? 0 : 1, textoVis: s.tela === 'apps' || s.tela === 'comando' ? 'hidden' : 'visible', eEsfera: s.tela === 'esfera', eNucleo: s.tela === 'nucleo', eApps: s.tela === 'apps', eComando: s.tela === 'comando', eCentral: s.tela === 'central', eBloqueio: s.tela === 'bloqueio', temDock: s.tela !== 'esfera' && s.tela !== 'bloqueio',
      acordar: () => { this.acordado = true; }, dormir: () => { this.acordado = !this.props.economico; },
      voltar: () => this.ir('mesa'), entrar: () => this.ir('mesa'), bloquear: () => this.ir('bloqueio'), irNucleo: () => { if (!(this.nucAndou > 6)) this.ir('nucleo'); this.nucAndou = 0; }, irCentral: () => this.ir('central'),
      tecla: (e) => {
        if (e.key === 'Escape') { e.preventDefault(); if (s.gModo === 'aberta' || s.gModo === 'ouvindo') this.setState({ gModo: 'repouso' }); else this.ir('mesa'); } else if (/^(INPUT)$/.test(e.target.tagName)) return;
        else if (e.ctrlKey && e.code === 'Space') { e.preventDefault(); this.ir('comando'); } else if (e.key === 'g' || e.key === 'G') { e.preventDefault(); this.setState({ gModo: s.gModo === 'aberta' ? 'repouso' : 'aberta' }); } else if (e.key === 'e' || e.key === 'E') this.abrirEsfera('tudo'); else if (e.key === '/') { e.preventDefault(); this.ir('comando'); }
        else if (s.tela === 'esfera' && e.key.startsWith('Arrow')) { const v = { ArrowLeft: [0, 60], ArrowRight: [0, -60], ArrowUp: [-37, 0], ArrowDown: [37, 0] }[e.key]; g.ax = (g.ax ?? g.x) + v[0]; g.ay = (g.ay ?? g.y) + v[1]; g.ax = Math.max(-40, Math.min(40, g.ax)); this.faltam = 90; }
      },
      projetos: ESP.slice(1, 4).map(([k, nome]) => ({ nome, qtd: conta(k) + ' janelas', abrir: () => this.abrirEsfera(k) })), modoNome: MODOS[s.modo][0],
      janelas: base ? vis.map((w) => { const [p1, p2, p3] = mini(w), mx = w.max; return { id: w.id, titulo: w.titulo, app: NOMES[w.app], d: D[w.app], x: mx ? 24 : w.x, y: mx ? 62 : w.y, w: mx ? 1392 : w.w, h: mx ? 642 : w.h, z: w.z, p1, p2, p3, borda: w.id === ativa ? 'var(--acc)' : 'var(--linha)', eArquivos: w.app === 'arquivos', eTerminal: w.app === 'terminal', eOutro: w.app !== 'arquivos' && w.app !== 'terminal',
        frente: () => { if (w.id !== ativa) this.setState((x) => ({ topo: x.topo + 1, wins: x.wins.map((q) => (q.id === w.id ? { ...q, z: x.topo + 1 } : q)) })); },
        pegar: (e) => { if (mx || e.target.closest('button')) return; e.currentTarget.setPointerCapture(e.pointerId); this.jan = { id: w.id, px: e.clientX, py: e.clientY, x: w.x, y: w.y }; },
        esconder: () => this.mudarWin(w.id, { vis: false }), maximizar: () => this.mudarWin(w.id, { max: !mx }), fechar: () => this.setState((x) => ({ wins: x.wins.filter((q) => q.id !== w.id) })) }; }) : [],
      arrastarJanela: (e) => { const j = this.jan; if (!j) return; const k = this.escala(); this.mudarWin(j.id, { x: Math.max(-500, Math.min(1340, j.x + (e.clientX - j.px) / k)), y: Math.max(0, Math.min(700, j.y + (e.clientY - j.py) / k)) }); }, soltarJanela: () => { this.jan = null; },
      pastas: ['estok-api', 'estok-web', 'Parsec_estrutura', 'agromet_mcp', 'PowerBI-Estoque', 'Planilhas', 'Imagens', 'videos_loja'].map((nome) => ({ nome, abrir: () => { const w = s.wins.find((x) => x.titulo === nome); if (w) this.mostrar(w.id); } })),
      linhas: s.linhas.map(([t, cor]) => ({ t, cor })), cmd: s.cmd, digitarCmd: (e) => this.setState({ cmd: e.target.value }), rodarCmd: (e) => { if (e.key === 'Enter' && s.cmd.trim()) this.terminal(s.cmd); },
      cartoes: s.tela === 'esfera' ? ver.map((w) => { const [p1, p2, p3] = mini(w), p = this.pos[w.id]; return { id: w.id, titulo: w.titulo, d: D[w.app], p1, p2, p3, transform: p.t, abrir: () => { if (this.andou < 6) this.mostrar(w.id); }, focar: (e) => { if (!this.pega && !plano && e.target.matches(':focus-visible')) { g.ay = -p.a; g.ax = -p.b; } }, pegar: () => { this.carta = plano ? w.id : null; } }; }) : [],
      giroPega: (e) => { this.pega = { x: e.clientX, y: e.clientY }; this.andou = 0; g.ax = g.ay = null; g.vx = g.vy = 0; },
      giroMove: (e) => {
        const p = this.pega; if (!p) return; const k = this.escala(), dx = (e.clientX - p.x) / k, dy = (e.clientY - p.y) / k; p.x = e.clientX; p.y = e.clientY; this.andou += Math.abs(dx) + Math.abs(dy);
        if (this.andou > 6 && !p.cap) { p.cap = true; try { e.currentTarget.setPointerCapture(e.pointerId); } catch (_) {} }
        if (plano) { const id = this.carta; if (id) this.setState((x) => { const d = x.desl[id] || [0, 0]; return { desl: { ...x.desl, [id]: [d[0] + dx, d[1] + dy] } }; }); } else { g.vy = dx * 0.16; g.vx = -dy * 0.12; g.y += g.vy; g.x += g.vx; }
      },
      giroSolta: () => { this.pega = null; this.carta = null; this.faltam = 90; }, giroZoom: (e) => { g.z = Math.max(-500, Math.min(330, g.z - e.deltaY * 0.5)); },
      dicaEsfera: plano ? 'Arraste cada janela para arrumar a mesa. Clique para abrir.' : 'Arraste para girar. Clique em uma janela para entrar nela.',
      arranjos: [['esfera', 'Esfera'], ['mesa', 'Mesa']].map(([k, nome]) => ({ nome, ...sim(s.arranjo === k), usar: () => this.setState({ arranjo: k, desl: {} }) })),
      espacos: ESP.map(([k, nome]) => ({ nome, qtd: conta(k), ...sim(s.esp === k), usar: () => { g.ax = k === 'tudo' ? null : 0; g.ay = k === 'tudo' ? null : 0; this.setState({ esp: k, desl: {} }); } })),
      threads: this.carga.map((_, i) => ({ i })), maquina: [['Memória', 58, '9,3 GB'], ['RTX 3060', { trabalho: 12, criar: 64, jogar: 91 }[s.modo], null], ['Disco', 71, '71%']].map(([nome, pct, v]) => ({ nome, pct, valor: v || pct + '%' })),
      modos: Object.entries(MODOS).map(([k, m]) => ({ nome: m[0], desc: m[1], ...sim(s.modo === k), fundo: s.modo === k ? 'var(--sel)' : 'transparent', usar: () => this.setState({ modo: k }) })),
      grupos: GRUPOS.map(([nome, a]) => ({ nome, apps: a.map((k) => ({ nome: NOMES[k], d: D[k], abrir: () => this.abrirApp(k) })) })),
      q: s.q, achados, nadaAchado: !achados.length, digitar: (e) => this.setState({ q: e.target.value, idx: 0 }),
      teclaBusca: (e) => { const n = achados.length; if (e.key === 'ArrowDown' && n) { e.preventDefault(); this.setState({ idx: (s.idx + 1) % n }); } else if (e.key === 'ArrowUp' && n) { e.preventDefault(); this.setState({ idx: (s.idx + n - 1) % n }); } else if (e.key === 'Enter' && achados[s.idx]) { e.preventDefault(); achados[s.idx].fazer(); } },
      chaves: [chave('wifi', 'Wi-Fi', D.wifi, s.liga.wifi, liga('wifi'), 'Ligado', 'Desligado'), chave('blue', 'Bluetooth', D.blue, s.liga.blue, liga('blue'), 'Ligado', 'Desligado'), chave('sino', 'Não perturbe', D.sino, s.liga.sino, liga('sino'), 'Ligado', 'Desligado'), chave('vivo', 'Quadro vivo', D.esfera, s.vivo, () => this.setState({ vivo: !s.vivo }), 'Luz e movimento', 'Parado')],
      vol: s.vol, mudaVol: (e) => this.setState({ vol: +e.target.value }), dockPct: s.dockPct, mudaDock: (e) => this.setState({ dockPct: +e.target.value }), dockEscala: s.dockPct / 100, dockFill: (s.dockPct - 70) * 2,
      cores: [...CORES, ...(s.corQuadro ? [['quadro', 'Do quadro', s.corQuadro]] : [])].map(([k, nome, hex]) => ({ nome, hex, sel: s.cor === k ? 'true' : 'false', aro: s.cor === k ? 'var(--ink)' : 'transparent', usar: () => this.setState({ cor: k }) })),
      avisos: s.liga.sino ? [] : [{ t: 'estok-api: testes concluídos', h: '14:02', abrir: () => this.mostrar('w8') }, { t: 'WhatsApp: 3 mensagens', h: '13:40', abrir: () => this.abrirApp('whats') }], semAvisos: s.liga.sino,
      dock: [...MODOS[s.modo][3], 'lupa', 'grade', 'esfera'].map((k) => ({ nome: { lupa: 'Comando', grade: 'Aplicativos', esfera: 'Esfera' }[k] || NOMES[k], d: D[k], ponto: s.wins.some((w) => w.app === k) ? 'var(--acc)' : 'transparent', abrir: () => this.abrirApp(k) })),
    };
  }
}

module.exports={Component,JAN};