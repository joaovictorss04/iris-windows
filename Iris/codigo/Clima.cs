// O tempo em qualquer cidade (22/12/2026). Antes, "quantos graus em Piracicaba" respondia o da cidade dele.
// "e em São Luís do Maranhão?", "e amanhã?" continuam o assunto. Só o nome da cidade vai para o Open-Meteo.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

public static partial class Clima
{
    const string Dia = @"hoje|agora|amanha|depois de amanha|segunda|terca|quarta|quinta|sexta|sabado|domingo|semana|fim de semana";
    static readonly string[] Estados = { "acre:ac", "alagoas:al", "amapa:ap", "amazonas:am", "bahia:ba", "ceara:ce", "distrito federal:df", "espirito santo:es", "goias:go", "maranhao:ma", "mato grosso do sul:ms", "mato grosso:mt", "minas gerais:mg", "minas:mg", "para:pa", "paraiba:pb", "parana:pr", "pernambuco:pe", "piaui:pi", "rio de janeiro:rj", "rio grande do norte:rn", "rio grande do sul:rs", "rondonia:ro", "roraima:rr", "santa catarina:sc", "sao paulo:sp", "sergipe:se", "tocantins:to" };
    static readonly Regex NaoCidade = new Regex(@"^(?:casa|minha casa|aqui|la|la fora|fora|rua|cidade|minha cidade|" + Dia + @"|janeiro|fevereiro|marco|abril|maio|junho|julho|agosto|setembro|outubro|novembro|dezembro|verao|inverno|outono|primavera|celsius|manha|tarde|noite|madrugada|media|geral|graus|quarto|sala|cpu|gpu|placa|computador|pc|processador|notebook|celular|geladeira|forno|chuva|sol|tempo|clima|todo lugar|mim|voce|isso|que)\b");
    static Acao A(string alvo) { return new Acao { Tipo = "tempo-em", Alvo = alvo }; }

    public static Acao Entende(string frase)
    {
        string f = Cerebro.Limpa(frase); if (f.Split(' ').Length > 16 || Regex.IsMatch(f, @"^(?:iris )?(?:pesquis|procur|busc|abr[ae]|toca|toque|escrev|digit|anot|me lembr|lembr|mand|envi|clic|avis|coloca|bota|poe)")) return null;
        var amplo = Amplo(frase, f); if (amplo != null) return amplo;
        if (!Regex.IsMatch(f, @"\b(?:tempo|clima|temperatura|graus?|previsao|chove|chovendo|chover|choveu|chuva|frio|calor|quente|sol|ventando|vento|maxima|minima|umidade|nublado|nevando|neve|sensacao termica|esquentar|esfriar)\b") || Regex.IsMatch(f, @"\b(?:quanto tempo|muito tempo|tempo todo|perder tempo|ha tempo|a tempo|musica|filme|video|livro|jogo|agua|forno|processador|placa|cpu|gpu)\b")) return null;
        string q = Quando(f), s = Regex.Replace(f, @"\b(?:de |da |do |na |no |pra |para |a |nessa |essa |neste |este )*(?:" + Dia + @")(?: feira)?\b", " "); s = Regex.Replace(s, @"\b(?:neste momento|nesse momento|no momento|por favor|iris|ai|fazendo|ta fazendo|esta fazendo|pra mim|para mim|de manha|a tarde|a noite)\b", " "); s = Regex.Replace(s, @"\s+", " ").Trim();
        var m = Regex.Match(s, @"^.*?\b(?:tempo|clima|temperatura|graus?|previsao(?: do tempo)?|chove|chovendo|chover|choveu|chuva|frio|calor|quente|sol|ventando|vento|maxima|minima|umidade|nublado|nevando|neve)\b.*?\b(?:la em|la no|la na|aqui em|em|la pra|n[ao] cidade de|n[oa] (?=rio|recife|cairo|china|japao|canada|bahia|ceara|para|parana|acre|piaui|maranhao|porto))\s*(?<c>[a-z].+)$"); if (!m.Success) m = Regex.Match(s, @"\b(?:tempo|clima|temperatura|previsao|previsao do tempo|maxima|minima|umidade) (?:de|do|da|pra|para) (?!tempo\b)(?<c>[a-z].+)$"); if (!m.Success) m = Regex.Match(s, @"^(?:la )?em (?<c>.+?) (?:ta|esta|tem|vai|faz|como)\b.*$");
        if (!m.Success) return Regex.IsMatch(f, @"^(?:iris )?(?:e |me (?:diz|fala) |quero saber |sabe )*(?:(?:qual|quais|quanto) (?:e |foi |vai ser |sao |esta |ta )?)?(?:as? )?(?:temperaturas? )?(?:maximas?|minimas?|umidade|sensacao(?: termica)?)(?: do ar)?(?: e (?:qual (?:e )?)?(?:as? )?(?:temperaturas? )?(?:maximas?|minimas?))?(?: (?:de|do|para|pra|prevista(?: para)?))* ?(?:hoje|agora|dia)?$|^(?:iris )?(?:(?:vai (?:fazer|chegar)|chega|faz)(?: a| ate)? quantos graus|(?:ate |a )?quantos graus (?:chega|vai chegar|vai fazer)(?: a)?)(?: hoje)?$") ? new Acao { Tipo = "tempo", Alvo = Regex.IsMatch(f, @"\bquantos graus\b") ? "maxima e minima" : "" } : null;
        string c = Regex.Replace(m.Groups["c"].Value, @"\s+(?:ta|esta|vai|tem|faz|agora|como|com|quantos|qual|e|que|ne|mesmo|ou nao|ou)$", "").Trim(); if (c.Length < 3 || NaoCidade.IsMatch(c) || c.Split(' ').Length > 9) return null; return A(Nome(frase, c) + "|" + q);
    }
    static string Quando(string f) { var m = Regex.Match(f, @"\b(depois de amanha|amanha|segunda|terca|quarta|quinta|sexta|sabado|domingo|fim de semana|semana)\b"); return !m.Success ? "" : m.Value == "fim de semana" ? "semana" : m.Value; }
    public static string Original(string frase, string c) { return Nome(frase, c); }
    static string Nome(string frase, string c) { var pal = c.Split(' '); var t = Regex.Matches(frase, @"[\p{L}\d.'-]+").Cast<Match>().Select(x => x.Value).ToList(); for (int i = 0; i + pal.Length <= t.Count; i++) if (Enumerable.Range(0, pal.Length).All(k => Cerebro.Limpa(t[i + k]) == pal[k])) { var todos = Regex.Matches(frase, @"[\p{L}\d.'-]+"); return frase.Substring(todos[i].Index, todos[i + pal.Length - 1].Index + todos[i + pal.Length - 1].Length - todos[i].Index).Trim('.'); } return c; }
    // continuação: "e em Santos?", "e amanhã?", "e lá em São Luís?"
    public static Acao Segue(string f, string frase, Acao ant)
    {
        var am = SegueAmplo(f, frase, ant); if (am != null) return am;
        f = Regex.Replace(f, @"^(?:iris|e|agora|entao|mas|ai) (?=\S)", ""); f = Regex.Replace(f, @"^(?:iris|e|agora|entao|mas|ai) (?=\S)", ""); string cid = ant.Tipo == "tempo-em" ? ant.Alvo.Split('|')[0] : "", dia = ant.Tipo == "tempo-em" ? ant.Alvo.Split('|')[1] : ant.Tipo == "previsao" ? ant.Alvo : "";
        if (cid != "" && Regex.IsMatch(f, @"^(?:(?:pra|para|na|no|a|de) )?(?:" + Dia + @")(?: feira)?$")) return A(cid + "|" + Quando(f)); if (cid != "" && Regex.IsMatch(f, @"^(?:(?:e |la )?(?:vai chover|chove|esta chovendo|ta chovendo)|(?:qual )?(?:a )?(?:maxima|minima|previsao))(?: la)?(?: (?:" + Dia + "))?$")) return A(cid + "|" + (Quando(f) != "" ? Quando(f) : dia));
        if (Regex.IsMatch(f, @"^(?:e )?(?:aqui|na minha cidade|aqui na minha cidade|em casa)$")) return dia == "" ? new Acao { Tipo = "tempo" } : new Acao { Tipo = "previsao", Alvo = dia };
        var m = Regex.Match(f, @"^(?:la )?(?:em|n[oa]|de) (?<c>[a-z].{2,45})$"); if (!m.Success) return null; string c = Regex.Replace(m.Groups["c"].Value, @" (?:" + Dia + @")$", "").Trim(); if (NaoCidade.IsMatch(c) || c.Split(' ').Length > 6 || Regex.IsMatch(c, @"^(?:youtube|spotify|chrome|google|claude|figma|tela|janela|pasta)\b")) return null; return A(Nome(frase, c) + "|" + (Quando(f) != "" ? Quando(f) : dia));
    }

    // ---------- buscar ----------
    public class Lugar { public string Nome, Regiao; public double Lat, Lon; public string Inteiro { get { return Regiao == "" ? Nome : Nome + ", " + Regiao; } } }
    static string S(Dictionary<string, object> d, string k) { object o; return d.TryGetValue(k, out o) && o != null ? Convert.ToString(o) : ""; }
    static readonly Dictionary<string, Lugar> sabidos = new Dictionary<string, Lugar>();
    public static Lugar Procura(string cidade)
    {
        if (Regex.IsMatch(Cerebro.Limpa(cidade), @"^nova (?:york|iorque|yorque)(?: (?:n[oa]s? )?(?:eua|estados unidos))?$")) cidade = "New York"; string c = Cerebro.Limpa(cidade).Trim(), uf = ""; Lugar ja; if (sabidos.TryGetValue(c, out ja)) return ja;
        foreach (string e in Estados.OrderByDescending(x => x.Length)) { var p = e.Split(':'); var m = Regex.Match(c, @"^(?<n>.{2,}?)(?: (?:n[oa]|d[oae]|em|estado d[oae]))? (?:" + p[0] + "|" + p[1] + ")$"); if (m.Success && c != "sao paulo" && c != "rio de janeiro" && !Regex.IsMatch(m.Groups["n"].Value, "^(?:belem|santa|sao|mato|rio|porto)$") || m.Success && m.Groups["n"].Value == "belem" && p[1] == "pa") { uf = p[0] == "minas" ? "minas gerais" : p[0]; c = m.Groups["n"].Value; break; } }
        string orig = cidade; if (uf != "") { var t = cidade.Trim().Split(' '); orig = string.Join(" ", t.Take(c.Split(' ').Length)); } List<Dictionary<string, object>> l = null; string busca = orig;
        for (int corte = 0; corte < 4; corte++) // nome mal ouvido (“Codoro” é Codó): vai encurtando
        {
            var r = (Dictionary<string, object>)Tempo.Baixa("https://geocoding-api.open-meteo.com/v1/search?count=20&language=pt&name=" + Uri.EscapeDataString(busca)); object o; l = r.TryGetValue("results", out o) && o != null ? ((object[])o).Cast<Dictionary<string, object>>().ToList() : new List<Dictionary<string, object>>();
            if (uf != "") { var noEstado = l.Where(x => Cerebro.Limpa(S(x, "admin1")).Contains(uf)).ToList(); if (noEstado.Count > 0) { l = noEstado; break; } if (corte == 0 && l.Any(x => Cerebro.Limpa(S(x, "name")) == c && S(x, "country_code") == "BR")) break; } else if (l.Count > 0) break;
            l.Clear(); if (busca.Length <= 4) break; busca = busca.Substring(0, busca.Length - 1);
        }
        if (l.Count == 0) return null; Func<Dictionary<string, object>, double> gente = x => { double v; double.TryParse(S(x, "population"), out v); return v; }; var exatos = l.Where(x => Cerebro.Limpa(S(x, "name")) == c).ToList(); if (exatos.Count > 0 && !(gente(l[0]) > 900000 && exatos.Max(gente) < 150000)) l = exatos; /* o nome vem traduzido: "New York" chega como "Nova Iorque", e a vila inglesa de mesmo nome ganhava */
        var br = l.Where(x => S(x, "country_code") == "BR").OrderByDescending(gente).FirstOrDefault(); var maior = l.OrderByDescending(gente).First(); var fica = br != null && !(gente(maior) > 900000 && gente(br) < 150000) ? br : maior;
        ja = new Lugar { Nome = S(fica, "name"), Regiao = S(fica, "country_code") == "BR" ? S(fica, "admin1") : S(fica, "country"), Lat = Convert.ToDouble(fica["latitude"], CultureInfo.InvariantCulture), Lon = Convert.ToDouble(fica["longitude"], CultureInfo.InvariantCulture) }; if (Cerebro.Limpa(ja.Regiao) == Cerebro.Limpa(ja.Nome)) ja.Regiao = ""; sabidos[Cerebro.Limpa(cidade).Trim()] = ja; return ja;
    }
    public static string[] Cartao; // número, título, detalhe do último pedido de uma cidade só
    public static string Diz(string alvo)
    {
        Cartao = null; var p = alvo.Split('|'); string quando = p.Length > 1 ? p[1] : ""; if (p.Length > 2 || p[0] == "" || quando == "fds" || Regex.IsMatch(quando, @"^\d")) return Responde(p[0], quando, p.Length > 2 ? p[2] : "", p.Length > 3 ? p[3] : ""); var cs = Regex.Split(p[0], @"\s+(?:ou|e)\s+(?:em\s+|n[oa]\s+)?" + (Regex.IsMatch(p[0], @"\sou\s") ? @"|\s*,\s*" : ""), RegexOptions.IgnoreCase).Where(x => x.Trim().Length > 2).Take(3).ToList(); var r = new List<string>();
        foreach (string c in cs)
        {
            var l = Procura(c); if (l == null) { r.Add("Não achei a cidade “" + c.Trim() + "”. Diga também o estado."); continue; } if (quando != "") { r.Add(Mais.Previsao(quando, l.Inteiro, l.Lat, l.Lon)); continue; }
            dynamic d = Tempo.Baixa("https://api.open-meteo.com/v1/forecast?forecast_days=1&timezone=auto&current=temperature_2m,weather_code,apparent_temperature,relative_humidity_2m&daily=temperature_2m_max,temperature_2m_min,precipitation_probability_max&latitude=" + l.Lat.ToString("0.####", CultureInfo.InvariantCulture) + "&longitude=" + l.Lon.ToString("0.####", CultureInfo.InvariantCulture));
            int g = (int)Math.Round(Convert.ToDouble(d["current"]["temperature_2m"])), se = (int)Math.Round(Convert.ToDouble(d["current"]["apparent_temperature"] ?? g)), mx = (int)Math.Round(Convert.ToDouble(d["daily"]["temperature_2m_max"][0])), mn = (int)Math.Round(Convert.ToDouble(d["daily"]["temperature_2m_min"][0])), ch = Convert.ToInt32(d["daily"]["precipitation_probability_max"][0] ?? 0); string ceu = Tempo.Nome(Convert.ToInt32(d["current"]["weather_code"])).ToLower();
            r.Add(cs.Count > 1 ? l.Nome + ": " + g + "° agora, máxima de " + mx + "° e mínima de " + mn + "°." : g + "° em " + l.Inteiro + (se != g ? ", sensação de " + se + "°" : "") + ", " + ceu + ". Máxima de " + mx + "° e mínima de " + mn + "°. Chance de chuva hoje: " + ch + "%."); if (cs.Count == 1) Cartao = new[] { g + "°", l.Inteiro + " · " + ceu, "Mínima " + mn + "° · Máxima " + mx + "° · Chuva " + ch + "%\nSensação " + se + "°" };
        }
        return string.Join(" ", r);
    }
}
