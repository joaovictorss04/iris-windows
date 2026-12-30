// Vídeo no navegador (20/12/2026): velocidade, avançar/voltar segundos, legendas, curtir e se inscrever no YouTube da frente.
// Usa os atalhos do próprio player (k, j, l, setas, c, < e >) com o foco no player, e os botões pela acessibilidade. Não lê o histórico.
using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Automation;

public static class Videos
{
    static AutomationElement Player(out IntPtr h, out string erro)
    {
        string t; erro = null; if (!Clica.Navegador(out h, out t)) { erro = "Não achei o navegador aberto."; return null; }
        if (!Regex.IsMatch(t, "YouTube", RegexOptions.IgnoreCase)) { erro = "A aba da frente do navegador não é o YouTube."; return null; }
        Maos.Frente(h); Thread.Sleep(120);
        try
        {
            var raiz = AutomationElement.FromHandle(h);
            var p = raiz.FindFirst(TreeScope.Descendants, new PropertyCondition(AutomationElement.AutomationIdProperty, "movie_player"));
            if (p == null) { erro = "Não achei o player de vídeo nessa página."; return null; }
            try { p.SetFocus(); } catch (Exception) { } return p;
        }
        catch (Exception e) { erro = "Não consegui chegar no player: " + e.Message; return null; }
    }
    static string Teclas(params string[] k) { IntPtr h; string e; if (Player(out h, out e) == null) return e; foreach (var x in k) { Maos.Atalho(x); Thread.Sleep(70); } return ""; }

    // segundos > 0 avança, < 0 volta. O player anda de 10 em 10 (l/j) e de 5 em 5 (setas).
    public static string Pula(int segundos)
    {
        int s = Math.Abs(segundos); if (s == 0) s = 10; s = (int)Math.Round(s / 5.0) * 5; if (s == 0) s = 5; if (s > 600) return "Isso é muito: diga até 10 minutos.";
        var l = Enumerable.Repeat(segundos < 0 ? "j" : "l", s / 10).ToList(); if (s % 10 == 5) l.Add(segundos < 0 ? "left" : "right");
        string r = Teclas(l.ToArray()); return r != "" ? r : (segundos < 0 ? "Voltei " : "Avancei ") + s + " segundos.";
    }
    // 0,25 a 2. "mais rápido"/"mais devagar" = um degrau; valor = vai para ele (desce até o mínimo e sobe contando).
    public static string Velocidade(double alvo, int degrau)
    {
        if (degrau != 0) { string r = Teclas(degrau > 0 ? "shift+." : "shift+,"); return r != "" ? r : degrau > 0 ? "Acelerei o vídeo." : "Deixei o vídeo mais devagar."; }
        alvo = Math.Max(.25, Math.Min(2, Math.Round(alvo * 4) / 4)); var k = Enumerable.Repeat("shift+,", 8).Concat(Enumerable.Repeat("shift+.", (int)Math.Round((alvo - .25) / .25))).ToArray();
        string e = Teclas(k); return e != "" ? e : "Velocidade " + (alvo == 1 ? "normal" : alvo.ToString("0.##").Replace('.', ',') + "x") + ".";
    }
    public static string Pausa() { string r = Teclas("k"); return r; }
    // Uma tecla do player ("f" tela cheia, "0" começo, "escape" sai da tela cheia). Devolve o motivo de não ter feito, ou "feito".
    public static string Tecla(string k, string feito) { string r = Teclas(k); return r != "" ? r : feito; }
    // Legendas: confere o botão (ligado/desligado) para não desligar o que você pediu para ligar.
    public static string Legenda(bool? liga)
    {
        IntPtr h; string e; var p = Player(out h, out e); if (p == null) return e;
        var b = Botao(p, @"legenda|subtitles|closed captions"); bool? agora = Ligado(b);
        if (liga != null && agora != null && agora.Value == liga.Value) return liga.Value ? "As legendas já estão ligadas." : "As legendas já estão desligadas.";
        try { p.SetFocus(); } catch (Exception) { } Maos.Atalho("c"); Thread.Sleep(250);
        bool? depois = Ligado(b); return depois == null ? "Apertei as legendas (c)." : depois.Value ? "Legendas ligadas." : "Legendas desligadas.";
    }
    public static string Curte() { return Aperta(@"^(gostei|marcar como gostei|marque este v[ií]deo como gostei|like this video|i like this)", "Curti o vídeo.", "Esse vídeo já está curtido.", true); }
    public static string Inscreve() { return Aperta(@"^(inscrever-se|inscreva-se|subscribe)\b", "Me inscrevi no canal.", "Você já está inscrito nesse canal.", false); }
    static string Aperta(string nome, string feito, string ja, bool alterna)
    {
        IntPtr h; string t; if (!Clica.Navegador(out h, out t)) return "Não achei o navegador aberto."; if (!Regex.IsMatch(t, "YouTube", RegexOptions.IgnoreCase)) return "A aba da frente do navegador não é o YouTube.";
        try
        {
            var raiz = AutomationElement.FromHandle(h); var b = Botao(raiz, nome); if (b == null) return alterna ? "Não achei o botão de gostei nessa página." : Botao(raiz, @"^(inscrito|subscribed)") != null ? ja : "Não achei o botão de inscrever nessa página.";
            if (alterna && Ligado(b) == true) return ja;
            object pt; if (b.TryGetCurrentPattern(InvokePattern.Pattern, out pt)) ((InvokePattern)pt).Invoke(); else if (b.TryGetCurrentPattern(TogglePattern.Pattern, out pt)) ((TogglePattern)pt).Toggle(); else return "Não consegui apertar o botão.";
            return feito;
        }
        catch (Exception e) { return "Não consegui: " + e.Message; }
    }
    static AutomationElement Botao(AutomationElement raiz, string nome)
    {
        var rx = new Regex(nome, RegexOptions.IgnoreCase);
        foreach (AutomationElement b in raiz.FindAll(TreeScope.Descendants, new OrCondition(new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button), new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.CheckBox))))
        { try { var c = b.Current; if (!c.IsOffscreen && rx.IsMatch((c.Name ?? "").Trim())) return b; } catch (Exception) { } }
        return null;
    }
    static bool? Ligado(AutomationElement b) { if (b == null) return null; try { object p; if (b.TryGetCurrentPattern(TogglePattern.Pattern, out p)) return ((TogglePattern)p).Current.ToggleState == ToggleState.On; } catch (Exception) { } return null; }
}
