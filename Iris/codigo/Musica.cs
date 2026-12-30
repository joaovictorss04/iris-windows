// Spotify sem ligar a conta: abre a busca do próprio app e aperta o "Tocar" do primeiro resultado, pela acessibilidade do Windows.
// "Toca um lo-fi", "música para trabalhar", "toca Coldplay": toca direto. "Toca as que eu mais repito": a playlist "Suas músicas mais ouvidas" da biblioteca dele.
// Só aperta botões "Tocar …" do Spotify; não lê nem muda nada da conta.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Automation;

public static class Musica
{
    // O nome como está na biblioteca dele: "Nordeste Fixado Playlist • Fulano" vira "Nordeste".
    static string NaLista(string n) { return Regex.Replace(n ?? "", @"\s+(?:Fixad[oa]\s+)?(?:Playlist|Álbum|Artista)\b.*$", "").Trim(); }
    public static string QualLista(string busca, IEnumerable<string> nomes)
    {
        string f = Cerebro.Limpa(busca); if (Regex.IsMatch(f, @"^(?:as |a |o )?(?:minhas |musicas )*(?:curtidas|favoritas)$|^minhas musicas(?: curtidas| favoritas)?$|^(?:as )?(?:musicas )?que eu (?:curti|salvei)$")) return nomes.FirstOrDefault(n => Regex.IsMatch(n, "^(?:Músicas curtidas|Músicas Curtidas|Liked Songs)", RegexOptions.IgnoreCase));
        var m = Regex.Match(f, @"^(?:a |uma |na )?(?:minha )?(?:playlist|lista)(?: (?:de musicas?|chamada|que chama|de|do|da|com nome))* (.{2,50})$"); if (!m.Success) return null; string q = m.Groups[1].Value; var p = q.Split(' ').Where(w => w.Length > 2).ToArray(); if (p.Length == 0) return null;
        return nomes.Where(n => Regex.IsMatch(n, @"\bPlaylist\b")).Select(n => new { n, c = Cerebro.Limpa(NaLista(n)) }).Where(x => x.c == q || p.All(w => (" " + x.c + " ").Contains(" " + w + " "))).OrderBy(x => x.c == q ? 0 : 1).ThenBy(x => x.c.Length).Select(x => x.n).FirstOrDefault();
    }
    static string DaBiblioteca(string busca)
    {
        if (QualLista(busca, new[] { "Músicas curtidas" }) == null && !Regex.IsMatch(Cerebro.Limpa(busca), @"^(?:a |uma |na )?(?:minha )?(?:playlist|lista)\b")) return null; Process.Start(new ProcessStartInfo("spotify:") { UseShellExecute = true }); var fim = DateTime.Now.AddSeconds(10); AutomationElement raiz = null, item = null; int vistos = 0;
        while (DateTime.Now < fim && item == null && vistos < 3) { Thread.Sleep(500); if (raiz == null) raiz = Janela(); if (raiz == null) continue; var l = Todos(raiz, ControlType.Button).Select(e => { string n = ""; try { n = e.Current.Name ?? ""; } catch (Exception) { } return new { e, n }; }).Where(x => !x.n.StartsWith("Tocar ")).ToList(); string q = QualLista(busca, l.Select(x => x.n)); if (q != null) item = l.First(x => x.n == q).e; else if (l.Count > 15) vistos++; }
        return item == null ? null : AbreEToca(raiz, item);
    }
    static string AbreEToca(AutomationElement raiz, AutomationElement item)
    {
        string lista = NaLista(item.Current.Name); object p; if (item.TryGetCurrentPattern(InvokePattern.Pattern, out p)) ((InvokePattern)p).Invoke(); else return "Não consegui abrir “" + lista + "”."; var fim = DateTime.Now.AddSeconds(8);
        while (DateTime.Now < fim) { Thread.Sleep(500); var b = Botoes(raiz).FirstOrDefault(e => (e.Current.Name ?? "").IndexOf(lista, StringComparison.OrdinalIgnoreCase) >= 0); if (b == null) continue; object ip; if (!b.TryGetCurrentPattern(InvokePattern.Pattern, out ip)) break; ((InvokePattern)ip).Invoke(); return "Tocando " + lista + "."; }
        return "Abri “" + lista + "”. É só dar o play.";
    }
    // A parte dos resultados, sem a biblioteca do lado nem a barra de baixo: o grupo "Busque … | Spotify".
    static AutomationElement Regiao(AutomationElement raiz)
    {
        try { foreach (AutomationElement g in raiz.FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Group))) try { if (Regex.IsMatch(g.Current.Name ?? "", @"\|\s*Spotify\s*\.?\s*$|^Spotify [–-] ")) return g; } catch (Exception) { } } catch (Exception) { } return null;
    }
    static List<Escolha.Item> Itens(AutomationElement regiao)
    {
        var l = new List<Escolha.Item>(); if (regiao == null) return l; var cr = new CacheRequest(); cr.Add(AutomationElement.NameProperty); cr.Add(AutomationElement.ControlTypeProperty);
        try { AutomationElementCollection c; using (cr.Activate()) c = regiao.FindAll(TreeScope.Descendants, Condition.TrueCondition); foreach (AutomationElement e in c) { string t = e.Cached.ControlType.ProgrammaticName.Replace("ControlType.", ""); if (!string.IsNullOrWhiteSpace(e.Cached.Name)) l.Add(new Escolha.Item { Tipo = t, Nome = e.Cached.Name, E = e }); } } catch (Exception) { } return l;
    }
    static string Assina(List<Escolha.Achado> l) { return string.Join("~", l.Take(12).Select(a => a.Titulo + "/" + a.Dono)); }
    static bool Aperta(Escolha.Achado a) { try { object ip; var e = a.E as AutomationElement; if (e == null) return false; try { object sp; if (e.Current.IsOffscreen && e.TryGetCurrentPattern(ScrollItemPattern.Pattern, out sp)) { ((ScrollItemPattern)sp).ScrollIntoView(); Thread.Sleep(150); } } catch (Exception) { } if (!e.TryGetCurrentPattern(InvokePattern.Pattern, out ip)) return false; ((InvokePattern)ip).Invoke(); return true; } catch (Exception) { return false; } }
    // O que está tocando agora, pelo nome da janela: "Artista - Título". Parado, o nome é só "Spotify Premium".
    [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)] static extern int GetWindowText(IntPtr h, System.Text.StringBuilder s, int n);
    static string[] Agora() { IntPtr h = JanelaSpotify(); if (h == IntPtr.Zero) return new[] { "", "" }; var sb = new System.Text.StringBuilder(400); GetWindowText(h, sb, 400); string t = sb.ToString(); int i = t.IndexOf(" - ", StringComparison.Ordinal); return i <= 0 ? new[] { "", "" } : new[] { t.Substring(0, i).Trim(), t.Substring(i + 3).Trim() }; }
    static string Dito(string[] f, Escolha.Achado a) { return "Tocando " + f[1] + ", de " + f[0] + (a != null && a.Tipo == "Playlist" ? ", da playlist " + a.Titulo : "") + "."; }
    // Aperta e olha se começou mesmo o que foi pedido. null = não começou, ou começou outra coisa.
    static string Comeca(Escolha.Quero q, Escolha.Achado a)
    {
        string[] antes = Agora(); if (a.Tocando && antes[1] != "") return "Já está tocando " + antes[1] + ", de " + antes[0] + "."; if (!Aperta(a)) return null; string[] f = antes; var fim = DateTime.Now.AddSeconds(5); bool certa = a.Tipo == "Música" || a.Tipo == "Artista" || q != null && q.Artista != "" && a.Tipo != "Álbum"; /* playlist ou álbum: só vale se a música trocou */
        while (DateTime.Now < fim) { Thread.Sleep(200); f = Agora(); if (f[1] == "") continue; bool mudou = f[1] != antes[1] || f[0] != antes[0]; if (Escolha.Confere(q ?? new Escolha.Quero(), a, f[0], f[1]) && (mudou || certa)) return Dito(f, a); } return null;
    }
    static string ultima = ""; public static bool SoVer; public static readonly List<string> Passos = new List<string>(); // na prova: escolhe e conta, sem apertar
    public static string Toca(string busca)
    {
        string dela = DaBiblioteca(busca); return dela ?? Toca(Escolha.Le(busca), busca);
    }
    // O que ele pediu e tocou diz do gosto dele: "um reggae do Bob Marley" conta para reggae e para Bob Marley.
    public static string TocaPedido(string busca)
    {
        string r = Toca(busca); if (r.StartsWith("Tocando")) try { var q = Escolha.Le(busca); string quem = Agora()[0].Split(new[] { ", " }, StringSplitOptions.None)[0]; if (quem != "" && Escolha.Casa(q.Artista != "" ? q.Artista : q.Titulo, quem) >= .7) Gostos.Pediu(quem); foreach (string g in Escolha.GenerosDe(busca)) Gostos.Pediu(g); } catch (Exception) { } return r;
    }
    // Para a conversa: "Tocando no Spotify: X, de Y."
    public static string ParaIa() { try { var f = Agora(); return f[1] == "" ? "" : " Tocando agora no Spotify: “" + f[1] + "”, de " + f[0] + "."; } catch (Exception) { return ""; } }
    public static string TocaFaixa(string titulo, string artista) { return Toca(new Escolha.Quero { Titulo = titulo, Artista = artista, Busca = (titulo + " " + artista).Trim(), Musica = true }, titulo); }
    static string Toca(Escolha.Quero q, string dito)
    {
        AutomationElement raiz = Janela(); string antes = raiz == null ? "" : Assina(Escolha.Linhas(Itens(Regiao(raiz)))); bool mesma = antes != "" && CampoDeBusca(raiz, q.Busca) && ultima == q.Busca; ultima = q.Busca;
        Process.Start(new ProcessStartInfo("spotify:search:" + Uri.EscapeDataString(q.Busca)) { UseShellExecute = true });
        DateTime comeco = DateTime.Now, fim = comeco.AddSeconds(raiz == null ? 24 : 15), certo = DateTime.MinValue; string vista = ""; List<Escolha.Achado> linhas = null;
        while (DateTime.Now < fim)
        {
            Thread.Sleep(250); if (raiz == null) raiz = Janela(); if (raiz == null) continue; if (certo == DateTime.MinValue) { if (!CampoDeBusca(raiz, q.Busca)) continue; certo = DateTime.Now; }
            // O nome da busca muda antes dos resultados: espera a lista trocar e parar de mexer.
            var l = Escolha.Linhas(Itens(Regiao(raiz))); string s = Assina(l); double t = (DateTime.Now - certo).TotalSeconds; if (l.Count == 0 || s == antes && !mesma && t < 4) { vista = ""; continue; } if (SoVer) Passos.Add(t.ToString("0.0") + " " + l.Count + " " + (s == vista ? "parou" : "mexeu") + " " + s.Substring(0, Math.Min(40, s.Length))); linhas = l; if (s != vista && t < 5) { vista = s; continue; } if (Escolha.Ordena(q, l).Count > 0 || t > 3) break;
        }
        if (raiz == null) return "O Spotify não abriu. Tenta abrir ele e me pedir de novo."; if (linhas == null || linhas.Count == 0) return "Abri a busca no Spotify: " + q.Busca + ". Não consegui ler os resultados.";
        var bons = Escolha.Ordena(q, linhas); if (bons.Count == 0) { var res = Escolha.Reserva(q, linhas); if (res != null) bons.Add(res); } int vez = 0; if (SoVer) return bons.Count == 0 ? "NADA (" + string.Join(" | ", linhas.Take(3).Select(a => a.Tipo + ": " + a.Titulo + " / " + a.Dono)) + ")" : string.Join(" || ", bons.Take(2).Select(a => a.Tipo + ": " + a.Titulo + " / " + a.Dono + " " + Escolha.Nota(q, a).ToString("0"))); foreach (var a in bons.Take(3)) { vez++; string r = Comeca(q, a); if (r != null) return r; if (vez == 1 && Agora()[1] == "") { Thread.Sleep(1200); var f = Agora(); if (f[1] != "" && Escolha.Confere(q ?? new Escolha.Quero(), a, f[0], f[1])) return Dito(f, a); } }
        if (bons.Count > 0) return "Achei “" + bons[0].Titulo + "”, mas o Spotify não começou a tocar. Dá o play nele para mim?";
        var perto = linhas.FirstOrDefault(a => a.Tipo != "Gênero"); return "Não achei “" + dito + "” no Spotify" + (perto == null ? "." : ". O mais perto foi “" + perto.Titulo + "”" + (perto.Dono == "" ? "" : ", de " + perto.Dono) + ". Se servir, diga “toca a primeira música”.");
    }
    public static string SoBusca(string q) { Process.Start(new ProcessStartInfo("spotify:search:" + Uri.EscapeDataString(q)) { UseShellExecute = true }); return "Procurei “" + q + "” no Spotify. Para tocar, diga “toca a primeira música”."; }
    // "Toca a primeira", "a segunda playlist": o que já está na tela do Spotify.
    public static string TocaDaTela(string item, int n)
    {
        var raiz = Janela(); if (raiz == null) return "O Spotify está fechado. Me diga uma música ou um artista."; var a = Escolha.DaTela(Escolha.Linhas(Itens(Regiao(raiz) ?? raiz)), item, n); if (a == null) return "Não vi " + (item == "playlist" ? "essa playlist" : item == "album" ? "esse álbum" : item.StartsWith("a") || item.StartsWith("c") ? "esse artista" : "essa música") + " na tela do Spotify."; return Comeca(null, a) ?? "Apertei “" + a.Titulo + "”, mas não começou a tocar.";
    }

    static readonly Regex MaisOuvidas = new Regex(@"mais ouvidas|No Repeat|On Repeat|Em repetição|Repeat Rewind|Your Top Songs", RegexOptions.IgnoreCase), Recentes = new Regex(@"No Repeat|On Repeat|Em repetição", RegexOptions.IgnoreCase);
    // Das listas de "mais ouvidas", a do último mês vem antes; a de um ano que passou é gosto velho. soAtual: só serve lista de agora.
    public static string MelhorLista(IEnumerable<string> nomes, bool soAtual, int ano)
    {
        return nomes.Where(n => MaisOuvidas.IsMatch(n) && !n.StartsWith("Tocar ")).Select(n => { var m = Regex.Match(n, @"\b20\d\d\b"); int a = m.Success ? int.Parse(m.Value) : 0; return new { n, p = Recentes.IsMatch(n) ? 0 : a >= ano ? 1 : n.IndexOf("Rewind", StringComparison.OrdinalIgnoreCase) >= 0 ? 4 : a > 0 ? 5 + ano - a : 2 }; }).Where(x => !soAtual || x.p < 2).OrderBy(x => x.p).Select(x => x.n).FirstOrDefault();
    }
    public static string TocaMaisOuvidas(bool soAtual = false)
    {
        Process.Start(new ProcessStartInfo("spotify:") { UseShellExecute = true });
        var fim = DateTime.Now.AddSeconds(12); int vistas = 0; AutomationElement raiz = null, item = null;
        while (DateTime.Now < fim && item == null) { Thread.Sleep(500); if (raiz == null) raiz = Janela(); if (raiz != null) { var l = Todos(raiz, ControlType.Button).Select(e => { string n = ""; try { n = e.Current.Name ?? ""; } catch (Exception) { } return new { e, n }; }).ToList(); string q = MelhorLista(l.Select(x => x.n), soAtual, DateTime.Now.Year); if (q != null) item = l.First(x => x.n == q).e; else if (l.Count > 15 && ++vistas >= 4) break; } }
        if (item == null) return raiz == null ? "O Spotify não abriu." : "Não achei a playlist das suas mais ouvidas na sua biblioteca do Spotify.";
        string lista = Regex.Replace(item.Current.Name, @"\s+(Fixad[oa]\s+)?Playlist\b.*$", "").Trim();
        object p; if (item.TryGetCurrentPattern(InvokePattern.Pattern, out p)) ((InvokePattern)p).Invoke(); else return "Não consegui abrir “" + lista + "”.";
        fim = DateTime.Now.AddSeconds(8);
        while (DateTime.Now < fim)
        {
            Thread.Sleep(500);
            var b = Botoes(raiz).FirstOrDefault(e => (e.Current.Name ?? "").IndexOf(lista, StringComparison.OrdinalIgnoreCase) >= 0); if (b == null) continue;
            object ip; if (!b.TryGetCurrentPattern(InvokePattern.Pattern, out ip)) break; ((InvokePattern)ip).Invoke(); return "Tocando " + lista + ".";
        }
        return "Abri “" + lista + "”. É só dar o play.";
    }

    internal static IntPtr JanelaSpotify()
    {
        foreach (var p in Process.GetProcessesByName("Spotify"))
            using (p) try { if (p.MainWindowHandle != IntPtr.Zero) return p.MainWindowHandle; } catch (Exception) { }
        return IntPtr.Zero;
    }
    static AutomationElement Janela()
    {
        var h = JanelaSpotify();
        return h == IntPtr.Zero ? null : AutomationElement.FromHandle(h);
    }
    static List<AutomationElement> Todos(AutomationElement raiz, ControlType t)
    {
        try { return raiz.FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, t)).Cast<AutomationElement>().ToList(); } catch (Exception) { return new List<AutomationElement>(); }
    }
    // Os "Tocar …" da página (a barra de baixo é "Play", sem nome; os itens da biblioteca não começam com "Tocar").
    static IEnumerable<AutomationElement> Botoes(AutomationElement raiz)
    {
        return Todos(raiz, ControlType.Button).Where(e => { try { string n = e.Current.Name ?? ""; return Regex.IsMatch(n, @"^(Tocar|Play) \S") && !e.Current.IsOffscreen && e.Current.IsEnabled; } catch (Exception) { return false; } });
    }
    // O campo de busca do Spotify mostra os espaços como "+".
    static bool CampoDeBusca(AutomationElement raiz, string busca)
    {
        string q = Cerebro.Limpa(busca);
        foreach (var e in Todos(raiz, ControlType.ComboBox).Concat(Todos(raiz, ControlType.Edit))) try { object v; if (e.TryGetCurrentPattern(ValuePattern.Pattern, out v) && Cerebro.Limpa(((ValuePattern)v).Current.Value.Replace('+', ' ')) == q) return true; } catch (Exception) { }
        return false;
    }
}
