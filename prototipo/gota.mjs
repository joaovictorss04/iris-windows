// node gota.mjs <dir>: acrescenta a Gota (assistente no alto da tela) ao protótipo.
import fs from 'node:fs'; import path from 'node:path';
const dir = process.argv[2]; let f, h;
const abre = (n) => { f = path.join(dir, n); h = fs.readFileSync(f, 'utf8'); }, salva = () => fs.writeFileSync(f, h);
const t = (a, b, n = 1) => { const q = h.split(a).length - 1; if (q !== n) throw new Error(`${path.basename(f)}: ${q}x em vez de ${n}x: ${a.slice(0, 80)}`); h = h.split(a).join(b); };

abre('project/Main.dc.html');
t('@media (prefers-reduced-motion:reduce){', `.so [data-tema=tinta]{--bg:#0b0907;--ink:#f8edd6;--sub:#bcae93;--linha:rgba(248,237,214,.17);--toque:rgba(248,237,214,.13);--sel:#f8edd6;color:var(--ink)}
.gt{transition:left .5s cubic-bezier(.3,1.3,.45,1),width .5s cubic-bezier(.3,1.3,.45,1),height .45s cubic-bezier(.3,1.2,.45,1),border-radius .45s}
.surge{animation:surge .3s .12s both}@keyframes surge{from{opacity:0;transform:scale(.96)}}
.gira[data-on="1"] ellipse{animation:gira 2.4s linear infinite;transform-origin:12px 12px}@keyframes gira{to{rotate:360deg}}
.som i{display:block;width:3px;height:100%;border-radius:2px;background:var(--acc);animation:som .9s ease-in-out infinite alternate}.som i:nth-child(2n){animation-delay:-.5s;animation-duration:.7s}.som i:nth-child(3n){animation-delay:-.2s;animation-duration:1.1s}@keyframes som{from{transform:scaleY(.2)}}
@media (prefers-reduced-motion:reduce){.gt{transition:none}.surge,.gira ellipse,.som i{animation:none!important}`);
const nucleo = (n) => `<svg class="gira" data-on="{{ gAtiva }}" width="${n}" height="${n}" viewBox="0 0 24 24" style="stroke-width: 1; flex: none; overflow: visible" aria-hidden="true"><ellipse cx="12" cy="12" rx="10.500" ry="4" transform="rotate(20 12 12)"></ellipse><ellipse cx="12" cy="12" rx="10.500" ry="4" transform="rotate(80 12 12)"></ellipse><ellipse cx="12" cy="12" rx="10.500" ry="4" transform="rotate(140 12 12)"></ellipse><circle class="a" cx="12" cy="12" r="3.600"></circle></svg>`;
const som = '<span class="som" style="display: flex; gap: 3px; height: 16px; align-items: center"><i></i><i></i><i></i><i></i></span>';
t('</div>\n</x-dc>', `
  <svg width="0" height="0" aria-hidden="true" style="position: absolute"><defs><filter id="tinta" x="-5%" y="-5%" width="110%" height="110%"><feGaussianBlur in="SourceGraphic" stdDeviation="6" result="b"></feGaussianBlur><feColorMatrix in="b" type="matrix" values="1 0 0 0 0 0 1 0 0 0 0 0 1 0 0 0 0 0 20 -9"></feColorMatrix></filter></defs></svg>
  <sc-if value="{{ gAberta }}" hint-placeholder-val="{{ false }}"><div onClick="{{ gFechar }}" aria-hidden="true" style="position: absolute; inset: 0; z-index: 940"></div></sc-if>
  <div aria-hidden="true" style="position: absolute; left: 400px; top: 0; width: 640px; height: 430px; z-index: 950; pointer-events: none; filter: url(#tinta)">
    <div class="gt" style="position: absolute; left: {{ gx }}px; top: 12px; width: {{ gw }}px; height: {{ gh }}px; border-radius: {{ gr }}px; background: #0b0907"></div>
    <div class="gt" style="position: absolute; left: {{ gdx }}px; top: 12px; width: 38px; height: 38px; border-radius: 19px; background: #0b0907"></div>
  </div>
  <sc-if value="{{ gLado }}" hint-placeholder-val="{{ false }}">
    <button class="surge" data-tema="tinta" onClick="{{ gAbrirApp }}" aria-label="{{ gLadoNome }}" style="position: absolute; left: {{ gdxTela }}px; top: 12px; width: 38px; height: 38px; z-index: 961; border-radius: 19px; color: #f8edd6; display: grid; place-items: center; background: conic-gradient(var(--acc) {{ gPct }}%, rgba(248,237,214,.16) 0)"><span style="width: 32px; height: 32px; border-radius: 16px; background: #0b0907; display: grid; place-items: center"><svg width="18" height="18" viewBox="0 0 24 24" aria-hidden="true"><path d="{{ gIcone }}"></path></svg></span></button>
  </sc-if>
  <div class="gt" data-tema="tinta" role="region" aria-label="Gota, o assistente" aria-live="polite" style="position: absolute; left: {{ gxTela }}px; top: 12px; width: {{ gw }}px; height: {{ gh }}px; border-radius: {{ gr }}px; z-index: 960; overflow: hidden">
    <sc-if value="{{ gRepouso }}" hint-placeholder-val="{{ true }}">
      <button onClick="{{ gAbrir }}" aria-label="Chamar a Gota" style="width: 100%; height: 100%; display: flex; align-items: center; justify-content: space-between; padding: 0 12px; font-size: 14px">${nucleo(22)}<span style="white-space: nowrap">{{ gCurto }}</span><sc-if value="{{ gMusica }}" hint-placeholder-val="{{ false }}">${som}</sc-if></button>
    </sc-if>
    <sc-if value="{{ gAviso }}" hint-placeholder-val="{{ false }}">
      <button class="surge" onClick="{{ gAbrir }}" style="width: 100%; height: 100%; display: flex; align-items: center; gap: 14px; padding: 0 22px; font-size: 16px; line-height: 1.3">${nucleo(30)}<span>{{ gFala }}</span></button>
    </sc-if>
    <sc-if value="{{ gOuvindo }}" hint-placeholder-val="{{ false }}">
      <div class="surge" style="height: 100%; display: flex; align-items: center; gap: 16px; padding: 0 22px; font-size: 16px"><span class="som" style="display: flex; gap: 4px; height: 30px; align-items: center"><i></i><i></i><i></i><i></i><i></i><i></i><i></i></span><span style="flex: 1">{{ gFala }}</span><button class="it" onClick="{{ gFechar }}" style="height: 36px; padding: 0 14px; border-radius: 18px; color: var(--sub)">Parar</button></div>
    </sc-if>
    <sc-if value="{{ gPedido }}" hint-placeholder-val="{{ false }}">
      <div class="surge" style="padding: 18px 20px; display: flex; flex-direction: column; gap: 14px">
        <div style="display: flex; gap: 14px; align-items: center">${nucleo(34)}<div><div style="font-size: 14px; color: var(--sub)">{{ gQuemNome }} no estok-api</div><div style="font-size: 18px; line-height: 1.3">Dois testes falharam. Posso corrigir?</div></div></div>
        <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 10px"><button onClick="{{ gNegar }}" style="height: 44px; border-radius: 22px; text-align: center; background: var(--toque)">Agora não</button><button onClick="{{ gPermitir }}" style="height: 44px; border-radius: 22px; text-align: center; background: var(--ink); color: var(--bg); font-weight: 500">Pode corrigir</button></div>
      </div>
    </sc-if>
    <sc-if value="{{ gAberta }}" hint-placeholder-val="{{ false }}">
      <div class="surge" style="padding: 20px 22px; display: flex; flex-direction: column; gap: 16px; width: 560px; box-sizing: border-box">
        <div style="display: flex; align-items: center; gap: 12px">${nucleo(34)}<h2 style="margin: 0; flex: 1; font-size: 28px; line-height: 1; font-weight: 500">Gota</h2>
          <div role="group" aria-label="Quem responde" style="display: flex; padding: 3px; border-radius: 22px; background: var(--toque)"><sc-for list="{{ gQuens }}" as="g" hint-placeholder-count="2"><button aria-pressed="{{ g.sel }}" onClick="{{ g.usar }}" style="height: 38px; padding: 0 14px; border-radius: 19px; display: flex; align-items: center; gap: 8px; background: {{ g.fundo }}; color: {{ g.cor }}"><svg width="18" height="18" viewBox="0 0 24 24" aria-hidden="true"><path d="{{ g.d }}"></path></svg>{{ g.nome }}</button></sc-for></div></div>
        <div style="display: flex; gap: 10px"><input ref="{{ gCampo }}" aria-label="Pedir algo à Gota" value="{{ gTxt }}" onChange="{{ gDigitar }}" onKeyDown="{{ gTecla }}" placeholder="Peça alguma coisa" style="flex: 1; min-width: 0; height: 52px; box-sizing: border-box; padding: 0 20px; border-radius: 26px; border: 1px solid var(--linha); background: var(--toque); font-size: 18px"><button onClick="{{ gOuvir }}" aria-label="Falar com a Gota" style="width: 52px; height: 52px; border-radius: 26px; background: var(--acc); color: #0b0907; display: grid; place-items: center"><svg width="24" height="24" viewBox="0 0 24 24" aria-hidden="true"><path d="M12 3.500a3 3 0 0 1 3 3V12a3 3 0 0 1-6 0V6.500a3 3 0 0 1 3-3M6 11.500a6 6 0 0 0 12 0M12 17.500V21"></path></svg></button></div>
        <div style="display: flex; gap: 8px"><sc-for list="{{ gIdeias }}" as="g" hint-placeholder-count="4"><button class="it" onClick="{{ g.pedir }}" style="height: 44px; padding: 0 15px; border-radius: 22px; border: 1px solid var(--linha); white-space: nowrap">{{ g.nome }}</button></sc-for></div>
        <div style="border-top: 1px solid var(--linha); padding-top: 14px; display: flex; align-items: center; gap: 12px; min-height: 30px"><span style="flex: 1">{{ gAgora }}</span><span style="color: var(--sub); font-size: 14px">Respostas de demonstração</span></div>
      </div>
    </sc-if>
  </div>
</div>
</x-dc>`);
t('"central"],"default":"mesa"', '"central","gota","pedido"],"default":"mesa"');
// janela maximizada deixa a Gota livre
t('y: mx ? 20 : w.y', 'y: mx ? 62 : w.y'); t('h: mx ? 684 : w.h', 'h: mx ? 642 : w.h');
t("this.state = { tela: ini,", "const gi = { gota: 'aberta', pedido: 'pedido' }[ini]; this.tm = {};\n    this.state = { tela: gi ? 'mesa' : ini, gModo: gi || 'repouso', gAtv: gi === 'pedido' ? { app: 'terminal', nome: 'Testes', pct: 48 } : null, gQuem: 'claude', gTxt: '', gFala: '', ");
t("'barras', 'pintura']", "'barras', 'pintura', 'gCampo']"); t("this.par = [0, 0];", "this.par = [0, 0]; this.halo = [0, 0];");
t("let ant = performance.now();", "if (this.state.tela === 'mesa' && this.state.gModo === 'repouso' && !this.props.economico && !this.props.semdemo) this.depois('demo', 6000, () => { if (this.state.gModo === 'repouso' && !this.state.gAtv) this.gTarefa(); });\n    let ant = performance.now();");
t("clearInterval(this.rel); }", "clearInterval(this.rel); Object.values(this.tm).forEach(clearTimeout); }");
t("componentDidUpdate(_, a) { this.faltam = 90;", "componentDidUpdate(_, a) { this.faltam = 90; if (a && a.gModo !== this.state.gModo && this.state.gModo === 'aberta' && this._gCampo) this._gCampo.focus({ preventScroll: true });");
t("if (!calmo) this.t += dt;", "if (!calmo) this.t += dt * (s.gModo === 'pensando' || (s.gAtv && !s.gAtv.som) ? 2.4 : 1);");
// a auréola de quem responde acende na pintura
t("    let maior = 0;", `    const ativo = s.gModo !== 'repouso' || (s.gAtv && !s.gAtv.som); [[687, 224, 'claude'], [1287, 236, 'gpt']].forEach(([x, y, q], i) => {
      this.halo[i] += ((qd && !s.img && ativo && s.gQuem === q ? 1 : 0) - this.halo[i]) * k * 0.6; const v = this.halo[i] * (0.82 + 0.18 * Math.sin(this.t * 2.6)); if (v < 0.01) return;
      x = s.np[0] + (x - s.np[0]) * 1.025; y = s.np[1] + (y - s.np[1]) * 1.025; const l = g.createRadialGradient(x, y, 46, x, y, 190); l.addColorStop(0, 'rgba(255,190,90,0)'); l.addColorStop(0.3, 'rgba(255,200,104,.62)'); l.addColorStop(0.42, 'rgba(255,178,84,.3)'); l.addColorStop(1, 'rgba(255,150,60,0)');
      g.globalCompositeOperation = 'lighter'; g.globalAlpha = v; g.fillStyle = l; g.fillRect(x - 190, y - 190, 380, 380);
      g.fillStyle = 'rgb(255,226,160)'; for (let j = 0; j < 48; j++) { const an = j / 48 * 6.2832 + this.t * 0.16, rr = 112 + 9 * Math.sin(j * 2.4 + this.t * 3); g.globalAlpha = v * (0.35 + 0.5 * Math.abs(Math.sin(j * 1.7 + this.t))); g.fillRect(x + Math.cos(an) * rr - 1, y + Math.sin(an) * rr - 1, 2.2, 2.2); }
      g.globalCompositeOperation = 'source-over'; g.globalAlpha = 1; });
    let maior = 0;`);
t("  lerImagem(arq) {", `  depois(k, ms, fn) { clearTimeout(this.tm[k]); this.tm[k] = setTimeout(fn, ms); }
  gAvisar(fala) { this.setState({ gModo: 'aviso', gFala: fala }); this.depois('aviso', 4200, () => { if (this.state.gModo === 'aviso') this.setState({ gModo: 'repouso' }); }); }
  gTarefa() { this.setState({ gModo: 'repouso', gAtv: { app: 'terminal', nome: 'Testes', pct: 4 }, gResp: false }); this.gPasso(); }
  gPasso() { this.depois('passo', 260, () => { const a = this.state.gAtv; if (!a || a.som) return; const pct = Math.min(100, a.pct + 3); this.setState({ gAtv: { ...a, pct } }); if (pct >= 48 && !this.state.gResp) return this.setState({ gModo: 'pedido' }); if (pct >= 100) { this.setState({ gAtv: null }); return this.gAvisar('Corrigi dois testes. O estok-api está passando.'); } this.gPasso(); }); }
  pedir(txt) {
    const c = limpa(txt.trim()); if (!c) return; const s = this.state, tem = (...l) => l.some((x) => c.includes(x)); let fala, faz = () => {};
    const esp = ESP.slice(1, 4).find(([k]) => c.includes(k)), app = Object.entries(NOMES).find(([k, n]) => c.includes(limpa(n)) || (k.length > 3 && c.includes(k))), cena = CENAS.find(([k]) => c.includes(k));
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
  lerImagem(arq) {`);
t("if (e.key === 'Escape') { e.preventDefault(); this.ir('mesa'); }", "if (e.key === 'Escape') { e.preventDefault(); if (s.gModo === 'aberta' || s.gModo === 'ouvindo') this.setState({ gModo: 'repouso' }); else this.ir('mesa'); }");
t("else if (e.key === 'e' || e.key === 'E')", "else if (e.key === 'g' || e.key === 'G') { e.preventDefault(); this.setState({ gModo: s.gModo === 'aberta' ? 'repouso' : 'aberta' }); } else if (e.key === 'e' || e.key === 'E')");
t("l.push({ nome: 'Ver todas as janelas'", "l.push({ nome: 'Chamar a Gota', tipo: 'Assistente', d: D.claude, fazer: () => { this.ir('mesa'); this.setState({ gModo: 'aberta' }); } }, { nome: 'Ver todas as janelas'");
t("    return {\n      eQuadro: qd,", `    const gm = s.gModo, atv = s.gAtv, lado = !!atv && (gm === 'repouso' || gm === 'pensando'), [gw, gh] = { aberta: [560, 278], pedido: [440, 142], ouvindo: [400, 66], aviso: [430, 66], pensando: [168, 38], repouso: atv ? [atv.som ? 178 : 150, 38] : [118, 38] }[gm], gx = 320 - gw / 2, gdx = lado ? 320 + gw / 2 + 9 : 320 + gw / 2 - 44;
    return {
      gw, gh, gx, gdx, gr: Math.min(gh / 2, 34), gxTela: gx + 400, gdxTela: gdx + 400, gLado: lado, gPct: atv ? atv.pct : 0, gIcone: atv ? D[atv.app] : D.terminal, gLadoNome: atv ? 'Abrir ' + NOMES[atv.app] : 'Abrir', gAbrirApp: () => { if (atv) this.abrirApp(atv.app); },
      gAtiva: gm !== 'repouso' || (atv && !atv.som) ? '1' : '0', gRepouso: gm === 'repouso' || gm === 'pensando', gAviso: gm === 'aviso', gOuvindo: gm === 'ouvindo', gPedido: gm === 'pedido', gAberta: gm === 'aberta', gMusica: !!(atv && atv.som && gm === 'repouso'), gCurto: gm === 'pensando' ? 'Pensando' : atv ? (atv.som ? atv.nome : atv.nome + ' ' + atv.pct + '%') : 'Gota', gFala: s.gFala,
      gQuemNome: s.gQuem === 'gpt' ? 'ChatGPT' : 'Claude', gQuens: [['claude', 'Claude', D.claude], ['gpt', 'ChatGPT', 'M4 12a8 3.400 0 1 0 16 0a8 3.400 0 1 0-16 0M8 5.070a8 3.400 60 1 0 8 13.860a8 3.400 60 1 0-8-13.860M16 5.070a8 3.400 120 1 0-8 13.860a8 3.400 120 1 0 8-13.860']].map(([k, nome, d]) => ({ nome, d, sel: s.gQuem === k ? 'true' : 'false', fundo: s.gQuem === k ? 'var(--ink)' : 'transparent', cor: s.gQuem === k ? 'var(--bg)' : 'var(--ink)', usar: () => this.setState({ gQuem: k }) })),
      gCampo: this.gCampoRef, gTxt: s.gTxt, gDigitar: (e) => this.setState({ gTxt: e.target.value }), gTecla: (e) => { if (e.key === 'Enter') { e.preventDefault(); this.pedir(s.gTxt); } }, gAbrir: () => this.setState({ gModo: 'aberta' }), gFechar: () => this.setState({ gModo: 'repouso' }), gOuvir: () => this.gOuvir(),
      gPermitir: () => { this.setState({ gModo: 'repouso', gResp: true }); this.gPasso(); }, gNegar: () => { this.setState({ gAtv: null, gResp: true }); this.gAvisar('Certo, deixei como estava.'); },
      gIdeias: [['Abre o Estok'], ['Modo jogar'], ['Roda os testes'], ['Toca música']].map(([nome]) => ({ nome, pedir: () => this.pedir(nome) })), gAgora: atv ? (atv.som ? 'Tocando música' : 'Rodando os testes do estok-api, ' + atv.pct + '%') : 'Nada rodando agora',
      eQuadro: qd,`);
salva();

abre('gerar.mjs'); t("['Esfera', 'Esfera de janelas', 'esfera'],", "['Gota', 'Gota, o assistente', 'gota'], ['Pedido', 'Gota pedindo permissão', 'pedido'], ['Esfera', 'Esfera de janelas', 'esfera'],"); salva();
abre('conferir.cjs'); t("console.log(falhas ?", `const g = novo(); g.depois = (k, ms, fn) => { (g.fila = g.fila || []).push(fn); }; const roda = (n = 80) => { while (n-- && g.fila && g.fila.length) g.fila.shift()(); };
for (const [p, v] of [['abre o Parsec', () => g.state.tela === 'esfera' && g.state.esp === 'parsec'], ['modo jogar', () => g.state.modo === 'jogar' && g.state.tela === 'mesa'], ['me mostra a memória', () => g.state.tela === 'nucleo'], ['cenário claro', () => g.state.tema === 'claro'], ['abre o blender', () => g.state.wins.some((w) => w.app === 'blender' && w.vis)], ['toca uma música', () => g.state.gAtv && g.state.gAtv.som], ['xyz', () => g.state.gFala.startsWith('Ainda não')]]) { g.pedir(p); g.fila.shift()(); ok('Gota entende “' + p + '”', v()); roda(); }
g.pedir('roda os testes'); roda(); ok('tarefa para e pede permissão', g.state.gModo === 'pedido' && g.state.gAtv.pct >= 48); g.renderVals().gPermitir(); roda(60); ok('permitir termina a tarefa', !g.state.gAtv && g.state.gFala.includes('passando'));
g.gTarefa(); roda(); g.renderVals().gNegar(); ok('negar cancela a tarefa', !g.state.gAtv && g.state.gFala.includes('deixei'));
console.log(falhas ?`); salva();
abre('navegar.mjs');
t("{ url: base + q }", "{ url: base + (q ? q + '&' : '?') + 'semdemo=1' }"); t("filter(a=>a.playState==='running')", "filter(a=>a.playState==='running'&&a.effect.getTiming().iterations!==Infinity)");
t("fluxo(), quadro()", "fluxo(), quadro(), tela('gota', '?inicio=gota'), tela('pedido', '?inicio=pedido'), gota()");
t("try {\n  const r = await", `async function gota() {
  const a = await aba(''), bt = (t) => \`[...document.querySelectorAll('button')].find(b=>b.textContent.trim()===\${JSON.stringify(t)}||b.getAttribute('aria-label')===\${JSON.stringify(t)})\`, est = (e) => ate(() => a.js(e));
  await a.parada(); await a.foto('gota-repouso'); await a.clicarEm(bt('Chamar a Gota')); ok('clicar abre a Gota com o campo pronto', await est("C.state.gModo==='aberta'&&document.activeElement===C._gCampo")); await a.parada();
  await a.clicarEm(bt('ChatGPT')); ok('troca para o ChatGPT e acende a auréola dele', await est("C.state.gQuem==='gpt'&&C.halo[1]>.8&&C.halo[0]<.2")); await a.foto('gota-gpt'); await a.clicarEm(\`document.querySelector('[aria-label="Pedir algo à Gota"]')\`); await a.c('Input.insertText', { text: 'roda os testes' }); await a.tecla('Enter', 'Enter', 0, '\\r');
  ok('gota ao lado aparece com a tarefa', await est("C.state.gAtv&&C.state.gAtv.pct>20&&!!document.querySelector('[aria-label=\\"Abrir Terminal\\"]')")); await a.foto('gota-tarefa'); ok('pede permissão sozinha', await est("C.state.gModo==='pedido'")); await a.parada(); await a.clicarEm(bt('Pode corrigir')); ok('segue e avisa no fim', await ate(() => a.js("C.state.gModo==='aviso'&&!C.state.gAtv"), 15000)); await a.parada(); await a.foto('gota-aviso');
  await a.clicarEm("document.querySelector('[role=region] button')"); await est("C.state.gModo==='aberta'"); await a.parada(); await a.clicarEm(bt('Falar com a Gota')); await a.parada(); await a.foto('gota-ouvindo'); ok('voz de demonstração abre o Estok', await ate(() => a.js("C.state.tela==='esfera'&&C.state.esp==='estok'")));
  await a.tecla('g', 'KeyG', 0, 'g'); await a.parada(); await a.clicar(200, 600); ok('clicar fora fecha', await est("C.state.gModo==='repouso'")); await a.js("C.ir('mesa');C.pedir('toca música')"); await est("C.state.gAtv&&C.state.gAtv.som"); await ate(() => a.js("C.state.gModo==='repouso'")); await a.parada(); await a.foto('gota-musica');
}
try {
  const r = await`);
salva(); console.log('ok');
