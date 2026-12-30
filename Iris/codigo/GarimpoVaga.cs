// As vagas do LinkedIn com a conta aberta (29/12/2026): lá cada vaga da lista é um botão, sem endereço; só a que está aberta ao lado tem link, e ela contava "só esta".
// Aqui ela lê os botões (título e empresa) e, para abrir, aperta o da vaga pedida. Nunca aperta "Candidatar-se", "Salvar" nem "Fechar vaga".
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Automation;

public static class GarimpoVaga
{
    public class Cartao { public string Titulo = "", Empresa = ""; public AutomationElement E; }
    public const string Marca = "#vaga=";
    static readonly Regex Fecha = new Regex(@"^(?:Fechar vaga de |Dismiss )(?<t>.+?)(?: job)?$"), Meio = new Regex(@"\s(?:Fechar vaga de |Dismiss )");
    static readonly string[] Lugares = { "brasil", "brazil", "america latina", "latin america", "estados unidos", "united states", "portugal" };

    // nomes = o que o Windows diz de cada botão da página, na ordem. Depois do cartão vem o "Fechar vaga de …" dele, que traz o título certinho.
    public static List<KeyValuePair<int, Cartao>> Le(IList<string> nomes)
    {
        var r = new List<KeyValuePair<int, Cartao>>(); int cartao = -1;
        for (int i = 0; i < nomes.Count; i++)
        {
            string n = Regex.Replace(nomes[i] ?? "", @"\s+", " ").Trim(); var f = Fecha.Match(n);
            if (f.Success) { if (cartao < 0) continue; string t = f.Groups["t"].Value.Trim(); r.Add(new KeyValuePair<int, Cartao>(cartao, new Cartao { Titulo = t, Empresa = Empresa(Regex.Replace(nomes[cartao] ?? "", @"\s+", " ").Trim(), t) })); cartao = -1; }
            else if (Meio.IsMatch(n)) cartao = i;
        }
        return r;
    }
    // "Selecionada, Engenheiro de IA (Vaga verificada) Sicredi Brasil (Remoto) Fechar vaga de …" -> Sicredi. Sem certeza de onde acaba o nome, fica sem a empresa.
    public static string Empresa(string cartao, string titulo)
    {
        var c = Meio.Match(cartao); if (!c.Success) return ""; string s = cartao.Substring(0, c.Index).Trim(); s = Regex.Replace(s, @"^(?:Selecionada|Selected),? ", "");
        if (s.StartsWith(titulo, StringComparison.OrdinalIgnoreCase)) s = s.Substring(titulo.Length).Trim(); s = Regex.Replace(s, @"^\((?:vaga verificada|verified job)\) ?|^(?:com verificação|with verification) ", "", RegexOptions.IgnoreCase); s = Regex.Replace(s, @" ?\((?:Remoto|Híbrido|Presencial|Remote|Hybrid|On-site)\)$", "", RegexOptions.IgnoreCase).Trim();
        var p = s.Split(' '); string[] l = p.Select(x => Cerebro.Limpa(x)).ToArray();
        for (int i = 1; i < p.Length; i++)
        {
            string resto = string.Join(" ", p.Skip(i)), limpo = Regex.Replace(string.Join(" ", l.Skip(i)), @"[,.]", "").Trim();
            if (Lugares.Contains(limpo) || Garimpo.EhLugar(limpo) || Regex.IsMatch(resto, @"^[^,]+, [A-Z]{2}$") && Garimpo.EhLugar(Regex.Replace(limpo, " [a-z]{2}$", "")) || Regex.IsMatch(limpo, " e regiao$") && Garimpo.EhLugar(Regex.Replace(limpo, " e regiao$", ""))) return string.Join(" ", p.Take(i));
        }
        return "";
    }

    public static List<Cartao> DaJanela(IntPtr h)
    {
        var cr = new CacheRequest(); cr.Add(AutomationElement.NameProperty); cr.TreeScope = TreeScope.Element; AutomationElementCollection c;
        using (cr.Activate()) c = AutomationElement.FromHandle(h).FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button));
        var e = c.Cast<AutomationElement>().ToList(); return Le(e.Select(x => x.GetCachedPropertyValue(AutomationElement.NameProperty) as string ?? "").ToList()).Select(x => { x.Value.E = e[x.Key]; return x.Value; }).ToList();
    }
    // O endereço abre a mesma busca em qualquer lugar; o que vem depois do # diz qual vaga apertar.
    public static string Url(string busca, Cartao c) { return busca + Marca + Uri.EscapeDataString(c.Titulo) + "|" + Uri.EscapeDataString(c.Empresa); }
    public static Cartao De(string url) { int i = (url ?? "").IndexOf(Marca); if (i < 0) return null; var p = url.Substring(i + Marca.Length).Split('|'); return new Cartao { Titulo = Uri.UnescapeDataString(p[0]), Empresa = p.Length > 1 ? Uri.UnescapeDataString(p[1]) : "" }; }

    // A barra de endereço do navegador.
    public static string Barra(IntPtr h)
    {
        try { var e = AutomationElement.FromHandle(h).FindFirst(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Edit)); object p; return e != null && e.TryGetCurrentPattern(ValuePattern.Pattern, out p) ? ((ValuePattern)p).Current.Value ?? "" : ""; } catch (Exception) { return ""; }
    }
    static string Numero(IntPtr h) { return Regex.Match(Barra(h), @"currentJobId=(\d+)").Groups[1].Value; }

    // Aperta a vaga na lista. Devolve o número dela no LinkedIn, ou null se não achou.
    public static string Aperta(string url)
    {
        var q = De(url); if (q == null) return null; IntPtr h; string titulo; bool abri = false;
        for (int vez = 0; vez < 14; vez++)
        {
            if (vez > 0) Thread.Sleep(700); if (!Clica.Navegador(out h, out titulo, x => x.Contains("LinkedIn"))) { if (!abri) { abri = true; Cerebro.Navega(url.Substring(0, url.IndexOf(Marca))); } continue; }
            List<Cartao> l; try { l = DaJanela(h); } catch (Exception) { continue; } var c = l.FirstOrDefault(x => x.Titulo == q.Titulo && x.Empresa == q.Empresa) ?? (l.Count(x => x.Titulo == q.Titulo) == 1 ? l.First(x => x.Titulo == q.Titulo) : null);
            if (c == null) { if (vez >= 2 && !abri) { abri = true; Cerebro.Navega(url.Substring(0, url.IndexOf(Marca))); } continue; }
            string antes = Numero(h); Maos.Frente(h); object p; if (!Cuidado.Clique(c.Titulo, "vaga", c.E, h)) throw new InvalidOperationException(Cuidado.Negado);
            if (c.E.TryGetCurrentPattern(ScrollItemPattern.Pattern, out p)) try { ((ScrollItemPattern)p).ScrollIntoView(); } catch (Exception) { }
            if (!c.E.TryGetCurrentPattern(InvokePattern.Pattern, out p)) return null; ((InvokePattern)p).Invoke();
            string agora = antes; for (int i = 0; i < 12 && agora == antes; i++) { Thread.Sleep(200); agora = Numero(h); } return agora;
        }
        return null;
    }
}
