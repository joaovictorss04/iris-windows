// node cenario.mjs <dir> <url da pintura>: acrescenta o cenário Quadro ao protótipo.
import fs from 'node:fs'; import path from 'node:path';
const dir = process.argv[2], url = process.argv[3]; let f, h;
const abre = (n) => { f = path.join(dir, n); h = fs.readFileSync(f, 'utf8'); }, salva = () => fs.writeFileSync(f, h);
const t = (a, b, n = 1) => { const q = h.split(a).length - 1; if (q !== n) throw new Error(`${path.basename(f)}: ${q}x em vez de ${n}x: ${a.slice(0, 80)}`); h = h.split(a).join(b); };

abre('project/Main.dc.html');
t('family=Archivo:wdth', 'family=EB+Garamond:wght@400;500&family=Archivo:wdth');
t('.so[data-cor=azul]', `.so[data-tema=quadro]{--bg:#2a1d12;--bg2:#120c07;--ink:#f8edd6;--sub:#d8c7a4;--vidro:rgba(36,24,13,.7);--linha:rgba(236,202,138,.3);--cheio:#2c1f14;--toque:rgba(246,218,164,.14);--dock:rgba(24,15,8,.3);--sel:#6f5436}
.so[data-tema=quadro] :is(h1,h2:not(.leg),.tit){font-family:"EB Garamond",Georgia,serif;font-size-adjust:.46;font-variant-numeric:oldstyle-nums proportional-nums!important;letter-spacing:-.01em!important}
.so [data-tema=gesso]{--bg:#fdf9ef;--bg2:#d9ccb2;--ink:#2a1d12;--sub:#68553b;--vidro:rgba(255,251,240,.66);--linha:rgba(90,62,28,.24);--cheio:#fffdf7;--toque:rgba(90,62,28,.11);color:var(--ink)}
.tela{border:1px solid var(--linha)}[data-tema=gesso] .tela{border:4px solid;border-color:#dcb76e #a77a36 #87602a #c59a52}
.so[data-cor=azul]`);
t('border-radius: 10px; border: 1px solid var(--linha); background: var(--cheio); overflow: hidden; box-shadow: 0 22px', 'border-radius: {{ cantoTela }}; background: var(--cheio); overflow: hidden; box-shadow: 0 22px');
t('<div style="position: absolute; inset: 0; z-index: 500;', '<div data-tema="{{ temaEsfera }}" style="position: absolute; inset: 0; z-index: 500;');
t('onPointerLeave="{{ dormir }}">', 'onPointerLeave="{{ dormir }}" onPointerMove="{{ olhar }}">\n  <sc-if value="{{ eQuadro }}" hint-placeholder-val="{{ true }}"><img ref="{{ pintura }}" src="{{ quadroSrc }}" alt="" draggable="false" style="position: absolute; left: 0; top: 0; width: 1440px; height: 810px; object-fit: cover; transform-origin: {{ nx }}px {{ ny }}px"></sc-if>');
t('<h2 style="margin: 0 12px 8px;', '<h2 class="leg" style="margin: 0 12px 8px;');
t('<span style="flex: 1; font-size: 24px;', '<span class="tit" style="flex: 1; font-size: 24px;');
t('<button onClick="{{ irNucleo }}" aria-label="Abrir o Núcleo" style="position: absolute; left: 735px; top: 135px; width: 500px; height: 500px; border-radius: 50%">', '<button onClick="{{ irNucleo }}" onPointerDown="{{ nucPega }}" onPointerMove="{{ nucMove }}" onPointerUp="{{ nucSolta }}" aria-label="Abrir o Núcleo" style="position: absolute; left: {{ nbx }}px; top: {{ nby }}px; width: {{ nbd }}px; height: {{ nbd }}px; border-radius: 50%; touch-action: none">');
t('left: 830px; top: 84px; width: 540px;', 'left: {{ nucX }}px; top: 84px; width: {{ nucW }}px;');
// bloqueio: no quadro a hora fica à esquerda, no mesmo lugar da mesa
t('<span style="position: absolute; left: 0; right: 0; top: 44px;', '<span class="tit" style="position: absolute; left: {{ lkX }}px; right: 0; text-align: {{ lkA }}; top: 44px;');
t('<span style="position: absolute; left: 0; right: 0; top: 244px;', '<span style="position: absolute; left: {{ lkX }}px; right: 0; text-align: {{ lkA }}; top: 244px;');
t('<span style="position: absolute; left: 0; right: 0; bottom: 24px;', '<span style="position: absolute; left: {{ lkX }}px; right: 0; text-align: {{ lkA }}; bottom: 36px;');
// Central: escolha de cenário e da imagem
t('      <label for="vol"', `      <div style="display: flex; gap: 10px">
        <div style="flex: 1; display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); padding: 4px; border-radius: 22px; background: var(--toque)"><sc-for list="{{ cenarios }}" as="c" hint-placeholder-count="3"><button aria-pressed="{{ c.sel }}" onClick="{{ c.usar }}" style="height: 40px; border-radius: 18px; text-align: center; background: {{ c.fundo }}">{{ c.nome }}</button></sc-for></div>
        <label for="img" class="it" style="position: relative; display: flex; align-items: center; gap: 8px; padding: 0 14px; border-radius: 22px; border: 1px solid var(--linha); cursor: pointer"><svg width="20" height="20" viewBox="0 0 24 24" aria-hidden="true"><path d="M4 5h16v14H4zM4 16l5-5 4 4 2.500-2.500L20 17M15.500 8.500v.1"></path></svg>Trocar<input id="img" type="file" accept="image/*" aria-label="Usar minha imagem no quadro" onChange="{{ trocarImagem }}" style="position: absolute; inset: 0; width: 100%; opacity: 0; cursor: pointer"></label>
      </div>
      <label for="vol"`);
t('"options":["claro","noite"],"default":"claro"', '"options":["quadro","claro","noite"],"default":"quadro"');
t("(p && p.tema) || 'claro'", "(p && p.tema) || 'quadro'");
t("modo: 'trabalho', agora", "img: '', corQuadro: '', vivo: true, np: [985, 330], modo: 'trabalho', agora");
t("'campo', 'barras']", "'campo', 'barras', 'pintura']");
t('this.nuc = { x: 985, y: 385, R: 250, a: 1 };', "this.nuc = this.state.tema === 'quadro' ? { x: 985, y: 330, R: 125, a: 1 } : { x: 985, y: 385, R: 250, a: 1 }; this.olho = [0, 0]; this.par = [0, 0];");
t('componentDidUpdate(_, a) { this.faltam = 90;', "componentDidUpdate(_, a) { this.faltam = 90; if (this._raiz) { if (this.state.cor === 'quadro') this._raiz.style.setProperty('--acc', this.state.corQuadro); else this._raiz.style.removeProperty('--acc'); }");
t("  escala() {", `  lerImagem(arq) {
    if (!arq || !arq.type.startsWith('image/')) return; const r = new FileReader();
    r.onload = () => { const im = new Image(); im.onload = () => {
      // cor de destaque: o tom vivo que mais aparece na imagem
      const c = document.createElement('canvas'); c.width = 64; c.height = 36; const g = c.getContext('2d'); g.drawImage(im, 0, 0, 64, 36); const d = g.getImageData(0, 0, 64, 36).data, cx = Array.from({ length: 12 }, () => [0, 0, 0, 0]);
      for (let i = 0; i < d.length; i += 4) { const R = d[i], G = d[i + 1], B = d[i + 2], M = Math.max(R, G, B), m = Math.min(R, G, B), q = M - m; if (q < 30) continue; const t = ((M === R ? (G - B) / q + 6 : M === G ? (B - R) / q + 2 : (R - G) / q + 4) % 6) * 2, w = (q / M) ** 2 * q, b = cx[Math.floor(t) % 12]; b[0] += R * w; b[1] += G * w; b[2] += B * w; b[3] += w; }
      const b = cx.sort((x, y) => y[3] - x[3])[0], k = b[3] ? 235 / (Math.max(b[0], b[1], b[2]) / b[3]) : 0, hex = k ? '#' + b.slice(0, 3).map((v) => Math.min(255, Math.round(v / b[3] * k)).toString(16).padStart(2, '0')).join('') : '#e3a94a';
      this.setState({ img: r.result, tema: 'quadro', corQuadro: hex, cor: 'quadro' }); }; im.src = r.result; };
    r.readAsDataURL(arq);
  }
  escala() {`);
// Núcleo dentro da pintura
t("noite = s.tema === 'noite';", "qd = s.tema === 'quadro', noite = s.tema !== 'claro';");
t("const al = { bloqueio", "const al = qd ? (s.tela === 'esfera' ? [s.np[0], s.np[1], 40, 0] : [s.np[0], s.np[1], s.tela === 'nucleo' ? 150 : 125, s.tela === 'apps' || s.tela === 'comando' || s.tela === 'central' ? 0.8 : 1]) : { bloqueio");
t("g.setTransform(1.5, 0, 0, 1.5, 0, 0); g.clearRect(0, 0, 1440, 810);", `const alvo = qd && s.vivo && !(this.mq && this.mq.matches) ? this.olho : [0, 0]; this.par[0] += (alvo[0] - this.par[0]) * k * 0.5; this.par[1] += (alvo[1] - this.par[1]) * k * 0.5;
    if (this._pintura && qd) this._pintura.style.transform = \`translate(\${this.par[0].toFixed(2)}px, \${this.par[1].toFixed(2)}px) scale(1.025)\`;
    g.setTransform(1.5, 0, 0, 1.5, 0, 0); g.clearRect(0, 0, 1440, 810); if (qd) g.translate(this.par[0], this.par[1]);`);
t("const ink = noite ? '242,242,238'", "const ink = qd ? '255,236,196' : noite ? '242,242,238'");
t("acc = CORES.find((q) => q[0] === s.cor)[2]", "acc = s.cor === 'quadro' ? s.corQuadro : CORES.find((q) => q[0] === s.cor)[2]");
t("const sombra = g", `if (qd) { const md = this.carga.reduce((x, y) => x + y, 0) / 12, rl = R * 3.1, lz = g.createRadialGradient(n.x, n.y, 0, n.x, n.y, rl); lz.addColorStop(0, 'rgba(255,196,120,.62)'); lz.addColorStop(0.3, 'rgba(255,150,70,.24)'); lz.addColorStop(1, 'rgba(255,120,40,0)');
      g.globalCompositeOperation = 'lighter'; g.globalAlpha = n.a * (s.vivo ? 0.35 + md * 0.75 : 0.6); g.fillStyle = lz; g.fillRect(n.x - rl, n.y - rl, rl * 2, rl * 2); g.globalAlpha = 1; g.globalCompositeOperation = 'source-over'; }
    const sombra = g`);
t("g.save(); g.translate(n.x, n.y + R * 1.2);", "if (!qd) { g.save(); g.translate(n.x, n.y + R * 1.2);"); t("g.arc(0, 0, R * 1.05, 0, 7); g.fill(); g.restore();", "g.arc(0, 0, R * 1.05, 0, 7); g.fill(); g.restore(); }");
t("t = (1.3 + (pf + 1) * 0.85) * (quente ? 1.5 : 1);", "t = (1.3 + (pf + 1) * 0.85) * (quente ? 1.5 : 1) * (qd ? 0.86 : 1);");
t("0.14 + (pf + 1) * 0.34)", "(qd ? 0.3 : 0.14) + (pf + 1) * 0.34)");
// ações, terminal e valores
t(`l.push({ nome: s.tema === 'noite' ? 'Mudar para o claro' : 'Mudar para a noite', tipo: 'Ação', d: D.lua, fazer: () => { this.setState({ tema: s.tema === 'noite' ? 'claro' : 'noite' }); this.ir('mesa'); } });`, `for (const [k, nome] of CENAS) l.push({ nome: 'Cenário ' + nome, tipo: 'Ação', d: D.lua, fazer: () => { this.setState({ tema: k }); this.ir('mesa'); } });`);
t("const limpa =", "const CENAS = [['quadro', 'Quadro'], ['claro', 'Claro'], ['noite', 'Noite']], PINTURA = '" + url + "';\nconst limpa =");
t("projetos, esfera, nucleo, noite, claro, limpar", "projetos, esfera, nucleo, quadro, claro, noite, limpar"); t("c === 'noite' || c === 'claro'", "c === 'noite' || c === 'claro' || c === 'quadro'");
t("chave('lua', 'Noite', D.lua, th, () => this.setState({ tema: th ? 'claro' : 'noite' }), 'Ligada', 'Desligada')", "chave('vivo', 'Quadro vivo', D.esfera, s.vivo, () => this.setState({ vivo: !s.vivo }), 'Luz e movimento', 'Parado')");
t(", th = s.tema === 'noite';", ", qd = s.tema === 'quadro';");
t("return {\n      raiz: this.raizRef,", `return {
      eQuadro: qd, pintura: this.pinturaRef, quadroSrc: s.img || PINTURA, nx: s.np[0], ny: s.np[1], nbd: qd ? 300 : 500, nbx: qd ? s.np[0] - 150 : 735, nby: qd ? s.np[1] - 150 : 135, temaEsfera: qd ? 'gesso' : 'igual', cantoTela: qd ? '3px' : '10px',
      nucX: qd ? 64 : 830, nucW: qd ? 468 : 540, lkX: qd ? 64 : 0, lkA: qd ? 'left' : 'center', trocarImagem: (e) => this.lerImagem(e.target.files && e.target.files[0]),
      cenarios: CENAS.map(([k, nome]) => ({ nome, sel: s.tema === k ? 'true' : 'false', fundo: s.tema === k ? 'var(--sel)' : 'transparent', usar: () => this.setState({ tema: k }) })),
      olhar: (e) => { if (!qd || !this._raiz) return; const b = this._raiz.getBoundingClientRect(); this.olho = [((e.clientX - b.left) / b.width - 0.5) * -14, ((e.clientY - b.top) / b.height - 0.5) * -9]; },
      nucPega: (e) => { this.nucAndou = 0; if (qd) { this.nucDrag = [e.clientX, e.clientY, s.np[0], s.np[1]]; e.currentTarget.setPointerCapture(e.pointerId); } }, nucSolta: () => { this.nucDrag = null; },
      nucMove: (e) => { const d = this.nucDrag; if (!d) return; const k = this.escala(), x = (e.clientX - d[0]) / k, y = (e.clientY - d[1]) / k; this.nucAndou = Math.max(this.nucAndou, Math.abs(x) + Math.abs(y)); if (this.nucAndou > 6) { const np = [Math.max(160, Math.min(1280, d[2] + x)), Math.max(160, Math.min(560, d[3] + y))]; this.nuc.x = np[0]; this.nuc.y = np[1]; this.setState({ np }); } },
      raiz: this.raizRef,`);
t("irNucleo: () => this.ir('nucleo')", "irNucleo: () => { if (!(this.nucAndou > 6)) this.ir('nucleo'); this.nucAndou = 0; }");
t("cores: CORES.map(", "cores: [...CORES, ...(s.corQuadro ? [['quadro', 'Do quadro', s.corQuadro]] : [])].map(");
salva();

abre('gerar.mjs');
t("['Noite', 'Versão noite', 'mesa', 'noite'], ['Bloqueio', 'Tela de bloqueio', 'bloqueio', 'noite']", "['Bloqueio', 'Tela de bloqueio', 'bloqueio'], ['Claro', 'Cenário claro', 'mesa', 'claro'], ['Noite', 'Cenário noite', 'mesa', 'noite']"); t("${tema || 'claro'}", "${tema || 'quadro'}"); salva();
abre('conferir.cjs');
t("b.renderVals().chaves[3].trocar(); ok('chave Noite muda o tema', b.renderVals().tema === 'noite');", "ok('abre no cenário Quadro', b.renderVals().eQuadro); b.renderVals().cenarios[2].usar(); ok('cenário Noite muda o tema', b.renderVals().tema === 'noite' && !b.renderVals().eQuadro);"); salva();
abre('navegar.mjs');
t("else { s.statusCode = 404;", "else if (u.startsWith('/_blob/')) { s.setHeader('content-type', 'image/jpeg'); s.end(fs.readFileSync(path.join(dir, 'pintura/quadro.jpg'))); } else { s.statusCode = 404;");
t("tela('noite', '?tema=noite'), tela('bloqueio', '?inicio=bloqueio&tema=noite'), fluxo()", "tela('noite', '?tema=noite'), tela('claro', '?tema=claro'), tela('bloqueio', '?inicio=bloqueio'), fluxo(), quadro()");
t("try {\n  const r = await", `async function quadro() {
  const a = await aba(''); ok('pintura carregou', await ate(() => a.js('!!(C._pintura&&C._pintura.naturalWidth>1000)')));
  await a.arrastar(985, 330, -60, 40); ok('arrastar o Núcleo muda o lugar sem abrir', await a.js("C.state.tela==='mesa'&&Math.abs(C.state.np[0]-925)<3&&Math.abs(C.state.np[1]-370)<3")); await a.clicar(925, 370); ok('clicar no Núcleo abre', await a.js("C.state.tela==='nucleo'"));
  await a.js("C.setState({np:[985,330]});C.ir('central')"); await ate(() => a.js("!!document.getElementById('img')")); const { root } = await a.c('DOM.getDocument'), { nodeId } = await a.c('DOM.querySelector', { nodeId: root.nodeId, selector: '#img' });
  await a.c('DOM.setFileInputFiles', { nodeId, files: [path.resolve(dir, 'pintura/zoom.png')] }); ok('imagem própria entra no quadro e dá a cor', await ate(() => a.js("C.state.img.startsWith('data:image')&&/^#[0-9a-f]{6}$/.test(C.state.corQuadro)&&C._raiz.style.getPropertyValue('--acc')===C.state.corQuadro")), await a.js('C.state.corQuadro'));
  await a.parada(); await a.foto('imagem-propria');
}
try {
  const r = await`);
salva(); console.log('ok');
