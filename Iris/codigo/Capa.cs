// Olhos para o YouTube (22/12/2026): "clica nesse vídeo que está na capa escrito Bunny Girl", "o vídeo do carro vermelho", "desce até achar o do Felipe Neto".
// Procura nesta ordem: título e canal; texto escrito na capa (o leitor de texto do próprio Windows); a IA local olhando as capas; desce a página e tenta de novo.
// A foto é só da janela do navegador, fica na memória e nunca vai para o disco nem para a internet. Depois de clicar, confere se a página mudou de verdade.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Automation;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

// ---------- ler texto de uma imagem ----------
public class Palavra { public string T; public Rectangle R; }
public static class Leitor
{
    // Um leitor por tarefa: dividido entre várias ao mesmo tempo, ele perde texto.
    [ThreadStatic] static OcrEngine motor; [ThreadStatic] static bool tentei;
    static OcrEngine Motor()
    {
        {
            if (tentei) return motor; tentei = true;
            try { motor = OcrEngine.TryCreateFromLanguage(new Windows.Globalization.Language("pt-BR")) ?? OcrEngine.TryCreateFromUserProfileLanguages(); } catch (Exception) { }
            return motor;
        }
    }
    public static bool Tem { get { return Motor() != null; } }
    // As linhas de texto do pedaço "o" da imagem, ampliado "zoom" vezes; as posições voltam no tamanho original.
    // modo: 0 como está; 1 só o que é quase branco (letra branca em cima de foto); 2 negativo em cinza (letra clara em fundo escuro).
    public static List<List<Palavra>> Le(Bitmap b, Rectangle o, double zoom, int modo = 0)
    {
        var r = new List<List<Palavra>>(); var m = Motor(); o = Rectangle.Intersect(o, new Rectangle(0, 0, b.Width, b.Height)); if (m == null || o.Width < 12 || o.Height < 12) return r;
        zoom = Math.Min(zoom, (OcrEngine.MaxImageDimension - 1) / (double)Math.Max(o.Width, o.Height)); int w = (int)(o.Width * zoom), h = (int)(o.Height * zoom); byte[] y = new byte[w * h * 4];
        using (var q = new Bitmap(w, h, PixelFormat.Format32bppArgb))
        {
            using (var g = Graphics.FromImage(q)) { g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.PixelOffsetMode = PixelOffsetMode.HighQuality; g.DrawImage(b, new Rectangle(0, 0, w, h), o, GraphicsUnit.Pixel); }
            var d = q.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb); Marshal.Copy(d.Scan0, y, 0, y.Length); q.UnlockBits(d);
        }
        if (modo > 0) for (int i = 0; i < y.Length; i += 4) { byte v = modo == 1 ? (byte)(Math.Min(y[i], Math.Min(y[i + 1], y[i + 2])) > 185 ? 0 : 255) : (byte)(255 - (y[i] + 6 * y[i + 1] + 3 * y[i + 2]) / 10); y[i] = y[i + 1] = y[i + 2] = v; y[i + 3] = 255; }
        var s = new SoftwareBitmap(BitmapPixelFormat.Bgra8, w, h, BitmapAlphaMode.Ignore); var dw = new Windows.Storage.Streams.DataWriter(); dw.WriteBytes(y); s.CopyFromBuffer(dw.DetachBuffer());
        var op = m.RecognizeAsync(s); while (op.Status == Windows.Foundation.AsyncStatus.Started) Thread.Sleep(2); if (op.Status != Windows.Foundation.AsyncStatus.Completed) return r;
        foreach (var l in op.GetResults().Lines) r.Add(l.Words.Select(p => new Palavra { T = p.Text, R = new Rectangle(o.X + (int)(p.BoundingRect.X / zoom), o.Y + (int)(p.BoundingRect.Y / zoom), (int)(p.BoundingRect.Width / zoom), (int)(p.BoundingRect.Height / zoom)) }).ToList());
        return r;
    }
    // A janela inteira, mesmo com outra por cima (a da Íris, por exemplo).
    public static Bitmap Janela(IntPtr h, out Rectangle r)
    {
        using (new Visao.Fisico())
        {
            RET w; GetWindowRect(h, out w); r = Rectangle.FromLTRB(w.L, w.T, w.R, w.B); var b = new Bitmap(Math.Max(1, r.Width), Math.Max(1, r.Height), PixelFormat.Format24bppRgb); bool ok;
            using (var g = Graphics.FromImage(b)) { var dc = g.GetHdc(); ok = PrintWindow(h, dc, 2); g.ReleaseHdc(dc); }
            if (!ok) using (var g = Graphics.FromImage(b)) g.CopyFromScreen(r.X, r.Y, 0, 0, r.Size, CopyPixelOperation.SourceCopy);
            return b;
        }
    }
    // Onde está escrito "alvo" na janela (para clicar em algo que o Windows não descreve). null = não achei.
    public static Marca Acha(IntPtr h, string alvo)
    {
        if (!Tem || h == IntPtr.Zero) return null; Rectangle r; Marca melhor = null; double nota = .84;
        using (var b = Janela(h, out r))
            for (int modo = 0; modo < 2 && melhor == null; modo++) // letra clara em botão cinza só aparece no segundo jeito
            foreach (var l in Le(b, new Rectangle(0, 0, r.Width, r.Height), modo == 0 ? 2 : 1.5, modo))
                for (int i = 0; i < l.Count; i++)
                {
                    int n = Math.Max(1, Capa.Palavras(alvo).Length);
                    for (int k = Math.Max(1, n - 1); k <= n + 1 && i + k <= l.Count; k++)
                    {
                        var p = l.GetRange(i, k); string t = string.Join(" ", p.Select(x => x.T)); double v = Capa.Inteiro(alvo, t); if (v <= nota) continue; nota = v;
                        var q = p.Select(x => x.R).Aggregate(Rectangle.Union); melhor = new Marca { Nome = t, Tipo = "texto", R = new Rectangle(r.X + q.X, r.Y + q.Y, q.Width, q.Height) };
                    }
                }
        return melhor;
    }
    struct RET { public int L, T, R, B; }
    [DllImport("user32.dll")] static extern bool PrintWindow(IntPtr h, IntPtr dc, uint f);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RET r);
}

// ---------- descer e subir, conferindo se andou ----------
public static class Rolagem
{
    static AutomationElement Pagina(IntPtr h, Rectangle j)
    {
        AutomationElement m = null; double area = 0;
        foreach (AutomationElement e in AutomationElement.FromHandle(h).FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.IsScrollPatternAvailableProperty, true)))
            try
            {
                var c = e.Current; var b = c.BoundingRectangle; if (b.IsEmpty) continue; var r = Rectangle.Intersect(j, new Rectangle((int)b.X, (int)b.Y, (int)b.Width, (int)b.Height)); double a = (double)r.Width * r.Height; if (a <= area || r.Height < 120) continue;
                var s = ((ScrollPattern)e.GetCurrentPattern(ScrollPattern.Pattern)).Current; if (!s.VerticallyScrollable || s.VerticalViewSize >= 99.9 || s.VerticalViewSize <= 0) continue; area = a; m = e;
            }
            catch (Exception) { }
        return area > .15 * j.Width * j.Height ? m : null;
    }
    // telas > 0 desce, < 0 sobe; "" = andou. Sem mexer no mouse quando o programa deixa; senão usa a rodinha.
    public static string Anda(IntPtr h, double telas)
    {
        using (new Visao.Fisico())
        {
            string fim = telas > 0 ? "Já está no fim da página." : "Já está no começo da página."; var j = Visao.Ret(h);
            try
            {
                var e = Pagina(h, j);
                if (e != null)
                {
                    var s = (ScrollPattern)e.GetCurrentPattern(ScrollPattern.Pattern); double v = s.Current.VerticalViewSize, de = Math.Max(0, s.Current.VerticalScrollPercent), para = Math.Max(0, Math.Min(100, de + 100 * telas * v / (100 - v)));
                    if (Math.Abs(para - de) < .01) return fim;
                    s.SetScrollPercent(ScrollPattern.NoScroll, para);
                    for (int i = 0; i < 12; i++) { Thread.Sleep(60); if (Math.Abs(s.Current.VerticalScrollPercent - de) > .005) { Thread.Sleep(120); return ""; } }
                }
            }
            catch (Exception) { }
            if (Visao.SoJanela != IntPtr.Zero) return "Não consegui " + (telas > 0 ? "descer" : "subir") + " a página."; // nos testes a rodinha não alcança
            var foto = Visao.Digital(j); PONTO p; GetCursorPos(out p); if (!Maos.Frente(h)) return "Não consegui trazer essa janela para a frente."; Maos.Rola(j.X + j.Width / 2, j.Y + j.Height * 6 / 10, (int)Math.Round(telas * 8)); Thread.Sleep(350); SetCursorPos(p.X, p.Y);
            return Visao.Diferenca(foto, Visao.Digital(j)) > .004 ? "" : "Tentei " + (telas > 0 ? "descer" : "subir") + ", mas a tela não se mexeu.";
        }
    }
    struct PONTO { public int X, Y; }
    [DllImport("user32.dll")] static extern bool GetCursorPos(out PONTO p);
    [DllImport("user32.dll")] static extern bool SetCursorPos(int x, int y);

    // "desce um pouco a tela aí", "vai descendo", "rola mais pra baixo". Num: 0 sem dizer quanto, 1 um pouco, 2 mais, 3 bastante.
    static readonly Regex Jeito = new Regex(@"^(?:(?:pode|vai|va|agora|entao|e|por favor|so|continua|da uma|me) )*(?<v>desce|desca|descer|descendo|descida|sobe|suba|subir|subindo|subida|rola|role|rolar|rolando|rolada|scrolla|scroll|mais|pra|para|a|deixa|deixem)(?<r>(?: (?:mais|um|uma|pouco|pouquinho|pouquinha|tiquinho|bocado|bem|muito|bastante|so|a|o|essa|esse|na|no|pagina|tela|site|aba|youtube|video|videos|pra|para|baixo|cima|ai|aqui|la|vai|descendo|subindo|desce|sobe|de novo|outra vez|por favor|isso))*)$");
    public static Acao Entende(string f)
    {
        if (Regex.IsMatch(f, @"^(?:vai |pode )?(?:desce|descer|rola)(?: a (?:pagina|tela))? (?:tudo|toda|ate (?:o (?:fim|final)|la embaixo|embaixo))(?: ai)?$")) return new Acao { Tipo = "nav", Alvo = "fim" };
        if (Regex.IsMatch(f, @"^(?:vai |pode )?(?:sobe|subir|rola)(?: a (?:pagina|tela))? (?:tudo|toda|ate (?:o (?:topo|inicio|comeco)|la em cima|em cima))(?: ai)?$")) return new Acao { Tipo = "nav", Alvo = "topo" };
        var m = Jeito.Match(f); if (!m.Success) return null; string v = m.Groups["v"].Value, r = " " + v + m.Groups["r"].Value + " ";
        bool sobe = Regex.IsMatch(r, @" (?:sobe|suba|subir|subindo|subida|cima) "), desce = Regex.IsMatch(r, @" (?:desce|desca|descer|descendo|descida|baixo) ");
        if (Regex.IsMatch(v, "^(?:mais|pra|para|a|deixa|deixem)$") && !Regex.IsMatch(r, @" (?:(?:pra|para) (?:baixo|cima)|descendo|subindo) ") && !Regex.IsMatch(f, @"^deixem um pouco a tela( ai)?$")) return null; // "deixem um pouco a tela" é como o ouvido escreve "desce um pouco a tela"
        if (sobe && desce) return null; bool pouco = Regex.IsMatch(r, " (?:pouco|pouquinho|pouquinha|tiquinho) "); int n = Regex.IsMatch(r, " (?:bastante|muito|bem|bocado) ") ? 3 : Regex.IsMatch(r, " mais ") && !pouco ? 2 : pouco ? 1 : 0;
        return new Acao { Tipo = "nav", Alvo = sobe ? "sobe" : "desce", Num = n };
    }
    public static double Telas(int num) { return num <= 0 ? .65 : num == 1 ? .42 : num == 2 ? .85 : num == 3 ? 1.8 : Math.Min(6, num * .8); }
}

// ---------- achar o vídeo ----------
public static class Capa
{
    public class Visto { public string Id = "", Titulo = "", Canal = "", PelaIa = ""; public string[] Leituras; public string Escrito { get { return Leituras == null ? "" : string.Join(" ¦ ", Leituras); } } public bool Short; public AutomationElement E; public Rectangle T, Foto; public double Nota, NaCapa; public bool Rosto; }
    public const int Nome = 0, SoNome = 1, Texto = 2, Olhar = 3, Longe = 4, Mouse = 5, Lista = 6; // Acao.Num
    public static Action<string> Diz = s => { }; // o que ela mostra enquanto procura
    public static volatile int Vez; // muda quando ele pede outra coisa: para de procurar

    // ---------- o pedido ----------
    const string Verbo = @"(?:clica|clique|clicar|aperta|aperte|abre|abra|abrir|toca|toque|tocar|coloca|coloque|bota|bote|poe|entra|entre|seleciona|selecione|escolhe|escolha|assiste|assistir|da play|da um play|quero ver|quero assistir|acha|ache|achar|encontra|encontre|procura|procure)";
    static readonly Regex Fim = new Regex(@"(?: (?:e )?(?:(?:clica|aperta|abre|entra|toca)(?: ai)?(?: (?:nele|nela|ele|ela|em cima))?|nele|nela)| (?:que )?(?:(?:ta|esta|tem|aparece|apareceu|aparecendo|passando|mostrando) )*(?:(?:ai|ali|la|aqui|bem) )*(?:na|no|da|do) (?:(?:propria|proprio|minha|frente da) )?(?:capa|capinha|thumb|thumbnail|miniatura|imagem|foto|tela|pagina|youtube|video)(?: (?:do video|dele|ai|ali))?| (?:que )?(?:ta|esta) (?:ai|ali|la|aparecendo)| (?:ai|ali|la|ne|hein|por favor|pra mim|agora|mesmo))+$");
    static string Tira(string x) { string a; do { a = x; x = Fim.Replace(" " + x, "").Trim(); } while (x != a); return Regex.Replace(x, @"^(?:(?:que|assim|tipo|o nome|a palavra|as palavras|a frase|o texto|escrito|escrita|de|com|ta|esta|em) )+(?=\S)", ""); }

    public static Acao Entende(string frase)
    {
        string f = Regex.Replace(Cerebro.Limpa(frase), @"[,;.!?""“”]", " "); f = Regex.Replace(" " + f + " ", @" (?:sei la|quer dizer|tipo assim|digamos|por exemplo|vamos supor|acho que) ", " "); f = Regex.Replace(f, @"\s+", " ").Trim();
        f = Regex.Replace(f, @"^(?:(?:iris|oi|ei|ok|olha|entao|por favor|pode|voce pode|voce consegue|consegue|da pra|quero que voce|agora|ai|e|depois) )+", "");
        if (Regex.IsMatch(f, @"^(?:quais|que|me diz quais|me fala quais|mostra quais|le|leia|me le)(?: sao)?(?: os)? (?:videos|titulos)\b.*\b(?:tela|aparecendo|ai|pagina|vendo)$")) return A("", Lista);
        if (Regex.IsMatch(f, @"^(?:o que|que|qual)\b.*\b(?:escrito|aparece|tem|texto)\b.*\b(?:capa|thumb|thumbnail|miniatura)\b")) return new Acao { Tipo = "tela-ver", Alvo = frase };
        var ate = Regex.Match(f, @"^(?:vai )?(?:desce|desca|descer|descendo|rola|role|rolar|procura|vai)(?: (?:a|na) (?:pagina|tela))?(?: ai| pra baixo)? ate (?:voce )?(?:achar|encontrar|aparecer|ver|chegar n?[oa]?|chegar em)(?: (?:o|a|no|na|um|uma|aquele|esse))? ?(?:(?:video|clipe|short|canal) )?(?:(?:d[aoe]s?|que (?:ta|esta|tem)|com|chamado|escrito) )*(?<x>.+)$");
        if (ate.Success) { string a = Tira(ate.Groups["x"].Value); return a == "" ? null : A(a, Longe); }
        var m = Regex.Match(f, "^" + Verbo + @"(?: ai)?(?: em cima)?(?: na tela)? ?(?<r>.*)$"); bool verbo = m.Success; string r = verbo ? m.Groups["r"].Value : f;
        if (!verbo && !Regex.IsMatch(f, @"^(?:n?[eao]?(?:o|a|esse|este|aquele|aquela|essa)) (?:video|clipe|capa)\b.*\bescrit[oa]\b")) return null;
        if (!Regex.IsMatch(r, @"\b(?:videos?|clipe|shorts?|capa|capinha|thumb|thumbnail|miniatura)\b")) return null;
        // "um vídeo de gatos", "o vídeo novo do Alanzoka": não é um que ele está vendo, é para pesquisar
        var busca = Regex.Match(r, @"^(?:um|algum|outro) (?:video|clipe) (?:d[aoe]s?|sobre|com|que fala d[aoe]|falando d[aoe]) (?<x>.+?)(?: no youtube)?$");
        if (!busca.Success) busca = Regex.Match(r, @"^o (?:(?:ultimo|novo|mais novo|mais recente) video|video (?:novo|mais novo|mais recente|de hoje)) d[aoe]s? (?<x>.+?)(?: no youtube)?$");
        if (busca.Success && !Regex.IsMatch(r, @"\b(?:escrit[oa]|capa|tela|ai)\b")) return new Acao { Tipo = "youtube-busca", Alvo = busca.Groups["x"].Value };
        if (Regex.IsMatch(r, @"^(?:videos|clipes|um video|uns videos|algum video)\b") && !Regex.IsMatch(r, @"\b(?:escrit[oa]|capa|tela)\b")) return null; // "procura vídeos de bolo", "quero ver um vídeo de…" é busca
        if (Regex.IsMatch(f, @"^(?:procur|ach|encontr)") && !Regex.IsMatch(f, @"\b(?:tela|capa|escrit[oa]|esse|aquele|pagina|ai)\b")) return null;
        if (Regex.IsMatch(f, @"\b(?:recomend|baix|download|grava|edita|minha pasta|computador|arquivo)")) return null;
        if (Regex.IsMatch(r, @"^(?:n?esse|n?este|n?aquele|o|no)(?: mesmo)? video(?: (?:ai|aqui|ali|que (?:eu )?(?:to|estou) (?:apontando|com o mouse|mostrando)|(?:em que|onde) (?:ta|esta) o mouse|do mouse|embaixo do mouse|debaixo do mouse))*$")) return Regex.IsMatch(r, "^(?:o|no) video$") ? null : A("", Mouse);
        Match x; string q = r;
        // "que tem Bunny Girl escrito na capa": o texto vem antes de "escrito"
        if ((x = Regex.Match(q, @"\b(?:que (?:ta|esta) com|que (?:tem|aparece)|tem|com) (?<x>(?!escrit).+?) escrit[oa]\b(?<d>.*)$")).Success && Tira("x" + x.Groups["d"].Value) == "x") return P(x.Groups["x"].Value, Texto);
        if ((x = Regex.Match(q, @"\b(?:escrit[oa]|dizendo|que diz|que fala|diz assim|com (?:o|a) (?:texto|frase|palavra|escrita))(?: (?:que|assim|tipo|o nome|a palavra|a frase|na capa|na thumb|na thumbnail|na miniatura|na imagem|nele|bem grande|em cima|embaixo|de))* (?<x>.+)$")).Success) return P(x.Groups["x"].Value, Texto);
        if (Clica.TemNumero(" " + r + " ")) return null; // "o segundo vídeo da tela" é posição
        if ((x = Regex.Match(q, @"\b(?:chamad[oa]|que se chama|com (?:o )?(?:titulo|nome)(?: de)?|de titulo|do canal|canal) (?<x>.+)$")).Success) return P(x.Groups["x"].Value, Nome);
        if ((x = Regex.Match(q, @"\b(?:que (?:ta|esta) com|que (?:tem|aparece|mostra)|onde (?:tem|aparece)|em que (?:tem|aparece)|com|tem) (?<x>.+?) (?:na|no) (?:capa|capinha|thumb|thumbnail|miniatura|imagem|foto)\b")).Success ||
            (x = Regex.Match(q, @"\b(?:capa|capinha|thumb|thumbnail|miniatura)(?: (?:que )?(?:tem|com|d[aeo]s?|que aparece|mostra|ta|esta))+ (?<x>.+)$")).Success) return P(x.Groups["x"].Value, Cena(x.Groups["x"].Value) ? Olhar : Texto);
        if ((x = Regex.Match(q, @"\b(?:video|clipe|short)s? (?:que (?:tem|aparece|mostra)|onde (?:tem|aparece)|em que (?:tem|aparece)|com) (?<x>.+)$")).Success) return P(x.Groups["x"].Value, Cena(x.Groups["x"].Value) ? Olhar : Texto);
        if ((x = Regex.Match(q, @"^(?:n?(?:esse|este|aquele)|n?[oa]|d[oa]|um|em um)? ?(?:video|clipe|short) (?:d[aoe]s?|sobre|de um|de uma) (?<x>.+)$")).Success) { string v = Tira(x.Groups["x"].Value); return Regex.IsMatch(v, "^(?:youtube|tela|spotify|)$") ? null : A(v, Nome); }
        return null;
    }
    static bool Cena(string x) { return Regex.IsMatch(x, @"^(?:um|uma|uns|umas|dois|duas|tres|o|a|os|as|muit[oa]s?|varios|varias) \S+"); }
    static Acao P(string x, int modo) { x = Tira(x); return x.Length < 2 ? null : A(x, modo); }
    static Acao A(string alvo, int n) { return new Acao { Tipo = "youtube-tela", Alvo = alvo, Num = n }; }

    // ---------- "achei 3, qual?" e "é esse?" ----------
    static List<Visto> opcoes; static DateTime opcoesAte; static readonly string[] Ordem = { "primeiro", "segundo", "terceiro", "quarto", "quinto" };
    static string buscar;
    public static Acao Escolha(string f)
    {
        if (buscar != null && DateTime.Now < opcoesAte)
        {
            string b = buscar, g = Cerebro.Limpa(f); if (Regex.IsMatch(g, @"^(?:sim|pode|pode ser|quero|isso|aham|uhum|pesquisa|procura|busca|pode pesquisar|pode procurar|sim pesquisa|pesquisa ai|pesquisa pra mim|pesquisa no youtube)$")) { buscar = null; return new Acao { Tipo = "youtube-busca", Alvo = b }; }
            if (Regex.IsMatch(g, "^(?:nao|nao precisa|nao quero)$")) { buscar = null; return new Acao { Tipo = "fala", Alvo = "Tudo bem." }; }
        }
        if (opcoes == null || DateTime.Now > opcoesAte) return null; f = Cerebro.Limpa(f);
        if (opcoes.Count == 1) { if (Regex.IsMatch(f, @"^(?:isso|sim|e|e esse|esse|esse mesmo|isso mesmo|pode|pode abrir|pode ser|abre|abre esse|abre ele|clica|clica nele|clica nesse|aham|uhum)(?: (?:ai|mesmo|sim))?$")) return A("#1", Nome); if (Regex.IsMatch(f, "^(?:nao|nao e|nao e esse)$")) { opcoes = null; return new Acao { Tipo = "fala", Alvo = "Tudo bem. Me diga outro pedaço do título ou da capa." }; } return null; }
        var m = Regex.Match(f, @"^(?:(?:clica|abre|quero|e|coloca) )?(?:n?o |n?a |esse )?(?<n>primeiro|segundo|terceiro|quarto|quinto|ultimo|1|2|3|4|5)(?: (?:ai|mesmo|video|opcao))?$"); if (!m.Success) return null;
        string w = m.Groups["n"].Value; int n = w == "ultimo" ? opcoes.Count : Array.IndexOf(Ordem, w) + 1; if (n == 0) n = int.Parse(w); return n <= opcoes.Count ? A("#" + n, Nome) : null;
    }

    // ---------- semelhança: aguenta o que o ouvido e o leitor trocam ----------
    static readonly HashSet<string> Soltas = new HashSet<string>("o a os as um uma de do da dos das e em no na nos nas que com para pra pro por ao the of".Split(' '));
    static string Limpo(string s) { return Regex.Replace(Cerebro.Limpa(s ?? ""), @"[^\p{L}\d]+", " ").Trim(); }
    public static string[] Palavras(string s) { return Limpo(s).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); }
    static double Som(string a, string b) { string x = Nomes.Chave(a), y = Nomes.Chave(b); if (x == "" || y == "") return a == b && a != "" ? 1 : 0; double n = Nomes.Parecido(x, y); return Math.Min(x.Length, y.Length) <= 3 && n < 1 ? n * .8 : n; }
    public static double Inteiro(string pedido, string texto) { string p = Limpo(pedido), t = Limpo(texto); return p == "" || t == "" ? 0 : p == t ? 1 : Math.Min(.99, Som(p, t)); }
    public static double Nota1(string pedido, string texto)
    {
        string p = Limpo(pedido), t = Limpo(texto); if (p == "" || t == "") return 0; if (p == t) return 1; if ((" " + t + " ").Contains(" " + p + " ")) return .98;
        var a = p.Split(' '); var b = t.Split(' '); double m = 0;
        for (int i = 0; i < b.Length; i++) for (int k = Math.Max(1, a.Length - 1); k <= a.Length + 1 && i + k <= b.Length; k++) m = Math.Max(m, Som(p, string.Join(" ", b.Skip(i).Take(k))) * .97);
        var fortes = a.Where(x => !Soltas.Contains(x)).ToArray(); if (fortes.Length < 2) return m;
        double soma = 0, peso = 0; foreach (string x in fortes) { double g = Regex.IsMatch(x, @"^\d+$") ? (b.Contains(x) ? 1 : 0) : b.Where(y => !Soltas.Contains(y)).Select(y => Som(x, y)).DefaultIfEmpty(0).Max(); if (g < .74) g = 0; int w = Math.Min(6, x.Length); soma += g * w; peso += w; }
        return Math.Max(m, soma / peso * .94);
    }
    static void DaNota(List<Visto> l, string alvo, int modo)
    {
        foreach (var v in l)
        {
            double t = Nota1(alvo, v.Titulo), c = Inteiro(alvo, v.Canal), e = Math.Max((v.Leituras ?? new string[0]).Select(x => Nota1(alvo, x)).DefaultIfEmpty(0).Max(), Nota1(alvo, v.PelaIa));
            v.NaCapa = e; v.Nota = modo == SoNome ? Math.Max(Inteiro(alvo, v.Titulo), c) : modo == Texto ? Math.Max(e, Math.Max(t, c) * .92) : Math.Max(Math.Max(t, c), e * .95);
        }
    }

    // ---------- os vídeos que estão na tela ----------
    public static bool Teste; // nos testes a janela fica fora da tela, e o Windows diz que nada está visível
    static string Duracao(string s) { return Regex.Replace(s, @"(,?\s+(e\s+)?\d+ (horas?|minutos?|segundos?|hours?|minutes?|seconds?))+$", "").Trim(); }
    static List<Visto> NaTela(IntPtr h, out Rectangle j)
    {
        j = Visao.Ret(h); var tela = j; List<Clica.Item> links = null; List<Visto> l = new List<Visto>();
        for (int i = 0; i < 14; i++) // a página pode ainda estar carregando
        {
            links = Clica.Links(AutomationElement.FromHandle(h), false); l.Clear(); // sem filtrar pelo título: a capa pode estar visível com o título ainda embaixo
            foreach (bool curto in new[] { false, true })
                foreach (var it in Clica.Videos(links, curto))
                {
                    var r = new Rectangle((int)it.R.X, (int)it.R.Y, (int)it.R.Width, (int)it.R.Height); if (it.R.IsEmpty || r.Width < 4 || r.Bottom < tela.Y + 90 || r.Y > tela.Bottom + 420 || r.Right < tela.X || r.X > tela.Right) continue;
                    l.Add(new Visto { Id = it.Chave, Titulo = Duracao(it.Nome), Short = curto, E = it.E, T = r });
                }
            if (l.Count > 0) break; Thread.Sleep(350);
        }
        l = l.OrderBy(v => v.T.Y / 24).ThenBy(v => v.T.X).ToList();
        foreach (var c in links)
        {
            if (!c.R.IsEmpty && c.R.Width < 60 && c.R.Height >= 14) foreach (var v in l) if (c.R.Right <= v.T.X + 2 && v.T.X - c.R.X < 62 && Math.Abs(c.R.Y - v.T.Y) < 24) v.Rosto = true; // a foto do canal ao lado do título: na página inicial o título começa 48 px depois da capa
            if (c.R.IsEmpty || !Regex.IsMatch(c.Chave, @"youtube\.com/(?:@|channel/|c/|user/)") || Regex.IsMatch(c.Nome, "^(?:acessar o canal|go to channel)", RegexOptions.IgnoreCase) || c.Nome == "") continue;
            var dono = l.Where(v => c.R.Y > v.T.Y && c.R.Y - v.T.Bottom < 130 && c.R.X >= v.T.X - 60 && c.R.X < v.T.X + Math.Max(v.T.Width, 200)).OrderBy(v => c.R.Y - v.T.Y).FirstOrDefault(); if (dono != null && dono.Canal == "") dono.Canal = Regex.Replace(c.Nome, @"(?i)\s*(?:verificado|verified)$", "");
        }
        Fotos(l, tela); return l.Where(v => v.T.Y <= tela.Bottom - 8 || v.Foto.Height >= 90).ToList(); // só o que dá para ver
    }
    // O YouTube não conta ao Windows onde está a capa. Numa grade ela fica em cima do título; numa lista, à esquerda dele.
    static void Fotos(List<Visto> l, Rectangle tela)
    {
        foreach (var v in l)
        {
            if (v.T.Height >= 80 && v.T.Width >= 120) { v.Foto = v.T; continue; }
            var lado = l.Where(o => o != v && o.Short == v.Short && Math.Abs(o.T.Y - v.T.Y) < 14 && Math.Abs(o.T.X - v.T.X) > 90).Select(o => Math.Abs(o.T.X - v.T.X)).DefaultIfEmpty(0).Min();
            if (lado > 0)
            {
                int margem = v.Rosto ? 48 : 0, w = lado - 16, x = v.T.X - margem, a = v.Short ? w * 3 / 2 : w * 9 / 16; v.Foto = new Rectangle(x, v.T.Y - a - 14, w, a + 10);
            }
            else
            {
                int prox = l.Where(o => o.T.Y > v.T.Y + 20).Select(o => o.T.Y).DefaultIfEmpty(tela.Bottom + 400).Min(), a = Math.Max(90, Math.Min(286, prox - v.T.Y - 14)); int w = a * 16 / 9; v.Foto = new Rectangle(v.T.X - 12 - w, v.T.Y - 4, w, a);
            }
            v.Foto = Rectangle.Intersect(v.Foto, Rectangle.FromLTRB(tela.X, tela.Y + 90, tela.Right, tela.Bottom));
        }
    }
    // Depois de descer, as capas ainda estão chegando: espera um pouco (até 1,5 s) enquanto alguma está lisa.
    static Bitmap Foto(List<Visto> l, IntPtr h, out Rectangle j)
    {
        for (int i = 0; i < 6 && l.Count > 0; i++) // a página ainda andando: espera parar e corrige as posições
        {
            int dy = 0; foreach (var v in l) try { var r = v.E.Current.BoundingRectangle; if (r.IsEmpty) continue; int d = (int)r.Y - v.T.Y; if (d != 0) { dy = d; v.T.Offset(0, d); v.Foto.Offset(0, d); } } catch (Exception) { }
            if (dy == 0 && i > 0) break; Thread.Sleep(70);
        }
        var b = Leitor.Janela(h, out j);
        for (int i = 0; i < 5; i++)
        {
            Rectangle q = j; Bitmap f = b; if (!l.Any(v => v.Foto.Width > 60 && v.Foto.Height > 40 && Lisa(f, new Rectangle(v.Foto.X - q.X, v.Foto.Y - q.Y, v.Foto.Width, v.Foto.Height)))) break;
            Thread.Sleep(300); b.Dispose(); b = Leitor.Janela(h, out j);
        }
        return b;
    }
    static bool Lisa(Bitmap b, Rectangle r)
    {
        r = Rectangle.Intersect(r, new Rectangle(0, 0, b.Width, b.Height)); if (r.Width < 20 || r.Height < 20) return false; int mn = 255, mx = 0;
        for (int y = 1; y < 9; y++) for (int x = 1; x < 13; x++) { var c = b.GetPixel(r.X + r.Width * x / 13, r.Y + r.Height * y / 9); int k = (c.R * 3 + c.G * 6 + c.B) / 10; mn = Math.Min(mn, k); mx = Math.Max(mx, k); } return mx - mn < 18;
    }
    static void LeCapas(List<Visto> l, Bitmap b, Rectangle j)
    {
        System.Threading.Tasks.Parallel.ForEach(l.Where(v => v.Leituras == null && v.Foto.Width > 60 && v.Foto.Height > 40), new System.Threading.Tasks.ParallelOptions { MaxDegreeOfParallelism = 4 }, v =>
        {
            try { Bitmap p; lock (b) p = b.Clone(new Rectangle(v.Foto.X - j.X, v.Foto.Y - j.Y, v.Foto.Width, v.Foto.Height), PixelFormat.Format24bppRgb); using (p) v.Leituras = new[] { new { M = 0, Z = 1.5 }, new { M = 1, Z = 1.5 }, new { M = 2, Z = 1.5 }, new { M = 0, Z = 2.5 }, new { M = 1, Z = 2.5 } }.Select(k => string.Join(" ", Leitor.Le(p, new Rectangle(0, 0, p.Width, p.Height), k.Z, k.M).Select(x => string.Join(" ", x.Select(y => y.T))))).Where(x => x.Length > 1).Distinct().ToArray(); } catch (Exception) { }
        });
    }

    // ---------- a IA local olha as capas ----------
    static string Quadro(List<Visto> l, Bitmap b, Rectangle j)
    {
        int col = l.Count <= 4 ? 2 : 3, w = 1200 / col, a = w * 9 / 16 + 26, lin = (l.Count + col - 1) / col;
        using (var q = new Bitmap(1200, lin * a, PixelFormat.Format24bppRgb))
        {
            using (var g = Graphics.FromImage(q)) using (var letra = new Font("Segoe UI", 15, FontStyle.Bold))
            {
                g.Clear(Color.Black); g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                for (int i = 0; i < l.Count; i++)
                {
                    var f = l[i].Foto; int x = i % col * w, y = i / col * a; if (f.Width < 20 || f.Height < 20) continue; double z = Math.Min((w - 8.0) / f.Width, (a - 30.0) / f.Height);
                    g.DrawString("Capa " + (i + 1), letra, Brushes.Yellow, x + 2, y); g.DrawImage(b, new Rectangle(x + 4, y + 27, (int)(f.Width * z), (int)(f.Height * z)), new Rectangle(f.X - j.X, f.Y - j.Y, f.Width, f.Height), GraphicsUnit.Pixel);
                }
            }
            double esc; return Visao.Jpeg(q, new Rectangle(0, 0, q.Width, q.Height), 1200, null, out esc, 85);
        }
    }
    public static readonly List<string> Tempos = new List<string>(); // só números e o que a IA respondeu, para as provas
    static string Pede(string img, string q, int max) { var w = System.Diagnostics.Stopwatch.StartNew(); string r = Agente.OlhaImagem(img, q, max) ?? ""; if (Teste) Tempos.Add(w.ElapsedMilliseconds + " ms, imagem " + img.Length * 3 / 4096 + " KB → " + r.Replace("\n", " / ")); return r; }
    static void LeComIa(List<Visto> l, Bitmap b, Rectangle j, int vez)
    {
        for (int de = 0; de < l.Count && vez == Vez; de += 6)
        {
            var p = l.Skip(de).Take(6).ToList(); string r = Pede(Quadro(p, b, j), "A imagem mostra " + p.Count + " capas de vídeos, numeradas de 1 a " + p.Count + ". Para cada capa, copie exatamente o texto que está escrito dentro da imagem dela. Responda uma linha por capa, no formato “número: texto”. Se a capa não tem texto, escreva “número: -”.", 260);
            foreach (Match m in Regex.Matches(r, @"(?m)^\W*(?:capa )?(\d+)\s*[:.\-]\s*(.+)$", RegexOptions.IgnoreCase)) { int n = int.Parse(m.Groups[1].Value); if (n >= 1 && n <= p.Count) p[n - 1].PelaIa = m.Groups[2].Value.Trim(); }
        }
    }
    static Visto Procura(List<Visto> l, Bitmap b, Rectangle j, string cena, int vez)
    {
        for (int de = 0; de < l.Count && vez == Vez; de += 6)
        {
            var p = l.Skip(de).Take(6).ToList(); string r = Pede(Quadro(p, b, j), "A imagem mostra " + p.Count + " capas de vídeos, numeradas de 1 a " + p.Count + ". Em qual capa aparece isto: “" + cena + "”? Responda só o número da capa, ou 0 se não aparece em nenhuma.", 8);
            var m = Regex.Match(r, @"\d+"); int n = m.Success ? int.Parse(m.Value) : 0; if (n < 1 || n > p.Count || vez != Vez) continue;
            string c = Pede(Quadro(new List<Visto> { p[n - 1] }, b, j), "Nesta capa de vídeo aparece isto: “" + cena + "”? Responda só sim ou não.", 5); if (Regex.IsMatch(Cerebro.Limpa(c), "^sim")) return p[n - 1]; // olha de novo, só essa capa, antes de acreditar
        }
        return null;
    }

    // ---------- procurar e abrir ----------
    static IntPtr Pagina(out string erro)
    {
        IntPtr h; string t; erro = null; if (Visao.SoJanela != IntPtr.Zero) return Visao.SoJanela; if (Clica.YoutubeNaFrente(out h)) return h;
        if (Clica.Navegador(out h, out t, x => Regex.IsMatch(x, @"\bYouTube\b") && !x.Contains("Pesquisa Google"))) { if (Maos.Frente(h)) { Thread.Sleep(250); return h; } erro = "Não consegui trazer o YouTube para a frente."; return IntPtr.Zero; }
        erro = "Não achei o YouTube aberto. Abra o YouTube e me peça de novo."; return IntPtr.Zero;
    }
    public static string Faz(string alvo, int modo)
    {
        using (new Visao.Fisico())
        {
            string erro; IntPtr h = Pagina(out erro); if (h == IntPtr.Zero) return erro; int vez = Vez; Rectangle j; var guardadas = opcoes; opcoes = null; buscar = null;
            if (alvo.StartsWith("#")) { int n; if (guardadas == null || !int.TryParse(alvo.Substring(1), out n) || n < 1 || n > guardadas.Count) return "A página mudou. Pode repetir o pedido?"; var g = guardadas[n - 1]; var a = NaTela(h, out j).FirstOrDefault(v => v.Id == g.Id); return a != null ? Abre(a, h) : "Esse vídeo não está mais na tela. Pode repetir o pedido?"; }
            if (modo == Lista) { var t = NaTela(h, out j); return t.Count == 0 ? "Não achei vídeos na tela." : "Estou vendo: " + string.Join("; ", t.Take(6).Select((v, i) => (i + 1) + ", " + Curto(v.Titulo))) + "."; }
            if (modo == Mouse) return NoMouse(h);
            var conhecidos = new Dictionary<string, Visto>(); int paginas = modo == Longe ? 10 : 5; double andou = 0; bool cena = modo == Olhar;
            for (int p = 0; p < paginas; p++)
            {
                if (p > 0)
                {
                    double passo = .8;
                    if (modo != Longe && p == 1) { if (Rolagem.Anda(h, -.6) != "") continue; andou = -.6; } // talvez tenha passado dele: olha logo acima antes de descer
                    else { Diz(modo == Longe ? "Descendo até achar “" + alvo + "”…" : "Não está nesta parte. Descendo para procurar…"); passo -= Math.Min(0, andou); if (Rolagem.Anda(h, passo) != "") break; andou += passo; }
                    Thread.Sleep(650);
                }
                if (vez != Vez) return ""; var todos = NaTela(h, out j); var l = todos.Where(v => !conhecidos.ContainsKey(v.Id) || conhecidos[v.Id].Foto.Height < v.Foto.Height * .8).ToList(); // a capa que apareceu cortada é lida de novo
                if (l.Count == 0) continue; Visto achei = null;
                if (!cena && modo != Texto) { DaNota(l, alvo, modo); achei = Certo(l, modo); if (achei == null && opcoes != null) return Pergunta(); }
                if (achei == null && modo != SoNome)
                    using (var b = Foto(l, h, out j))
                    {
                        if (!cena) { LeCapas(l, b, j); DaNota(l, alvo, modo); achei = Certo(modo == Texto ? l.Where(v => v.NaCapa >= .8).ToList() : l, modo); if (achei == null && opcoes != null) return Pergunta(); } // "escrito na capa": o título só vale se nenhuma capa servir
                        if (achei == null && vez == Vez && (p == 0 || cena) && modo != Longe && Agente.PodeOlhar)
                        {
                            Diz("Olhando as capas…"); var vistas = l.Where(v => v.Foto.Width > 60 && v.Foto.Height > 40).ToList();
                            try { if (!cena && modo == Texto) { LeComIa(vistas, b, j, vez); DaNota(l, alvo, modo); achei = Certo(l.Where(v => v.NaCapa >= .8).ToList(), modo); if (achei == null && opcoes != null) return Pergunta(); } if (achei == null && vez == Vez && (cena || modo == Nome)) achei = Procura(vistas, b, j, alvo, vez); } catch (System.Net.WebException) { }
                        }
                    }
                if (achei == null && modo == Texto && vez == Vez) { achei = Certo(l, modo); if (achei == null && opcoes != null) return Pergunta(); }
                foreach (var v in l) conhecidos[v.Id] = v; if (vez != Vez) return ""; if (achei != null) return Abre(achei, h);
            }
            if (Math.Abs(andou) > .01 && modo != Longe) Rolagem.Anda(h, -andou); // não achou: devolve a página para onde ele estava
            var quase = conhecidos.Values.Where(v => v.Nota >= .62).OrderByDescending(v => v.Nota).FirstOrDefault();
            if (quase != null && modo != Longe && NaTela(h, out j).Any(v => v.Id == quase.Id)) { opcoes = new List<Visto> { quase }; opcoesAte = DateTime.Now.AddSeconds(40); return "Não achei “" + alvo + "” certinho. O mais parecido é “" + Curto(quase.Titulo) + "”. É esse?"; }
            if (!cena && conhecidos.Count > 0) { buscar = alvo; opcoesAte = DateTime.Now.AddSeconds(40); return "Não achei “" + alvo + "” em " + conhecidos.Count + " vídeos" + (andou > 0 ? ", nem descendo a página" : "") + ". Quer que eu pesquise no YouTube?"; }
            return conhecidos.Count == 0 ? "Não achei vídeos nessa página." : "Não achei “" + alvo + "”: olhei " + conhecidos.Count + " vídeos" + (andou > 0 ? ", descendo a página" : "") + ". Me diga outro pedaço do título ou a posição.";
        }
    }
    // Um só bem na frente dos outros, ou nada; se vários servem igual, ela pergunta qual.
    static Visto Certo(List<Visto> l, int modo)
    {
        var o = l.OrderByDescending(v => v.Nota).ToList(); if (o.Count == 0 || o[0].Nota < .8) return null; var iguais = o.Where(v => o[0].Nota - v.Nota < .04).OrderBy(l.IndexOf).ToList();
        if (iguais.Count == 1) return iguais[0]; if (o[0].Nota < .86) return null;
        opcoes = iguais.Take(5).ToList(); opcoesAte = DateTime.Now.AddSeconds(40); return null;
    }
    static string Pergunta() { return "Achei " + opcoes.Count + ": " + string.Join("; ", opcoes.Take(3).Select((v, i) => "o " + Ordem[i] + " é “" + Curto(v.Titulo) + "”")) + (opcoes.Count > 3 ? "…" : "") + ". Qual deles?"; }
    static string Curto(string s) { s = Regex.Replace(s ?? "", @"\s*#\S+", "").Trim(); return s.Length > 42 ? s.Substring(0, 41).TrimEnd() + "…" : s; }
    static string NoMouse(IntPtr h)
    {
        PONTO p; GetCursorPos(out p); Rectangle j; var l = NaTela(h, out j); var v = l.FirstOrDefault(x => Rectangle.Union(x.Foto.Width > 0 ? x.Foto : x.T, x.T).Contains(p.X, p.Y));
        return v != null ? Abre(v, h) : l.Count == 1 ? Abre(l[0], h) : "Qual deles? Diga um pedaço do título, o que está na capa ou a posição, ou deixe o mouse em cima dele.";
    }

    // Aperta e confere: só diz que abriu se a página mudou mesmo.
    static string Situacao(IntPtr h) { var s = new StringBuilder(400); GetWindowText(h, s, 400); return Regex.Replace(s.ToString(), @"^\(\d+\) ", ""); }
    static bool Mudou(IntPtr h, string antes, string titulo)
    {
        for (int i = 0; i < 28; i++) { Thread.Sleep(150); string t = Situacao(h); if (t != antes && t != "" && !Regex.IsMatch(t, @"^YouTube(?: - |$)")) return true; } return false;
    }
    static string Abre(Visto v, IntPtr h)
    {
        string antes = Situacao(h); if (antes.StartsWith(v.Titulo) && v.Titulo.Length > 5) return "Esse vídeo já está aberto.";
        try { object p; if (v.E.TryGetCurrentPattern(InvokePattern.Pattern, out p)) ((InvokePattern)p).Invoke(); } catch (ElementNotAvailableException) { return "A página mudou. Pode repetir o pedido?"; } catch (Exception) { }
        if (Mudou(h, antes, v.Titulo)) return "Abrindo “" + Curto(v.Titulo) + "”.";
        if (Visao.SoJanela == IntPtr.Zero) { Maos.ClicaMarca(new Marca { Nome = v.Titulo, R = v.T, E = v.E }, h); if (Mudou(h, antes, v.Titulo)) return "Abrindo “" + Curto(v.Titulo) + "”."; } // segunda tentativa, com o mouse
        return "Não consegui abrir “" + Curto(v.Titulo) + "”: cliquei, mas a página não mudou.";
    }

    // Prova: o que ela enxerga numa janela.
    public static string Conta(IntPtr h, bool ia)
    {
        using (new Visao.Fisico())
        {
            var w = System.Diagnostics.Stopwatch.StartNew(); Rectangle j; var l = NaTela(h, out j); long a = w.ElapsedMilliseconds; var sb = new StringBuilder(); long c;
            using (var b = Foto(l, h, out j)) { long b0 = w.ElapsedMilliseconds; LeCapas(l, b, j); c = w.ElapsedMilliseconds - b0; if (ia) { var com = l.Where(v => v.Foto.Width > 60 && v.Foto.Height > 40).ToList(); LeComIa(com.Take(1).ToList(), b, j, Vez); long i0 = w.ElapsedMilliseconds; LeComIa(com, b, j, Vez); sb.AppendLine("IA lendo " + com.Count + " capas: " + (w.ElapsedMilliseconds - i0) + " ms"); System.IO.File.WriteAllBytes("quadro.jpg", Convert.FromBase64String(Quadro(com.Take(6).ToList(), b, j))); } }
            sb.AppendLine("achar " + a + " ms, ler capas " + c + " ms, total " + w.ElapsedMilliseconds + " ms"); foreach (var v in l) sb.AppendLine((v.Short ? "S " : "V ") + v.Id + " " + v.Foto + " | " + v.Titulo + " | " + v.Canal + " | LIDO: " + v.Escrito + (ia ? " | IA: " + v.PelaIa : "")); foreach (string t in Tempos) sb.AppendLine("IA: " + t); return sb.ToString();
        }
    }
    struct PONTO { public int X, Y; }
    [DllImport("user32.dll")] static extern bool GetCursorPos(out PONTO p);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
}
