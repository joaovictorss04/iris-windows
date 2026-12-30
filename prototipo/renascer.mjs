// node renascer.mjs <dir>: a pintura do João vira a base e o tema vai para todas as telas.
import fs from 'node:fs'; import path from 'node:path';
const dir = process.argv[2]; let f, h;
const abre = (n) => { f = path.join(dir, n); h = fs.readFileSync(f, 'utf8'); }, salva = () => fs.writeFileSync(f, h);
const t = (a, b, n = 1) => { const q = h.split(a).length - 1; if (q !== n) throw new Error(`${path.basename(f)}: ${q}x em vez de ${n}x: ${a.slice(0, 90)}`); h = h.split(a).join(b); };
const rx = (re, b) => { const m = h.match(re); if (!m) throw new Error('sem ' + re); h = h.replace(re, () => b); };

abre('project/Main.dc.html');
// letras: Newsreader (serifa) e Hanken Grotesk, livres, no espírito das da Anthropic
t('family=EB+Garamond:wght@400;500&family=Archivo:wdth,wght@62..125,200..700', 'family=Newsreader:opsz,wght@6..72,300..600&family=Hanken+Grotesk:wght@400..600');
t('Archivo,"Segoe UI",sans-serif', '"Hanken Grotesk","Segoe UI",sans-serif');
rx(/^\.so\{--bg:#fff;.*?--acc:#ff4a1c;/m, '.so{--bg:#f3e8cd;--bg2:#c9b184;--ink:#2d1e11;--sub:#654c2f;--vidro:rgba(249,240,218,.78);--linha:rgba(92,62,26,.3);--cheio:#fbf4e2;--toque:rgba(92,62,26,.12);--dock:rgba(250,240,214,.3);--sel:#fffaf0;--acc:#cc6238;');
rx(/^\.so\[data-tema=noite\].*$/m, '.so[data-tema=noite]{--bg:#1c130b;--bg2:#0a0603;--ink:#f6e6c6;--sub:#c9b48c;--vidro:rgba(22,14,7,.78);--linha:rgba(232,190,116,.28);--cheio:#22170d;--toque:rgba(246,214,150,.13);--dock:rgba(14,9,4,.36);--sel:#0f0904}');
rx(/^\.so\[data-tema=quadro\]\{.*$/m, '.so[data-tema=quadro]{--bg:#2e251a;--bg2:#15100a;--ink:#f8edd6;--sub:#dccaa6;--vidro:rgba(40,31,21,.76);--linha:rgba(236,202,138,.32);--cheio:#2d2318;--toque:rgba(246,218,164,.15);--dock:rgba(28,20,12,.36);--sel:#171009}');
rx(/^\.so\[data-tema=quadro\] :is.*$/m, '.so :is(h1,h2:not(.leg),.tit){font-family:Newsreader,Georgia,serif;font-optical-sizing:auto;font-stretch:normal!important;letter-spacing:-.02em!important}');
t('.tela{border:1px solid var(--linha)}[data-tema=gesso] .tela{border:4px solid;', '.moldura{outline:1px solid var(--linha);outline-offset:-8px}.tela{border:4px solid;');
rx(/^\.so\[data-cor=azul\].*$/m, '.so[data-cor=azul]{--acc:#6b93a8}.so[data-cor=verde]{--acc:#6d9272}.so[data-cor=ouro]{--acc:#c99b47}');
// ícones como pequenas gravuras em pergaminho
t('border-radius:16px;background:var(--cheio);display:grid;place-items:center;box-shadow:0 1px 0 rgba(255,255,255,.5) inset,0 6px 14px -6px rgba(0,0,0,.35)', 'border-radius:15px;color:#35210f;background:linear-gradient(160deg,#f4e7c8,#d9c294);border:1px solid #94703a;box-sizing:border-box;display:grid;place-items:center;box-shadow:0 0 0 2px rgba(255,247,224,.35) inset,0 7px 14px -7px rgba(0,0,0,.6)');
t('border-radius:50%;background:#fff;box-shadow:0 1px 5px', 'border-radius:50%;background:#f6e9cc;box-shadow:0 1px 5px');
t('background: #101112; color: #f2f2ee; padding: 18px 20px', 'background: #17100a; color: #f6e6c6; padding: 18px 20px');
t("[['laranja', 'Laranja', '#ff4a1c'], ['azul', 'Azul', '#2f5bff'], ['verde', 'Verde', '#12a150'], ['ouro', 'Ouro', '#d99a00']]", "[['laranja', 'Terracota do manto', '#cc6238'], ['azul', 'Azul do céu', '#6b93a8'], ['verde', 'Verde do manto', '#6d9272'], ['ouro', 'Ocre', '#c99b47']]");
// molduras duplas nos painéis
t('<div class="sobe vidro" style="position: absolute; left: 190px;', '<div class="sobe vidro moldura" style="position: absolute; left: 190px;'); t('<div class="sobe vidro" style="position: absolute; left: 370px;', '<div class="sobe vidro moldura" style="position: absolute; left: 370px;'); t('<div class="sobe vidro" style="position: absolute; right: 28px; top: 26px; width: 396px;', '<div class="sobe vidro moldura" style="position: absolute; right: 28px; top: 26px; width: 396px;');
// pintura, luz e véu
t('object-fit: cover; transform-origin:', 'object-fit: cover; filter: {{ luzQuadro }}; transition: filter 1s; transform-origin:');
rx(/opacity: \{\{ veu \}\}; background: linear-gradient\(90deg.*?24%\)"/, 'background: {{ veu }}"');
t('veu: s.img ? 1 : 0,', "veu: s.img ? 'linear-gradient(90deg, rgba(18,11,5,.8) 0%, rgba(18,11,5,.66) 34%, rgba(18,11,5,0) 56%), linear-gradient(0deg, rgba(18,11,5,.78) 0%, rgba(18,11,5,.5) 24%, rgba(18,11,5,0) 40%)' : 'radial-gradient(ellipse 34% 40% at 33% 17%, rgba(22,17,12,.62) 0%, rgba(22,17,12,.4) 55%, rgba(22,17,12,0) 100%), linear-gradient(0deg, rgba(20,13,7,.82) 0%, rgba(20,13,7,.62) 20%, rgba(20,13,7,0) 38%)', luzQuadro: s.tema === 'noite' ? 'brightness(.42) saturate(.85) sepia(.25)' : 'none',");
rx(/PINTURA = '[^']*'/, "PINTURA = '@@PINTURA@@'");
t("qd = s.tema === 'quadro'", "qd = s.tema !== 'claro'", 2); t("np: [985, 330]", "np: [617, 383]");
t("this.state.tema === 'quadro' ? { x: 985, y: 330, R: 125, a: 1 }", "this.state.tema !== 'claro' ? { x: 617, y: 383, R: 90, a: 1 }"); t("this.halo = [0, 0];", "this.halo = [0, 0]; this.cam = [0, 0, 1.025];");
t("temaEsfera: qd ? 'gesso' : 'igual', cantoTela: qd ? '3px' : '10px'", "temaEsfera: s.tema === 'quadro' ? 'gesso' : 'igual', cantoTela: '3px'");
// mesa: hora no céu aberto; projetos numa faixa, como legenda do quadro
t('left: 64px; top: 54px; display: flex', 'left: {{ relX }}px; top: 54px; display: flex');
const a0 = h.indexOf('    <div style="position: absolute; opacity: {{ textoOp }}; visibility: {{ textoVis }}; left: 52px;'), a1 = h.indexOf('    <button onClick="{{ irNucleo }}"'); if (a0 < 0 || a1 < a0) throw new Error('lista de projetos ' + a0 + ' ' + a1);
const lista = h.slice(a0, a1);
h = h.slice(0, a0) + '    <sc-if value="{{ eLista }}" hint-placeholder-val="{{ false }}">\n' + lista + `    </sc-if>
    <sc-if value="{{ eQuadro }}" hint-placeholder-val="{{ true }}"><div style="position: absolute; opacity: {{ textoOp }}; visibility: {{ textoVis }}; left: 664px; top: 606px; width: 744px">
      <h2 class="leg" style="margin: 0 0 6px; font-size: 15px; font-weight: 500; color: var(--sub)">Continuar de onde parei</h2>
      <div style="display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); gap: 18px"><sc-for list="{{ projetos }}" as="p" hint-placeholder-count="3"><button class="it" onClick="{{ p.abrir }}" style="display: flex; align-items: baseline; justify-content: space-between; gap: 10px; padding: 9px 6px 10px; border-top: 1px solid var(--linha)"><span class="tit" style="font-size: 25px; line-height: 1.2; font-weight: 450; white-space: nowrap">{{ p.nome }}</span><span style="color: var(--sub); white-space: nowrap">{{ p.qtd }}</span></button></sc-for></div>
    </div></sc-if>
` + h.slice(a1);
t("eQuadro: qd,", "eQuadro: qd, eLista: !qd, relX: qd ? 300 : 64,"); t("lkX: qd ? 64 : 0", "lkX: qd ? 300 : 0");
t("nbd: qd ? 300 : 500, nbx: qd ? s.np[0] - 150 : 735, nby: qd ? s.np[1] - 150 : 135", "nbd: qd ? 200 : 500, nbx: qd ? s.np[0] - 100 : 735, nby: qd ? s.np[1] - 100 : 135");
// Núcleo: a câmera entra no quadro até a carta
t('left: {{ nucX }}px; top: 84px; width: {{ nucW }}px;', 'left: {{ nucX }}px; top: {{ nucY }}px; width: {{ nucW }}px; padding: {{ nucP }}px; border-radius: 30px; background: {{ nucF }}; backdrop-filter: {{ nucB }}; outline: 1px solid {{ nucL }}; outline-offset: -8px;');
t("nucX: qd ? 64 : 830, nucW: qd ? 468 : 540,", "nucX: qd ? 32 : 830, nucY: qd ? 28 : 84, nucW: qd ? 452 : 540, nucP: qd ? 28 : 0, nucF: qd ? 'var(--vidro)' : 'transparent', nucB: qd ? 'blur(22px)' : 'none', nucL: qd ? 'var(--linha)' : 'transparent',");
t('<button class="it vidro" onClick="{{ voltar }}" style="position: absolute; left: 28px; top: 26px;', '<button class="it vidro" onClick="{{ voltar }}" style="position: absolute; right: 28px; top: 26px;');
t("const al = qd ? (s.tela === 'esfera' ? [s.np[0], s.np[1], 40, 0] : [s.np[0], s.np[1], s.tela === 'nucleo' ? 150 : 125,", `const perto = qd && s.tela === 'nucleo', lim = (v, a, b) => Math.max(a, Math.min(b, v)), cx = perto ? lim(960 - s.np[0], -0.6 * (1440 - s.np[0]), 0.6 * s.np[0]) : 0, cy = perto ? lim(400 - s.np[1], -0.6 * (810 - s.np[1]), 0.6 * s.np[1]) : 0;
    const al = qd ? (s.tela === 'esfera' ? [s.np[0], s.np[1], 40, 0] : [s.np[0] + cx, s.np[1] + cy, perto ? 140 : 90,`);
t("k = 1 - Math.exp(-dt * 6);", "k = 1 - Math.exp(-dt * (perto ? 4 : 6)); this.cam[0] += (cx - this.cam[0]) * k; this.cam[1] += (cy - this.cam[1]) * k; this.cam[2] += ((perto ? 1.6 : 1.025) - this.cam[2]) * k;");
t("translate(${this.par[0].toFixed(2)}px, ${this.par[1].toFixed(2)}px) scale(1.025)", "translate(${(this.par[0] + this.cam[0]).toFixed(2)}px, ${(this.par[1] + this.cam[1]).toFixed(2)}px) scale(${this.cam[2].toFixed(4)})");
// luz da carta e figuras que acendem: raios no manto laranja (Claude), laços no manto verde (ChatGPT)
t("'rgba(255,196,120,.62)'", "'rgba(255,222,160,.55)'"); t("'rgba(255,150,70,.24)'", "'rgba(240,176,96,.2)'");
t("(s.vivo ? 0.35 + md * 0.75 : 0.6)", "(s.vivo ? 0.3 + md * 0.7 : 0.55) * (noite && s.tema === 'noite' ? 1.5 : 1)");
const b0 = h.indexOf("    const ativo = s.gModo"), b1 = h.indexOf("    let maior = 0;"); if (b0 < 0 || b1 < b0) throw new Error('auréola');
h = h.slice(0, b0) + `    const ativo = s.gModo !== 'repouso' || (s.gAtv && !s.gAtv.som), z = this.cam[2]; [[990, 281, 'claude', 250], [372, 560, 'gpt', 170]].forEach(([x, y, q, r], i) => {
      this.halo[i] += ((qd && !s.img && ativo && s.gQuem === q ? 1 : 0) - this.halo[i]) * k * 0.6; const v = this.halo[i] * (0.82 + 0.18 * Math.sin(this.t * 2.6)); if (v < 0.01 || s.tela === 'esfera') return;
      x = s.np[0] + this.cam[0] + (x - s.np[0]) * z; y = s.np[1] + this.cam[1] + (y - s.np[1]) * z; r *= z; const l = g.createRadialGradient(x, y, 0, x, y, r); l.addColorStop(0, 'rgba(255,206,128,.5)'); l.addColorStop(0.4, 'rgba(255,176,92,.2)'); l.addColorStop(1, 'rgba(255,150,60,0)');
      g.globalCompositeOperation = 'lighter'; g.globalAlpha = v; g.fillStyle = l; g.fillRect(x - r, y - r, r * 2, r * 2); g.fillStyle = 'rgb(255,232,180)';
      if (q === 'claude') for (let j = 0; j < 12; j++) { const an = j * 0.5236 + 0.14 * Math.sin(j * 5); for (let m = 0; m < 22; m++) { const p = (m / 22 + this.t * 0.1) % 1, rr = r * (0.1 + p * (0.62 + 0.2 * Math.sin(j * 3))); g.globalAlpha = v * Math.sin(p * 3.1416) * 0.9; g.fillRect(x + Math.cos(an) * rr - 1.2, y + Math.sin(an) * rr * 0.72 - 1.2, 2.4, 2.4); } }
      else for (let j = 0; j < 6; j++) for (let m = 0; m < 46; m++) { const an = m / 46 * 6.2832 + this.t * 0.25, ex = Math.cos(an) * r * 0.36 + r * 0.3, ey = Math.sin(an) * r * 0.2, gi = j * 1.0472; g.globalAlpha = v * (0.35 + 0.45 * Math.abs(Math.sin(an))); g.fillRect(x + Math.cos(gi) * ex - Math.sin(gi) * ey - 1.1, y + (Math.sin(gi) * ex + Math.cos(gi) * ey) * 0.8 - 1.1, 2.2, 2.2); }
      g.globalCompositeOperation = 'source-over'; g.globalAlpha = 1; });
` + h.slice(b1);
// no quadro dele, a carta é o centro; a esfera só volta se a imagem for outra
t("    const rn = R * (0.17", "    if (!qd || s.img) { const rn = R * (0.17"); t("g.arc(n.x, n.y, rn, 0, 7); g.fill();", "g.arc(n.x, n.y, rn, 0, 7); g.fill(); }");
t("const ink = qd ? '255,236,196' : noite ? '242,242,238' : '16,17,18'", "const ink = qd ? '255,238,202' : '62,38,16'");
t("for (let q = 0; q < 150; q++) {\n        const h = q / 150", "const np = qd ? 108 : 150; for (let q = 0; q < np; q++) {\n        const h = q / np");
// pergaminho: linhas de construção a sépia, como um estudo de caderno
t("    let maior = 0;", `    if (!qd) { g.strokeStyle = 'rgb(98,62,26)'; g.lineWidth = 1; g.globalAlpha = n.a * 0.34; const traco = (fn) => { g.beginPath(); fn(); g.stroke(); }; for (const q of [0.5, 0.84, 1.18]) traco(() => g.arc(n.x, n.y, R * q, 0, 7)); traco(() => g.rect(n.x - R * 1.18, n.y - R * 1.18, R * 2.36, R * 2.36));
      for (const an of [0, 0.7854, 1.5708, 2.3562]) traco(() => { g.moveTo(n.x - Math.cos(an) * R * 1.4, n.y - Math.sin(an) * R * 1.4); g.lineTo(n.x + Math.cos(an) * R * 1.4, n.y + Math.sin(an) * R * 1.4); }); for (let j = 0; j < 72; j++) { const an = j * 0.08727, q = j % 6 ? 1.21 : 1.25; traco(() => { g.moveTo(n.x + Math.cos(an) * R * 1.18, n.y + Math.sin(an) * R * 1.18); g.lineTo(n.x + Math.cos(an) * R * q, n.y + Math.sin(an) * R * q); }); } g.globalAlpha = 1; }
    let maior = 0;`);
// nomes dos cenários
t("[['quadro', 'Quadro'], ['claro', 'Claro'], ['noite', 'Noite']]", "[['quadro', 'Quadro'], ['claro', 'Pergaminho'], ['noite', 'Vela']]");
t("nome: 'Cenário ' + nome, tipo: 'Ação'", "nome: { quadro: 'Cenário Quadro', claro: 'Pergaminho, para o dia claro', noite: 'Luz de vela, para a noite' }[k], tipo: 'Cenário'");
t("cena = CENAS.find(([k]) => c.includes(k))", "cena = CENAS.find(([k, n]) => c.includes(k) || c.includes(limpa(n)))");
t("quadro, claro, noite, limpar", "quadro, pergaminho, vela, limpar");
t("if (c === 'noite' || c === 'claro' || c === 'quadro') { this.setState({ tema: c });", "const cn = CENAS.find(([k, n]) => c === k || c === limpa(n)); if (cn) { this.setState({ tema: cn[0] });");
t('<div style="flex: 1; display: grid; grid-template-columns: repeat(3, minmax(0, 1fr)); padding: 4px; border-radius: 22px; background: var(--toque)"><sc-for list="{{ cenarios }}"', '<div style="flex: 1; display: grid; grid-template-columns: auto auto auto; font-size: 14px; padding: 4px; border-radius: 22px; background: var(--toque)"><sc-for list="{{ cenarios }}"');
t('Cada anel é uma das 12 threads do seu Ryzen 5 5600. Quanto mais trabalho, mais ele se abre. Os valores aqui são de exemplo.', 'Cada anel é uma das 12 threads do seu Ryzen 5 5600 e se abre conforme o trabalho. Valores de exemplo.');
salva();

abre('gerar.mjs'); t("'Cenário claro'", "'Cenário Pergaminho'"); t("'Cenário noite'", "'Cenário Vela'"); salva();
abre('conferir.cjs'); t("b.renderVals().tema === 'noite' && !b.renderVals().eQuadro", "b.renderVals().tema === 'noite' && b.renderVals().eQuadro"); t("['cenário claro',", "['cenário pergaminho',"); salva();
abre('navegar.mjs'); t("'image/jpeg'", "'image/webp'"); t("pintura/quadro.jpg", "pintura/criacao.webp"); t("['Quadro','Claro']", "['Quadro','Pergaminho']");
t("await a.arrastar(985, 330, -60, 40);", "await a.arrastar(617, 383, -60, 40);"); t("Math.abs(C.state.np[0]-925)<3&&Math.abs(C.state.np[1]-370)<3", "Math.abs(C.state.np[0]-557)<3&&Math.abs(C.state.np[1]-423)<3"); t("await a.clicar(925, 370);", "await a.clicar(557, 423);"); t("np:[985,330]", "np:[617,383]");
t("JSON.stringify([C.nuc.x|0,C.nuc.R|0])", "JSON.stringify([C.nuc.x|0,C.nuc.R|0,C.cam[2].toFixed(3)])"); salva();
console.log('ok');
