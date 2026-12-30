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

/* ===== GALÁXIA ===== */
const TIPO = 'galaxia-projetos', RAIZ = 'Projetos';
/* A órbita mostra o status: quanto mais perto do centro, mais o projeto pede sua atenção. */
const STATUS = {
  'ativo': { nome: 'Ativo', raio: 1.05, cor: [1, 0.82, 0.42], css: '#ffd16b' },
  'ideia': { nome: 'Ideia', raio: 1.6, cor: [0.74, 0.64, 1], css: '#bda3ff' },
  'pausado': { nome: 'Pausado', raio: 2.1, cor: [0.56, 0.72, 1], css: '#8fb8ff' },
  'concluido': { nome: 'Concluído', raio: 2.6, cor: [0.5, 0.92, 0.72], css: '#80ebb8' },
};
function lerStatus(v) { const s = semAcento(String(v || '')); return STATUS[s] ? s : 'ativo'; }

function nuvensGalaxia(f) {
  const r = sorteio(771), estrelas = new Lote(9), poeira = new Lote(9), nevoa = new Lote(9);
  for (let i = 0; i < 2600 * f; i++) {
    const u = r() * 2 - 1, a = r() * 6.2831853, s = Math.sqrt(1 - u * u), d = 9 + r() * 14;
    estrelas.por(s * Math.cos(a) * d, u * d, s * Math.sin(a) * d, 0.82 + r() * 0.18, 0.84, 1, 0.35 + r() * 0.6, 0.025 + r() ** 3 * 0.07, r() * 6.28);
  }
  const grao = (raio, ang, alt, cor, alfa) => poeira.por(Math.cos(ang) * raio, alt, Math.sin(ang) * raio, cor[0], cor[1], cor[2], alfa, 0.008 + r() ** 3 * 0.022, r() * 6.28);
  /* anéis de poeira, um por órbita */
  for (const [qtd, st] of [[11000, 'ativo'], [9000, 'ideia'], [9000, 'pausado'], [12000, 'concluido']]) {
    const o = STATUS[st];
    for (let i = 0; i < qtd * f; i++) {
      const a = r() * 6.2831853, dens = 0.5 + 0.5 * Math.sin(a * 2 + o.raio * 3); if (r() > 0.25 + 0.75 * dens) continue;
      const m = 0.55 + 0.45 * r(); grao(o.raio + gauss(r) * 0.07, a, gauss(r) * 0.03, o.cor.map((c) => c * m + (1 - m) * 0.9), 0.35 + r() * 0.65);
    }
  }
  /* dois braços espirais */
  for (let i = 0; i < 15000 * f; i++) {
    const q = Math.sqrt(r()), raio = 0.35 + q * 2.7, a = q * 5.2 + (r() < 0.5 ? 0 : Math.PI) + gauss(r) * 0.22;
    grao(raio, a, gauss(r) * 0.05, [0.86, 0.8, 1], 0.2 + r() * 0.5);
  }
  for (let i = 0; i < 170; i++) {
    const raio = 0.5 + r() * 2.9, a = r() * 6.2831853, quente = r() < 0.35, c = quente ? [0.6, 0.42, 0.3] : [0.34, 0.26, 0.62];
    nevoa.por(Math.cos(a) * raio, gauss(r) * 0.12, Math.sin(a) * raio, c[0], c[1], c[2], 0.035 + r() * 0.05, 0.7 + r() * 1.1, r() * 6.28);
  }
  return { estrelas, poeira, nevoa };
}

class VistaGalaxia extends VistaBase {
  constructor(folha, plugin) { super(folha); this.plugin = plugin; }
  getViewType() { return TIPO; }
  getDisplayText() { return 'Galáxia'; }
  getIcon() { return 'orbit'; }
  async onOpen() {
    this.montarBase('cg-galaxia', 'Buscar projeto ou nota  /');
    this.projetos = []; this.ligacoes = []; this.sel = null; this.projSel = null; this.filtro = null; this.tour = false; this.geracao = 0;
    this.cena = new Cena(this.palco, {
      camera: { yaw: 0.5, pitch: 0.5, dist: 5.9, min: 0.5, max: 12, giro: 0.025 }, modoNo: 1, fundo: [0.016, 0.012, 0.03],
      fonte: FONTE, desvio: () => this.desvioPaineis(), corSub: '#c4bfd8', corFoco: '#ffd98a',
      aoQuadro: (t, dt) => this.quadro(t, dt), aoClicar: (n) => { this.pararTour(); this.focar(n); }, aoAbrir: (n) => this.abrirArquivo(n.arquivo),
    });
    if (!this.cena.ok) return;
    this.cena.girar = this.plugin.cfg.girar;
    const n = nuvensGalaxia(FATOR[this.plugin.cfg.qualidade] || 1);
    this.cena.addNuvem(n.nevoa, { modo: 2, gira: 0.02, pisca: 0.1, fundo: 1 });
    this.cena.addNuvem(n.estrelas, { modo: 1, pisca: 0.5, fundo: 1 });
    this.cena.addNuvem(n.poeira, { modo: 1, gira: 0.02, pisca: 0.35, fundo: 0.5 });
    const rel = this.raiz.createDiv({ cls: 'cg-relogio' }), bater = () => rel.setText('AO VIVO ' + window.moment().format('HH:mm:ss'));
    bater(); this.registerInterval(window.setInterval(bater, 1000));
    const d = this.pe.createDiv({ cls: 'cg-dicas' });
    for (const t of ['Arraste: orbitar', 'Roda: zoom', 'Clique: visitar', 'Duplo clique: abrir']) d.createSpan({ text: t });
    this.botaoGiro(d);
    this.bTour = d.createEl('button', { cls: 'cg-botao', text: 'Iniciar tour' });
    this.bTour.addEventListener('click', () => (this.tour ? this.pararTour() : this.iniciarTour()));
    this.atualizar();
  }
  iniciarTour() { if (!this.projetos.length) return; this.tour = true; this.tourT = 99; this.tourI = -1; this.bTour.setText('Parar tour'); }
  pararTour() { this.tour = false; this.bTour.setText('Iniciar tour'); }

  atualizar() {
    if (!this.cena || !this.cena.ok) return;
    const { projetos, soltas } = this.plugin.coletar(), nos = []; this.projetos = projetos;
    const porOrbita = {}; for (const p of projetos) (porOrbita[p.status] = porOrbita[p.status] || []).push(p);
    for (const [st, lista] of Object.entries(porOrbita)) lista.forEach((p, i) => {
      p.ang = i / lista.length * 6.2831853 + STATUS[st].raio * 2.1; p.raio = STATUS[st].raio; p.cor = STATUS[st].cor;
      const no = { id: p.caminho, tipo: 'projeto', projeto: p, arquivo: p.principal, nome: p.nome, grupo: STATUS[st].nome, sub: `${STATUS[st].nome.toUpperCase()} · ${p.notas.length} ${p.notas.length === 1 ? 'NOTA' : 'NOTAS'}`, prio: 3, tam: 0.16 + Math.min(0.08, p.notas.length * 0.005) };
      p.no = no; nos.push(no);
      const outras = p.notas.filter((f) => f !== p.principal);
      outras.forEach((f, k) => {
        const r = sorteio(hash(f.path)), d = 0.17 + 0.05 * Math.sqrt(k), y = outras.length > 1 ? 1 - 2 * (k + 0.5) / outras.length : 0.3, s = Math.sqrt(1 - y * y), a = k * 2.39996;
        nos.push({ id: f.path, tipo: 'nota', projeto: p, arquivo: f, nome: f.basename, grupo: p.nome, sub: '', prio: 0, tam: 0.07, orb: d * (0.9 + 0.2 * r()), oy: y, os: s, oa: a });
      });
    });
    soltas.forEach((f, i) => {
      const r = sorteio(hash(f.path)), central = f.path === 'Central.md';
      nos.push({ id: f.path, tipo: 'solta', arquivo: f, nome: f.basename, grupo: central ? 'Centro' : f.parent && f.parent.name || 'Sem projeto', sub: central ? `${projetos.length} PROJETOS` : 'SEM PROJETO', prio: central ? 4 : soltas.length < 8 ? 1 : 0, tam: central ? 0.2 : 0.045, central, ang: i / Math.max(1, soltas.length) * 6.28 + r(), raio: 0.52 + r() * 0.12, alt: gauss(r) * 0.05 });
    });
    this.cena.nos = nos; this.cena.sobre = null; this.porId = new Map(nos.map((n) => [n.id, n]));
    /* o projeto é representado pela nota principal */
    const ponta = new Map(nos.filter((n) => n.arquivo).map((n) => [n.arquivo.path, n])), links = this.app.metadataCache.resolvedLinks, vistos = new Set(); this.ligacoes = [];
    for (const [c, a] of ponta) for (const alvo of Object.keys(links[c] || {})) {
      const b = ponta.get(alvo); if (!b || b === a) continue;
      const k = a.id < b.id ? a.id + '|' + b.id : b.id + '|' + a.id; if (vistos.has(k)) continue;
      vistos.add(k); this.ligacoes.push({ a, b, dentro: a.projeto && a.projeto === b.projeto });
    }
    this.focar(this.porId.get(this.sel) || null, true); this.pintarEsq();
  }
  buscar(q) {
    return this.cena.nos.filter((n) => semAcento(n.nome + ' ' + n.grupo).includes(q))
      .sort((a, b) => (semAcento(b.nome).includes(q) - semAcento(a.nome).includes(q)) || (b.tipo === 'projeto') - (a.tipo === 'projeto'));
  }
  focar(n, quieto) {
    this.sel = n ? n.id : null; this.cena.selecionado = n || null; this.projSel = n && n.projeto || null;
    for (const x of this.cena.nos) {
      x.apagado = this.projSel ? x.projeto !== this.projSel : !!this.filtro && !(x.projeto && x.projeto.status === this.filtro);
      if (x.tipo === 'nota') x.prio = this.projSel && x.projeto === this.projSel ? 1 : 0;
    }
    if (!quieto) this.cena.meta.dist = n && !n.central ? 1.45 : this.cena.op.camera.dist;
    this.pintarDir(n);
  }
  quadro(t, dt) {
    const c = this.cena;
    if (this.tour) { this.tourT += dt; if (this.tourT > 7) { this.tourT = 0; this.tourI = (this.tourI + 1) % this.projetos.length; this.focar(this.projetos[this.tourI].no); } }
    for (const n of c.nos) {
      if (n.tipo === 'nota') {
        const p = n.projeto.no, a = n.oa + t * 0.12; n.x = p.x + Math.cos(a) * n.os * n.orb; n.y = p.y + n.oy * n.orb; n.z = p.z + Math.sin(a) * n.os * n.orb;
      } else if (n.central) { n.x = n.y = n.z = 0; } else {
        const o = n.projeto || n, a = o.ang + t * 0.02 / (0.4 + o.raio); n.x = Math.cos(a) * o.raio; n.z = Math.sin(a) * o.raio; n.y = n.alt || 0;
      }
    }
    const alvo = c.selecionado && !c.selecionado.central ? c.selecionado : null; c.meta.alvo = alvo ? [alvo.x, alvo.y, alvo.z] : [0, 0, 0];
    /* sol em globo de arame */
    const R = 0.21, giro = t * 0.1, ouro = [0.86, 0.8, 0.95], na = 28;
    for (let i = 1; i < 8; i++) { const fi = i / 8 * Math.PI, y = Math.cos(fi) * R, s = Math.sin(fi) * R; for (let k = 0; k < na; k++) { const a = k / na * 6.2832, b = (k + 1) / na * 6.2832; c.reta([Math.cos(a) * s, y, Math.sin(a) * s], [Math.cos(b) * s, y, Math.sin(b) * s], ouro, 0.22); } }
    for (let i = 0; i < 12; i++) { const a = i / 12 * 6.2832 + giro; for (let k = 0; k < 14; k++) { const f = k / 14 * Math.PI, g = (k + 1) / 14 * Math.PI; c.reta([Math.cos(a) * Math.sin(f) * R, Math.cos(f) * R, Math.sin(a) * Math.sin(f) * R], [Math.cos(a) * Math.sin(g) * R, Math.cos(g) * R, Math.sin(a) * Math.sin(g) * R], ouro, 0.22); } }
    /* órbitas em uso */
    for (const [st, o] of Object.entries(STATUS)) {
      if (!this.projetos.some((p) => p.status === st)) continue;
      for (let k = 0; k < 120; k++) { const a = k / 120 * 6.2832, b = (k + 1) / 120 * 6.2832; c.reta([Math.cos(a) * o.raio, 0, Math.sin(a) * o.raio], [Math.cos(b) * o.raio, 0, Math.sin(b) * o.raio], o.cor, this.filtro && this.filtro !== st ? 0.04 : 0.16); }
    }
    for (const l of this.ligacoes) {
      const a = [l.a.x, l.a.y, l.a.z], b = [l.b.x, l.b.y, l.b.z], perto = this.sel && (l.a.id === this.sel || l.b.id === this.sel), apaga = l.a.apagado && l.b.apagado;
      if (l.dentro) c.reta(a, b, l.a.projeto.cor, apaga ? 0.06 : perto ? 0.7 : 0.35);
      else c.arco(a, [(a[0] + b[0]) / 2, 0.35, (a[2] + b[2]) / 2], [0.8, 0.76, 1], apaga ? 0.04 : perto ? 0.6 : 0.16);
    }
    for (const n of c.nos) {
      const cor = n.projeto ? n.projeto.cor : [0.95, 0.95, 1], k = n.id === this.sel ? 1.35 : 1;
      c.ponto(n.x, n.y, n.z, cor, n.apagado ? 0.25 : n.central ? 0.5 : 1, n.tam * k, hash(n.id) % 6);
    }
  }
  pintarEsq() {
    const p = this.esq, ps = this.projetos; p.empty();
    const s = this.secao(p, 'Galáxia'), soma = (k) => ps.reduce((x, y) => x + y[k], 0);
    this.linha(s, 'Projetos', ps.length); this.linha(s, 'Notas', this.cena.nos.length); this.linha(s, 'Tarefas abertas', soma('abertas')); this.linha(s, 'Tarefas feitas', soma('feitas'));
    const o = this.secao(p, 'Órbitas');
    for (const [st, d] of Object.entries(STATUS)) {
      const l = this.linha(o, d.nome, ps.filter((x) => x.status === st).length, () => { this.filtro = this.filtro === st ? null : st; this.focar(null); this.pintarEsq(); }, this.filtro === st ? 'cg-ativo' : '');
      l.setAttr('aria-pressed', String(this.filtro === st)); l.style.setProperty('--cor', d.css); l.addClass('cg-ponto');
    }
    const g = this.secao(p, 'Projetos');
    for (const x of ps.filter((y) => !this.filtro || y.status === this.filtro)) {
      const total = x.abertas + x.feitas, l = this.linha(g, x.nome, total ? Math.round(x.feitas / total * 100) + '%' : '–', () => { this.pararTour(); this.focar(x.no); }, 'cg-ponto');
      l.style.setProperty('--cor', STATUS[x.status].css);
    }
    if (!ps.length) g.createDiv({ cls: 'cg-vazio', text: 'Crie o primeiro projeto para acender uma estrela.' });
    p.createEl('button', { cls: 'cg-botao cg-forte cg-largo', text: 'Novo projeto' }).addEventListener('click', () => new ModalProjeto(this.app, this.plugin, (c) => { this.sel = c; this.plugin.agendar(); }).open());
  }
  async pintarDir(n) {
    const vez = ++this.geracao, d = this.dir; if (!n) { d.hide(); return; }
    const p = n.projeto, tarefas = p ? await this.plugin.tarefas(p) : []; if (vez !== this.geracao) return;
    d.empty(); d.show();
    d.createDiv({ cls: 'cg-fraco', text: n.tipo === 'nota' ? p.nome : n.tipo === 'projeto' ? 'Projeto' : n.grupo }); d.createEl('h2', { text: n.nome });
    const b = d.createDiv({ cls: 'cg-botoes' });
    if (n.arquivo) b.createEl('button', { cls: 'cg-botao cg-forte', text: 'Abrir nota' }).addEventListener('click', () => this.abrirArquivo(n.arquivo));
    b.createEl('button', { cls: 'cg-botao', text: 'Visão geral' }).addEventListener('click', () => { this.pararTour(); this.focar(null); });
    if (!p) return;
    const s = this.secao(d, 'Situação');
    if (p.principal) {
      const l = s.createDiv({ cls: 'cg-linha' }); l.createSpan({ cls: 'cg-nome', text: 'Status' });
      const sel = l.createEl('select', { cls: 'dropdown', attr: { 'aria-label': 'Status do projeto' } });
      for (const [k, v] of Object.entries(STATUS)) sel.createEl('option', { text: v.nome, attr: { value: k } });
      sel.value = p.status; sel.addEventListener('change', () => this.app.fileManager.processFrontMatter(p.principal, (m) => { m.status = sel.value; }));
    }
    if (p.area) this.linha(s, 'Área', p.area); if (p.prazo) this.linha(s, 'Prazo', p.prazo);
    if (p.proxima) { s.createDiv({ cls: 'cg-fraco', text: 'Próxima ação' }); s.createDiv({ cls: 'cg-proxima', text: p.proxima }); }
    const t = this.secao(d, `Tarefas abertas (${tarefas.length})`); if (!tarefas.length) t.createDiv({ cls: 'cg-vazio', text: 'Nenhuma tarefa aberta.' });
    for (const x of tarefas.slice(0, 10)) {
      const l = t.createEl('label', { cls: 'cg-tarefa' }), k = l.createEl('input', { attr: { type: 'checkbox' } }); l.createSpan({ text: x.texto });
      k.addEventListener('change', async () => { k.disabled = true; if (!await this.plugin.concluir(x)) { new Notice('A nota mudou. Abra-a para marcar a tarefa.'); this.plugin.agendar(); } });
    }
    const g = this.secao(d, `Notas (${p.notas.length})`);
    for (const f of [...p.notas].sort((a, c) => c.stat.mtime - a.stat.mtime).slice(0, 12)) this.linha(g, f.basename, haQuantoTempo(f.stat.mtime), () => this.abrirArquivo(f));
  }
}

class ModalProjeto extends Modal {
  constructor(app, plugin, pronto) { super(app); this.plugin = plugin; this.pronto = pronto; }
  onOpen() {
    this.titleEl.setText('Novo projeto'); const v = { nome: '', status: 'ativo', area: '', proxima: '' }, c = this.contentEl;
    const criar = async () => {
      try { const caminho = await this.plugin.criarProjeto(v); this.close(); this.pronto(caminho); } catch (e) { new Notice(e.message); }
    };
    const texto = (nome, k, dica) => new Setting(c).setName(nome).addText((t) => { t.setPlaceholder(dica).onChange((x) => { v[k] = x; }); t.inputEl.addEventListener('keydown', (e) => { if (e.key === 'Enter') { e.preventDefault(); criar(); } }); });
    texto('Nome', 'nome', 'Ex.: Site novo');
    new Setting(c).setName('Status').addDropdown((d) => { for (const [k, s] of Object.entries(STATUS)) d.addOption(k, s.nome); d.setValue(v.status).onChange((x) => { v.status = x; }); });
    texto('Área', 'area', 'Ex.: Trabalho, estudo, pessoal'); texto('Próxima ação', 'proxima', 'O menor passo possível');
    new Setting(c).addButton((b) => b.setButtonText('Criar projeto').setCta().onClick(criar));
  }
  onClose() { this.contentEl.empty(); }
}

module.exports = class GalaxiaProjetos extends Plugin {
  async onload() {
    const d = (await this.loadData()) || {}; this.cfg = Object.assign({ abrirAoIniciar: true, girar: true, qualidade: 'normal' }, d.cfg);
    this.salvar = debounce(() => this.saveData({ cfg: this.cfg }), 800, true); this.agendar = debounce(() => this.atualizar(), 350, true);
    this.registerView(TIPO, (f) => new VistaGalaxia(f, this));
    this.addRibbonIcon('orbit', 'Abrir Galáxia', () => abrirVista(this.app, TIPO));
    this.addCommand({ id: 'abrir', name: 'Abrir visualização', callback: () => abrirVista(this.app, TIPO) });
    this.addCommand({ id: 'novo-projeto', name: 'Novo projeto', callback: () => new ModalProjeto(this.app, this, () => this.agendar()).open() });
    this.addSettingTab(new AbaAjustes(this.app, this));
    this.app.workspace.onLayoutReady(async () => {
      const { vault, metadataCache } = this.app;
      this.registerEvent(metadataCache.on('resolved', () => this.agendar())); this.registerEvent(metadataCache.on('changed', () => this.agendar()));
      for (const e of ['create', 'delete', 'rename']) this.registerEvent(vault.on(e, () => this.agendar()));
      this.atualizar(); if (this.cfg.abrirAoIniciar) await abrirVista(this.app, TIPO);
    });
  }
  atualizar() { for (const l of this.app.workspace.getLeavesOfType(TIPO)) if (l.view instanceof VistaGalaxia) l.view.atualizar(); }

  /* Cada pasta dentro de Projetos/ é um projeto; uma nota solta ali também vale como projeto. */
  coletar() {
    const todos = this.app.vault.getMarkdownFiles().filter((f) => !ignorado(f.path)), mapa = new Map(), soltas = [];
    for (const f of todos) {
      const p = f.path.split('/'); if (p[0] !== RAIZ || p.length < 2) { soltas.push(f); continue; }
      const nome = p.length === 2 ? f.basename : p[1], k = RAIZ + '/' + nome;
      if (!mapa.has(k)) mapa.set(k, { caminho: k, nome, notas: [], abertas: 0, feitas: 0 });
      mapa.get(k).notas.push(f);
    }
    const projetos = [...mapa.values()].sort((a, b) => a.nome.localeCompare(b.nome, 'pt-BR'));
    for (const p of projetos) {
      p.principal = p.notas.find((f) => f.basename === p.nome) || p.notas[0];
      const c = this.app.metadataCache.getFileCache(p.principal), m = (c && c.frontmatter) || {};
      p.status = lerStatus(m.status); p.area = m.area ? String(m.area) : ''; p.prazo = m.prazo ? String(m.prazo) : ''; p.proxima = m.proxima ? String(m.proxima) : '';
      for (const f of p.notas) for (const i of (this.app.metadataCache.getFileCache(f) || {}).listItems || []) if (i.task !== undefined) p[i.task === ' ' ? 'abertas' : 'feitas']++;
    }
    return { projetos, soltas };
  }
  async tarefas(p) {
    const r = [];
    for (const f of p.notas) {
      const itens = ((this.app.metadataCache.getFileCache(f) || {}).listItems || []).filter((i) => i.task === ' '); if (!itens.length) continue;
      const linhas = (await this.app.vault.cachedRead(f)).split('\n');
      for (const i of itens) {
        const n = i.position.start.line, bruto = linhas[n] || '', m = /^\s*(?:[-*+]|\d+[.)])\s+\[ \]\s*(.*)$/.exec(bruto);
        if (m && m[1].trim()) r.push({ arquivo: f, linha: n, bruto, texto: m[1].replace(/\[\[([^\]|]+\|)?([^\]]+)\]\]/g, '$2').replace(/\[([^\]]+)\]\([^)]*\)/g, '$1').trim() });
      }
    }
    return r;
  }
  async concluir(t) {
    let ok = false;
    await this.app.vault.process(t.arquivo, (txt) => {
      const l = txt.split('\n'); if (l[t.linha] !== t.bruto) return txt;
      l[t.linha] = t.bruto.replace('[ ]', '[x]'); ok = true; return l.join('\n');
    });
    return ok;
  }
  async criarProjeto(v) {
    const { vault } = this.app, nome = nomeSeguro(v.nome); if (!nome) throw new Error('Dê um nome ao projeto.');
    const pasta = `${RAIZ}/${nome}`; if (vault.getAbstractFileByPath(pasta) || vault.getAbstractFileByPath(pasta + '.md')) throw new Error('Já existe um projeto com esse nome.');
    if (!vault.getAbstractFileByPath(RAIZ)) await vault.createFolder(RAIZ);
    await vault.createFolder(pasta); const j = JSON.stringify;
    await vault.create(`${pasta}/${nome} - Tarefas.md`, `# Tarefas de ${nome}\n\nProjeto: [[${nome}]]\n\n- [ ] ${v.proxima.trim() || 'Definir a próxima ação'}\n`);
    await vault.create(`${pasta}/${nome} - Decisões.md`, `# Decisões de ${nome}\n\nProjeto: [[${nome}]]\n\n| Data | Decisão | Por quê |\n| --- | --- | --- |\n`);
    await vault.create(`${pasta}/${nome}.md`, `---\nstatus: ${v.status}\narea: ${j(v.area.trim())}\nprazo:\nproxima: ${j(v.proxima.trim())}\ncriado: ${dataHoje()}\n---\n\n# ${nome}\n\n## Objetivo\n\n\n## Notas do projeto\n- [[${nome} - Tarefas]]\n- [[${nome} - Decisões]]\n`);
    return pasta;
  }
};
