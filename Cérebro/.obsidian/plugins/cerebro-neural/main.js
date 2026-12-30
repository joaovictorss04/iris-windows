'use strict';
/* Núcleo 3D compartilhado pelos cofres Cérebro e Galáxia. WebGL puro, sem dependências. */
const obsidian = require('obsidian');
const { Plugin, ItemView, Notice, Modal, Setting, PluginSettingTab, TFile, TFolder, normalizePath, debounce } = obsidian;

function hash(s) {
  let h = 2166136261;
  for (let i = 0; i < s.length; i++) { h ^= s.charCodeAt(i); h = Math.imul(h, 16777619); }
  return h >>> 0;
}
function sorteio(semente) {
  let a = semente >>> 0;
  return () => {
    a = (a + 0x6D2B79F5) | 0;
    let t = Math.imul(a ^ (a >>> 15), 1 | a);
    t = (t + Math.imul(t ^ (t >>> 7), 61 | t)) ^ t;
    return ((t ^ (t >>> 14)) >>> 0) / 4294967296;
  };
}
function gauss(r) { return Math.sqrt(-2 * Math.log(1 - r())) * Math.cos(6.2831853 * r()); }
function limitar(v, a, b) { return v < a ? a : v > b ? b : v; }
function semAcento(s) { return s.normalize('NFD').replace(/[\u0300-\u036f]/g, '').toLowerCase(); }
function nomeSeguro(s) {
  return s.replace(/[\\/:*?"<>|#^[\]]/g, ' ').replace(/\s+/g, ' ').trim().replace(/^\.+|\.+$/g, '').trim();
}
function ignorado(caminho) { return caminho.split('/').some((p) => p.startsWith('_')); }
function dataHoje() { return window.moment().format('YYYY-MM-DD'); }
function haQuantoTempo(ms) {
  const m = Math.max(0, Math.round((Date.now() - ms) / 60000));
  if (m < 1) return 'agora';
  if (m < 60) return m + ' min';
  if (m < 1440) return Math.floor(m / 60) + ' h';
  return Math.floor(m / 1440) + ' d';
}

const VS_PONTO = `
attribute vec3 p; attribute vec4 c; attribute vec2 s;
uniform mat4 m; uniform float t, esc, gira, pisca, dist, fundo;
varying vec4 vc;
void main(){
  vec3 q=p;
  if(gira!=0.0){ float r=length(p.xz); float a=t*gira/(0.4+r); float ca=cos(a), sa=sin(a);
    q=vec3(p.x*ca-p.z*sa, p.y, p.x*sa+p.z*ca); }
  gl_Position=m*vec4(q,1.0);
  float w=max(gl_Position.w,0.01);
  gl_PointSize=clamp(s.x*esc/w,1.0,420.0);
  float prof=clamp((dist-w)*0.6+0.5,0.0,1.0);
  float tw=1.0-pisca*(0.5+0.5*sin(t*1.7+s.y));
  vc=vec4(c.rgb,c.a*tw*mix(fundo,1.0,prof));
}`;
const FS_PONTO = `
precision mediump float; varying vec4 vc; uniform float modo;
void main(){
  float a=1.0;
  if(modo>0.5){ float d=length(gl_PointCoord-0.5)*2.0; if(d>1.0) discard;
    a = modo>1.5 ? (1.0-d)*(1.0-d) : pow(1.0-d,2.2)+1.0-smoothstep(0.2,0.34,d); }
  gl_FragColor=vec4(vc.rgb, min(vc.a*a,1.0));
}`;
const VS_LINHA = `attribute vec3 p; attribute vec4 c; uniform mat4 m; varying vec4 vc;
void main(){ gl_Position=m*vec4(p,1.0); vc=c; }`;
const FS_LINHA = `precision mediump float; varying vec4 vc; void main(){ gl_FragColor=vc; }`;

/* Vetor de floats que cresce sob demanda e é reaproveitado a cada quadro. */
class Lote {
  constructor(passo) { this.passo = passo; this.d = new Float32Array(passo * 512); this.n = 0; }
  zerar() { this.n = 0; }
  por(...v) {
    const i = this.n * this.passo;
    if (i + this.passo > this.d.length) { const g = new Float32Array(this.d.length * 2); g.set(this.d); this.d = g; }
    for (let k = 0; k < this.passo; k++) this.d[i + k] = v[k];
    this.n++;
  }
}

class Cena {
  /* op: { camera, modoNo, fundo, fonte, corSub, corFoco, aoQuadro(t,dt), aoClicar(no), aoAbrir(no) } */
  constructor(host, op) {
    this.host = host; this.op = op;
    this.canvas = host.createEl('canvas', { cls: 'cg-tela' });
    this.rotulos = host.createEl('canvas', { cls: 'cg-rotulos' });
    this.ctx = this.rotulos.getContext('2d');
    this.pontos = new Lote(9); this.linhas = new Lote(7);
    this.nuvens = []; this.nos = [];
    const c = op.camera;
    this.cam = { yaw: c.yaw, pitch: c.pitch, dist: c.dist * 1.5, alvo: [0, 0, 0] };
    this.meta = { yaw: c.yaw, pitch: c.pitch, dist: c.dist, alvo: [0, 0, 0] };
    this.t = 0; this.desvio = 0; this.girar = true; this.arrastando = false; this.sobre = null; this.selecionado = null;
    this.calmo = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
    this.ok = this.iniciarGL();
    if (!this.ok) { host.createDiv({ cls: 'cg-aviso', text: 'O Obsidian não conseguiu usar WebGL. Ative a aceleração de hardware em Configurações > Aparência.' }); return; }
    this.escutar();
    this.ro = new ResizeObserver(() => this.redimensionar());
    this.ro.observe(host); this.redimensionar();
    this.ultimo = performance.now();
    const laco = (agora) => {
      this.raf = window.requestAnimationFrame(laco);
      const dt = Math.min(0.05, (agora - this.ultimo) / 1000); this.ultimo = agora;
      if (!this.w || !this.h || document.hidden || !this.host.isShown() || this.perdido) return;
      this.quadro(dt);
    };
    this.raf = window.requestAnimationFrame(laco);
  }

  iniciarGL() {
    const gl = this.gl = this.canvas.getContext('webgl', { antialias: true, alpha: false });
    if (!gl) return false;
    const programa = (vs, fs, us) => {
      const pr = gl.createProgram();
      for (const [tipo, src] of [[gl.VERTEX_SHADER, vs], [gl.FRAGMENT_SHADER, fs]]) {
        const sh = gl.createShader(tipo); gl.shaderSource(sh, src); gl.compileShader(sh);
        if (!gl.getShaderParameter(sh, gl.COMPILE_STATUS)) throw new Error(gl.getShaderInfoLog(sh));
        gl.attachShader(pr, sh);
      }
      gl.bindAttribLocation(pr, 0, 'p'); gl.bindAttribLocation(pr, 1, 'c'); gl.bindAttribLocation(pr, 2, 's');
      gl.linkProgram(pr);
      const u = {}; for (const n of us) u[n] = gl.getUniformLocation(pr, n);
      return { pr, u };
    };
    this.pPonto = programa(VS_PONTO, FS_PONTO, ['m', 't', 'esc', 'gira', 'pisca', 'dist', 'fundo', 'modo']);
    this.pLinha = programa(VS_LINHA, FS_LINHA, ['m']);
    this.bPontos = gl.createBuffer(); this.bLinhas = gl.createBuffer();
    gl.enable(gl.BLEND); gl.blendFunc(gl.SRC_ALPHA, gl.ONE); gl.disable(gl.DEPTH_TEST);
    for (const n of this.nuvens) this.enviarNuvem(n);
    return true;
  }
  enviarNuvem(n) {
    const gl = this.gl; n.buf = gl.createBuffer();
    gl.bindBuffer(gl.ARRAY_BUFFER, n.buf);
    gl.bufferData(gl.ARRAY_BUFFER, n.lote.d.subarray(0, n.lote.n * 9), gl.STATIC_DRAW);
  }
  addNuvem(lote, o) {
    const n = Object.assign({ lote, modo: 0, gira: 0, pisca: 0.2, fundo: 0.3 }, o);
    this.nuvens.push(n); this.enviarNuvem(n); return n;
  }

  redimensionar() {
    const r = Math.min(2, window.devicePixelRatio || 1);
    this.w = this.host.clientWidth; this.h = this.host.clientHeight; this.r = r;
    for (const c of [this.canvas, this.rotulos]) {
      c.width = Math.max(1, Math.round(this.w * r)); c.height = Math.max(1, Math.round(this.h * r));
    }
  }

  escutar() {
    const el = this.canvas; let px = 0, py = 0, andou = 0;
    const em = (e) => { const q = el.getBoundingClientRect(); return this.achar(e.clientX - q.left, e.clientY - q.top); };
    el.addEventListener('pointerdown', (e) => {
      if (e.button !== 0) return;
      el.setPointerCapture(e.pointerId); this.arrastando = true; px = e.clientX; py = e.clientY; andou = 0;
    });
    el.addEventListener('pointermove', (e) => {
      if (this.arrastando) {
        const dx = e.clientX - px, dy = e.clientY - py; px = e.clientX; py = e.clientY;
        andou += Math.abs(dx) + Math.abs(dy);
        this.meta.yaw -= dx * 0.006; this.meta.pitch = limitar(this.meta.pitch + dy * 0.005, -1.45, 1.45);
      } else {
        const no = em(e);
        if (no !== this.sobre) { this.sobre = no; el.style.cursor = no ? 'pointer' : 'grab'; }
      }
    });
    el.addEventListener('pointerup', (e) => {
      if (!this.arrastando) return;
      this.arrastando = false; if (andou < 5) this.op.aoClicar(em(e));
    });
    el.addEventListener('pointercancel', () => { this.arrastando = false; });
    el.addEventListener('pointerleave', () => { this.sobre = null; });
    el.addEventListener('dblclick', (e) => { const no = em(e); if (no) this.op.aoAbrir(no); });
    el.addEventListener('wheel', (e) => {
      e.preventDefault();
      this.meta.dist = limitar(this.meta.dist * Math.exp(e.deltaY * 0.001), this.op.camera.min, this.op.camera.max);
    }, { passive: false });
    el.addEventListener('webglcontextlost', (e) => { e.preventDefault(); this.perdido = true; });
    el.addEventListener('webglcontextrestored', () => { this.iniciarGL(); this.perdido = false; });
  }

  matriz() {
    const c = this.cam, asp = this.w / this.h;
    const dist = c.dist * (asp < 1.15 ? 1.15 / asp : 1); this.distReal = dist;
    const cp = Math.cos(c.pitch), sp = Math.sin(c.pitch), cy = Math.cos(c.yaw), sy = Math.sin(c.yaw);
    const z = [cp * sy, sp, cp * cy], x = [cy, 0, -sy], y = [-sp * sy, cp, -sp * cy];
    const o = [c.alvo[0] + z[0] * dist, c.alvo[1] + z[1] * dist, c.alvo[2] + z[2] * dist];
    const pe = (a) => -(a[0] * o[0] + a[1] * o[1] + a[2] * o[2]);
    const f = 1 / Math.tan(0.4), fx = f / asp, n = 0.02, l = 80, A = (l + n) / (n - l), B = 2 * l * n / (n - l);
    const tx = pe(x), ty = pe(y), tz = pe(z);
    this.m = new Float32Array([
      fx * x[0], f * y[0], A * z[0], -z[0], fx * x[1], f * y[1], A * z[1], -z[1],
      fx * x[2], f * y[2], A * z[2], -z[2], fx * tx, f * ty, A * tz + B, -tz]);
    for (let i = 0; i < 16; i += 4) this.m[i] += this.desvio * this.m[i + 3];
  }
  projetar(x, y, z) {
    const m = this.m, w = m[3] * x + m[7] * y + m[11] * z + m[15];
    if (w < 0.03) return null;
    return [
      ((m[0] * x + m[4] * y + m[8] * z + m[12]) / w * 0.5 + 0.5) * this.w,
      (0.5 - (m[1] * x + m[5] * y + m[9] * z + m[13]) / w * 0.5) * this.h, w];
  }
  achar(x, y) {
    let melhor = null, dm = 18 * 18;
    for (const n of this.nos) {
      if (!n.tela) continue;
      const d = (n.tela[0] - x) ** 2 + (n.tela[1] - y) ** 2;
      if (d < dm) { dm = d; melhor = n; }
    }
    return melhor;
  }

  ponto(x, y, z, cor, alfa, tam, fase) { this.pontos.por(x, y, z, cor[0], cor[1], cor[2], alfa, tam, fase || 0); }
  reta(a, b, cor, alfa) {
    this.linhas.por(a[0], a[1], a[2], cor[0], cor[1], cor[2], alfa);
    this.linhas.por(b[0], b[1], b[2], cor[0], cor[1], cor[2], alfa);
  }
  arco(a, ctrl, b, cor, alfa) {
    let ant = a;
    for (let i = 1; i <= 14; i++) { const p = Cena.bezier(a, ctrl, b, i / 14); this.reta(ant, p, cor, alfa); ant = p; }
  }
  static bezier(a, c, b, t) {
    const u = 1 - t, i = u * u, j = 2 * u * t, k = t * t;
    return [i * a[0] + j * c[0] + k * b[0], i * a[1] + j * c[1] + k * b[1], i * a[2] + j * c[2] + k * b[2]];
  }

  desenhar(buf, lote, estatico, o) {
    const gl = this.gl, u = this.pPonto.u;
    gl.bindBuffer(gl.ARRAY_BUFFER, buf);
    if (!estatico) gl.bufferData(gl.ARRAY_BUFFER, lote.d.subarray(0, lote.n * 9), gl.DYNAMIC_DRAW);
    for (let i = 0; i < 3; i++) gl.enableVertexAttribArray(i);
    gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 36, 0);
    gl.vertexAttribPointer(1, 4, gl.FLOAT, false, 36, 12);
    gl.vertexAttribPointer(2, 2, gl.FLOAT, false, 36, 28);
    gl.uniform1f(u.modo, o.modo); gl.uniform1f(u.gira, o.gira); gl.uniform1f(u.pisca, o.pisca); gl.uniform1f(u.fundo, o.fundo);
    gl.drawArrays(gl.POINTS, 0, lote.n);
  }

  quadro(dt) {
    const gl = this.gl, c = this.cam, g = this.meta;
    if (!this.calmo) this.t += dt;
    if (this.girar && !this.calmo && !this.arrastando && !this.sobre) g.yaw += dt * this.op.camera.giro;
    const k = 1 - Math.exp(-dt * 5);
    c.yaw += (g.yaw - c.yaw) * k; c.pitch += (g.pitch - c.pitch) * k; c.dist += (g.dist - c.dist) * k;
    for (let i = 0; i < 3; i++) c.alvo[i] += (g.alvo[i] - c.alvo[i]) * k;
    this.desvio += ((this.op.desvio ? this.op.desvio() : 0) / this.w - this.desvio) * k;
    this.matriz();
    this.pontos.zerar(); this.linhas.zerar();
    this.op.aoQuadro(this.t, dt);
    for (const n of this.nos) n.tela = this.projetar(n.x, n.y, n.z);

    gl.viewport(0, 0, this.canvas.width, this.canvas.height);
    const f = this.op.fundo; gl.clearColor(f[0], f[1], f[2], 1); gl.clear(gl.COLOR_BUFFER_BIT);
    gl.useProgram(this.pPonto.pr); const u = this.pPonto.u;
    gl.uniformMatrix4fv(u.m, false, this.m); gl.uniform1f(u.t, this.t);
    gl.uniform1f(u.esc, this.canvas.height); gl.uniform1f(u.dist, this.distReal);
    for (const n of this.nuvens) this.desenhar(n.buf, n.lote, true, n);
    if (this.linhas.n) {
      gl.useProgram(this.pLinha.pr); gl.uniformMatrix4fv(this.pLinha.u.m, false, this.m);
      gl.bindBuffer(gl.ARRAY_BUFFER, this.bLinhas);
      gl.bufferData(gl.ARRAY_BUFFER, this.linhas.d.subarray(0, this.linhas.n * 7), gl.DYNAMIC_DRAW);
      gl.enableVertexAttribArray(0); gl.enableVertexAttribArray(1); gl.disableVertexAttribArray(2);
      gl.vertexAttribPointer(0, 3, gl.FLOAT, false, 28, 0); gl.vertexAttribPointer(1, 4, gl.FLOAT, false, 28, 12);
      gl.drawArrays(gl.LINES, 0, this.linhas.n);
    }
    if (this.pontos.n) {
      gl.useProgram(this.pPonto.pr);
      this.desenhar(this.bPontos, this.pontos, false, { modo: this.op.modoNo, gira: 0, pisca: 0.12, fundo: 0.45 });
    }
    this.desenharRotulos();
  }

  desenharRotulos() {
    const x = this.ctx, r = this.r; x.setTransform(r, 0, 0, r, 0, 0); x.clearRect(0, 0, this.w, this.h);
    const fonte = this.op.fonte, ocupados = [];
    const focado = (n) => n === this.sobre || n === this.selecionado;
    const lista = this.nos.filter((n) => n.tela && (n.prio > 0 || focado(n)));
    const peso = (n) => (n === this.selecionado ? 1e6 : n === this.sobre ? 1e5 : n.prio * 100) - n.tela[2];
    lista.sort((a, b) => peso(b) - peso(a));
    let postos = 0;
    for (const n of lista) {
      if (postos >= 26) break;
      const foco = focado(n), px = n.tela[0], py = n.tela[1];
      if (px < -40 || py < -20 || px > this.w + 40 || py > this.h + 20) continue;
      const nome = n.nome.length > 34 ? n.nome.slice(0, 33) + '…' : n.nome;
      x.font = '600 12px ' + fonte;
      const larg = Math.max(x.measureText(nome).width, n.sub ? x.measureText(n.sub).width : 0);
      let lx = px + 13; if (lx + larg > this.w - 6) lx = px - 13 - larg;
      const cx = { a: lx - 4, b: py - 16, c: lx + larg + 4, d: py + 16 };
      if (!foco && ocupados.some((o) => cx.a < o.c && cx.c > o.a && cx.b < o.d && cx.d > o.b)) continue;
      ocupados.push(cx); postos++;
      const prof = limitar((this.distReal - n.tela[2]) * 0.4 + 0.85, 0.78, 1);
      x.globalAlpha = foco ? 1 : prof * (n.apagado ? 0.35 : 1);
      x.fillStyle = foco ? 'rgba(0,0,0,.85)' : 'rgba(0,0,0,.6)'; x.fillRect(cx.a, cx.b, cx.c - cx.a, 32);
      if (n.sub) { x.font = '11px ' + fonte; x.fillStyle = this.op.corSub; x.fillText(n.sub, lx, py - 3); x.font = '600 12px ' + fonte; }
      x.fillStyle = foco ? this.op.corFoco : '#f2f1ee'; x.fillText(nome, lx, n.sub ? py + 11 : py + 4);
      if (foco || n.prio >= 2) {
        x.strokeStyle = foco ? this.op.corFoco : 'rgba(255,255,255,.6)'; x.lineWidth = 1; const q = 8, e = 4;
        x.beginPath();
        for (const [sx, sy] of [[-1, -1], [1, -1], [1, 1], [-1, 1]]) {
          x.moveTo(px + sx * q, py + sy * (q - e)); x.lineTo(px + sx * q, py + sy * q); x.lineTo(px + sx * (q - e), py + sy * q);
        }
        x.stroke();
      }
    }
    x.globalAlpha = 1;
  }
  destruir() {
    window.cancelAnimationFrame(this.raf); if (this.ro) this.ro.disconnect();
    if (this.gl) { const e = this.gl.getExtension('WEBGL_lose_context'); if (e) e.loseContext(); }
  }
}

/* Tela base: cena 3D, busca, painéis e atalhos. */
class VistaBase extends ItemView {
  montarBase(classe, dicaBusca) {
    const c = this.contentEl; c.empty(); c.addClass('cg-conteudo');
    this.raiz = c.createDiv({ cls: 'cg-raiz ' + classe, attr: { tabindex: '0' } });
    this.palco = this.raiz.createDiv({ cls: 'cg-palco' });
    const b = this.raiz.createDiv({ cls: 'cg-busca' });
    this.campo = b.createEl('input', { attr: { type: 'text', placeholder: dicaBusca, 'aria-label': dicaBusca, spellcheck: 'false' } });
    this.resultados = b.createDiv({ cls: 'cg-resultados' }); this.resultados.hide();
    this.esq = this.raiz.createDiv({ cls: 'cg-painel cg-esq' });
    this.dir = this.raiz.createDiv({ cls: 'cg-painel cg-dir' }); this.dir.hide();
    this.pe = this.raiz.createDiv({ cls: 'cg-pe' });
    let idx = 0, achados = [];
    const pintar = () => {
      this.resultados.empty(); const q = semAcento(this.campo.value.trim());
      if (!q) { this.resultados.hide(); achados = []; return; }
      achados = this.buscar(q).slice(0, 8); idx = Math.min(idx, Math.max(0, achados.length - 1));
      this.resultados.show();
      if (!achados.length) this.resultados.createDiv({ cls: 'cg-vazio', text: 'Nada encontrado.' });
      achados.forEach((n, i) => {
        const l = this.resultados.createEl('button', { cls: 'cg-linha' + (i === idx ? ' cg-ativo' : '') });
        l.createSpan({ cls: 'cg-nome', text: n.nome }); l.createSpan({ cls: 'cg-valor', text: n.grupo || '' });
        l.addEventListener('mousedown', (e) => { e.preventDefault(); escolher(n); });
      });
    };
    const escolher = (n) => { this.campo.value = ''; pintar(); this.raiz.focus(); this.focar(n); };
    this.campo.addEventListener('input', () => { idx = 0; pintar(); });
    this.campo.addEventListener('blur', () => this.resultados.hide());
    this.campo.addEventListener('focus', pintar);
    this.campo.addEventListener('keydown', (e) => {
      if ((e.key === 'ArrowDown' || e.key === 'ArrowUp') && achados.length) {
        e.preventDefault(); idx = (idx + (e.key === 'ArrowDown' ? 1 : achados.length - 1)) % achados.length; pintar();
      } else if (e.key === 'Enter' && achados[idx]) escolher(achados[idx]);
      else if (e.key === 'Escape') { e.stopPropagation(); this.campo.value = ''; this.raiz.focus(); }
    });
    this.raiz.addEventListener('keydown', (e) => {
      if (/^(INPUT|TEXTAREA|SELECT)$/.test(e.target.tagName)) return;
      if (e.key === '/') { e.preventDefault(); this.campo.focus(); } else if (e.key === 'Escape') this.focar(null);
    });
  }
  /* diferença de largura entre os painéis visíveis, em pixels */
  desvioPaineis() {
    const l = (e) => (e.isShown() ? e.offsetWidth + 16 : 0); return this.palco.clientWidth > 680 ? l(this.esq) - l(this.dir) : 0;
  }
  secao(pai, titulo) { pai.createEl('h3', { cls: 'cg-titulo', text: titulo }); return pai.createDiv({ cls: 'cg-secao' }); }
  linha(pai, a, b, acao, cls) {
    const l = pai.createEl(acao ? 'button' : 'div', { cls: 'cg-linha ' + (cls || '') });
    l.createSpan({ cls: 'cg-nome', text: a }); l.createSpan({ cls: 'cg-valor', text: String(b) });
    if (acao) l.addEventListener('click', acao);
    return l;
  }
  abrirArquivo(f) { if (f) this.app.workspace.getLeaf('tab').openFile(f); }
  botaoGiro(pai) {
    const b = pai.createEl('button', { cls: 'cg-botao' });
    const pintar = () => b.setText(this.cena.girar ? 'Parar giro' : 'Girar');
    b.addEventListener('click', () => { this.cena.girar = this.plugin.cfg.girar = !this.cena.girar; this.plugin.salvar(); pintar(); });
    pintar();
  }
  async onClose() { if (this.cena) this.cena.destruir(); this.contentEl.empty(); }
}

async function abrirVista(app, tipo) {
  let folha = app.workspace.getLeavesOfType(tipo)[0];
  if (!folha) { folha = app.workspace.getLeaf(false); await folha.setViewState({ type: tipo, active: true }); }
  app.workspace.revealLeaf(folha);
}

class AbaAjustes extends PluginSettingTab {
  constructor(app, plugin) { super(app, plugin); this.plugin = plugin; }
  display() {
    const c = this.containerEl, p = this.plugin; c.empty();
    new Setting(c).setName('Abrir ao iniciar').setDesc('Mostra a visualização 3D assim que o cofre abre.')
      .addToggle((t) => t.setValue(p.cfg.abrirAoIniciar).onChange((v) => { p.cfg.abrirAoIniciar = v; p.salvar(); }));
    new Setting(c).setName('Qualidade').setDesc('Quantidade de partículas. Use Leve se o computador esquentar. Vale na próxima vez que a visualização abrir.')
      .addDropdown((d) => d.addOptions({ leve: 'Leve', normal: 'Normal', alta: 'Alta' }).setValue(p.cfg.qualidade).onChange((v) => { p.cfg.qualidade = v; p.salvar(); }));
  }
}
const FATOR = { leve: 0.4, normal: 1, alta: 1.8 };
const FONTE = 'ui-monospace, "Cascadia Mono", Consolas, monospace';

/* ===== CÉREBRO ===== */
const TIPO = 'cerebro-neural';
const REGIOES = {
  'Entrada': { lobo: 'Tronco', forma: 'tronco' },
  'Ideias': { lobo: 'Frontal', dir: [0.5, 0.35, 0.8] },
  'Conexões': { lobo: 'Parietal', dir: [0.45, 0.9, -0.25] },
  'Conhecimento': { lobo: 'Temporal', dir: [0.95, -0.3, 0.15] },
  'Referências': { lobo: 'Occipital', dir: [0.4, 0.2, -0.95] },
  'Habilidades': { lobo: 'Cerebelo', forma: 'cerebelo' },
  'Diário': { lobo: 'Hipocampo', forma: 'hipocampo' },
};
const LARANJA = [1, 0.48, 0.18], VERMELHO = [1, 0.27, 0.24], CINZA = [0.75, 0.78, 0.82];

/* ---- forma do cérebro ---- */
function ruido(x, y, z) {
  const xi = Math.floor(x), yi = Math.floor(y), zi = Math.floor(z);
  const s = (v) => v * v * (3 - 2 * v), u = s(x - xi), v = s(y - yi), w = s(z - zi);
  const h = (a, b, c) => {
    let n = Math.imul(a, 374761393) + Math.imul(b, 668265263) + Math.imul(c, 1274126177);
    n = Math.imul(n ^ (n >>> 13), 1103515245); return ((n ^ (n >>> 16)) >>> 0) / 4294967296;
  };
  const l = (a, b, t) => a + (b - a) * t;
  const plano = (c) => l(l(h(xi, yi, c), h(xi + 1, yi, c), u), l(h(xi, yi + 1, c), h(xi + 1, yi + 1, c), u), v);
  return l(plano(zi), plano(zi + 1), w);
}
/* Direção unitária -> ponto no córtex e altura do giro (0 = sulco, 1 = crista). */
function cortex(dx, dy, dz) {
  const lat = Math.abs(dx), lado = dx < 0 ? 37 : 0;
  let x = dx * 0.7, y = dy * 0.68, z = dz * 0.98;
  if (dy < 0) y *= 0.62;
  x *= 1 - 0.2 * Math.max(0, dz) ** 2;
  y *= 1 - 0.14 * Math.max(0, -dz - 0.2);
  const temporal = Math.exp(-(((dy + 0.4) / 0.3) ** 2 + ((dz - 0.2) / 0.45) ** 2)) * lat;
  x *= 1 + 0.16 * temporal; y -= 0.13 * temporal;
  const campo = ruido(dx * 2.3 + lado, dy * 2.3 + 9, dz * 2.3) + 0.45 * ruido(dx * 5 + lado, dy * 5, dz * 5 + 4);
  let g = Math.abs(Math.sin(campo * 12));
  const silvio = Math.exp(-(((dy + 0.06 + 0.28 * dz) / 0.055) ** 2)) * (dz > -0.35 && dz < 0.75 ? 1 : 0) * Math.min(1, lat * 1.6);
  const fissura = Math.exp(-((dx / 0.06) ** 2)) * (dy > -0.15 || dz > 0.6 ? 1 : 0);
  g *= 1 - Math.max(silvio, fissura) * 0.95;
  const k = 1 - 0.075 * (1 - g) ** 2 - 0.09 * fissura - 0.05 * silvio;
  return [x * k, y * k + 0.08, z * k, g];
}
function pontoCerebelo(r, escala, folhas) {
  let u = r() * 2 - 1; if (folhas) u = (Math.round(u * 13) + gauss(r) * 0.14) / 13;
  u = limitar(u, -1, 1);
  const a = r() * 6.2831853, s = Math.sqrt(1 - u * u), cx = Math.cos(a), meio = 1 - 0.14 * Math.exp(-((cx * s / 0.12) ** 2));
  return [s * cx * 0.47 * escala * meio, -0.46 + u * 0.21 * escala, -0.6 + s * Math.sin(a) * 0.29 * escala * meio];
}
function pontoTronco(r, escala) {
  const h = r(), a = r() * 6.2831853, raio = (0.13 - 0.055 * h + 0.03 * Math.exp(-(((h - 0.3) / 0.15) ** 2))) * escala;
  return [Math.cos(a) * raio, -0.3 - h * 0.68, -0.2 - h * 0.14 + Math.sin(a) * raio];
}
function nuvemCerebro(fator) {
  const r = sorteio(20261219), n = new Lote(9), total = Math.round(44000 * fator), j = 0.004;
  while (n.n < total) {
    const u = r() * 2 - 1, a = r() * 6.2831853, s = Math.sqrt(1 - u * u), p = cortex(s * Math.cos(a), u, s * Math.sin(a));
    if (r() > 0.03 + 0.97 * p[3] ** 2.6) continue;
    n.por(p[0] + gauss(r) * j, p[1] + gauss(r) * j, p[2] + gauss(r) * j, 0.93, 0.95, 1, 0.2 + 0.5 * p[3] * r(), 0.0044 + r() * 0.003, r() * 6.28);
  }
  const extra = (qtd, forma, a0, a1) => {
    for (let i = 0; i < qtd * fator; i++) { const p = forma(); n.por(p[0], p[1], p[2], 0.86, 0.9, 1, a0 + a1 * r(), 0.0042 + r() * 0.002, r() * 6.28); }
  };
  extra(8500, () => pontoCerebelo(r, 1, true), 0.16, 0.26);
  extra(3000, () => pontoTronco(r, 1), 0.12, 0.24);
  return n;
}
function posicaoNeuronio(caminho, pasta) {
  const r = sorteio(hash(caminho)), g = REGIOES[pasta], lado = r() < 0.5 ? -1 : 1;
  if (g && g.forma === 'cerebelo') return pontoCerebelo(r, 0.96, false);
  if (g && g.forma === 'tronco') return pontoTronco(r, 0.9);
  if (g && g.forma === 'hipocampo') return [lado * (0.2 + 0.08 * r()), -0.05 + gauss(r) * 0.05, -0.02 + gauss(r) * 0.16];
  let d = g ? g.dir : [r() * 0.9 + 0.1, r() * 1.2 - 0.3, r() * 2 - 1];
  const e = g ? 0.3 : 0;
  d = [(d[0] + gauss(r) * e) * lado, d[1] + gauss(r) * e, d[2] + gauss(r) * e];
  const m = Math.hypot(d[0], d[1], d[2]) || 1, p = cortex(d[0] / m, d[1] / m, d[2] / m), k = 0.9 + 0.1 * r();
  return [p[0] * k, p[1] * k, p[2] * k];
}

/* ---- rede: sinapses escritas, sinapses aprendidas e semelhança de texto ---- */
const DIA = 86400000, MEIA_PESO = 30 * DIA, MEIA_ATIV = 7 * DIA, JANELA = 10 * 60000, LIMIAR = 0.1;
const VAZIAS = new Set(('para por com sem sob que quem qual quais como quando onde mas mais menos muito muita muitos muitas pouco isso isto esse essa esses essas este esta estes estas aquele aquela ele ela eles elas nos voce voces seu sua seus suas meu minha meus minhas dele dela uma uns umas dos das nas aos pelo pela pelos pelas ser sao era foi ter tem tinha vai vou estao estou fazer faz feito pode podem deve sobre entre ate tambem ainda apenas nao sim cada todo toda todos todas outro outra outros outras mesmo mesma depois antes aqui ali the and for with that this from are was you your have not but what can will http https www com').split(' '));
function palavras(texto) {
  const limpo = semAcento(texto.replace(/^---\r?\n[\s\S]*?\r?\n---/, ' ').replace(/\]\([^)]*\)/g, ' '));
  return (limpo.match(/[a-z0-9]{3,}/g) || []).filter((p) => !VAZIAS.has(p)).map((p) => (p.length > 4 && p.endsWith('s') ? p.slice(0, -1) : p));
}
class Rede {
  constructor(app, dados) { this.app = app; this.pesos = dados.pesos || {}; this.ativ = dados.ativ || {}; this.docs = new Map(); this.df = new Map(); this.rastro = []; }
  static par(a, b) { return a < b ? a + '|' + b : b + '|' + a; }
  arquivos() { return this.app.vault.getMarkdownFiles().filter((f) => !ignorado(f.path)); }
  valor(reg, meia) { return reg ? reg.v * Math.pow(0.5, (Date.now() - reg.t) / meia) : 0; }
  peso(a, b) { return this.valor(this.pesos[Rede.par(a, b)], MEIA_PESO); }
  ativacao(c) { return this.valor(this.ativ[c], MEIA_ATIV); }

  /* Regra de Hebb: notas usadas com até 10 minutos de diferença fortalecem a ligação entre si. */
  disparar(caminho) {
    const agora = Date.now();
    this.ativ[caminho] = { v: Math.min(1, this.ativacao(caminho) + 0.35), t: agora };
    this.rastro = this.rastro.filter((x) => agora - x.t < JANELA && x.c !== caminho);
    for (const x of this.rastro) this.fortalecer(x.c, caminho, 0.2);
    this.rastro.push({ c: caminho, t: agora }); if (this.rastro.length > 6) this.rastro.shift();
  }
  fortalecer(a, b, taxa) { const p = this.peso(a, b); this.pesos[Rede.par(a, b)] = { v: p + taxa * (1 - p), t: Date.now() }; }
  renomear(de, para) {
    const troca = (c) => (c === de ? para : c);
    if (this.ativ[de]) { this.ativ[para] = this.ativ[de]; delete this.ativ[de]; }
    for (const k of Object.keys(this.pesos)) {
      const [a, b] = k.split('|'); if (a !== de && b !== de) continue;
      const reg = this.pesos[k]; delete this.pesos[k]; this.pesos[Rede.par(troca(a), troca(b))] = reg;
    }
    for (const x of this.rastro) x.c = troca(x.c);
    this.docs.delete(de);
  }
  esquecer(c) {
    delete this.ativ[c]; this.docs.delete(c); this.rastro = this.rastro.filter((x) => x.c !== c);
    for (const k of Object.keys(this.pesos)) if (k.split('|').includes(c)) delete this.pesos[k];
  }
  dados() {
    for (const k of Object.keys(this.pesos)) if (this.valor(this.pesos[k], MEIA_PESO) < 0.03) delete this.pesos[k];
    return { pesos: this.pesos, ativ: this.ativ };
  }

  sinapses() {
    const m = new Map(), existe = new Set(this.arquivos().map((f) => f.path)), links = this.app.metadataCache.resolvedLinks;
    for (const a of existe) for (const b of Object.keys(links[a] || {})) if (a !== b && existe.has(b)) m.set(Rede.par(a, b), { a, b, escrita: true, peso: 0.35 });
    for (const k of Object.keys(this.pesos)) {
      const [a, b] = k.split('|'), p = this.peso(a, b), s = m.get(k);
      if (!existe.has(a) || !existe.has(b)) continue;
      if (s) s.peso = Math.min(1, s.peso + p * 0.65); else if (p >= 0.3) m.set(k, { a, b, escrita: false, peso: p });
    }
    return [...m.values()];
  }
  /* Ativação que se espalha: a energia sai de uma nota e enfraquece a cada sinapse, até 3 saltos. */
  propagar(origem, sinapses) {
    const viz = new Map(), por = (a, b, p) => { if (!viz.has(a)) viz.set(a, []); viz.get(a).push([b, p]); };
    for (const s of sinapses) { por(s.a, s.b, s.peso); por(s.b, s.a, s.peso); }
    const e = new Map([[origem, 1]]); let frente = [origem];
    for (let salto = 0; salto < 3 && frente.length; salto++) {
      const prox = new Set();
      for (const a of frente) for (const [b, p] of viz.get(a) || []) {
        const v = e.get(a) * (0.35 + 0.55 * p);
        if (v > 0.06 && v > (e.get(b) || 0)) { e.set(b, v); prox.add(b); }
      }
      frente = [...prox];
    }
    return e;
  }

  vetor(texto, titulo) {
    const m = new Map();
    for (const p of palavras(texto)) m.set(p, (m.get(p) || 0) + 1);
    for (const p of palavras(titulo || '')) m.set(p, (m.get(p) || 0) + 3);
    return m;
  }
  async indexar() {
    const fs = this.arquivos(), vivos = new Set(fs.map((f) => f.path));
    for (const c of [...this.docs.keys()]) if (!vivos.has(c)) this.docs.delete(c);
    await Promise.all(fs.map(async (f) => {
      const d = this.docs.get(f.path), mtime = f.stat.mtime; if (d && d.mtime === mtime) return;
      this.docs.set(f.path, { mtime, v: this.vetor(await this.app.vault.cachedRead(f), f.basename) });
    }));
    const df = new Map(); for (const d of this.docs.values()) for (const p of d.v.keys()) df.set(p, (df.get(p) || 0) + 1);
    this.df = df;
  }
  /* TF-IDF + cosseno: palavras raras em comum contam mais. */
  semelhantes(vetor, k, fora) {
    const N = this.docs.size + 1, peso = (n, p) => (1 + Math.log(n)) * Math.log(1 + N / (1 + (this.df.get(p) || 0)));
    const norma = (v) => { let s = 0; for (const [p, n] of v) s += peso(n, p) ** 2; return Math.sqrt(s) || 1; };
    const nv = norma(vetor), r = [];
    for (const [c, d] of this.docs) {
      if (fora.has(c)) continue;
      let s = 0; for (const [p, n] of vetor) { const o = d.v.get(p); if (o) s += peso(n, p) * peso(o, p); }
      if (s > 0) r.push({ c, s: s / (nv * norma(d.v)) });
    }
    return r.filter((x) => x.s >= LIMIAR).sort((a, b) => b.s - a.s).slice(0, k);
  }
}

class VistaCerebro extends VistaBase {
  constructor(folha, plugin) { super(folha); this.plugin = plugin; }
  getViewType() { return TIPO; }
  getDisplayText() { return 'Cérebro'; }
  getIcon() { return 'brain'; }
  async onOpen() {
    this.montarBase('cg-cerebro', 'Buscar neurônio  /');
    this.pulsos = []; this.energia = null; this.sinapses = []; this.relogio = 0; this.sel = null; this.geracao = 0; this.porId = new Map();
    this.cena = new Cena(this.palco, {
      camera: { yaw: 1.2, pitch: 0.12, dist: 3.3, min: 0.9, max: 7, giro: 0.07 }, modoNo: 0, fundo: [0.012, 0.012, 0.014],
      fonte: FONTE, desvio: () => this.desvioPaineis(), corSub: '#c3c5ca', corFoco: '#ff9a5c',
      aoQuadro: (t, dt) => this.quadro(t, dt), aoClicar: (n) => this.focar(n), aoAbrir: (n) => this.abrirArquivo(n.arquivo),
    });
    if (!this.cena.ok) return;
    this.cena.girar = this.plugin.cfg.girar;
    this.cena.addNuvem(nuvemCerebro(FATOR[this.plugin.cfg.qualidade] || 1), { modo: 0, pisca: 0.25, fundo: 0.16 });
    this.montarEntrada(); this.atualizar();
  }
  montarEntrada() {
    const f = this.pe.createEl('form', { cls: 'cg-alimentar' });
    const campo = f.createEl('textarea', { attr: { rows: '1', placeholder: 'Escreva uma ideia ou cole um link…', 'aria-label': 'Alimentar o cérebro' } });
    const sel = f.createEl('select', { cls: 'dropdown', attr: { 'aria-label': 'Região' } });
    sel.createEl('option', { text: 'Região automática', attr: { value: '' } });
    for (const r of Object.keys(REGIOES)) sel.createEl('option', { text: r, attr: { value: r } });
    const b = f.createEl('button', { cls: 'cg-botao cg-forte', text: 'Alimentar', attr: { type: 'submit' } });
    const altura = () => { campo.style.height = 'auto'; campo.style.height = Math.min(140, campo.scrollHeight + 2) + 'px'; };
    campo.addEventListener('input', altura);
    campo.addEventListener('keydown', (e) => { if (e.key === 'Enter' && !e.shiftKey) { e.preventDefault(); f.requestSubmit(); } });
    f.addEventListener('submit', async (e) => {
      e.preventDefault(); const texto = campo.value.trim(); if (!texto || b.disabled) return;
      b.disabled = true;
      try {
        const r = await this.plugin.alimentar(texto, sel.value); campo.value = ''; altura();
        new Notice(r.ligadas.length ? `Novo neurônio em ${r.regiao}, ligado a: ${r.ligadas.join(', ')}` : `Novo neurônio em ${r.regiao}. Ainda não há notas parecidas.`);
        this.focarDepois = r.arquivo.path; this.plugin.agendar();
      } catch (erro) { console.error(erro); new Notice('Não consegui criar a nota: ' + erro.message); }
      b.disabled = false;
    });
    const d = this.pe.createDiv({ cls: 'cg-dicas' });
    for (const t of ['Arraste: girar', 'Roda: zoom', 'Clique: ativar', 'Duplo clique: abrir']) d.createSpan({ text: t });
    this.botaoGiro(d);
  }
  atualizar() {
    if (!this.cena || !this.cena.ok) return;
    const rede = this.plugin.rede, antigos = new Map(this.cena.nos.map((n) => [n.id, n])), grau = new Map();
    this.sinapses = rede.sinapses();
    for (const s of this.sinapses) for (const c of [s.a, s.b]) grau.set(c, (grau.get(c) || 0) + 1);
    const g = (c) => grau.get(c) || 0;
    const arquivos = rede.arquivos().sort((a, b) => a.stat.ctime - b.stat.ctime || a.path.localeCompare(b.path));
    const destaque = new Set([...arquivos].sort((a, b) => g(b.path) - g(a.path)).slice(0, 14).map((f) => f.path));
    this.cena.nos = arquivos.map((f, i) => {
      const pasta = f.path.includes('/') ? f.path.split('/')[0] : '', p = posicaoNeuronio(f.path, pasta), velho = antigos.get(f.path), n = g(f.path);
      return {
        id: f.path, arquivo: f, nome: f.basename, grupo: pasta, x: p[0], y: p[1], z: p[2], sub: 'NEURÔNIO ' + String(i + 1).padStart(3, '0'),
        prio: destaque.has(f.path) ? 1 + Math.min(1, n / 8) : 0, grau: n, tam: 0.016 + Math.min(0.02, n * 0.0016),
        nasc: velho ? velho.nasc : antigos.size ? this.cena.t : -9,
      };
    });
    this.porId = new Map(this.cena.nos.map((n) => [n.id, n]));
    for (const s of this.sinapses) {
      s.na = this.porId.get(s.a); s.nb = this.porId.get(s.b);
      s.pa = [s.na.x, s.na.y, s.na.z]; s.pb = [s.nb.x, s.nb.y, s.nb.z];
      s.ctrl = [0, 1, 2].map((k) => (s.pa[k] + s.pb[k]) * 0.27);
    }
    this.pulsos = []; this.cena.sobre = null;
    const novo = this.focarDepois && this.porId.get(this.focarDepois);
    if (novo) { this.focarDepois = null; this.focar(novo); } else this.focar(this.porId.get(this.sel) || null, true);
    this.pintarEsq();
  }
  buscar(q) {
    const pos = (n) => { const i = semAcento(n.nome).indexOf(q); return i < 0 ? 999 : i; };
    return this.cena.nos.filter((n) => semAcento(n.nome + ' ' + n.grupo).includes(q)).sort((a, b) => pos(a) - pos(b) || b.grau - a.grau);
  }
  focar(n, quieto) {
    this.sel = n ? n.id : null; this.cena.selecionado = n || null;
    this.energia = n ? this.plugin.rede.propagar(n.id, this.sinapses) : null;
    if (n && !quieto) {
      const d = Math.atan2(n.x, n.z) - this.cena.meta.yaw; this.cena.meta.yaw += Math.atan2(Math.sin(d), Math.cos(d)) * 0.75;
      for (const s of this.sinapses) if (s.a === n.id || s.b === n.id) this.pulsos.push({ s, t: 0, inv: s.b === n.id, forte: true });
    }
    for (const x of this.cena.nos) x.apagado = !!this.energia && !this.energia.has(x.id);
    this.pintarDir(n);
  }
  quadro(t, dt) {
    const c = this.cena, e = this.energia;
    this.relogio += dt;
    if (!c.calmo && !e && this.relogio > 0.35 && this.sinapses.length && this.pulsos.length < 40) {
      this.relogio = 0; this.pulsos.push({ s: this.sinapses[Math.floor(Math.random() * this.sinapses.length)], t: 0, inv: Math.random() < 0.5 });
    }
    for (const s of this.sinapses) {
      const en = e ? Math.min(e.get(s.a) || 0, e.get(s.b) || 0) : 0, direta = e && (s.a === this.sel || s.b === this.sel);
      c.arco(s.pa, s.ctrl, s.pb, direta ? VERMELHO : s.escrita ? CINZA : LARANJA, direta ? 0.85 : e ? 0.04 + en * 0.45 : 0.1 + 0.3 * s.peso);
    }
    this.pulsos = this.pulsos.filter((p) => (p.t += dt * 0.9) < 1);
    for (const p of this.pulsos) for (let k = 0; k < 4; k++) {
      const v = p.t - k * 0.025; if (v < 0) continue;
      const q = Cena.bezier(p.s.pa, p.s.ctrl, p.s.pb, p.inv ? 1 - v : v);
      c.ponto(q[0], q[1], q[2], LARANJA, (p.forte ? 1 : 0.8) * (1 - k * 0.24), 0.013 - k * 0.002);
    }
    for (const n of c.nos) {
      const en = e ? e.get(n.id) || 0 : 0, nasce = limitar((t - n.nasc) / 1.2, 0, 1), q = e ? en : this.plugin.rede.ativacao(n.id) * 0.85;
      c.ponto(n.x, n.y, n.z, [1, 1 - 0.5 * q, 1 - 0.8 * q], e ? 0.16 + en : 0.9, n.tam * (1 + (1 - nasce) * 3 + (n.id === this.sel ? 0.7 : 0)), hash(n.id) % 6);
    }
  }
  pintarEsq() {
    const p = this.esq, nos = this.cena.nos; p.empty();
    const s = this.secao(p, 'Rede');
    this.linha(s, 'Neurônios', nos.length); this.linha(s, 'Sinapses escritas', this.sinapses.filter((x) => x.escrita).length);
    this.linha(s, 'Sinapses aprendidas', this.sinapses.filter((x) => !x.escrita).length, null, 'cg-quente');
    this.linha(s, 'Isolados', nos.filter((n) => !n.grau).length);
    const g = this.secao(p, 'Regiões');
    for (const [nome, r] of Object.entries(REGIOES)) this.linha(g, `${nome} · ${r.lobo}`, nos.filter((n) => n.grupo === nome).length);
    const u = this.secao(p, 'Últimos alimentados');
    for (const n of [...nos].sort((a, b) => b.arquivo.stat.mtime - a.arquivo.stat.mtime).slice(0, 5)) this.linha(u, n.nome, haQuantoTempo(n.arquivo.stat.mtime), () => this.focar(n));
  }
  async pintarDir(n) {
    const vez = ++this.geracao, p = this.dir; if (!n) { p.hide(); return; }
    await this.plugin.indexado; if (vez !== this.geracao) return;
    p.empty(); p.show();
    p.createDiv({ cls: 'cg-fraco', text: n.grupo ? n.grupo + (REGIOES[n.grupo] ? ' · ' + REGIOES[n.grupo].lobo : '') : 'Sem região' });
    p.createEl('h2', { text: n.nome });
    const b = p.createDiv({ cls: 'cg-botoes' });
    b.createEl('button', { cls: 'cg-botao cg-forte', text: 'Abrir nota' }).addEventListener('click', () => this.abrirArquivo(n.arquivo));
    b.createEl('button', { cls: 'cg-botao', text: 'Fechar' }).addEventListener('click', () => this.focar(null));
    const viz = this.sinapses.filter((s) => s.a === n.id || s.b === n.id).sort((x, y) => y.peso - x.peso), c = this.secao(p, `Sinapses (${viz.length})`);
    if (!viz.length) c.createDiv({ cls: 'cg-vazio', text: 'Nenhuma ainda. Veja as sugestões abaixo.' });
    for (const s of viz.slice(0, 12)) { const o = s.a === n.id ? s.nb : s.na; this.linha(c, o.nome, Math.round(s.peso * 100) + '%', () => this.focar(o), s.escrita ? '' : 'cg-quente'); }
    const doc = this.plugin.rede.docs.get(n.id); if (!doc) return;
    const ja = new Set([n.id, ...viz.filter((s) => s.escrita).map((s) => (s.a === n.id ? s.b : s.a))]);
    const sug = this.plugin.rede.semelhantes(doc.v, 4, ja).filter((x) => this.porId.has(x.c)), g = this.secao(p, 'Sinapses sugeridas');
    if (!sug.length) g.createDiv({ cls: 'cg-vazio', text: 'Nada parecido por enquanto.' });
    for (const x of sug) {
      const o = this.porId.get(x.c), l = g.createDiv({ cls: 'cg-sugestao' });
      this.linha(l, o.nome, Math.round(x.s * 100) + '%', () => this.focar(o));
      l.createEl('button', { cls: 'cg-botao', text: 'Conectar', attr: { 'aria-label': 'Conectar com ' + o.nome } }).addEventListener('click', async (e) => {
        e.currentTarget.disabled = true; await this.plugin.conectar(n.arquivo, [o.arquivo]); new Notice(`${n.nome} ligado a ${o.nome}`);
      });
    }
  }
}

module.exports = class CerebroNeural extends Plugin {
  async onload() {
    const d = (await this.loadData()) || {}; this.cfg = Object.assign({ abrirAoIniciar: true, girar: true, qualidade: 'normal' }, d.cfg);
    this.rede = new Rede(this.app, d); this.indexado = Promise.resolve();
    this.salvar = debounce(() => this.saveData({ cfg: this.cfg, ...this.rede.dados() }), 1200, true);
    this.agendar = debounce(() => this.reconstruir(), 350, true);
    this.registerView(TIPO, (f) => new VistaCerebro(f, this));
    this.addRibbonIcon('brain', 'Abrir Cérebro', () => abrirVista(this.app, TIPO));
    this.addCommand({ id: 'abrir', name: 'Abrir visualização', callback: () => abrirVista(this.app, TIPO) });
    this.addSettingTab(new AbaAjustes(this.app, this));
    this.app.workspace.onLayoutReady(async () => {
      const { workspace, vault, metadataCache } = this.app;
      this.registerEvent(workspace.on('file-open', (f) => { if (f instanceof TFile && f.extension === 'md' && !ignorado(f.path)) { this.rede.disparar(f.path); this.salvar(); this.agendar(); } }));
      this.registerEvent(metadataCache.on('resolved', () => this.agendar()));
      this.registerEvent(vault.on('create', () => this.agendar()));
      this.registerEvent(vault.on('delete', (f) => { this.rede.esquecer(f.path); this.salvar(); this.agendar(); }));
      this.registerEvent(vault.on('rename', (f, velho) => { if (f instanceof TFile) { this.rede.renomear(velho, f.path); this.salvar(); } this.agendar(); }));
      await this.reconstruir(); if (this.cfg.abrirAoIniciar) await abrirVista(this.app, TIPO);
    });
  }
  async reconstruir() {
    this.indexado = this.rede.indexar(); await this.indexado;
    for (const l of this.app.workspace.getLeavesOfType(TIPO)) if (l.view instanceof VistaCerebro) l.view.atualizar();
  }
  onunload() { this.saveData({ cfg: this.cfg, ...this.rede.dados() }); }

  async conectar(arquivo, alvos) {
    const links = alvos.map((a) => '- ' + this.app.fileManager.generateMarkdownLink(a, arquivo.path)).join('\n');
    if (!links) return;
    await this.app.vault.process(arquivo, (txt) => {
      const m = /^## Sinapses[ \t]*$/m.exec(txt); if (!m) return txt.trimEnd() + '\n\n## Sinapses\n' + links + '\n';
      const i = m.index + m[0].length; return txt.slice(0, i) + '\n' + links + txt.slice(i);
    });
    for (const a of alvos) this.rede.fortalecer(arquivo.path, a.path, 0.3);
    this.salvar();
  }
  async alimentar(texto, regiao) {
    const { vault } = this.app; await this.rede.indexar();
    let titulo = nomeSeguro(texto.split('\n')[0].replace(/https?:\/\/(www\.)?/g, ''));
    if (titulo.length > 60) titulo = titulo.slice(0, 60).replace(/\s+\S*$/, '');
    if (!titulo) titulo = 'Nota ' + window.moment().format('YYYY-MM-DD HHmmss');
    const eixos = Object.keys(REGIOES).map((r) => `${r}/${r}.md`);
    const perto = this.rede.semelhantes(this.rede.vetor(texto, titulo), 3, new Set([...eixos, 'Comece aqui.md']));
    if (!regiao) { const p = perto[0] && perto[0].c.split('/')[0]; regiao = REGIOES[p] ? p : /https?:\/\//.test(texto) ? 'Referências' : 'Entrada'; }
    if (!vault.getAbstractFileByPath(regiao)) await vault.createFolder(regiao);
    let caminho = `${regiao}/${titulo}.md`;
    for (let i = 2; vault.getAbstractFileByPath(caminho); i++) caminho = `${regiao}/${titulo} ${i}.md`;
    const arquivo = await vault.create(normalizePath(caminho), `---\ncriado: ${dataHoje()}\n---\n\n${texto}\n`);
    const alvos = perto.map((x) => vault.getAbstractFileByPath(x.c)).filter((f) => f instanceof TFile), eixo = vault.getAbstractFileByPath(`${regiao}/${regiao}.md`);
    await this.conectar(arquivo, eixo instanceof TFile ? [...alvos, eixo] : alvos); this.rede.disparar(arquivo.path);
    return { arquivo, regiao, ligadas: alvos.map((f) => f.basename) };
  }
};
