// O cérebro da Íris numa página (28/12/2026): “mostra o seu cérebro”. Uma constelação com as partes de verdade do programa, contadas na hora, e o caminho que cada pedido acendeu.
// Os caminhos ficam só na memória desta sessão; o que é particular (mensagem, e-mail, texto ditado, lembranças) entra sem as palavras. Na janela anônima, nada entra.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

public static class Mapa
{
    class Area { public string Nome, Cor, Exemplo; public int X, Y; public Regex Partes, Tipos; }
    static Area A(string nome, string cor, int x, int y, string partes, string tipos, string exemplo) { return new Area { Nome = nome, Cor = cor, X = x, Y = y, Partes = new Regex("^(?:" + partes + ")$"), Tipos = new Regex("^(?:" + tipos + ")"), Exemplo = exemplo }; }
    static readonly Area[] Areas = {
        A("música", "#E9C45A", 100, 380, @"Musica|Tocador|Cantada|Letra|Gostos?|ArtistaOuvido|CadernoDeGostos|Som|Ouvida|SomDoPc", "spotify|musica|gosto|tocar$|pausar$|proxima$|anterior$", "toca algo que eu gosto"),
        A("agenda", "#E08A63", 335, 250, @"Agenda|Lembrete|Tarefa|Dia|Planos|Relogio|Despertar|Atalhos|Passo\w*|Descanso", "lembrete|agenda|tarefa|resumo|timer|foco|hora|data|dias|atalho|descanso", "me lembra de pagar a luz amanhã às 9"),
        A("celular", "#EFE9DC", 520, 178, @"Carteiro|Carta|Correio|Mime|Imap\w*|ConectaEmail|ProvaEmail|Chamado", "email|mensagem|whatsapp", "resume meus e-mails"),
        A("memória", "#E08A63", 962, 158, @"Memoria|Lembranca|Caderno|Habilidades?|Aprend\w+|Licao|Molde|Costume|Guardado|Vetor|Armario|Banco|Assunto|Familias|Acerta", "memoria|aprendido|adianta|lista|anota|prateleira", "o que você aprendeu sozinha?"),
        A("criar", "#C9BF8F", 1247, 130, @"Criar|Escritorio|Escrita|Desenho|Blender|Lousa|Peca|Anotar|Slides|Desenhos|Cena", "documento|apresentacao|planilha|desenhar|blender|lousa|figma|escrever|formata", "cria uma apresentação sobre o sol"),
        A("voz", "#E5A93C", 1360, 312, @"Ouvido|Voz|Boca|Fio|Nomes|Papo|Sentido|Idioma|Palavra|Tradutor|ProvaFala|Jeito|Ensaio", "traducao|voz|fala|cala|repete-fala|conta$|decisao", "traduz esse vídeo"),
        A("tela", "#DE6A45", 1471, 560, @"Telas?|Visao|Visor|Rato|Maos|Clica|Janelas|Aberta|Marca|Olhar|Percepcao|Captura|FotoTela|Rolagem|Divide|TelaMidia|ProvaTela|Icones|Lugar|Onde|Agente|Doca|CartaoTarefa|Capa|Controle", "tela|clicar|janela|nav|fechar|maximizar|minimizar|esquerda|direita|dividir|agente|teclas|doca|print|painel", "fecha a janela do Instagram"),
        A("dados", "#4A9AC0", 1164, 665, @"Base|BaseVista|PowerBi|Relatorio|Medidas|Conta\w*", "base|mundo", "arruma a base de vendas e monta o painel no Power BI"),
        A("código", "#9DBF92", 1015, 790, @"Programa|Motor|Comando|Acao|Varios|Equipe|Trabalho|CartaoEquipe|Conducao|Cerebro|Config|Antecipacao", "programa|projeto|varios", "faz um programa em Python que avisa o que vai acabar no estoque"),
        A("pesquisa", "#6FA3D0", 702, 780, @"Pesquisador|Busca|Garimpo|Achados?|Escolha|Decisao|Jogos", "investiga|garimpo|estudar|cursos|pesquisar|achar|site", "pesquisa a fundo: por que o café ficou tão caro?"),
        A("clima", "#B5D3D6", 378, 815, @"Clima|Nuvem|Local|Mundo|Tempo", "tempo|previsao|mundo|cidade", "compara a temperatura do mundo em 1975 e hoje"),
        A("vídeos", "#86B6C4", 277, 548, @"Youtube|Videos?|VideoVisto|Assistindo|JanelaLegenda", "youtube|video|pular|canal|legenda|traducao", "me recomenda 6 vídeos de clima e inteligência artificial"),
        A("outras IAs", "#B79AC8", 118, 715, @"Forte|Ia|Outras|Raciocinio|Ponte\w*", "outra-ia", "pergunta pro ChatGPT qual a melhor linguagem para começar"),
        A("computador", "#D9D2C3", 1395, 792, "", "volume|brilho|app|pasta|internet|rede|wifi|disco|limpeza|computador|pc|config|mudo|lixeira|desligar|reiniciar|suspender|bloquear|organizar|mesa|vida", "deixa o volume em 30") };
    static readonly Regex Particular = new Regex("^(?:mensagem|email|whatsapp|escrever|memoria|anota|lista|tarefa|teclas|vida)"); // aqui as palavras dele não aparecem
    class Passagem { public string Frase; public DateTime Quando; public List<int> Por; public bool Voz, Pensou; }
    static readonly List<Passagem> idas = new List<Passagem>(); static readonly object trava = new object();

    public static List<int> Caminho(Acao a)
    {
        var r = new List<int>(); if (a is Varios) { foreach (var x in ((Varios)a).Lista) r.AddRange(Caminho(x)); return r.Distinct().Take(6).ToList(); } string t = a.Tipo ?? "";
        if (Regex.IsMatch(t, "^(?:gosto-toca|videos|video-escolhe)$")) r.Add(Indice("memória")); for (int i = 0; i < Areas.Length; i++) if (Areas[i].Tipos.IsMatch(t)) r.Add(i); if (t == "base" && (a.Alvo ?? "").EndsWith("|p")) r.Add(Indice("tela")); if (t == "planilha") r.Add(Indice("dados")); if (t == "investiga" && a.Num == 7) r.Insert(0, Indice("voz")); return r.Distinct().ToList();
    }
    static int Indice(string nome) { return Array.FindIndex(Areas, x => x.Nome == nome); }
    public static void Passa(string frase, Acao a, bool voz, bool pensou)
    {
        if (a == null || Vida.Privado || a.Tipo == "cerebro" || a.Tipo == "desconhecido" || a.Tipo == "nao-achei") return; var c = Caminho(a); if (c.Count == 0) return; bool p = Particular.IsMatch(a.Tipo) || Lugar.Reservado(a) || a is Varios && ((Varios)a).Lista.Any(x => Particular.IsMatch(x.Tipo ?? "")); string f = p || string.IsNullOrWhiteSpace(frase) ? "Pedido particular" : frase.Trim(); if (f.Length > 80) f = f.Substring(0, 79) + "…";
        lock (trava) { var u = idas.LastOrDefault(); if (u != null && u.Frase == f && (DateTime.Now - u.Quando).TotalSeconds < 5) { u.Por = u.Por.Concat(c).Distinct().Take(6).ToList(); return; } idas.Add(new Passagem { Frase = f, Quando = DateTime.Now, Por = c, Voz = voz, Pensou = pensou }); if (idas.Count > 40) idas.RemoveAt(0); }
    }
    public static void Esquece() { lock (trava) idas.Clear(); }

    static readonly Regex Quer = new Regex(@"^(?:(?:iris|me|quero|queria|deixa eu|posso|pode|agora|por favor) )*(?:(?:mostr\w+|abr[ae]|ver|ve|exib[ae]) (?:o |a )?(?:(?:seu|teu) (?:cerebro|mapa|miolo)|cerebro da iris|(?:suas|tuas) partes)|(?:como (?:e|esta) o )(?:seu|teu) cerebro(?: por dentro)?|(?:mostr\w+ )?como (?:e que )?voce (?:funciona|e) por dentro|quantas partes (?:voce tem|tem (?:o )?seu cerebro))(?: por favor| pra mim)?$");
    public static Acao Entende(string frase) { return Quer.IsMatch(Regex.Replace(Cerebro.Limpa(frase ?? ""), @"\s+", " ").Trim()) ? new Acao { Tipo = "cerebro", Alvo = "" } : null; }

    static Dictionary<string, object> D(params object[] p) { var d = new Dictionary<string, object>(); for (int i = 0; i + 1 < p.Length; i += 2) d[(string)p[i]] = p[i + 1]; return d; }
    // Quantas partes caem em cada área; o que não tem área certa é do computador.
    static int[] Conta(out int total)
    {
        var n = new int[Areas.Length]; Type[] l; try { l = typeof(Mapa).Assembly.GetTypes(); } catch (System.Reflection.ReflectionTypeLoadException e) { l = e.Types.Where(t => t != null).ToArray(); } total = 0;
        foreach (string nome in l.Where(t => !t.IsNested && t.Name.IndexOf('<') < 0 && string.IsNullOrEmpty(t.Namespace)).Select(t => t.Name).Distinct()) { int i = Array.FindIndex(Areas, x => x.Partes.IsMatch(nome)); n[i < 0 ? Areas.Length - 1 : i]++; total++; } return n;
    }
    // “Qwen3-VL-8B-…” → “8 bilhões de parâmetros”. "" = não dá para saber pelo nome.
    public static string Parametros(string modelo) { var m = Regex.Match(modelo ?? "", @"(?<![\w.])(\d{1,3}(?:\.\d)?)\s?[bB](?![a-zA-Z0-9])"); if (!m.Success) return ""; string v = m.Groups[1].Value.Replace('.', ','); return v + (v == "1" ? " bilhão" : " bilhões") + " de parâmetros"; }
    public static string Html(DateTime agora)
    {
        int total; var n = Conta(out total); string modelo = Cerebro.Dados == null ? "" : (Path.GetFileName(Cerebro.Dados.IaArquivo ?? "") + " " + Cerebro.Dados.IaModelo); var ap = Aprende.Contas(); List<Passagem> l; lock (trava) l = idas.ToList();
        var d = D("partes", total, "parametros", Parametros(modelo), "frases", ap[0], "jeitos", ap[1], "areas", Areas.Select((a, i) => (object)D("n", a.Nome, "c", a.Cor, "x", a.X, "y", a.Y, "p", n[i], "ex", a.Exemplo)).ToList(), "idas", l.Skip(Math.Max(0, l.Count - 14)).Select(p => (object)D("f", p.Frase, "h", p.Quando.ToString("HH:mm"), "a", p.Por, "v", p.Voz, "ia", p.Pensou)).ToList());
        return Pagina.Replace("/*DADOS*/null", new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(d).Replace("<", "\\u003c"));
    }
    public static string Mostra()
    {
        string pasta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Íris"); Directory.CreateDirectory(pasta); string arq = Path.Combine(pasta, "cerebro.html"); File.WriteAllText(arq, Html(DateTime.Now), new UTF8Encoding(true)); Criar.AbreEm(arq); int t; Conta(out t); int q; lock (trava) q = idas.Count; return "Aqui estou por dentro: " + t + " partes. " + (q == 0 ? "Cada pedido seu acende um caminho." : "Acendi os caminhos dos seus últimos pedidos.");
    }
    const string Pagina = @"<!DOCTYPE html><html lang='pt-BR'><head><meta charset='utf-8'><meta name='viewport' content='width=device-width,initial-scale=1'><title>O cérebro da Íris</title><style>
:root{color-scheme:dark}*{box-sizing:border-box}body{margin:0;background:#0f0b0a;color:#f3ecdf;font:16px/1.45 'Segoe UI',system-ui,sans-serif}
header{display:flex;flex-wrap:wrap;gap:10px;align-items:center;padding:20px 24px 0}h1{font-size:20px;margin:0 8px 0 0;font-weight:600}.papel{background:#f3ecdf;color:#1b1613;padding:4px 12px;font-weight:600;transform:rotate(-1deg)}.papel.o{background:#e5b04a;transform:rotate(.8deg)}
#ceu{position:relative;width:min(100%,calc((100vh - 170px)*1.7778));min-width:0;margin:6px auto 0;aspect-ratio:16/9}canvas{position:absolute;inset:0;width:100%;height:100%}
.nome{position:absolute;transform:translate(-50%,-50%) rotate(var(--g));border:0;color:#1b1613;font:600 clamp(9px,1.45cqw,24px)/1.1 'Segoe UI',system-ui,sans-serif;padding:.3em .55em;cursor:pointer;white-space:nowrap;border-radius:2px}#ceu{container-type:inline-size}.nome:focus-visible{outline:3px solid #fff;outline-offset:3px}.nome.acesa{box-shadow:0 0 0 3px #fff}
#fala{min-height:58px;text-align:center;padding:8px 20px 0;font-size:19px}#fala small{display:block;color:#b9ae9d;font-size:14px}
#lista{max-width:900px;margin:14px auto 40px;padding:0 20px;display:grid;gap:6px}#lista h2{font-size:15px;color:#b9ae9d;font-weight:600;margin:10px 0 2px}#lista button{all:unset;box-sizing:border-box;cursor:pointer;display:flex;gap:12px;align-items:baseline;padding:8px 12px;border-radius:8px;background:#1b1512}#lista button:hover,#lista button:focus-visible{background:#2a211c}#lista button:focus-visible{outline:2px solid #f3ecdf}#lista time{color:#b9ae9d;font-variant-numeric:tabular-nums}#lista b{font-weight:500;flex:1;min-width:0;overflow-wrap:anywhere}#lista i{font-style:normal;color:#d9b77a;font-size:14px;text-align:right}
@media(max-width:640px){#lista button{flex-wrap:wrap}#lista i{flex-basis:100%;text-align:left}header{padding:14px 16px 0}#fala{font-size:17px}}
</style></head><body><header><h1>O cérebro da Íris</h1></header><div id='ceu'><canvas id='fundo' aria-hidden='true'></canvas><canvas id='luz' aria-hidden='true'></canvas></div><div id='fala' role='status'></div><div id='lista'></div><script>
var D=/*DADOS*/null,L=1600,A=900,ceu=document.getElementById('ceu'),fundo=document.getElementById('fundo'),luz=document.getElementById('luz'),fala=document.getElementById('fala'),calmo=matchMedia('(prefers-reduced-motion: reduce)').matches,nos=[],eixo=[],nomes=[];
function dado(s){return function(){s|=0;s=s+0x6D2B79F5|0;var t=Math.imul(s^s>>>15,1|s);t=t+Math.imul(t^t>>>7,61|t)^t;return((t^t>>>14)>>>0)/4294967296}}
function papel(t,o){var e=document.createElement('span');e.className='papel'+(o?' o':'');e.textContent=t;document.querySelector('header').appendChild(e)}
papel(D.partes+' partes');if(D.parametros)papel(D.parametros,1);if(D.frases)papel(D.frases==1?'1 frase aprendida':D.frases+' frases aprendidas');if(D.jeitos)papel(D.jeitos==1?'1 jeito que ela criou':D.jeitos+' jeitos que ela criou',1);
var r=dado(11);for(var k=0;k<16;k++){var an=k/16*6.2832-1.2,rx=205+18*r(),ry=140+14*r();eixo.push({x:800+Math.cos(an)*rx,y:450+Math.sin(an)*ry,r:k==0||k==9?62:14+16*r()})}
D.areas.forEach(function(a,i){var g=dado(100+i),l=[],tenta=0,n=Math.max(1,a.p),raio=58+13*Math.sqrt(n)*1.6;while(l.length<n&&tenta++<4000){var an=g()*6.2832,q=raio*Math.sqrt(.18+.82*g()),x=a.x+Math.cos(an)*q*1.25,y=a.y+Math.sin(an)*q*.8,z=11+15*g();if(x<24||x>1576||y<24||y>876||Math.abs(x-a.x)<78&&Math.abs(y-a.y)<26||Math.hypot((x-800)/245,(y-450)/185)<1.05)continue;if(l.some(function(o){return Math.hypot(o.x-x,o.y-y)<26-tenta/250})||nos.some(function(o){return o.some(function(v){return Math.hypot(v.x-x,v.y-y)<30})}))continue;l.push({x:x,y:y,r:z})}nos.push(l);
var b=document.createElement('button');b.className='nome';b.textContent=a.n;b.style.cssText='left:'+a.x/16+'%;top:'+a.y/9+'%;background:'+a.c+';--g:'+((g()*5-2.5).toFixed(1))+'deg';b.setAttribute('aria-label',a.n+', '+a.p+(a.p==1?' parte':' partes'));function diz(){para();mostra(a.n+': '+a.p+(a.p==1?' parte':' partes'),'Experimente: “'+a.ex+'”');acende([i],1)}b.onclick=diz;b.onmouseenter=diz;b.onfocus=function(){if(b.matches(':focus-visible'))diz()};b.onmouseleave=segue;b.onblur=segue;ceu.appendChild(b);nomes.push(b)});
function mede(c){var d=Math.min(2,devicePixelRatio||1),w=ceu.clientWidth;c.width=w*d;c.height=w*A/L*d;var x=c.getContext('2d');x.setTransform(c.width/L,0,0,c.width/L,0,0);return x}
function flor(c,o,cor,g){c.fillStyle=cor;var n=o.r*o.r*.42;for(var i=0;i<n;i++){var a=g()*6.2832,q=o.r*Math.sqrt(g()),s=.7+g()*1.1;c.globalAlpha=.45+.55*g();c.fillRect(o.x+Math.cos(a)*q,o.y+Math.sin(a)*q,s,s)}c.globalAlpha=1;c.beginPath();c.arc(o.x,o.y,Math.min(8,4+o.r*.12),0,7);c.fill()}
function perto(l,x,y){return l.reduce(function(m,o){return Math.hypot(o.x-x,o.y-y)<Math.hypot(m.x-x,m.y-y)?o:m})}
function risco(c,a,b){c.beginPath();c.moveTo(a.x,a.y);c.lineTo(b.x,b.y);c.stroke()}
function pinta(){var c=mede(fundo),g=dado(5),i;for(i=0;i<2600;i++){c.globalAlpha=.12+.5*g();c.fillStyle=g()<.12?D.areas[Math.floor(g()*D.areas.length)].c:'#cfc4b2';c.fillRect(g()*L,g()*A,1+g(),1+g())}c.globalAlpha=1;c.lineWidth=1.6;c.strokeStyle='rgba(217,183,122,.34)';nos.forEach(function(l,k){if(!l.length)return;for(i=1;i<l.length;i++)risco(c,l[i],perto(l.slice(0,i),l[i].x,l[i].y));risco(c,perto(l,800,450),perto(eixo,D.areas[k].x,D.areas[k].y))});for(i=0;i<eixo.length;i++)risco(c,eixo[i],eixo[(i+1)%eixo.length]);nos.forEach(function(l,k){l.forEach(function(o){flor(c,o,D.areas[k].c,g)})});eixo.forEach(function(o){flor(c,o,'#f6f1e7',g)});tudo()}
var x2,pisca=1;function olhos(c){c.fillStyle='#fff';[-1,1].forEach(function(s){var h=86*pisca;c.beginPath();c.roundRect?c.roundRect(800+s*57-19,450-h/2,38,h,Math.min(19,h/2)):c.rect(800+s*57-19,450-h/2,38,h);c.fill()})}
var rota=null,anda=0,relogio=0,vez=-1,parado=false;function tudo(){x2=mede(luz);quadro()}
function pontos(areas){var p=[],f={x:800,y:450};areas.forEach(function(k){var l=nos[k];if(!l||!l.length)return;var e=!p.length?perto(eixo,D.areas[k].x,D.areas[k].y):null;if(e){p.push(e);f=e}var o=perto(l,f.x,f.y);p.push(o);f={x:D.areas[k].x,y:D.areas[k].y};p.push(f)});return p}
function quadro(){x2.clearRect(0,0,L,A);olhos(x2);if(!rota)return;var p=rota.p,t=0,i;for(i=1;i<p.length;i++)t+=Math.hypot(p[i].x-p[i-1].x,p[i].y-p[i-1].y);var falta=t*anda;x2.lineCap='round';x2.lineWidth=5;x2.strokeStyle='#ffd98a';x2.shadowColor='#ffb940';x2.shadowBlur=18;for(i=1;i<p.length&&falta>0;i++){var d=Math.hypot(p[i].x-p[i-1].x,p[i].y-p[i-1].y),q=Math.min(1,falta/(d||1)),b={x:p[i-1].x+(p[i].x-p[i-1].x)*q,y:p[i-1].y+(p[i].y-p[i-1].y)*q};risco(x2,p[i-1],b);falta-=d;if(falta<=0||i==p.length-1){x2.fillStyle='#fff';x2.beginPath();x2.arc(b.x,b.y,8,0,7);x2.fill()}}x2.shadowBlur=0;olhos(x2);nomes.forEach(function(n,k){n.classList.toggle('acesa',anda>.92&&rota.a.indexOf(k)>=0)})}
function acende(areas,ja){cancelAnimationFrame(relogio);rota={a:areas,p:pontos(areas)};if(ja||calmo){anda=1;quadro();return}anda=0;var ini=performance.now(),dur=900+350*areas.length;(function f(t){anda=Math.min(1,(t-ini)/dur);anda=1-Math.pow(1-anda,2);quadro();if(t-ini<dur)relogio=requestAnimationFrame(f)})(ini)}
function mostra(t,s){fala.textContent=t;var e=document.createElement('small');e.textContent=s||'';fala.appendChild(e)}
function ida(k){var d=D.idas[k];vez=k;mostra('“'+d.f+'”',(d.v?'Você falou':'Você escreveu')+' às '+d.h+(d.ia?', e ela pensou antes de fazer':'')+'. Caminho: '+d.a.map(function(i){return D.areas[i].n}).join(' → '));acende(d.a)}
var ciclo=0;function para(){clearTimeout(ciclo)}function segue(){para();ciclo=setTimeout(proxima,3800)}
function proxima(){if(!D.idas.length){var k=(vez+1)%D.areas.length;vez=k;mostra('Cada pedido acende um caminho.','Experimente: “'+D.areas[k].ex+'”');acende([k])}else ida((vez+1)%D.idas.length);if(!calmo)segue()}
var lista=document.getElementById('lista');if(D.idas.length){var h=document.createElement('h2');h.textContent='Seus últimos pedidos nesta sessão';lista.appendChild(h);D.idas.map(function(d,k){return k}).reverse().forEach(function(k){var d=D.idas[k],b=document.createElement('button'),t=document.createElement('time'),f=document.createElement('b'),i=document.createElement('i');t.textContent=d.h;f.textContent=d.f;i.textContent=d.a.map(function(j){return D.areas[j].n}).join(' → ');b.appendChild(t);b.appendChild(f);b.appendChild(i);b.onclick=function(){para();ida(k);ceu.scrollIntoView({behavior:calmo?'auto':'smooth',block:'nearest'})};lista.appendChild(b)})}
pinta();addEventListener('resize',pinta);proxima();if(!calmo)(function bate(){setTimeout(function(){pisca=.12;quadro();setTimeout(function(){pisca=1;quadro();bate()},130)},2600+Math.random()*3200)})();
</script></body></html>";
}
