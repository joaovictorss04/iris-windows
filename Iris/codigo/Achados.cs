// Música nova para ele e pedidos de vídeo com mais detalhe (22/12/2026). As músicas saem dos artistas parecidos com os que ele ouve (catálogo público do
// Deezer, sem conta: só vai o nome do artista), sem o que ele já conhece e sem os estilos que ele disse que não quer.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

public static class Achados
{
    public class Faixa { public string Titulo, Artista, Porque = ""; }
    static Acao A(string t, string alvo = "", int n = 0, string pergunta = null) { return new Acao { Tipo = t, Alvo = alvo, Num = n, Pergunta = pergunta }; }
    static Match M(string f, string p) { return Regex.Match(f, "^(?:" + p + ")$"); }
    static readonly string[] Num = { "um", "dois", "tres", "quatro", "cinco", "seis", "sete", "oito", "nove", "dez" };
    static int Quanto(string s, int padrao) { int n; if (int.TryParse(s, out n)) return Math.Max(1, Math.Min(10, n)); n = Array.IndexOf(Num, s == "uma" ? "um" : s == "duas" ? "dois" : s); return n >= 0 ? n + 1 : padrao; }

    public static Acao Entende(string frase, string f)
    {
        Match m; const string Pede = @"(?:me )?(?:recomenda|recomende|indica|indique|sugere|sugira|mostra|manda)(?: ai)?|(?:eu )?(?:quero|queria)(?: conhecer| ouvir| descobrir| umas recomendacoes de| recomendacao de)?|me da (?:umas? )?(?:dicas?|sugestoes|recomendacoes) de|(?:tem )?(?:alguma )?(?:dica|recomendacao|sugestao) de", Toca = @"(?:toca|toque|coloca|bota|poe|solta)(?: ai)?", Qtd = @"(?<n>\d{1,2}|uma?s?|dois|duas|tres|quatro|cinco|seis|sete|oito|nove|dez|algumas?)", Como = @"(?:parecid[oa]s? com|tipo|no estilo d[aeo]|do estilo d[aeo]|na pegada d[aeo]|igual (?:a|ao)|que lembr\w+|baseadas? n[ao])";
        const string Nova = @"nov[ao]s?|diferentes?|desconhecid[ao]s?|que eu (?:nunca ouvi|ainda nao (?:ouvi|conheco)|nao (?:conheco|conheca)|va gostar|possa gostar|goste)|pra (?:eu )?(?:conhecer|descobrir)|bo[na]s?|boas|lega(?:l|is)|do meu gosto|pra mim|(?:com )?(?:a )?minha cara";
        if ((m = M(f, "(?:" + Pede + "|" + Toca + ")(?: " + Qtd + @")? ?(?:musicas?|algo|alguma coisa|artistas?|bandas?|cantor(?:es|a|as)?|som|sons)(?: (?:" + Nova + "))* " + Como + "(?: (?:o|a|os|as))? (?<b>.{2,40})")).Success && !Regex.IsMatch(m.Groups["b"].Value, @"^(?:essa?|esta|que eu|a que|ela|ele|isso)\b")) return Cria(m, frase, f, Toca);
        if ((m = M(f, "(?:" + Pede + ")(?: mais)?(?: " + Qtd + @")? ?(?:musicas?|recomendac\w+ de musicas?)(?: (?:" + Nova + "))*(?: (?:de|do estilo) (?<b>.{3,24}))?")).Success && !Regex.IsMatch(f, @"^(?:me )?(?:quero|queria|passa|manda|da|mostra|eu quero|eu queria) (?:uma )?musica$") && (!m.Groups["b"].Success || Gostos.EhEstilo(m.Groups["b"].Value))) return Cria(m, frase, f, Toca);
        if ((m = M(f, "(?:" + Pede + ")(?: " + Qtd + @")? ?(?:artistas?|bandas?|cantor(?:es|a|as)?)(?: (?:" + Nova + "))*")).Success) return Cria(m, frase, f, Toca);
        if (M(f, "(?:" + Toca + @"|quero ouvir)(?: (?:uma|umas))? ?(?:musicas?|algo|alguma coisa|coisa|um som)?(?: (?:" + Nova + "))* ?(?:novidades?|novas?|novo|diferentes?|desconhecid[ao]s?|que eu (?:nunca ouvi|ainda nao (?:ouvi|conheco)|nao (?:conheco|conheca))|pra (?:eu )?(?:conhecer|descobrir))|(?:quero )?(?:descobrir|conhecer) (?:uma )?musicas? novas?").Success) return A("vida", "ytb|nova-toca|", 1);
        if ((m = M(f, @"(?:tem|teve|saiu|lancou|quais (?:os|sao os)|mostra (?:os)?|algum|quais)(?: (?:alguma?|algo|os))* ?(?:musicas? novas?|lancamentos?|novidades? (?:de|na) musicas?|albuns? novos?|algo novo)(?: (?:d[aeo]s? (?:meus artistas|artistas que eu (?:gosto|ouco|escuto|curto))|pra mim|d[aeo] (?<b>.{2,30})|que eu (?:possa|vou) gostar))?")).Success && !Regex.IsMatch(m.Groups["b"].Value, "^(?:hoje|agora|video|youtube|filme|jogo|musica)")) return A("vida", "ytb|nova-lanc|" + (m.Groups["b"].Success ? Clima.Original(frase, m.Groups["b"].Value) : ""));
        if (M(f, @"(?:eu )?(?:quero|queria) (?:ouvir )?(?:uma|umas) musicas?").Success) return A("gosto-toca");
        if (fila.Count > 0 && DateTime.Now < filaAte)
        {
            if ((m = M(f, "(?:" + Toca + @"|quero|escolho|pode ser)(?: (?:a|o))? (?<n>primeir[ao]|segund[ao]|terceir[ao]|quart[ao]|quint[ao]|sext[ao]|setim[ao]|oitav[ao]|non[ao]|decim[ao]|ultim[ao]|\d{1,2})(?: (?:da lista|musica|que voce (?:falou|recomendou|disse)))*")).Success) { string q = m.Groups["n"].Value; int n = q.StartsWith("ultim") ? fila.Count : Regex.IsMatch(q, @"^\d") ? int.Parse(q) : Array.FindIndex(new[] { "primeir", "segund", "terceir", "quart", "quint", "sext", "setim", "oitav", "non", "decim" }, x => q.StartsWith(x)) + 1; return A("vida", "ytb|nova-fila|", n); }
            if (M(f, @"(?:(?:nao (?:gostei|curti)|essa nao)(?: dessa| dela)? ?(?:e )?)?(?:(?:me )?(?:recomenda|indica|manda|toca|coloca|da|sugere) )?(?:outra|a proxima|mais uma)(?: recomendacao| recomendada| (?:da|dessa) lista| das que voce (?:falou|recomendou))").Success) return A("vida", "ytb|nova-fila|", 0);
        }
        return Video(frase, f);
    }
    static Acao Cria(Match m, string frase, string f, string toca)
    {
        bool art = Regex.IsMatch(f, @"\b(?:artistas?|bandas?|cantor(?:es|a|as)?)\b") && !Regex.IsMatch(f, @"\bmusicas?\b"), ja = Regex.IsMatch(f, "^(?:" + toca + ")"); int n = Quanto(m.Groups["n"].Value, Regex.IsMatch(f, @"\b(?:musicas|artistas|bandas|cantores|umas|algumas)\b") ? 5 : 1); if (Regex.IsMatch(m.Groups["n"].Value, "^(?:umas|algumas?|uns)$")) n = 5;
        return A("vida", "ytb|nova-" + (art ? "artista" : ja || n == 1 ? "toca" : "lista") + "|" + (m.Groups["b"].Success ? Clima.Original(frase, m.Groups["b"].Value).Replace('|', ' ') : ""), n);
    }

    // Pedidos de vídeo com tamanho, novidade ou assunto junto: "um vídeo curto", "vídeo novo de tecnologia", "tenho 10 minutos".
    static Acao Video(string frase, string f)
    {
        Match m = M(f, @"(?:(?:eu )?(?:tenho|to com|so tenho) (?:so )?(?<t0>\d{1,3}) minutos(?: livres?)? ?(?:e )?)?(?:(?:me )?(?:recomenda|recomende|indica|indique|sugere|sugira|mostra|escolhe|separa|procura|acha|passa)(?: ai)?|(?:eu )?(?:quero|queria)(?: ver| assistir)?)(?: (?<n>\d{1,2}|um|uns|dois|tres|quatro|cinco|seis|sete|oito|nove|dez|algum|alguns))? (?<r>(?:\w+ )?videos?\b.*)"); if (!m.Success) return null; string r = " " + m.Groups["r"].Value + " ", tag = "", tema = "";
        if (Regex.IsMatch(r, @"\b(?:do(?! que eu)|desse|dele|canal|meu|que eu (?:vi|tava|estava|assisti|salvei)|no whatsapp|curti|essa|esse|aberto|na tela|no figma|salvos?)\b")) return null;
        Match k = Regex.Match(r, @" (?:de |com |que (?:tenha|dure) )?(?:ate|no maximo|menos de|uns) (?<x>\d{1,3}) minutos?"); if (k.Success) { tag += "[ate" + k.Groups["x"].Value + "]"; r = r.Replace(k.Value, ""); } else if (m.Groups["t0"].Success) tag += "[ate" + m.Groups["t0"].Value + "]"; k = Regex.Match(r, @" (?:de |com |que (?:tenha|dure) )?mais de (?<x>\d{1,3}) minutos?"); if (k.Success) { tag += "[mais" + k.Groups["x"].Value + "]"; r = r.Replace(k.Value, ""); }
        Func<string, string, bool> tira = (p, t) => { if (!Regex.IsMatch(r, p)) return false; r = Regex.Replace(r, p, " "); tag += t; return true; }; tira(@" (?:bem )?(?:curt(?:o|os|inhos?)|rapid(?:o|os|inhos?))(?= )", "[ate10]"); tira(@" (?:bem )?(?:long(?:o|os)|compridos?|grandes?)(?= )", "[mais25]"); tira(@" (?:diferentes?(?: do que eu (?:vejo|assisto|costumo ver))?|que eu (?:nunca vi|nao conheco)|de canais? (?:nov[oa]s?|diferentes?|que eu nao conheco)|fora do (?:comum|que eu vejo))(?= )", "[outros]"); tira(@" (?:novos?|recentes?|de hoje|dessa semana|desta semana|que sairam (?:hoje|essa semana|agora))(?= )", "[novo]");
        k = Regex.Match(r, @" videos? (?:[\w ]*?)(?:de|sobre|falando de|falando sobre|que fal\w+ (?:de|sobre)|explicando|ensinando(?: a)?|que ensin\w+(?: a)?) (?<t>.{2,40}?) *$"); if (k.Success) tema = Clima.Original(frase, k.Groups["t"].Value); else if (Regex.IsMatch(r, @" (?:engracad\w+|comedia|pra (?:eu )?(?:rir|dar risada))(?= )")) tema = "comédia engraçado"; else if ((k = Regex.Match(r, @" (?:pra|para) (?:eu )?(?<t>relaxar|estudar|dormir|treinar|cozinhar|aprender [\w ]{3,25}?) *$")).Success) tema = k.Groups["t"].Value; else if ((k = Regex.Match(r, @" (?<t>educativ\w+|motivacion\w+|de terror|de receita)(?= )")).Success) tema = k.Groups["t"].Value;
        if (Regex.IsMatch(Cerebro.Limpa(tema), @"^(?:que|hoje|agora|novo|eu|mim|coisas que eu gosto|algo|jeito)\b")) tema = ""; if (tag == "" && (tema == "" || !Regex.IsMatch(f, @"^(?:me )?(?:recomend|indi[cq]|sug[ei]r|separa|escolhe)|^(?:eu )?(?:tenho|to com)"))) return null; // “procura vídeos de bolo” é busca, não recomendação
        string q = m.Groups["n"].Value; int n = q == "" ? (Regex.IsMatch(r, @"\bvideos\b") ? 6 : 1) : Regex.IsMatch(q, "^(?:uns|alguns)$") ? 6 : q == "algum" ? 1 : Quanto(q, 6);
        return A("videos", tag + tema, n, Cerebro.Dados.PodeVerYoutube ? null : "Posso ver seu histórico do YouTube no Chrome?");
    }

    // ---------- catálogo ----------
    static readonly Dictionary<string, object> lidas = new Dictionary<string, object>();
    static object Pega(string q)
    {
        object o; lock (lidas) if (lidas.TryGetValue(q, out o)) return o; for (int vez = 0; ; vez++) { try { o = new JavaScriptSerializer { MaxJsonLength = 9000000 }.DeserializeObject(Encoding.UTF8.GetString(Youtube.Baixa("https://api.deezer.com/" + q))); } catch (Exception) { return null; } if (Youtube.V(o, "error") == null) break; if (S(o, "error", "code") != "4" || vez == 3) return null; System.Threading.Thread.Sleep(1300); } /* 4: pedidos demais em pouco tempo, é só esperar */ lock (lidas) { if (lidas.Count > 400) lidas.Clear(); lidas[q] = o; } return o;
    }
    static object[] Lista(string q) { return Youtube.V(Pega(q), "data") as object[] ?? new object[0]; }
    static string S(object o, params object[] c) { return Convert.ToString(Youtube.V(o, c)); }
    static string Id(string artista)
    {
        string k = Cerebro.Limpa(artista); var l = Lista("search/artist?limit=5&q=" + Uri.EscapeDataString(artista)); Func<object, string> n = x => Regex.Replace(Cerebro.Limpa(S(x, "name")).Replace("&", "e"), @"[^\w ]", ""); string kk = Regex.Replace(k.Replace("&", "e"), @"[^\w ]", "");
        var o = l.Where(x => n(x) == kk).OrderByDescending(x => double.Parse("0" + S(x, "nb_fan"))).FirstOrDefault() ?? l.Where(x => kk.Length > 3 && (" " + n(x) + " ").Contains(" " + kk + " ")).OrderByDescending(x => double.Parse("0" + S(x, "nb_fan"))).FirstOrDefault() ?? l.FirstOrDefault(x => Nomes.Parecido(Nomes.Chave(n(x)), Nomes.Chave(kk)) > .8); return o == null ? null : S(o, "id");
    }
    // O estilo sai de até cinco discos: um disco só às vezes vem marcado errado. Vale o que aparece em pelo menos metade.
    static string Estilo(string id)
    {
        var discos = Lista("artist/" + id + "/top?limit=10").Select(x => S(x, "album", "id")).Where(x => x != "").Distinct().Take(5); var l = new List<string>();
        foreach (string a in discos) { var g = Youtube.V(Pega("album/" + a), "genres", "data") as object[]; if (g == null || g.Length == 0) continue; l.Add(Cerebro.Limpa(string.Join(" ", g.Select(x => S(x, "name")))).Replace('/', ' ')); if (l.Count == 2 && l[0] == l[1]) break; }
        return string.Join(" ", l.SelectMany(x => x.Split(' ').Where(p => p != "").Distinct()).GroupBy(p => p).Where(g => g.Count() * 2 >= l.Count).Select(g => g.Key));
    }
    static List<string> Nao() { return Gostos.Lista(Gostos.Musica, false).Select(x => Cerebro.Limpa(x.Nome)).ToList(); }
    static bool Ruim(string nome, string estilo) { if (Gostos.Evita(Gostos.Musica, nome)) return true; var e = estilo.Split(' '); return Nao().Any(n => n.Split(' ').Any(p => p.Length > 2 && p != "musica" && p != "universitario" && e.Contains(p))) || e.Any(p => Baixa().Contains(p)); }
    // Estilo em baixa: três ou mais artistas dele pulados há pouco, e nenhum dos que ele ouve é desse estilo.
    static HashSet<string> baixa = new HashSet<string>(); static DateTime baixaAte;
    static HashSet<string> Baixa()
    {
        lock (dado) { if (DateTime.Now < baixaAte) return baixa; baixaAte = DateTime.Now.AddMinutes(20); } var r = Gostos.Recusados(8); if (r.Count < 3) return baixa = new HashSet<string>(); Func<string, string[]> est = a => { string id = Id(a); return id == null ? new string[0] : Estilo(id).Split(' ').Where(p => p.Length > 2 && p != "musica").Distinct().ToArray(); };
        var ouve = new HashSet<string>(Gostos.MaisOuvidos(12).Where(x => !Gostos.EhEstilo(x.Artista)).Take(8).AsParallel().SelectMany(x => est(x.Artista))); return baixa = new HashSet<string>(r.AsParallel().SelectMany(est).GroupBy(x => x).Where(g => g.Count() >= 3 && !ouve.Contains(g.Key)).Select(g => g.Key));
    }
    public static void Relembra() { baixaAte = DateTime.MinValue; }
    // O artista é de um estilo que ele disse que não quer? Sem resposta do catálogo, deixa passar.
    public static bool Serve(string artista) { if (Gostos.EhEstilo(artista)) return !Gostos.Evita(Gostos.Musica, artista); if (Nao().Count == 0 && Baixa().Count == 0) return true; string id = Id(artista); return id == null || !Ruim(artista, Estilo(id)); }

    // ---------- escolher ----------
    static List<Faixa> fila = new List<Faixa>(); static DateTime filaAte; public static bool TemFila { get { return fila.Count > 0 && DateTime.Now < filaAte; } } static int onde; static readonly HashSet<string> dadas = new HashSet<string>(); static readonly Random dado = new Random();
    static List<Faixa> Escolhe(int n, string b, bool soArtista)
    {
        var conhece = new HashSet<string>(Gostos.Conhecidos().Select(Cerebro.Limpa).Concat(Gostos.Lista(Gostos.Musica, true).Select(x => Cerebro.Limpa(x.Nome))).Concat(Gostos.MaisPulados(100).Select(x => Cerebro.Limpa(x.Artista)))); var bases = b != "" ? new List<string> { b } : Gostos.ParaOuvir(7).Where(Serve).Take(4).ToList(); var cand = new List<Faixa>(); var ids = new Dictionary<string, string>(); object trava = new object();
        Parallel.ForEach(bases, s =>
        {
            IEnumerable<object> l; string mot; string id = Gostos.EhEstilo(s) ? null : Id(s);
            if (id == null) { var pl = Lista("search/playlist?limit=4&q=" + Uri.EscapeDataString(s)); if (pl.Length == 0) return; l = Lista("playlist/" + S(pl[dado.Next(pl.Length)], "id") + "/tracks?limit=60").Select(x => Youtube.V(x, "artist")).GroupBy(x => S(x, "id")).Select(g => g.First()); mot = "porque você gosta de " + s; } else { l = Lista("artist/" + id + "/related?limit=20"); mot = b != "" ? "parecido com " + s : "porque você ouve " + s; }
            lock (trava) foreach (object x in l) { string nm = S(x, "name"), k = Cerebro.Limpa(nm); if (nm == "" || conhece.Contains(k) || ids.ContainsKey(nm)) continue; ids[nm] = S(x, "id"); cand.Add(new Faixa { Artista = nm, Porque = b != "" && Gostos.EhEstilo(s) ? s : mot }); }
        });
        // alterna entre os artistas de onde saiu, para não vir tudo parecido com um só
        var ordem = cand.GroupBy(x => x.Porque).SelectMany(g => g.OrderBy(x => dado.Next()).Select((x, i) => new { x, i })).OrderBy(x => x.i).Select(x => x.x).ToList(); var r = new List<Faixa>();
        for (int i = 0; i < ordem.Count && r.Count < n && i < n * 6; i += 6)
        {
            var bloco = ordem.Skip(i).Take(6).ToList(); var ok = new bool[bloco.Count];
            Parallel.For(0, bloco.Count, j => { var x = bloco[j]; string id = ids[x.Artista]; if (b == "" && Ruim(x.Artista, Estilo(id))) return; var t = Lista("artist/" + id + "/top?limit=5").Where(y => S(y, "title") != "").ToList(); if (t.Count == 0) return; int q; lock (trava) q = dado.Next(Math.Min(3, t.Count)); for (int z = 0; z < t.Count; z++) { string ti = Regex.Replace(S(t[(q + z) % t.Count], "title"), @"\s*[\(\[](?:feat|ft|with|part|ao vivo|live|remaster|radio edit)[^\)\]]*[\)\]]", "", RegexOptions.IgnoreCase).Trim(); lock (trava) if (dadas.Contains(ti + "|" + x.Artista)) continue; x.Titulo = ti; ok[j] = true; break; } });
            for (int j = 0; j < bloco.Count && r.Count < n; j++) if (ok[j] && !(soArtista && dadas.Contains("|" + bloco[j].Artista))) r.Add(bloco[j]);
        }
        foreach (var x in r) { dadas.Add(x.Titulo + "|" + x.Artista); if (soArtista) dadas.Add("|" + x.Artista); } return r;
    }
    static string Diz(Faixa x) { return "“" + x.Titulo + "”, de " + x.Artista; }
    static string Toca(int i) { if (i < 0 || i >= fila.Count) return i < 0 ? "Diga o número da música." : "Acabaram as que eu separei. Diga “recomenda mais músicas”."; onde = i; var x = fila[i]; string r = Musica.TocaFaixa(x.Titulo, x.Artista); return r.StartsWith("Tocando") ? "Tocando " + Diz(x) + (x.Porque == "" ? "." : ", " + x.Porque + ".") + (fila.Count > i + 1 ? " Se não gostar, diga “recomenda outra”." : "") : r; }

    public static bool SemTocar; // nas provas: escolhe, mas não mexe no Spotify
    public static string Faz(string[] p, Acao a)
    {
        string b = p.Length > 2 ? p[2] : ""; if (p[1] == "nova-fila") return Toca(a.Num == 0 ? onde + 1 : a.Num - 1);
        if (p[1] == "nova-lanc")
        {
            var bases = b != "" ? new List<string> { b } : Gostos.ParaOuvir(12).Where(x => !Gostos.EhEstilo(x) && Serve(x)).ToList(); if (bases.Count == 0) return "Ainda não sei quais artistas você ouve. Me diga, por exemplo: “gosto de ouvir Matuê”."; var achei = new List<KeyValuePair<DateTime, string>>(); var novas = new List<Faixa>();
            Parallel.ForEach(bases, s => { string id = Id(s); if (id == null) return; foreach (object x in Lista("artist/" + id + "/albums?limit=100")) { DateTime d; if (DateTime.TryParse(S(x, "release_date"), out d) && (DateTime.Today - d).TotalDays <= (b != "" ? 400 : 60) && d <= DateTime.Today) lock (achei) { achei.Add(new KeyValuePair<DateTime, string>(d, S(x, "title") + "|" + s)); } } });
            var o = achei.OrderByDescending(x => x.Key).GroupBy(x => x.Value).Select(g => g.First()).Take(b != "" ? 3 : 5).ToList(); if (o.Count == 0) return b != "" ? "Não achei lançamento recente de " + b + "." : "Nenhum lançamento nos últimos dois meses dos artistas que você mais ouve."; fila = o.Select(x => new Faixa { Titulo = x.Value.Split('|')[0], Artista = x.Value.Split('|')[1] }).ToList(); onde = -1; filaAte = DateTime.Now.AddMinutes(20);
            return "Saiu: " + string.Join("; ", o.Select((x, i) => (i + 1) + ", " + Diz(fila[i]) + ", em " + x.Key.ToString(x.Key.Year == DateTime.Today.Year ? "d 'de' MMMM" : "d 'de' MMMM 'de' yyyy", new System.Globalization.CultureInfo("pt-BR")))) + ". Diga “toca a primeira”.";
        }
        bool art = p[1] == "nova-artista"; if (b == "" && Gostos.ParaOuvir(1).Count == 0) return "Ainda não sei o que você gosta de ouvir. Me diga um artista ou um estilo, por exemplo: “recomenda músicas parecidas com Matuê”."; var l = Escolhe(Math.Max(p[1] == "nova-toca" ? 5 : 1, a.Num), b, art); if (l.Count == 0) return b != "" ? "Não achei nada parecido com " + b + "." : "O catálogo de músicas não respondeu agora."; fila = l; onde = -1; filaAte = DateTime.Now.AddMinutes(20);
        if (p[1] == "nova-toca") return SemTocar ? "TOCARIA " + Diz(l[0]) + ", " + l[0].Porque : Toca(0);
        return (art ? "Acho que você vai gostar de: " + string.Join("; ", l.Select((x, i) => (i + 1) + ", " + x.Artista + ", " + x.Porque)) : "Separei " + l.Count + ": " + string.Join("; ", l.Select((x, i) => (i + 1) + ", " + Diz(x) + (i == 0 || l[i - 1].Porque != x.Porque ? ", " + x.Porque : "")))) + ". Diga “toca a primeira”.";
    }
}
