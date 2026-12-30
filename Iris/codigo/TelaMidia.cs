// Tela cheia é uma operação sobre UMA janela. Nunca encaminhar um pedido
// do Spotify ao navegador. A entrada e a saída são idempotentes.
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Automation;

public static class TelaMidia
{
    const string Aplicativo = @"(?:youtube|spotify)";
    const string Tela = @"(?:tela cheia|tela inteira|full ?screen)";
    public static Acao Pedido(string f, Acao anterior = null)
    {
        if (anterior == null || anterior.Tipo != "escrever-em") f = Normal(f);
        if (!Regex.IsMatch(f, @"\b(?:cheia|inteira|full ?screen)\b")) return null;
        f = Regex.Replace(f, @"\b(?:you tube|iu tube|iutube|iutubi|youtubi)\b", "youtube");
        f = Regex.Replace(f, @"\b(?:spot fy|spotifai|espotifai|spotfy)\b", "spotify");
        f = Regex.Replace(f, @"\b(?:entao ela|em tela|em tela de|em tela em tela) cheia$", "em tela cheia");
        if (f == "cheia" || f == "ela cheia")
        {
            string recente = AlvoRecente(anterior);
            return recente == null || recente == "ativa" ? Pergunta(1) : new Acao { Tipo = "tela-midia", Alvo = recente, Num = 1 };
        }
        if (!Regex.IsMatch(f, @"\b" + Tela + @"\b") || Regex.IsMatch(f, @"^(?:pesquisa|procura|busca|escreve|digita|me lembra|como|o que|porque|por que)\b")) return null;
        bool yt = Regex.IsMatch(f, @"\byoutube\b"), sp = Regex.IsMatch(f, @"\bspotify\b");
        bool sai = Regex.IsMatch(f, @"^(?:sai|saia|sair|tira|tire|tirar|volta|desativa|desative|fecha|remove|cancela)\b");
        int modo = sai ? -1 : Regex.IsMatch(f, @"^(?:abr[ae]|abrir|inicia|inicie)\b") ? 2 : 1;
        if (yt && sp || (yt || sp) && Regex.IsMatch(f, @"\byoutube music\b|\bspotify (web|no navegador)\b")) return Pergunta(modo);
        if (!yt && !sp && Regex.IsMatch(f, @"^(?:(?:coloca|coloque|poe|bota|deixa|sai|sair|tira|volta) )?(?:(?:o|esse) video |ele |ela )?(?:(?:em|na|da|de) )?" + Tela + "$"))
        {
            string recente = AlvoRecente(anterior);
            if (f.Contains("video")) recente = "youtube";
            return new Acao { Tipo = "tela-midia", Alvo = recente ?? "ativa", Num = modo };
        }
        if (!yt && !sp) return null;
        if (Regex.IsMatch(f, @"\b(?:nao|esquece|deixa pra la)\b"))
            return new Acao { Tipo = "fala", Alvo = "Tudo bem, mantive a tela como estava." };
        if (!Regex.IsMatch(f, @"^(?:(?:quero|eu quero|quero que voce|eu quero que voce) )?(?:(?:abr[ae]|abrir|coloca|coloque|colocar|inicia|inicie|poe|ponha|bota|deixa|deixe|ativa|ative|entra|sai|saia|sair|tira|tire|tirar|volta|desativa|desative|fecha|remove|cancela) )?(?:(?:o|a|da|do|de|no|na|em|para|pra|pro|modo|coloca|coloque|deixa|poe|video|aplicativo|app|player|musica|ele|ela|esse|essa|meu|minha|e|ai|la|" + Aplicativo + "|" + Tela + @")(?: |$))+$"))
            return Pergunta(modo);
        return new Acao { Tipo = "tela-midia", Alvo = yt ? "youtube" : "spotify", Num = modo };
    }
    // "tira do tela cheia", "sai do modo tela cheia", "não quero mais tela cheia", "diminui a tela": é tudo sair da tela cheia
    public static string Normal(string f)
    {
        string s = Regex.Replace(f, @"^(?:(?:iris|por favor|pode|voce pode|agora|ai|e|entao|eu quero que voce|quero que voce) )+(?=\S)", ""); s = Regex.Replace(s, @" (?:por favor|agora|ai|pra mim|para mim)$", "");
        const string Q = @"(?: (?:d?o|d?esse|n?o) (?<v>video|filme|youtube|spotify))?";
        if (Regex.IsMatch(s, @"\b(?:tela|modo)\b")) s = Regex.Replace(s, @"\b(?:d[aeo]|dess[ea]|dest[ea]|n[ao]|em|a|o|ess[ea]) (?:modo )?(?:de |em )?(?:tela (?:cheia|inteira|toda)|full ?screen)\b", x => Regex.IsMatch(x.Value, "^(?:em|n[ao]) ") ? "em tela cheia" : "da tela cheia");
        var m = Regex.Match(s, @"^(?:nao quero mais|nao quero|chega|para|para com|desliga|desativa|desative|cancela|remove|fecha|acaba com|tira|tire|tirar|sai|saia|sair|volta|desfaz)(?: (?:ficar|deixar|ver|usar))?" + Q + @"(?: (?:da|em|a|de))? tela cheia" + Q + "$");
        if (!m.Success) m = Regex.Match(s, @"^(?:diminui|diminua|reduz|encolhe|minimiza)" + Q + @"(?: (?:a|essa) tela)?" + Q + @"$|^(?:deixa|coloca|bota|poe|volta|faz)(?: (?:a|essa|em|na|pra|para))* tela (?:ficar )?(?:menor|normal|pequena|ao normal|no normal|do tamanho normal|no tamanho normal|como (?:era|estava)(?: antes)?)" + Q + "$|^tela (?:normal|menor)$");
        if (!m.Success || Regex.IsMatch(s, @"^(?:diminui|diminua|reduz|encolhe|minimiza)(?: (?:o|do|esse|desse|no|nesse) (?:youtube|spotify))?$")) return s == f || !Regex.IsMatch(s, @"\btela cheia\b") ? f : s;
        string v = m.Groups["v"].Value; return v == "youtube" || v == "spotify" ? "tira o " + v + " da tela cheia" : v == "video" ? "tira o video da tela cheia" : "sai da tela cheia";
    }
    static Acao Pergunta(int modo)
    {
        return new Acao { Tipo = "fala", Alvo = "Tela cheia no YouTube ou no Spotify?", EsperaNome = true, Num = modo };
    }
    static string AlvoRecente(Acao a)
    {
        if (a == null) return null;
        if (a.Tipo == "tela-midia") return a.Alvo;
        if (a.Tipo == "site" && a.Alvo == "youtube.com" || a.Tipo == "video" || a.Tipo == "youtube-busca" || a.Tipo == "youtube-tela") return "youtube";
        if (a.Tipo == "app" && Cerebro.Limpa(a.Alvo) == "spotify" || a.Tipo == "spotify" || a.Tipo == "spotify-top") return "spotify";
        return null;
    }
    public static Acao Escolhe(string f, int modo)
    {
        string n = Antecipacao.Destino("abre " + f);
        if (n != "youtube" && n != "spotify") return null;
        return new Acao { Tipo = "tela-midia", Alvo = n, Num = modo };
    }

    public static bool YouTube(string titulo)
    {
        return Regex.IsMatch(titulo ?? "", @"(?:^|[-–—]\s+)(?:\(\d+\) )?YouTube(?:\s+[-–—]\s+(?:.*[-–—]\s+)?(?:Google Chrome|Microsoft Edge|Mozilla Firefox|Brave|Opera|Vivaldi)(?:\s+.*)?)?$", RegexOptions.IgnoreCase) &&
            !Regex.IsMatch(titulo, @"Pesquisa Google|Google Search|YouTube Music|Spotify –", RegexOptions.IgnoreCase);
    }
    static IntPtr Janela(string alvo)
    {
        if (alvo == "spotify") return Musica.JanelaSpotify();
        IntPtr h; string titulo;
        return alvo == "youtube" && Clica.Navegador(out h, out titulo, YouTube) ? h : IntPtr.Zero;
    }
    // O nome acessível descreve o que o botão fará.
    public static int Botao(string nome)
    {
        string s = Cerebro.Limpa(nome);
        if (Regex.IsMatch(s, @"^(?:sair (?:da|do|de)|desativar|fechar|exit|leave) (?:modo (?:de )?)?" + Tela + @"(?: f| esc)?$")) return -1;
        return Regex.IsMatch(s, @"^(?:(?:entrar (?:na|em|no)|ativar|abrir|exibir em|enter|open) )?(?:modo (?:de )?)?" + Tela + @"(?: f)?$") ? 1 : 0;
    }
    static AutomationElement Controle(AutomationElement raiz, out int modo)
    {
        modo = 0;
        var cond = new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button);
        foreach (AutomationElement e in raiz.FindAll(TreeScope.Descendants, cond))
        {
            try
            {
                int n = Botao(e.Current.Name);
                if (n != 0 && e.Current.IsEnabled && !e.Current.IsOffscreen) { modo = n; return e; }
            }
            catch (ElementNotAvailableException) { }
        }
        return null;
    }
    [StructLayout(LayoutKind.Sequential)] struct Rect { public int X, Y, R, B; }
    [StructLayout(LayoutKind.Sequential)] struct Monitor { public int Tamanho; public Rect Tela, Area; public uint Opcoes; }
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern IntPtr MonitorFromWindow(IntPtr h, uint flag);
    [DllImport("user32.dll")] static extern bool GetMonitorInfo(IntPtr m, ref Monitor info);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out Rect r);
    [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr h);
    static bool Cheia(IntPtr h)
    {
        var m = new Monitor { Tamanho = Marshal.SizeOf(typeof(Monitor)) };
        Rect r;
        return GetMonitorInfo(MonitorFromWindow(h, 2), ref m) && GetWindowRect(h, out r) && !IsZoomed(h) &&
            r.X <= m.Tela.X && r.Y <= m.Tela.Y && r.R >= m.Tela.R && r.B >= m.Tela.B;
    }
    public static string Faz(Acao a, CancellationToken parar, bool emRotina)
    {
        string alvo = a.Alvo;
        if (alvo == "ativa")
        {
            IntPtr frente = GetForegroundWindow();
            if (frente == IntPtr.Zero) return "Diga o nome do aplicativo.";
            if (frente == Janela("spotify")) alvo = "spotify";
            else if (frente == Janela("youtube")) alvo = "youtube";
            else
            {
                IntPtr navegador; string t;
                if (Clica.Navegador(out navegador, out t) && navegador == frente)
                {
                    bool quer = a.Num > 0; if (Cheia(frente) == quer) return quer ? "Já está em tela cheia." : "A tela já está no tamanho normal.";
                    foreach (string tecla in quer ? new[] { "f11" } : new[] { "f11", "escape" }) // o vídeo do site sai com Esc; o navegador, com F11
                    {
                        if (GetForegroundWindow() != frente) return "Não alterei a tela. A janela mudou."; Maos.Atalho(tecla); for (int i = 0; i < 9; i++) { Thread.Sleep(120); if (Cheia(frente) == quer) return ""; }
                    }
                    return quer ? "Não consegui colocar em tela cheia." : "Não consegui sair da tela cheia.";
                }
                return Janelas.Faz(new Acao { Tipo = "janela-app", Alvo = "ativa|" + (a.Num > 0 ? "cheia" : "normal") }, parar); // qualquer outro programa
            }
        }
        bool spotify = alvo == "spotify";
        if (!spotify && alvo != "youtube") return "Não reconheci o aplicativo.";
        string nome = spotify ? "Spotify" : "YouTube";
        IntPtr h = Janela(alvo);
        if (h == IntPtr.Zero && a.Num == 2)
        {
            if (spotify) Process.Start(new ProcessStartInfo("spotify:") { UseShellExecute = true });
            else Cerebro.Faz(new Acao { Tipo = "site", Alvo = "youtube.com" });
        }
        if (a.Num == 2 || emRotina)
            for (int i = 0; i < 40 && h == IntPtr.Zero; ++i) { parar.ThrowIfCancellationRequested(); Thread.Sleep(250); h = Janela(alvo); }
        parar.ThrowIfCancellationRequested();
        if (h == IntPtr.Zero) return spotify ? "Não achei o aplicativo Spotify aberto." : "Não achei uma janela com a aba do YouTube selecionada.";
        if (!Maos.Frente(h)) return "Não consegui trazer o " + nome + " para a frente.";
        bool ligar = a.Num > 0;
        string ok = ligar ? nome + " em tela cheia." : "Saí da tela cheia do " + nome + ".";
        var raiz = AutomationElement.FromHandle(h);
        var painel = spotify ? raiz : raiz.FindFirst(TreeScope.Descendants, new PropertyCondition(AutomationElement.AutomationIdProperty, "movie_player"));
        int modo = 0;
        var botao = painel == null ? null : Controle(painel, out modo);
        for (int i = 0; spotify && botao == null && i < 8 && (a.Num == 2 || emRotina); i++) { parar.ThrowIfCancellationRequested(); Thread.Sleep(250); botao = Controle(raiz, out modo); }
        parar.ThrowIfCancellationRequested();
        if (GetForegroundWindow() != h || Janela(alvo) != h) return "Não alterei a tela. A janela mudou.";
        if (!spotify && !ligar && modo == 1 && Cheia(h)) { painel = botao = null; modo = 0; }
        if (modo == (ligar ? -1 : 1) || modo == 0 && Cheia(h) == ligar) return ok;
        object acao;
        if (botao != null && botao.TryGetCurrentPattern(TogglePattern.Pattern, out acao))
            ((TogglePattern)acao).Toggle();
        else if (botao != null && botao.TryGetCurrentPattern(InvokePattern.Pattern, out acao))
            ((InvokePattern)acao).Invoke();
        else if (spotify) return "Não achei o botão de tela cheia no Spotify.";
        else
        {
            // Página sem player usa a janela do YouTube. Só a aba verificada
            // pode receber uma tecla, mesmo se o usuário mudar de app no meio.
            if (painel != null) try { painel.SetFocus(); } catch (Exception) { return "Não consegui focar o vídeo."; }
            if (Janela("youtube") != h || GetForegroundWindow() != h || Maos.CampoDeSenha()) return "Não alterei a tela. O foco mudou.";
            Maos.Atalho(painel == null ? "f11" : ligar ? "f" : "escape");
        }
        for (int i = 0; i < 10; i++)
        {
            Thread.Sleep(120);
            if (Janela(alvo) != h) break;
            if (Cheia(h) == ligar) return ok;
            if (botao != null) try { if (Botao(botao.Current.Name) == (ligar ? -1 : 1)) return ok; } catch (ElementNotAvailableException) { }
        }
        return "Não consegui confirmar a mudança no " + nome + ".";
    }
}
