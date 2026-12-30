// Relatório numa página (28/12/2026): um arquivo HTML só, que abre em qualquer navegador e funciona sem internet.
// Quem usa: o painel de quem não tem o Power BI (PowerBiTela.cs) e o relatório da temperatura do mundo (Mundo.cs).
// Todo gráfico tem o valor ao passar o mouse (e pelas setas do teclado), a tabela com os números embaixo e versão escura.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Web.Script.Serialization;

public static class Relatorio
{
    static readonly CultureInfo Pt = CultureInfo.GetCultureInfo("pt-BR");
    public class Serie { public string Nome = ""; public double?[] Y; public double?[] Baixo, Alto; public int Cor = 1; public bool Referencia, Pontilhada; }
    public static string E(string s) { return System.Security.SecurityElement.Escape(s ?? "") ?? ""; }
    static string Json(object o) { return new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(o).Replace("</", "<\\/"); }
    public static string Valor(double? v, string f) { if (v == null) return "—"; double x = v.Value; return f == "R$" ? (x < 0 ? "-" : "") + "R$ " + Math.Abs(x).ToString("#,0.00", Pt) : f == "C" ? x.ToString("0.00", Pt) + " °C" : f == "+C" ? (x > 0 ? "+" : "") + x.ToString("0.00", Pt) + " °C" : f == "%" ? (x * 100).ToString("0.0", Pt) + "%" : x.ToString(Math.Abs(x - Math.Round(x)) < 1e-9 ? "#,0" : "#,0.00", Pt); }

    public static string Quadro(string classe, string dentro) { return "<section class='quadro " + classe + "'>" + dentro + "</section>"; }
    public static string Numero(string rotulo, string valor, string embaixo, string classe = "t") { return Quadro(classe + " numero", "<div class='r'>" + E(rotulo) + "</div><div class='v'>" + E(valor) + "</div>" + (string.IsNullOrEmpty(embaixo) ? "" : "<div class='d'>" + embaixo + "</div>")); } // embaixo já vem em HTML
    static string Titulo(string t, string sub) { return "<h2>" + E(t) + "</h2>" + (string.IsNullOrEmpty(sub) ? "" : "<p class='leg'>" + E(sub) + "</p>"); }
    static string Tabela(IEnumerable<string> cab, IEnumerable<IEnumerable<string>> linhas) { return "<details><summary>Ver os números</summary><div class='rola'><table><thead><tr>" + string.Concat(cab.Select(c => "<th>" + E(c) + "</th>")) + "</tr></thead><tbody>" + string.Concat(linhas.Select(l => "<tr>" + string.Concat(l.Select(v => "<td>" + E(v) + "</td>")) + "</tr>")) + "</tbody></table></div></details>"; }
    // corte: onde o que já aconteceu termina e a projeção começa. marcas: índice, texto, embaixo?
    public static string Linhas(string classe, string titulo, string sub, IList<string> x, IList<Serie> s, string formato, bool doZero = false, int corte = -1, string corteNome = null, IList<object[]> marcas = null, IList<string> nomes = null, int passo = 0, int alto = 300)
    {
        var d = new Dictionary<string, object> { { "titulo", titulo }, { "x", x }, { "fmt", formato }, { "zero", doZero }, { "alto", alto }, { "series", s.Select(q => { var o = new Dictionary<string, object> { { "n", q.Nome }, { "y", q.Y }, { "c", q.Cor } }; if (q.Baixo != null) { o["lo"] = q.Baixo; o["hi"] = q.Alto; } if (q.Referencia) o["ref"] = true; if (q.Pontilhada) o["pont"] = true; return (object)o; }).ToList() } };
        if (corte >= 0) { d["corte"] = corte; d["corteNome"] = corteNome ?? ""; } if (marcas != null) d["marcas"] = marcas.Select(m => new Dictionary<string, object> { { "i", m[0] }, { "t", m[1] }, { "baixo", m.Length > 2 && (bool)m[2] }, { "s", m.Length > 3 ? m[3] : 0 } }).ToList(); if (nomes != null) d["nomes"] = nomes; if (passo > 0) d["passo"] = passo;
        return Quadro(classe, Titulo(titulo, sub) + "<div class='grafico'><script type='application/json'>" + Json(d) + "</script></div>" + Tabela(new[] { "" }.Concat(s.SelectMany(q => q.Baixo != null ? new[] { q.Nome, "de", "até" } : new[] { q.Nome })), Enumerable.Range(0, x.Count).Select(i => new[] { nomes != null ? nomes[i] : x[i] }.Concat(s.SelectMany(q => q.Baixo != null ? new[] { Valor(q.Y[i], formato), Valor(q.Baixo[i], formato), Valor(q.Alto[i], formato) } : new[] { Valor(q.Y[i], formato) })))));
    }
    public static string Barras(string classe, string titulo, string sub, IList<KeyValuePair<string, double>> itens, string formato, int max = 12)
    {
        double soma = itens.Sum(i => i.Value); var l = itens.OrderByDescending(i => i.Value).ToList(); var v = l.Take(l.Count > max ? max - 1 : max).ToList(); if (l.Count > max) v.Add(new KeyValuePair<string, double>("Outros (" + (l.Count - max + 1) + ")", l.Skip(max - 1).Sum(i => i.Value)));
        var d = new Dictionary<string, object> { { "titulo", titulo }, { "fmt", formato }, { "soma", soma }, { "itens", v.Select((i, k) => new Dictionary<string, object> { { "n", i.Key }, { "v", Math.Round(i.Value, 6) }, { "f", k == 0 } }).ToList() } };
        return Quadro(classe, Titulo(titulo, sub) + "<div class='grafico'><script type='application/json'>" + Json(d) + "</script></div>" + Tabela(new[] { "", "Valor", "Parte do total" }, l.Select(i => new[] { i.Key, Valor(i.Value, formato), soma == 0 ? "—" : (i.Value / soma * 100).ToString("0.0", Pt) + "%" })));
    }
    public static string Lista(string classe, string titulo, IEnumerable<string> html) { return Quadro(classe, "<h2>" + E(titulo) + "</h2><ul>" + string.Concat(html.Select(x => "<li>" + x + "</li>")) + "</ul>"); }
    public static string Pagina(string titulo, string sub, string quadros, string rodape) { return "<!DOCTYPE html><html lang='pt-BR'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1'><title>" + E(titulo) + "</title><style>" + Css + "</style></head><body><main><h1>" + E(titulo) + "</h1><p class='sub'>" + E(sub) + "</p><div class='quadros'>" + quadros + "</div><footer>" + rodape + "</footer></main><script>" + Js + "</script></body></html>"; }
    public static void Salva(string arquivo, string html) { File.WriteAllText(arquivo, html, new UTF8Encoding(false)); }

    const string Css = @"
:root{color-scheme:light;--fundo:#f6f4ef;--papel:#ffffff;--tinta:#191919;--tinta2:#5f5f5f;--fio:#e3e3e3;--c1:#257de0;--c2:#f47230;--c3:#00b894;--claro:#9dc8f7;--forte:#2370cd;--certo:#006c10;--aviso:#8a5a00}
@media(prefers-color-scheme:dark){:root{color-scheme:dark;--fundo:#111111;--papel:#191919;--tinta:#efefef;--tinta2:#a8a8a8;--fio:#333333;--c1:#338ced;--c2:#e76624;--c3:#00a888;--claro:#1757ac;--forte:#519ced;--certo:#4ecb62;--aviso:#fbb315}}
*{box-sizing:border-box}body{margin:0;background:var(--fundo);color:var(--tinta);font:15px/1.5 'Segoe UI',system-ui,sans-serif}main{max-width:1080px;margin:0 auto;padding:36px 20px 56px}
h1{font-size:28px;line-height:1.2;margin:0 0 6px;text-wrap:balance}h2{font-size:16px;margin:0 0 2px}.sub{color:var(--tinta2);margin:0 0 22px;max-width:70ch}.leg{color:var(--tinta2);font-size:13.5px;margin:0 0 10px}
.quadros{display:grid;grid-template-columns:repeat(12,1fr);gap:14px}.quadro{grid-column:span 12;background:var(--papel);border:1px solid var(--fio);border-radius:10px;padding:18px 20px;min-width:0}@media(min-width:760px){.m{grid-column:span 6}.t{grid-column:span 4}}
.numero .v{font-size:32px;font-weight:600;line-height:1.2}.numero .r{color:var(--tinta2);font-size:13.5px}.numero .d{color:var(--tinta2);font-size:13.5px;margin-top:4px}
.certo{color:var(--certo);font-weight:600}.aviso{color:var(--aviso);font-weight:600}.grafico{width:100%;overflow-x:auto}.grafico svg{display:block}
.grade{stroke:var(--fio);stroke-width:1}.base{stroke:var(--tinta2);stroke-width:1}.eixo{fill:var(--tinta2);font-size:12px}.nome{fill:var(--tinta);font-size:13px}.rotulo{fill:var(--tinta);font-size:12.5px;font-weight:600;font-variant-numeric:tabular-nums}
.traco{fill:none;stroke-width:2;stroke-linejoin:round;stroke-linecap:round}.traco.pont{stroke-dasharray:1 5}.ref{fill:none;stroke-width:1.5;stroke-dasharray:6 4;stroke:var(--tinta2)}.traco.c1,.mira{stroke:var(--c1)}.traco.c2{stroke:var(--c2)}.traco.c3{stroke:var(--c3)}.mira,.corte{stroke:var(--tinta2);stroke-width:1}
.ponto{stroke:var(--papel);stroke-width:2}.ponto.c1{fill:var(--c1)}.ponto.c2{fill:var(--c2)}.ponto.c3{fill:var(--c3)}.faixa{opacity:.16}.faixa.c1{fill:var(--c1)}.faixa.c2{fill:var(--c2)}.faixa.c3{fill:var(--c3)}.barra.forte{fill:var(--forte)}.barra.fraca{fill:var(--claro)}
.legenda{display:flex;flex-wrap:wrap;gap:4px 18px;font-size:13px;margin-bottom:6px}.legenda i{display:inline-block;width:18px;height:0;border-top:2px solid;vertical-align:middle;margin-right:7px}i.c1{border-color:var(--c1)}i.c2{border-color:var(--c2)}i.c3{border-color:var(--c3)}i.ref{border-top-style:dashed;border-color:var(--tinta2)!important}i.pont{border-top-style:dotted}
.dica{display:none;position:fixed;z-index:9;pointer-events:none;background:var(--papel);color:var(--tinta);border:1px solid var(--fio);border-radius:8px;box-shadow:0 4px 18px rgba(0,0,0,.18);padding:8px 11px;font-size:13px;max-width:320px}.dica b{display:block;font-weight:400;color:var(--tinta2)}.dica i{display:inline-block;width:12px;border-top:2px solid;vertical-align:middle;margin-right:7px}.dica span{color:var(--tinta2)}
details{margin-top:12px;font-size:13.5px}summary{cursor:pointer;color:var(--tinta2)}.rola{overflow-x:auto;max-height:340px;margin-top:8px}table{border-collapse:collapse;font-variant-numeric:tabular-nums}th,td{padding:4px 14px 4px 0;text-align:right;border-bottom:1px solid var(--fio);white-space:nowrap}th:first-child,td:first-child{text-align:left}th{color:var(--tinta2);font-weight:600}
ul{margin:6px 0 0;padding-left:20px}li{margin:3px 0}a{color:var(--forte)}footer{color:var(--tinta2);font-size:13px;margin-top:22px}
";
    const string Js = @"
(function(){
var NS='http://www.w3.org/2000/svg';
function el(n,a,p,t){var e=document.createElementNS(NS,n);for(var k in a)e.setAttribute(k,a[k]);if(t!=null)e.textContent=t;if(p)p.appendChild(e);return e}
function nu(v,c){return v.toLocaleString('pt-BR',{minimumFractionDigits:c,maximumFractionDigits:c})}
function fmt(v,f){if(v==null)return 'sem dado';if(f=='R$')return (v<0?'-':'')+'R$ '+nu(Math.abs(v),2);if(f=='C')return nu(v,2)+' °C';if(f=='+C')return (v>0?'+':'')+nu(v,2)+' °C';if(f=='%')return nu(v*100,1)+'%';return nu(v,Math.abs(v-Math.round(v))<1e-9?0:2)}
function curto(v,f,q){if(f=='C'||f=='+C')return (f=='+C'&&v>0?'+':'')+nu(v,q)+' °C';var a=Math.abs(v),s=a>=1e6?nu(v/1e6,a%1e6?1:0)+' mi':a>=1e4?nu(v/1e3,a%1e3?1:0)+' mil':nu(v,q);return (f=='R$'?'R$ ':'')+s}
function passos(a,b,n){var r=(b-a)/n,p=Math.pow(10,Math.floor(Math.log(r)/Math.LN10)),k=r/p,s=(k<=1?1:k<=2?2:k<=2.5?2.5:k<=5?5:10)*p,o=[],v=Math.floor(a/s)*s;for(;v<b+s*.999;v+=s)o.push(Math.round(v/s)*s);o.casas=Math.max(0,-Math.floor(Math.log(s)/Math.LN10+1e-9)+(k>2&&k<=2.5?1:0));return o}
var dica=document.createElement('div');dica.className='dica';dica.setAttribute('role','status');document.body.appendChild(dica);
function mostra(ev,titulo,linhas){dica.textContent='';var h=document.createElement('b');h.textContent=titulo;dica.appendChild(h);linhas.forEach(function(l){var d=document.createElement('div');if(l.c){var i=document.createElement('i');i.className='c'+l.c;d.appendChild(i)}var v=document.createElement('strong');v.textContent=l.v;d.appendChild(v);if(l.n){var s=document.createElement('span');s.textContent=' '+l.n;d.appendChild(s)}dica.appendChild(d)});dica.style.display='block';var x=ev.clientX+14,y=ev.clientY+14,r=dica.getBoundingClientRect();if(x+r.width>innerWidth-8)x=ev.clientX-r.width-14;if(y+r.height>innerHeight-8)y=ev.clientY-r.height-14;dica.style.left=Math.max(4,x)+'px';dica.style.top=Math.max(4,y)+'px'}
function some(){dica.style.display='none'}
function larguraTexto(t){return t.length*7}
function linha(c,d){
 var W=Math.max(320,c.clientWidth),H=d.alto||300,un=d.fmt,ts=[],n=d.x.length;d.series.forEach(function(s){ts=ts.concat(s.y,s.lo||[],s.hi||[])});ts=ts.filter(function(v){return v!=null});
 var a=Math.min.apply(null,ts),b=Math.max.apply(null,ts);if(d.zero&&a>0)a=0;var ps=passos(a,b,5);a=Math.min(a,ps[0]);b=Math.max(b,ps[ps.length-1]);
 var fim=[];d.series.forEach(function(s){for(var i=n-1;i>=0;i--)if(s.y[i]!=null){fim.push({s:s,i:i});break}});var nomes=d.series.length>1&&W>520,mr=nomes?Math.max.apply(null,d.series.map(function(s){return larguraTexto(s.n)}))+18:16,ml=12+Math.max.apply(null,ps.map(function(p){return larguraTexto(curto(p,un,ps.casas))})),mt=14,mb=28;
 var X=function(i){return ml+(n<2?.5:i/(n-1))*(W-ml-mr)},Y=function(v){return mt+(b-v)/(b-a||1)*(H-mt-mb)},s=el('svg',{width:W,height:H,viewBox:'0 0 '+W+' '+H,role:'img','aria-label':d.titulo},c);
 ps.forEach(function(p){el('line',{x1:ml,x2:W-mr,y1:Y(p),y2:Y(p),'class':'grade'},s);el('text',{x:ml-8,y:Y(p)+4,'text-anchor':'end','class':'eixo'},s,curto(p,un,ps.casas))});
 var larg=Math.max.apply(null,d.x.map(function(x){return larguraTexto(String(x))}))+14,cada=Math.max(1,Math.ceil(n*larg/(W-ml-mr)));if(d.passo&&n>30)cada=Math.max(1,Math.ceil(cada/d.passo))*d.passo;for(var i=d.passo&&n>30?(d.passo-(parseInt(d.x[0],10)%d.passo))%d.passo:0;i<n;i+=cada)el('text',{x:X(i),y:H-8,'text-anchor':n>1&&i==0?'start':i==n-1?'end':'middle','class':'eixo'},s,d.x[i]);
 if(d.corte!=null){el('line',{x1:X(d.corte),x2:X(d.corte),y1:mt,y2:H-mb,'class':'corte'},s);if(W-mr-X(d.corte)>70)el('text',{x:X(d.corte)+6,y:H-mb-8,'class':'eixo'},s,d.corteNome||'')}
 d.series.forEach(function(q){if(!q.lo)return;var up='',dn='',on=false;for(var i=0;i<n;i++)if(q.hi[i]!=null){up+=(on?'L':'M')+X(i)+' '+Y(q.hi[i]);dn='L'+X(i)+' '+Y(q.lo[i])+dn;on=true}if(on)el('path',{d:up+dn+'Z','class':'faixa c'+q.c},s)});
 d.series.forEach(function(q){var p='',on=false;for(var i=0;i<n;i++){if(q.y[i]==null){on=false;continue}p+=(on?'L':'M')+X(i).toFixed(1)+' '+Y(q.y[i]).toFixed(1);on=true}el('path',{d:p,'class':(q.ref?'ref':'traco')+' c'+q.c+(q.pont?' pont':'')},s)});
 fim.forEach(function(f){if(!f.s.ref)el('circle',{cx:X(f.i),cy:Y(f.s.y[f.i]),r:4,'class':'ponto c'+f.s.c},s)});
 (d.marcas||[]).forEach(function(m){var v=d.series[m.s||0].y[m.i],x=X(m.i),fora=x>W-mr-60?'end':x<ml+60?'start':'middle';el('circle',{cx:x,cy:Y(v),r:5,'class':'ponto c'+d.series[m.s||0].c},s);el('text',{x:x,y:m.baixo?Y(v)+22:Y(v)-12,'text-anchor':fora,'class':'rotulo'},s,m.t)});
 if(nomes){var yy=fim.map(function(f){return {f:f,y:Y(f.s.y[f.i])}}).sort(function(p,q){return p.y-q.y});var junto=false;for(var k=1;k<yy.length;k++)if(yy[k].y-yy[k-1].y<15)junto=true;if(!junto)yy.forEach(function(o){el('text',{x:X(o.f.i)+9,y:o.y+4,'class':'rotulo'},s,o.f.s.n)})}
 var g=el('line',{y1:mt,y2:H-mb,'class':'mira',visibility:'hidden'},s),alvo=el('rect',{x:ml,y:0,width:W-ml-mr,height:H,fill:'transparent',tabindex:0},s),pos=n-1;
 function em(i,ev){pos=i;g.setAttribute('x1',X(i));g.setAttribute('x2',X(i));g.setAttribute('visibility','visible');mostra(ev,d.nomes?d.nomes[i]:d.x[i],d.series.filter(function(q){return q.y[i]!=null}).map(function(q){return {c:q.c,v:fmt(q.y[i],un)+(q.lo&&q.lo[i]!=null&&q.hi[i]-q.lo[i]>1e-9?' (de '+fmt(q.lo[i],un)+' a '+fmt(q.hi[i],un)+')':''),n:q.n}}))}
 alvo.addEventListener('mousemove',function(ev){var r=s.getBoundingClientRect(),i=Math.round((ev.clientX-r.left-ml)/(W-ml-mr)*(n-1));em(Math.max(0,Math.min(n-1,i)),ev)});alvo.addEventListener('mouseleave',function(){some();g.setAttribute('visibility','hidden')});alvo.addEventListener('blur',function(){some();g.setAttribute('visibility','hidden')});
 alvo.addEventListener('keydown',function(ev){if(ev.key!='ArrowLeft'&&ev.key!='ArrowRight')return;ev.preventDefault();var i=Math.max(0,Math.min(n-1,pos+(ev.key=='ArrowLeft'?-1:1))),r=s.getBoundingClientRect();em(i,{clientX:r.left+X(i),clientY:r.top+40})});
 if(d.series.length>1){var lg=document.createElement('div');lg.className='legenda';d.series.forEach(function(q){var o=document.createElement('span'),i=document.createElement('i');i.className='c'+q.c+(q.ref?' ref':q.pont?' pont':'');o.appendChild(i);o.appendChild(document.createTextNode(q.n));lg.appendChild(o)});c.insertBefore(lg,s)}
}
function barras(c,d){
 var W=Math.max(300,c.clientWidth),h=30,H=d.itens.length*h+6,un=d.fmt,mx=Math.max.apply(null,d.itens.map(function(i){return i.v})),mn=Math.min(0,Math.min.apply(null,d.itens.map(function(i){return i.v}))),ml=Math.min(W*.42,Math.max.apply(null,d.itens.map(function(i){return larguraTexto(i.n)}))+12),mr=Math.max.apply(null,d.itens.map(function(i){return larguraTexto(fmt(i.v,un))}))+12,s=el('svg',{width:W,height:H,viewBox:'0 0 '+W+' '+H,role:'img','aria-label':d.titulo},c),K=(W-ml-mr)/((mx-mn)||1),x0=ml-mn*K;
 d.itens.forEach(function(o,i){var y=i*h+5,w=Math.max(2,Math.abs(o.v)*K),t=o.n,g=el('g',{},s);while(larguraTexto(t)>ml-10&&t.length>4)t=t.slice(0,-2)+'…';el('text',{x:ml-10,y:y+14,'text-anchor':'end','class':'nome'},g,t);var r=Math.min(4,w);el('path',{d:'M'+x0+' '+y+'h'+(w-r)+'q'+r+' 0 '+r+' '+r+'v'+(20-2*r)+'q0 '+r+' -'+r+' '+r+'h-'+(w-r)+'z','class':'barra '+(o.f?'forte':'fraca'),transform:o.v<0?'translate('+(2*x0)+' 0) scale(-1 1)':''},g);el('text',{x:x0+w+8,y:y+14,'class':'rotulo'},g,fmt(o.v,un));var a=el('rect',{x:0,y:y-5,width:W,height:h,fill:'transparent'},g);a.addEventListener('mousemove',function(ev){mostra(ev,o.n,[{v:fmt(o.v,un)}].concat(d.soma?[{v:nu(o.v/d.soma*100,1)+'%',n:'do total'}]:[]))});a.addEventListener('mouseleave',some)});
 el('line',{x1:x0,x2:x0,y1:0,y2:H,'class':'base'},s)
}
function tudo(){document.querySelectorAll('.grafico').forEach(function(c){var d=JSON.parse(c.querySelector('script').textContent);[].slice.call(c.children).forEach(function(k){if(k.tagName!='SCRIPT')c.removeChild(k)});(d.itens?barras:linha)(c,d)})}
tudo();var t;addEventListener('resize',function(){clearTimeout(t);t=setTimeout(tudo,120)});
})();
";

    // ---------- o painel de vendas, para quem não tem o Power BI ----------
    public static string Painel(Base.Limpa r, Base.Papel p, string nome, bool bateu)
    {
        var cols = r.T.Colunas; string f = r.Tipos[p.Valor] == "dinheiro" ? "R$" : ""; double total = Base.Soma(r, p.Valor); var q = new StringBuilder(); Func<object[], double> V = l => l[p.Valor] is double ? (double)l[p.Valor] : 0;
        q.Append(Numero(f == "R$" ? "Total em reais" : "Total de " + cols[p.Valor].ToLower(Pt), Valor(total, f), bateu ? "<span class='certo'>✓ Conferi: bateu</span>" : "")); q.Append(Numero("Linhas na base", r.Linhas.Count.ToString("#,0", Pt), "")); q.Append(Numero("Correções na base", r.Correcoes.Count.ToString("#,0", Pt), r.Correcoes.Count == 0 ? "Já estava certinha" : "A lista está na aba Correções da planilha"));
        foreach (int g in p.Grupos.Take(2)) q.Append(Barras(p.Grupos.Count > 1 ? "m" : "", "Total por " + cols[g].ToLower(Pt), null, r.Linhas.GroupBy(l => (string)l[g] ?? "(em branco)").Select(x => new KeyValuePair<string, double>(x.Key, x.Sum(V))).ToList(), f));
        var ms = Meses(r, p); if (ms.Count > 1) { int pior = Enumerable.Range(0, ms.Count).OrderBy(i => ms[i].Value).First(), melhor = Enumerable.Range(0, ms.Count).OrderByDescending(i => ms[i].Value).First(); q.Append(Linhas("", "Total mês a mês", null, ms.Select(m => m.Key.ToString(ms.Select(z => z.Key.Year).Distinct().Count() > 1 ? "MMM/yy" : "MMM", Pt).Replace(".", "")).ToList(), new List<Serie> { new Serie { Nome = "Total", Y = ms.Select(m => (double?)Math.Round(m.Value, 2)).ToArray() } }, f, true, -1, null, new List<object[]> { new object[] { pior, ms[pior].Key.ToString("MMMM", Pt) + " " + Valor(ms[pior].Value, f), true }, new object[] { melhor, ms[melhor].Key.ToString("MMMM", Pt) + " " + Valor(ms[melhor].Value, f) } }, ms.Select(m => m.Key.ToString("MMMM 'de' yyyy", Pt)).ToList())); }
        if (r.Avisos.Count > 0) q.Append(Lista("", "Para você conferir", r.Avisos.Select(E))); return Pagina(nome, "Feito pela Íris em " + DateTime.Now.ToString("dd/MM/yyyy 'às' HH:mm", Pt) + ", a partir de " + Path.GetFileName(r.T.Arquivo) + ".", q.ToString(), "Passe o mouse nos gráficos para ver os valores.");
    }
    public static List<KeyValuePair<DateTime, double>> Meses(Base.Limpa r, Base.Papel p) { if (p.Data < 0) return new List<KeyValuePair<DateTime, double>>(); return r.Linhas.Where(l => l[p.Data] is DateTime && l[p.Valor] is double).GroupBy(l => new DateTime(((DateTime)l[p.Data]).Year, ((DateTime)l[p.Data]).Month, 1)).OrderBy(g => g.Key).Select(g => new KeyValuePair<DateTime, double>(g.Key, g.Sum(l => (double)l[p.Valor]))).ToList(); }
}
