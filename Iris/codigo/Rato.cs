// A seta do mouse por voz: tirar da frente, levar para um lado, um canto ou o meio, achar quando some e voltar para onde estava. Só move: nunca clica.
using System; using System.Runtime.InteropServices; using System.Text.RegularExpressions; using System.Threading;
public static class Rato
{
    const string R = @"(?:(?:o|a|esse|essa|este|meu|minha) )?(?:(?:setinha|seta|ponteiro|cursor) do (?:mouse|mause)|mouse|mause|maus|cursor|ponteiro|setinha)";
    const string Onde = @"(?: (?:d[aeo]s?|dess[ea]|dest[ea]|daqui|dai|dali|n[ao]|frente|meio|centro|cima|tela|video|filme|serie|texto|caminho|imagem|foto|janela|pagina|legenda|jogo|cara|minha|meu|la|fora|que|esta|ta|atrapalhando|o|a|em))*";
    const string Quanto = @"(?: (?:so|bem|mais|muito|tudo|todo|um|pouco|pouquinho|tantinho))*";
    static DateTime mexeu = DateTime.MinValue; static string ultima; static P antes; static bool temAntes;
    public static Acao Entende(string frase)
    {
        string f = Regex.Replace(Regex.Replace(Cerebro.Limpa(frase), @"\b(cant|lad|pont)inh([oa])\b", "$1$2"), @"\bla (?=(?:pra|para|pro|no|na) )", ""), a; do { a = f; f = Regex.Replace(f, @"^(?:iris|oi|ei|ok|olha|entao|por favor|voce pode|pode|voce consegue|consegue|da pra|tem como|agora|ai|e|eu quero que voce|quero que voce) (?=\S)", ""); f = Regex.Replace(f, @" (?:iris|por favor|agora|pra mim|para mim|ai|entao|ne|vai|ta)$", ""); } while (a != f);
        bool perto = (DateTime.Now - mexeu).TotalSeconds < 25; Match m;
        if (!Regex.IsMatch(f, @"\b(?:mouse|mause|maus|cursor|ponteiro|setinha)\b"))
        {
            if (!perto) return null; if (ultima != null && Regex.IsMatch(f, @"^(?:mais|mais um pouco|um pouco mais|mais um pouquinho|so mais um pouco|de novo)$")) return V(ultima);
            m = Regex.Match(f, "^(?<q>(?:mais|um|pouco|pouquinho|so|bem|tudo|todo|muito)(?: (?:mais|um|pouco|pouquinho|so|bem|tudo|todo|muito))*)? ?(?<d>(?:pra|para|pro|mais|a|na|no) .+)$"); string l = m.Success ? Lado(m.Groups["d"].Value, m.Groups["q"].Value) : null; return l == null ? null : V(l);
        }
        if (Regex.IsMatch(f, "^(?:tir[ae]|tirar|some com|esconde|esconda|esconder|afasta|afaste|remove|guarda) " + R + Onde + "$|^" + R + "(?: (?:ta|esta|fica|ficou))? (?:me |bem |muito )*(?:atrapalhando|na frente|no meio|em cima)" + Onde + "$")) return V("fora");
        if (Regex.IsMatch(f, "^(?:cade|onde (?:esta|ta|foi|foi parar)|acha|ache|encontra|perdi|nao (?:acho|encontro|vejo|to achando|estou achando|to vendo|estou vendo)|sumiu) " + R + "$|^" + R + " (?:sumiu|desapareceu)$")) return V("acha");
        if (Regex.IsMatch(f, "^(?:volta|volte|devolve|devolva)(?: com)? " + R + "(?: (?:pra|para|pro|onde|ele|estava|tava|o|lugar|de|antes|la))*$")) return V("volta");
        m = Regex.Match(f, "^(?<v>leva|leve|mov[ae]|mexe|mexa|joga|jogue|arrasta|arraste|passa|passe|empurra|empurre|coloca|coloque|bota|bote|poe|ponha|desloca|manda|puxa|puxe|traz|traga|vai com|sobe|suba|levanta|desce|desca|abaixa|abaixe) " + R + "(?<q>" + Quanto + ")(?<d>(?: .+)?)$"); if (!m.Success) return null;
        string vb = m.Groups["v"].Value, d = m.Groups["d"].Value.Trim(), q = m.Groups["q"].Value; if (d == "") { if (Regex.IsMatch(vb, "^(?:sobe|suba|levanta)")) d = "pra cima"; else if (Regex.IsMatch(vb, "^(?:desce|desca|abaix)")) d = "pra baixo"; else if (Regex.IsMatch(vb, "^mex")) return V("acha"); else return null; }
        string x = Lado(d, q); return x == null ? null : V(x);
    }
    static Acao V(string x) { return new Acao { Tipo = "vida", Alvo = "rato|" + x }; }
    // "um pouco pra direita" -> "dir|pouco"
    static string Lado(string d, string q)
    {
        d = Regex.Replace(d, @" (?:d[aeo]) (?:minha |meu |segund[ao] )?(?:tela|monitor|janela)$", ""); string t = Regex.IsMatch(q, "pouc|pouquinho|tantinho") ? "pouco" : Regex.IsMatch(q, "tudo|todo") ? "todo" : Regex.IsMatch(q, "muito|bem") ? "muito" : "normal";
        const string Ate = "^(?:mais )?(?:pra|para|pro|para o|para a|a|na|no|ate o|ate a|la (?:pra|pro|na|no|em)|em|de|mais (?:pra|para|pro))(?: (?:o|a))? "; var m = Regex.Match(d, Ate + "(?<x>.+)$"); if (!m.Success) return null; string x = m.Groups["x"].Value;
        if (Regex.IsMatch(x, "^(?:meio|centro)$")) return "meio"; if (Regex.IsMatch(x, "^(?:canto|lado|fora|longe)$")) return "fora"; var c = Regex.Match(x, @"^(?:canto|ponta|quina)(?: (?:d[aeo]|la|em|superior|inferior|cima|baixo|alto|direit[ao]|esquerd[ao]))+$");
        if (c.Success) { string h = Regex.IsMatch(x, "esquerd") ? "esq" : "dir", v = Regex.IsMatch(x, "superior|cima|alto") ? "cima" : Regex.IsMatch(x, "inferior|baixo") ? "baixo" : ""; return "canto|" + h + "|" + v; }
        string s = Regex.IsMatch(x, "^(?:lado )?direit[ao]$") ? "dir" : Regex.IsMatch(x, "^(?:lado )?esquerd[ao]$") ? "esq" : Regex.IsMatch(x, "^(?:cima|alto|topo)$") ? "cima" : Regex.IsMatch(x, "^baixo$") ? "baixo" : null; return s == null ? null : s + "|" + (x == "topo" ? "todo" : t);
    }
    // conta pura, para dar para provar sem mexer no mouse dele
    public static int[] Destino(string[] p, int x, int y, int e, int c, int d, int b)
    {
        int l = d - e, a = b - c; double q = p.Length > 1 ? (p[1] == "pouco" ? .06 : p[1] == "muito" ? .35 : p[1] == "todo" ? 2 : .16) : .16; int nx = x, ny = y;
        switch (p[0])
        {
            case "fora": nx = d - 2; ny = c + a * 6 / 10; break; // na beirada direita: não cobre nada e não acorda a barra de baixo nem o topo
            case "meio": case "acha": nx = e + l / 2; ny = c + a / 2; break;
            case "canto": nx = p[1] == "esq" ? e + 8 : d - 9; ny = p[2] == "cima" ? c + 8 : p[2] == "baixo" ? b - 9 : c + a / 2; break;
            case "dir": nx = x + (int)(l * q); break; case "esq": nx = x - (int)(l * q); break; case "cima": ny = y - (int)(l * q); break; case "baixo": ny = y + (int)(l * q); break;
        }
        return new[] { Math.Max(e + 1, Math.Min(d - 2, nx)), Math.Max(c + 1, Math.Min(b - 2, ny)) };
    }
    public static string Faz(string[] p) // p já sem o "rato"
    {
        using (new Visao.Fisico())
        {
            P o; if (!GetCursorPos(out o)) return "Não consegui achar o mouse."; if (GetAsyncKeyState(1) < 0) return "Você está segurando o botão do mouse. Solta que eu movo.";
            int[] n; if (p[0] == "volta") { if (!temAntes) return "Ainda não mexi no mouse, então não sei para onde voltar."; n = new[] { antes.X, antes.Y }; }
            else { var i = new MI { T = Marshal.SizeOf(typeof(MI)) }; if (!GetMonitorInfo(MonitorFromPoint(o, 2), ref i)) return "Não consegui ver o tamanho da tela."; n = Destino(p, o.X, o.Y, i.E, i.C, i.D, i.B); if (n[0] == o.X && n[1] == o.Y) { mexeu = DateTime.Now; return p[0] == "fora" || p[0] == "meio" || p[0] == "acha" || p[0] == "canto" ? "O mouse já está lá." : "O mouse já está na beirada da tela."; } }
            if (!Vai(n[0], n[1])) return "Não consegui mover o mouse. Algum programa pode estar prendendo ele."; antes = o; temAntes = true; mexeu = DateTime.Now; ultima = p[0] == "dir" || p[0] == "esq" || p[0] == "cima" || p[0] == "baixo" ? string.Join("|", p) : null;
            if (p[0] == "acha") { for (int k = 0; k < 12; k++) { SetCursorPos(n[0] + (k % 2 == 0 ? 14 : -14), n[1]); Thread.Sleep(45); } SetCursorPos(n[0], n[1]); return "Coloquei o mouse bem no meio da tela."; }
            return p[0] == "fora" ? "Tirei o mouse da frente." : p[0] == "volta" ? "Voltei o mouse para onde estava." : "Movi o mouse.";
        }
    }
    public static bool Vai(int x, int y) { P q; return SetCursorPos(x, y) && GetCursorPos(out q) && Math.Abs(q.X - x) < 4 && Math.Abs(q.Y - y) < 4; } // confere onde ele parou de verdade
    public static void Finge(string u) { mexeu = DateTime.Now; ultima = u; } // prova da continuação
    [StructLayout(LayoutKind.Sequential)] public struct P { public int X, Y; } [StructLayout(LayoutKind.Sequential)] struct MI { public int T, E, C, D, B, e, c, d, b; public uint F; }
    [DllImport("user32.dll")] public static extern bool GetCursorPos(out P p); [DllImport("user32.dll")] static extern bool SetCursorPos(int x, int y); [DllImport("user32.dll")] static extern short GetAsyncKeyState(int k);
    [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(P p, uint f); [DllImport("user32.dll")] static extern bool GetMonitorInfo(IntPtr m, ref MI i);
}
