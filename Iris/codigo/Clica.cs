// Clica no vídeo ou resultado de número N da página aberta no navegador: "clica no terceiro vídeo do YouTube", "abre o segundo resultado".
// Lê só os links da página, pela acessibilidade do próprio Windows, e aperta um deles. Não lê o que foi digitado, senhas nem o histórico.
// Clicar num link é coisa simples, então faz direto; e ela diz qual foi.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Automation;

public static class Clica
{
    static readonly string[] Raizes = { "primeir", "segund", "terceir", "quart", "quint", "sext", "setim", "oitav", "non", "decim" };
    static readonly string[] Ordinais = { "primeiro", "segundo", "terceiro", "quarto", "quinto", "sexto", "sétimo", "oitavo", "nono", "décimo" };
    static readonly string[] Contas = { "um", "dois", "tres", "quatro", "cinco", "seis", "sete", "oito", "nove", "dez" };
    static readonly HashSet<string> Navegadores = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "chrome", "msedge", "firefox", "brave", "opera", "vivaldi" };

    public static Acao Entende(string frase)
    {
        Acao cp = Capa.Entende(frase); if (cp != null) return cp; // pelo título, pelo canal ou pelo que está na capa
        string f = Cerebro.Limpa(frase);
        f = Regex.Replace(f, @"^((iris|oi|ei|ok|olha|entao|por favor|pode|voce pode|voce consegue|da pra|da para|quero que voce|eu quero que voce|agora|ai|e)\s+)+", "");
        var m = Regex.Match(f, @"^(clica|clique|clicar|aperta|aperte|abre|abra|abrir|toca|toque|tocar|coloca|coloque|bota|bote|poe|entra|entre|seleciona|selecione|escolhe|escolha|assiste|quero ver|quero assistir)( ai)?( no| na| num| numa| em| o| a| pro| pra| para o| para a)? (.+)$");
        if (!m.Success) return null;
        string verbo = m.Groups[1].Value, r = " " + m.Groups[4].Value + " ";
        if (Regex.IsMatch(r, @" (\d{1,2}|dois|tres|quatro|cinco|uns|alguns) (videos|shorts|resultados|links|opcoes|itens) ")) return null; // "escolhe 3 vídeos" é quantidade, não posição
        string tipo = Regex.IsMatch(r, @" shorts? ") ? "short" : Regex.IsMatch(r, @" (videos?|clipes?) ") ? "video" : Regex.IsMatch(r, @" (resultados?|links?|opcao|opcoes|itens?|item) ") ? "resultado" : null;
        var nome = Regex.Match(r.Trim(), @"^(?:(?:naquele|nesse|neste|aquele|esse|este|um) )?video (?:do canal|da|do|de|sobre|chamado) (.+?)(?: no youtube| (?:que )?(?:ta |esta )?(?:aparecendo |aparece )?(?:ai |ali )?na tela| da tela| ai| ali)?$");
        if (nome.Success && nome.Groups[1].Value != "youtube")
            return new Acao { Tipo = "youtube-tela", Alvo = nome.Groups[1].Value };
        int n = Numero(r); if (n == 0) return null;
        if (tipo == null)
        {
            // Sem dizer o quê ("abre o terceiro"), só com verbo de clicar e quase nada depois, para não confundir com "abre o primeiro projeto".
            if (!Regex.IsMatch(verbo, "^(clica|clique|clicar|aperta|aperte|abre|abra|abrir|entra|entre|seleciona|selecione|escolhe|escolha)$")) return null;
            if (!Regex.IsMatch(r.Trim(), @"^\S+( (dai|ai|ali|da lista|da tela|da pagina|do youtube|do google|que aparece|que apareceu))*$")) return null;
            tipo = "";
        }
        else if (Regex.IsMatch(verbo, "^(toca|toque|tocar|coloca|coloque|bota|bote|poe)$") && tipo != "video" && tipo != "short") return null; // "toca a segunda" é música
        return new Acao { Tipo = "clicar", Alvo = tipo, Num = n };
    }

    public static Acao PeloContexto(string frase, bool aceitaNome)
    {
        string f = Regex.Replace(Cerebro.Limpa(frase), @"^((ei|oi|iris|agora|por favor|pode|voce pode) )+", "");
        if (Regex.IsMatch(f, @"^(pesquis|procur|busc|como |quem |qual |quando |onde |por que |me |o que |sera |voce |eu )") || frase.TrimEnd().EndsWith("?")) return null;
        var m = Regex.Match(f, @"^(?:(?:clica|clique|abre|abra|toca|coloca|bota|quero ver|quero assistir) )?(?:no |na |o |a |nesse |naquele |esse |aquele )?(?:video |canal |do canal |da |do )(?:(?:do|da|de|sobre) )?(?:canal )?(.+?)(?: (?:que )?(?:ta|esta|aparece) (?:ai |ali )?na tela| no youtube| ai| ali)?$");
        if (m.Success && m.Groups[1].Value != "youtube") return new Acao { Tipo = "youtube-tela", Alvo = m.Groups[1].Value };
        if (!aceitaNome || f.Split(' ').Length > 5 || Cerebro.NaoEComigo(frase) ||
            Regex.IsMatch(f, @"^(explica|ajuda|mostra|abre|fecha|clica|toca|quero|faz|diz|e |da pra|tem como|quanto|porque|preciso|confere|calcula|traduz|resume|repete|de novo|deixa|esquece)\b")) return null;
        return new Acao { Tipo = "youtube-tela", Alvo = f, Num = 1 };
    }

    public static bool TemNumero(string r) { return Numero(r) != 0; }
    static int Numero(string r)
    {
        if (Regex.IsMatch(r, @" penultim[oa] ")) return -2;
        if (Regex.IsMatch(r, @" ultim[oa] ")) return -1;
        for (int i = 0; i < Raizes.Length; i++) if (Regex.IsMatch(r, " " + Raizes[i] + "[oa] ")) return i + 1;
        var m = Regex.Match(r, @" (\d{1,2})(º|ª|o|a) "); if (m.Success) return Faixa(int.Parse(m.Groups[1].Value));
        m = Regex.Match(r, @" (videos?|shorts?|resultados?|links?|opcao|item|numero) (numero )?(\d{1,2}|um|dois|tres|quatro|cinco|seis|sete|oito|nove|dez) ");
        if (m.Success) { string v = m.Groups[3].Value; int k = Array.IndexOf(Contas, v); return Faixa(k >= 0 ? k + 1 : int.Parse(v)); }
        m = Regex.Match(r.Trim(), @"^(\d{1,2})( (video|short|resultado|link|item|opcao)\b|$)"); if (m.Success) return Faixa(int.Parse(m.Groups[1].Value));
        return 0;
    }
    static int Faixa(int n) { return n >= 1 && n <= 30 ? n : 0; }

    public static string Ordinal(int n) { return n == -1 ? "último" : n == -2 ? "penúltimo" : n >= 1 && n <= 10 ? Ordinais[n - 1] : n + "º"; }

    public class Item { public AutomationElement E; public string Nome = "", Chave = ""; public System.Windows.Rect R = System.Windows.Rect.Empty; }

    public static string Faz(Acao a)
    {
        IntPtr h; string titulo; if (!Navegador(out h, out titulo)) return "Não achei um navegador aberto. Abre a página e me pede de novo.";
        bool google = Regex.IsMatch(titulo, @"Pesquisa Google|Google Search"), youtube = Regex.IsMatch(titulo, @"YouTube");
        if (a.Alvo == "resultado" && !google && !youtube) return "Nessa página eu ainda não sei contar. Sei contar os vídeos do YouTube e os resultados da pesquisa do Google.";
        string achou = a.Alvo == "short" ? "short" : google && a.Alvo != "video" ? "resultado" : "video";
        var raiz = AutomationElement.FromHandle(h); List<Item> l = new List<Item>();
        for (int vez = 0; vez < 16 && l.Count < Math.Max(1, a.Num); vez++) // o Chrome só monta a acessibilidade da página quando alguém pergunta pela primeira vez
        {
            if (vez > 0) Thread.Sleep(400); // 20/12/2026: logo depois de "abre o YouTube" a página ainda está carregando; espera até ~6 s os vídeos aparecerem
            var links = Links(raiz); l = achou == "resultado" ? Resultados(links) : Videos(links, achou == "short");
        }
        string coisa = achou == "video" ? "vídeo" : achou;
        if (l.Count == 0) return achou == "resultado" ? "Não achei resultados na pesquisa aberta." : "Não achei " + coisa + "s na página aberta.";
        int i = a.Num < 0 ? l.Count + a.Num : a.Num - 1;
        if (i < 0 || i >= l.Count) return "Só achei " + l.Count + " " + coisa + (l.Count == 1 ? "" : "s") + " daqui para baixo na página.";
        Aperta(l[i].E, h);
        string nome = Regex.Replace(l[i].Nome, @"(,?\s+(e\s+)?\d+ (horas?|minutos?|segundos?))+$", "").Trim(); // a duração vem grudada no título
        nome = nome.Length > 70 ? nome.Substring(0, 70).TrimEnd() + "…" : nome;
        return "Abrindo o " + Ordinal(a.Num) + " " + coisa + (nome == "" ? "." : ": " + nome + (Regex.IsMatch(nome, @"[.!?…]$") ? "" : "."));
    }

    // "Pula o anúncio": aperta o botão "Pular" do YouTube. Se o anúncio ainda está contando, espera o botão aparecer por uns segundos.
    static readonly System.Text.RegularExpressions.Regex Pular = new System.Text.RegularExpressions.Regex(@"^(pular|skip)( (o |os )?(an[uú]ncios?|ads?))?$|^pular an[uú]ncio", RegexOptions.IgnoreCase);
    public static string PulaAnuncio()
    {
        IntPtr h; string titulo; if (!Navegador(out h, out titulo)) return "Não achei um navegador aberto.";
        if (!Regex.IsMatch(titulo, "YouTube")) return "Não achei o YouTube na frente.";
        var raiz = AutomationElement.FromHandle(h); var fim = DateTime.Now.AddSeconds(8); bool viuAnuncio = false;
        while (true)
        {
            AutomationElement b = BotaoPular(raiz, ref viuAnuncio);
            if (b != null) { Aperta(b, h); return ""; } // pulou: não precisa aparecer nada
            if (DateTime.Now > fim || (!viuAnuncio && DateTime.Now > fim.AddSeconds(-6))) break; // sem sinal de anúncio, desiste logo
            Thread.Sleep(500);
        }
        return viuAnuncio ? "Esse anúncio ainda não deixa pular. Me pede de novo quando aparecer “Pular”." : "Não vi anúncio no vídeo agora.";
    }
    // Pular sozinha (20/12/2026, pedido dele): a cada pouco olha só o player do YouTube (rápido, ~40 ms) e aperta o "Pular" quando aparece.
    // Só pelo botão de apertar do próprio Chrome: nunca mexe no mouse nem traz a janela para a frente.
    static IntPtr playerDe; static AutomationElement player; static DateTime procurou;
    public static bool PulaSozinho()
    {
        IntPtr h; string titulo; if (!Navegador(out h, out titulo) || !Regex.IsMatch(titulo, "YouTube")) return false;
        try
        {
            if (player == null || h != playerDe)
            {
                if (h == playerDe && (DateTime.Now - procurou).TotalSeconds < 6) return false; procurou = DateTime.Now; playerDe = h;
                player = AutomationElement.FromHandle(h).FindFirst(TreeScope.Descendants, new PropertyCondition(AutomationElement.AutomationIdProperty, "movie_player")); if (player == null) return false;
            }
            foreach (AutomationElement e in player.FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button)))
            {
                var c = e.Current; if (c.IsOffscreen || !((c.AutomationId ?? "").StartsWith("skip-button") || Pular.IsMatch((c.Name ?? "").Trim()))) continue;
                object p; if (e.TryGetCurrentPattern(InvokePattern.Pattern, out p)) { ((InvokePattern)p).Invoke(); return true; }
            }
        }
        catch (Exception) { player = null; }
        return false;
    }
    static AutomationElement BotaoPular(AutomationElement raiz, ref bool viuAnuncio)
    {
        var cr = new CacheRequest(); cr.Add(AutomationElement.NameProperty); cr.Add(AutomationElement.IsOffscreenProperty); cr.Add(AutomationElement.ControlTypeProperty); cr.TreeScope = TreeScope.Element;
        AutomationElementCollection c;
        using (cr.Activate()) c = raiz.FindAll(TreeScope.Descendants, new OrCondition(new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button), new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Text)));
        foreach (AutomationElement e in c)
        {
            string n = ((e.GetCachedPropertyValue(AutomationElement.NameProperty) as string) ?? "").Trim(); if (n == "") continue;
            object fora = e.GetCachedPropertyValue(AutomationElement.IsOffscreenProperty); if (fora is bool && (bool)fora) continue;
            if (Regex.IsMatch(n, @"^(Patrocinado|Anúncio|Sponsored|Ad)\b|O vídeo será reproduzido após o anúncio|Video will play after ad", RegexOptions.IgnoreCase)) viuAnuncio = true;
            if (Pular.IsMatch(n)) { viuAnuncio = true; return e; }
        }
        return null;
    }

    public static List<Item> Links(AutomationElement raiz, bool soVisiveis = false)
    {
        var cr = new CacheRequest(); cr.Add(AutomationElement.NameProperty); cr.Add(AutomationElement.IsOffscreenProperty); cr.Add(AutomationElement.BoundingRectangleProperty); cr.Add(ValuePattern.ValueProperty); cr.TreeScope = TreeScope.Element;
        AutomationElementCollection c; using (cr.Activate()) c = raiz.FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Hyperlink));
        var todos = new List<Item>(); int primeiro = -1;
        foreach (AutomationElement e in c)
        {
            string url = e.GetCachedPropertyValue(ValuePattern.ValueProperty) as string ?? "", nome = (e.GetCachedPropertyValue(AutomationElement.NameProperty) as string ?? "").Trim();
            var it = new Item { E = e, Nome = Regex.Replace(nome, @"\s+", " "), Chave = url }; todos.Add(it);
            object fora = e.GetCachedPropertyValue(AutomationElement.IsOffscreenProperty); object b = e.GetCachedPropertyValue(AutomationElement.BoundingRectangleProperty); if (b is System.Windows.Rect) it.R = (System.Windows.Rect)b;
            bool some = fora is bool && (bool)fora; if (b is System.Windows.Rect && (((System.Windows.Rect)b).IsEmpty || ((System.Windows.Rect)b).Width < 2)) some = true;
            if (soVisiveis && (some || it.R.IsEmpty || it.R.Height < 2)) { todos.RemoveAt(todos.Count - 1); continue; }
            if (!some && primeiro < 0) primeiro = todos.Count - 1;
        }
        return primeiro > 0 ? todos.GetRange(primeiro, todos.Count - primeiro) : todos; // na ordem da página, do que está na tela para baixo; o que já passou para cima não conta
    }

    // Vídeos do YouTube: a miniatura e o título apontam para o mesmo vídeo; conta uma vez só, com o nome mais comprido.
    // Anúncio não conta (o vídeo patrocinado vem junto de links de propaganda com o mesmo video_id). Shorts só quando pedidos.
    public static List<Item> Videos(List<Item> links, bool shorts)
    {
        var l = new List<Item>(); var por = new Dictionary<string, Item>(); var anuncio = new HashSet<string>();
        foreach (var it in links) { var q = Regex.Match(it.Chave, @"googleadservices\.com/.*[?&]video_id=([\w-]{11})"); if (q.Success) anuncio.Add(q.Groups[1].Value); }
        // 20/12/2026: o cartão de anúncio da página inicial nem sempre traz o video_id; então todo vídeo no mesmo cartão de um link de propaganda também não conta.
        var areas = links.Where(x => !x.R.IsEmpty && Regex.IsMatch(x.Chave, @"googleadservices\.|doubleclick\.net|/pagead/|[?&]adurl=|[?&]ad_type=", RegexOptions.IgnoreCase)).Select(x => x.R).ToList();
        Func<System.Windows.Rect, bool> noAnuncio = r => !r.IsEmpty && areas.Any(a => Math.Min(r.Right, a.Right) - Math.Max(r.Left, a.Left) > Math.Min(r.Width, a.Width) * .5 && (r.Height < 80 ? (a.Top + a.Bottom) / 2 > r.Top - 10 && (a.Top + a.Bottom) / 2 < r.Bottom + 100 : Math.Abs((r.Top + r.Bottom) / 2 - (a.Top + a.Bottom) / 2) < 260)); // 22/12/2026: visto pelo título, o link de propaganda fica embaixo dele; o vídeo que vem depois do anúncio não é anúncio
        foreach (var it in links)
        {
            var m = Regex.Match(it.Chave, shorts ? @"youtube\.com/shorts/([\w-]{11})" : @"youtube\.com/watch\?(?:.*&)?v=([\w-]{11})"); if (!m.Success || anuncio.Contains(m.Groups[1].Value) || noAnuncio(it.R)) continue;
            Item j; if (por.TryGetValue(m.Groups[1].Value, out j)) { if (it.Nome.Length > j.Nome.Length && !Regex.IsMatch(it.Nome, @"^\d+:\d")) j.Nome = it.Nome; continue; }
            var novo = new Item { E = it.E, R = it.R, Nome = Regex.IsMatch(it.Nome, @"^\d+:\d") ? "" : it.Nome, Chave = m.Groups[1].Value }; por[novo.Chave] = novo; l.Add(novo);
        }
        return l;
    }

    static string Normaliza(string s)
    {
        return Regex.Replace(Cerebro.Limpa(s), @"[^\p{L}\d]+", " ").Trim();
    }

    // Cada canal pertence ao cartão mais próximo, nunca à coluna vizinha.
    static List<Item> Combina(List<Item> links, string pedido, bool soNome)
    {
        string q = Normaliza(pedido), junto = q.Replace(" ", "");
        var videos = Videos(links, false);
        var canais = new HashSet<Item>();
        if (junto.Length < 2) return new List<Item>();
        foreach (var c in links)
        {
            var m = Regex.Match(c.Chave, @"^https?://(?:www\.|m\.)?youtube\.com/(?:@|channel/|c/|user/)([^/?#]+)");
            if (!m.Success) continue;
            string nome = Normaliza(Regex.Replace(c.Nome, @"(?i)\s*(?:verificado|verified)$", ""));
            if (nome.Replace(" ", "") != junto && Normaliza(m.Groups[1].Value).Replace(" ", "") != junto) continue;
            // Miniatura acima do canal na página inicial ou à esquerda nos resultados.
            var perto = videos.Select(v => new { Video = v, R = v.R })
                .Where(x => x.R.Width >= 60 && c.R.Top >= x.R.Top - 5 &&
                    ((c.R.Left >= x.R.Left - 5 && c.R.Left < x.R.Right && c.R.Top <= x.R.Bottom + 100) ||
                     (c.R.Left >= x.R.Right && c.R.Left < x.R.Right + 85 && c.R.Top < x.R.Bottom)))
                .OrderBy(x => Math.Abs(c.R.Top - x.R.Bottom) + Math.Abs(c.R.Left - x.R.Left) * .25)
                .FirstOrDefault();
            if (perto != null) canais.Add(perto.Video);
        }
        if (canais.Count > 0) return videos.Where(canais.Contains).ToList();
        return videos.Where(v => {
            string titulo = Normaliza(v.Nome);
            return titulo == q || (!soNome && (" " + titulo + " ").Contains(" " + q + " "));
        }).ToList();
    }

    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    public static bool YoutubeNaFrente(out IntPtr h)
    {
        h = GetForegroundWindow();
        IntPtr navegador; string t;
        return Navegador(out navegador, out t) && navegador == h && Regex.IsMatch(t, @"\bYouTube\b") && !t.Contains("Pesquisa Google");
    }

    public static string NaTela(string pedido, bool soNome)
    {
        IntPtr h;
        if (!YoutubeNaFrente(out h)) return "Deixe o YouTube na frente para eu identificar o vídeo.";
        var raiz = AutomationElement.FromHandle(h);
        var links = Links(raiz, true);
        for (int i = 0; i < 5 && Videos(links, false).Count == 0; i++)
        {
            Thread.Sleep(350);
            links = Links(raiz, true);
        }
        var opcoes = Combina(links, pedido, soNome);
        if (opcoes.Count == 0) return "Não identifiquei esse vídeo na tela. Pode dizer um trecho do título ou a posição?";
        if (opcoes.Count > 1) return "Achei " + opcoes.Count + " vídeos. Diga “abre o vídeo sobre” e um trecho do título.";
        var alvo = opcoes[0];
        if (GetForegroundWindow() != h || alvo.E.Current.IsOffscreen ||
            !(alvo.E.GetCurrentPropertyValue(ValuePattern.ValueProperty) as string ?? "").Contains("v=" + alvo.Chave))
            return "A página mudou. Pode repetir o pedido?";
        Aperta(alvo.E, h);
        return "Abrindo o vídeo " + alvo.Nome;
    }

    // Resultados da pesquisa do Google: os links que saem do Google e têm um título dentro (os da caixa de resposta da IA e das imagens não têm).
    static List<Item> Resultados(List<Item> links)
    {
        var l = new List<Item>(); var vistos = new HashSet<string>();
        foreach (var it in links)
        {
            if (!Regex.IsMatch(it.Chave, "^https?://") || it.Nome == "") continue;
            string dono = Regex.Match(it.Chave, @"^https?://([^/]+)").Groups[1].Value.ToLowerInvariant();
            if (Regex.IsMatch(dono, @"(^|\.)(google|googleadservices|gstatic|youtube)\.|^webcache\.")) continue;
            string chave = Regex.Replace(it.Chave, "#.*$", ""); if (vistos.Contains(chave) || !Titulo(it.E)) continue; vistos.Add(chave);
            l.Add(new Item { E = it.E, Nome = Regex.Replace(it.Nome, @"\s+https?://.*$", ""), Chave = chave });
        }
        return l;
    }
    static readonly HashSet<string> Cabecalhos = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "título", "titulo", "cabeçalho", "cabecalho", "heading", "encabezado" };
    static bool Titulo(AutomationElement e)
    {
        try { var c = TreeWalker.ControlViewWalker.GetFirstChild(e); return c != null && Cabecalhos.Contains(c.Current.LocalizedControlType ?? ""); } catch (Exception) { return false; }
    }

    static void Aperta(AutomationElement e, IntPtr h)
    {
        if (!Cuidado.Clique("", "video", e, h)) throw new InvalidOperationException(Cuidado.Negado); object p; if (e.TryGetCurrentPattern(InvokePattern.Pattern, out p)) { ((InvokePattern)p).Invoke(); return; }
        // sem o botão de "apertar": clica com o mouse no meio do link e devolve o mouse para onde estava
        var r = e.Current.BoundingRectangle; if (r.IsEmpty) throw new InvalidOperationException("o link sumiu da tela");
        PONTO antes; GetCursorPos(out antes); SetForegroundWindow(h); Thread.Sleep(120);
        SetCursorPos((int)(r.Left + r.Width / 2), (int)(r.Top + r.Height / 2)); mouse_event(2, 0, 0, 0, UIntPtr.Zero); mouse_event(4, 0, 0, 0, UIntPtr.Zero); Thread.Sleep(60); SetCursorPos(antes.X, antes.Y);
    }

    // O navegador que está mais na frente, minimizado não conta.
    public static bool Navegador(out IntPtr h, out string titulo, Func<string, bool> filtro = null)
    {
        IntPtr achei = IntPtr.Zero; string t = ""; uint eu = (uint)Process.GetCurrentProcess().Id;
        EnumWindows((w, z) =>
        {
            if (!IsWindowVisible(w) || filtro == null && IsIconic(w)) return true; uint pid; GetWindowThreadProcessId(w, out pid); if (pid == eu) return true;
            var s = new StringBuilder(300); GetWindowText(w, s, 300); if (s.Length == 0) return true;
            try { using (var p = Process.GetProcessById((int)pid)) if (!Navegadores.Contains(p.ProcessName)) return true; } catch (Exception) { return true; }
            if (filtro != null && !filtro(s.ToString())) return true;
            achei = w; t = s.ToString(); return false;
        }, IntPtr.Zero);
        h = achei; titulo = t; return achei != IntPtr.Zero;
    }

    struct PONTO { public int X, Y; }
    delegate bool Cada(IntPtr h, IntPtr l);
    [DllImport("user32.dll")] static extern bool EnumWindows(Cada c, IntPtr l);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint pid);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool GetCursorPos(out PONTO p);
    [DllImport("user32.dll")] static extern bool SetCursorPos(int x, int y);
    [DllImport("user32.dll")] static extern void mouse_event(uint f, int x, int y, uint d, UIntPtr e);
}
