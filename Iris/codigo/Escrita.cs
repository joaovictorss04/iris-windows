// Escrever no lugar certo (22/12/2026): "entra no Claude e na caixa de texto coloca que deu certo", "digita para o Claude agora na caixa de texto que deu certo".
// Acha a janela do programa, acha a caixa de texto dela, escreve e confere se o texto apareceu. Nunca em campo de senha; enviar só com o "sim" dele.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Automation;

public static class Escrita
{
    const RegexOptions I = RegexOptions.IgnoreCase;
    const string Caixa = @"(?:(?:caixa|caixinha|campo|espaço|espaco|área|area|barra)(?: (?:de|do|da))? (?:texto|mensagem|mensagens|digitar|digitação|digitacao|escrever|escrita|conversa|chat)|caixinha|chat)";
    const string Verbo = @"(?:escrev(?:e|a|er)|digit(?:a|e|ar)|coloc(?:a|ar)|coloque|bot(?:a|e|ar)|põe|poe|pôr|ponha|insir[ae]|insere)", So = @"(?:escrev(?:e|a|er)|digit(?:a|e|ar))";
    const string Enche = @"(?:[\s,]+(?:aí|ai|agora|lá|la|pra mim|para mim|por favor|depois|então|entao))*", Liga = @"(?:[\s,:]+(?:que|assim|o seguinte|o texto|a frase|escrito))*[\s,:]+";
    const string Em = @"(?:no|na|pro|pra|para o|para a|ao|à|do|da)", Prog = @"(?<p>[^\s,.:]+(?: [^\s,.:]+){0,2}?)";
    static readonly Regex[] Jeitos = {
        // "entra no Claude e na caixa de texto coloca que deu certo"
        new Regex(@"^(?:entr(?:a|e|ar)|vai|ir|abr(?:e|a|ir)|volta) (?:(?:no|na|pro|pra|para o|para a|ao|o|a) )?" + Prog + Enche + @"[\s,]+(?:e[\s,]+)?" + @"(?:aí |ai |lá |la |depois )*(?:na|no|dentro da|dentro do) " + Caixa + "(?: dele| dela)?" + Enche + @"[\s,]+" + Verbo + Enche + Liga + "(?<t>.+)$", I),
        // "entra no Claude e escreve (na caixa de texto) que deu certo"; com "coloca", só se disser a caixa
        new Regex(@"^(?:entr(?:a|e|ar)|vai|ir|abr(?:e|a|ir)|volta) (?:(?:no|na|pro|pra|para o|para a|ao|o|a) )?" + Prog + Enche + @"[\s,]+(?:e[\s,]+)?" + @"(?:aí |ai |lá |la |depois )*(?:" + Verbo + Enche + @"[\s,]+(?:na|no) " + Caixa + "(?: dele| dela)?|" + So + ")" + Enche + Liga + "(?<t>.+)$", I),
        // "digita para o Claude agora na caixa de texto que deu certo", "escreve no Claude que deu certo"
        new Regex("^" + Verbo + Enche + " " + Em + " (?!" + Caixa + @"\b)" + Prog + Enche + @"[\s,]+(?:na|no) " + Caixa + Enche + Liga + "(?<t>.+)$", I),
        new Regex("^" + So + Enche + " (?:no|na|pro|para o|para a|ao) (?!" + Caixa + @"\b)" + Prog + Enche + Liga + "(?<t>.+)$", I),
        // "na caixa de texto (do Claude) coloca que deu certo", "coloca na caixa de texto (do Claude) que deu certo"
        new Regex("^(?:aí |ai )?(?:na|no) " + Caixa + "(?: (?:do|da|de) " + Prog + ")?" + Enche + @"[\s,]+" + Verbo + Enche + Liga + "(?<t>.+)$", I),
        new Regex("^" + Verbo + Enche + " (?:na|no) " + Caixa + @" (?:do|da) " + Prog + Enche + Liga + "(?<t>.+)$", I),
        new Regex("^" + Verbo + Enche + " (?:na|no) " + Caixa + Enche + Liga + "(?<t>.+)$", I),
        // "escreve deu certo na caixa de texto (do Claude)"
        new Regex("^" + Verbo + Enche + Liga + "(?<t>.+?) (?:na|no) " + Caixa + "(?: (?:do|da) " + Prog + ")?" + Enche + "$", I) };

    public static Acao Entende(string frase)
    {
        string f = Regex.Replace((frase ?? "").Trim(), @"^(?:(?:íris|iris|ei|oi|ok|por favor|pode|você pode|voce pode|eu quero que você|quero que você|agora|então)[\s,]+)+", "", I).TrimEnd('.', ' ');
        if (f.Length > 600 || !Regex.IsMatch(f, @"\b(?:" + Verbo + @")\b", I)) return null;
        for (int i = 0; i < Jeitos.Length; i++)
        {
            var m = Jeitos[i].Match(f); if (!m.Success) continue; string p = m.Groups["p"].Value.Trim(), t = m.Groups["t"].Value.Trim(); bool caixa = Regex.IsMatch(f, @"\b(?:na|no|da|do) " + Caixa + @"\b", I);
            if (p != "") { p = Programa(p, caixa || i == 1); if (p != null && i < 2 && Regex.IsMatch(f, "^abr", I) && Regex.IsMatch(Cerebro.Limpa(p), "bloco de notas|notepad|word|excel")) return null; /* "abre e escreve" num editor: abre primeiro, para não escrever no meio do que ele deixou aberto */ if (p == null) { if (i == 5) continue; return null; } }
            if (Regex.IsMatch(Cerebro.Limpa(t), @"^(?:de|do|da) (?:e-?mail|nome|senha|cpf|busca|pesquisa)\b|\bsenha (?:e|é)\b")) return null;
            bool envia = false; var e = Regex.Match(t, @"^(?<t>.+?)[\s,]+(?:e|e depois|depois)[\s,]+(?:(?:já )?(?:envi(?:a|e|ar)|mand(?:a|e|ar))(?: (?:a mensagem|isso|pra ele|para ele))?|(?:aperta|dá|da) (?:o )?enter)$", I); if (e.Success) { t = e.Groups["t"].Value; envia = true; }
            t = t.Trim(' ', ',', ':', '"', '“', '”'); if (t.Length < 2) return null; t = char.ToUpper(t[0]) + t.Substring(1);
            return new Acao { Tipo = "escrever-em", Alvo = p + "|" + t, Num = envia ? 1 : 0, Pergunta = envia ? "Escrevo “" + (t.Length > 80 ? t.Substring(0, 79) + "…" : t) + "”" + (p == "" ? "" : " no " + p) + " e envio?" : null };
        }
        return null;
    }
    // O nome tem de ser de um programa, site ou janela aberta: "escreve no domingo eu volto" é só texto.
    static string Programa(string p, bool certeza)
    {
        string a = Divide.Apelido(p); if (a == "claude") return "Claude"; if (a == "chatgpt") return "ChatGPT"; if (Regex.IsMatch(a, @"^(?:meu |minha )?(?:computador|pc|tela|janela|lousa|agenda|lista|e-?mail|whats ?app|whats|zap|google|youtube|spotify|celular|barra)$")) return null;
        bool certo; var ac = Nomes.Abre(p, out certo); if (ac != null && certo && (certeza || (" " + Cerebro.Limpa(Nomes.Bonito(ac, p)) + " ").Contains(" " + Cerebro.Limpa(p) + " "))) return Nomes.Bonito(ac, p); // parecido ("domingo" × Duolingo) só quando ele disse a caixa de texto
        return Telas.Acha(Telas.Lista(), Telas.Essencia(p)).Count > 0 || certeza && ac != null ? p : null;
    }

    // ---------- fazer ----------
    public static string Faz(string alvo, bool envia)
    {
        int c = alvo.IndexOf('|'); string p = c < 0 ? "" : alvo.Substring(0, c), t = c < 0 ? alvo : alvo.Substring(c + 1); t = Regex.Replace(t, @"[\r\n\t]+", " ").Trim(); if (t == "") return "Escrever o quê?";
        using (new Visao.Fisico())
        {
            IntPtr h = Visao.SoJanela; if (h == IntPtr.Zero) { if (p != "") h = Divide.Acha(Divide.Apelido(p), IntPtr.Zero); else { var j = Telas.Lista().FirstOrDefault(x => !x.Minimizada); h = j == null ? IntPtr.Zero : j.H; } }
            if (h == IntPtr.Zero) return p == "" ? "Não tem janela aberta para eu escrever." : "Não achei nem consegui abrir o " + p + ".";
            if (!Maos.Frente(h)) return "Não consegui trazer " + (p == "" ? "essa janela" : "o " + p) + " para a frente.";
            string onde = p == "" ? "na caixa de texto" : "no " + p; AutomationElement e = null; bool senha = false;
            for (int i = 0; i < 20 && e == null; i++) { e = Campo(h, out senha); if (e == null) Thread.Sleep(400); } // programa que acabou de abrir demora a mostrar a caixa
            if (e == null) return senha ? "Aí só tem campo de senha, e nele eu não escrevo." : "Não achei a caixa de texto " + (p == "" ? "nessa janela" : "do " + p) + ". Clica nela e me pede de novo.";
            if (!Foca(e, h)) return "Achei a caixa de texto, mas não consegui clicar nela.";
            if (Maos.CampoDeSenha()) return "Isso é um campo de senha: aí eu não escrevo."; if (Visao.Frente() != h) return "A janela mudou. Não escrevi.";
            string antes = Texto(e); Maos.Atalho("ctrl+end"); if (antes != null && antes.Trim() != "" && !char.IsWhiteSpace(antes[antes.Length - 1])) t = " " + t;
            string r = Maos.Digita(t); if (r != "") return r;
            string agora = null; for (int i = 0; i < 12; i++) { Thread.Sleep(100); agora = Texto(e); if (agora != null && Tem(agora, t) && !(antes != null && Tem(antes, t) && agora.Length <= antes.Length)) break; }
            if (agora == null) return envia ? "Escrevi, mas não consegui conferir. Olha se está certo e envia você." : "Escrevi " + onde + ", mas não consegui conferir. Dá uma olhada.";
            if (!Tem(agora, t)) return "Tentei escrever " + onde + ", mas o texto não apareceu lá.";
            if (!envia) return "Escrevi " + onde + "."; if (Visao.Frente() != h) return "Escrevi, mas a janela mudou. Não enviei.";
            Maos.Atalho("enter"); for (int i = 0; i < 12; i++) { Thread.Sleep(150); string d = Texto(e); if (d == null || !Tem(d, t)) return "Escrevi e enviei " + onde + "."; }
            return "Escrevi " + onde + ", mas parece que não foi enviado.";
        }
    }
    static string Junta(string s) { return Regex.Replace(s ?? "", @"[\s\u200b\ufeff]+", " ").Trim(); }
    static bool Tem(string tudo, string t) { return Junta(tudo).Contains(Junta(t)); }
    static string Texto(AutomationElement e)
    {
        object p; try { if (e.TryGetCurrentPattern(TextPattern.Pattern, out p)) return ((TextPattern)p).DocumentRange.GetText(20000); } catch (Exception) { }
        try { if (e.TryGetCurrentPattern(ValuePattern.Pattern, out p)) return ((ValuePattern)p).Current.Value; } catch (Exception) { } return null;
    }
    static bool Foca(AutomationElement e, IntPtr h)
    {
        for (int i = 0; i < 2; i++)
        {
            try { if (e.Current.HasKeyboardFocus) return true; if (i == 0) e.SetFocus(); else { var r = e.Current.BoundingRectangle; Maos.ClicaMarca(new Marca { Nome = "caixa", E = e, R = new Rectangle((int)r.X, (int)r.Y, (int)r.Width, (int)r.Height) }, h); } } catch (Exception) { }
            for (int k = 0; k < 8; k++) { Thread.Sleep(50); try { if (e.Current.HasKeyboardFocus) return true; } catch (Exception) { } }
        }
        return false;
    }
    // A caixa onde se conversa ou escreve: a maior, mais embaixo, com cara de mensagem; nunca a busca nem o endereço do navegador.
    public static AutomationElement Campo(IntPtr h, out bool senha)
    {
        senha = false; AutomationElement m = null; double melhor = 0; var j = Visao.Ret(h); if (j.Width < 1) return null;
        var tipo = new OrCondition(new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Edit), new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Document));
        AutomationElementCollection l; try { l = AutomationElement.FromHandle(h).FindAll(TreeScope.Descendants, tipo); } catch (Exception) { return null; }
        foreach (AutomationElement e in l)
            try
            {
                var c = e.Current; if (c.IsPassword) { senha = true; continue; } if (!c.IsEnabled || !c.IsKeyboardFocusable) continue; var b = c.BoundingRectangle; if (b.IsEmpty || b.Width < 60 || b.Height < 10) continue;
                var r = Rectangle.Intersect(j, new Rectangle((int)b.X, (int)b.Y, (int)b.Width, (int)b.Height)); if (r.Width < 60 || r.Height < 10) continue;
                object p; if (e.TryGetCurrentPattern(ValuePattern.Pattern, out p)) { if (((ValuePattern)p).Current.IsReadOnly) continue; } else if (c.ControlType == ControlType.Document && !Regex.IsMatch(c.ClassName ?? "", "RichEdit|Edit", I)) continue; // a página inteira não é caixa
                string n = Cerebro.Limpa((c.Name ?? "") + " " + (c.AutomationId ?? "") + " " + (c.HelpText ?? "")); double v = 1 + 1.5 * r.Width / j.Width + 1.5 * (r.Bottom - j.Y) / j.Height + 2.0 * r.Height / j.Height;
                if (Regex.IsMatch(n, @"mensag|message|prompt|pergunt|escrev|\bask\b|chat|repl|responda|write|editor|conversa")) v += 3; if (Regex.IsMatch(n, @"pesquis|search|busca|procur|endereco|address|omnibox|url|filtr|filter|find")) v -= 6; if (c.HasKeyboardFocus) v += 1.5;
                if (v > melhor) { melhor = v; m = e; }
            }
            catch (Exception) { }
        return m;
    }
}
