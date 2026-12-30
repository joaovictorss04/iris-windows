// Memória de longo prazo: o que você pede para ela guardar (gostos, projetos, decisões, nomes) e o que vocês conversaram.
// Só texto, só neste PC, em memoria.json ao lado do programa. Nada vai para a internet. "Não guarda nossas conversas" desliga o registro das conversas.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

public class Lembranca { public string Texto { get; set; } public string Quando { get; set; } }
public class Troca { public string Quando { get; set; } public string Voce { get; set; } public string Iris { get; set; } }
public class Guardado { public List<Lembranca> Fatos { get; set; } public List<Troca> Conversas { get; set; } }

public static class Memoria
{
    const int MaxFatos = 300, MaxTrocas = 1200;
    static Guardado d; static string arquivo; static readonly object trava = new object();
    static readonly CultureInfo Br = new CultureInfo("pt-BR");
    static readonly HashSet<string> Vazias = new HashSet<string>("voce|sobre|aquilo|aquele|aquela|isso|isto|esse|essa|este|esta|quando|onde|como|porque|minha|minhas|meus|para|pela|pelo|lembra|lembrar|lembro|falei|falou|disse|disser|conversa|conversou|conversamos|falamos|gente|iris|entao|ainda|agora|hoje|ontem|depois|antes|qual|quais|quem|tinha|tenho|tava|estava|estou|seria|sabe|saber|pode|poderia|quero|queria|coisa|coisas|muito|mais|menos|tambem|nada|tudo|algum|alguma|outro|outra".Split('|'));

    static Guardado D
    {
        get
        {
            lock (trava)
            {
                if (d != null) return d; arquivo = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "memoria.json");
                try { if (File.Exists(arquivo)) d = new JavaScriptSerializer { MaxJsonLength = 50000000 }.Deserialize<Guardado>(File.ReadAllText(arquivo, Encoding.UTF8)); }
                catch (Exception) { try { File.Copy(arquivo, arquivo + ".com-erro", true); } catch (Exception) { } } // não perde o que estava lá
                if (d == null) d = new Guardado(); if (d.Fatos == null) d.Fatos = new List<Lembranca>(); if (d.Conversas == null) d.Conversas = new List<Troca>();
                return d;
            }
        }
    }
    static void Salva()
    {
        lock (trava)
        {
            try
            {
                string j = new JavaScriptSerializer { MaxJsonLength = 50000000 }.Serialize(d).Replace("},{", "},\r\n{");
                File.WriteAllText(arquivo + ".novo", j, new UTF8Encoding(false));
                if (File.Exists(arquivo)) File.Replace(arquivo + ".novo", arquivo, null); else File.Move(arquivo + ".novo", arquivo);
            }
            catch (Exception) { }
        }
    }
    static string Agora() { return DateTime.Now.ToString("yyyy-MM-dd HH:mm"); }
    static DateTime Data(string q) { DateTime t; return DateTime.TryParseExact(q ?? "", "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out t) ? t : DateTime.MinValue; }
    static string Curto(string s, int n) { s = Regex.Replace(s ?? "", @"\s+", " ").Trim(); return s.Length > n ? s.Substring(0, n) + "…" : s; }
    static bool Teste { get { return Environment.GetEnvironmentVariable("IRIS_SEM_MEMORIA") == "1"; } }

    // Palavras que importam, cortadas em 5 letras para "projeto" achar "projetos" e "gosto" achar "gosta".
    static HashSet<string> Chaves(string s)
    {
        var r = new HashSet<string>(); foreach (string p in Cerebro.Limpa(s).Split(' ')) if (p.Length >= 4 && !Vazias.Contains(p) || p.Length >= 3 && p.Any(char.IsDigit)) r.Add(p.Length > 5 ? p.Substring(0, 5) : p); return r;
    }
    static int Nota(HashSet<string> busca, string texto) { return busca.Count == 0 ? 0 : Chaves(texto).Count(busca.Contains); }

    // ---------- o que você pede para guardar ----------
    public static string Guarda(string fato)
    {
        fato = Curto(fato, 300).TrimEnd('.', ' '); if (fato == "") return "Guardar o quê? Diga, por exemplo, “lembra que meu irmão se chama Pedro”.";
        lock (trava)
        {
            var l = D.Fatos; string f = Cerebro.Limpa(fato);
            l.RemoveAll(x => Cerebro.Limpa(x.Texto) == f || f.Contains(Cerebro.Limpa(x.Texto)) && Cerebro.Limpa(x.Texto).Length > 12); // o mais completo substitui o antigo
            l.Add(new Lembranca { Texto = fato, Quando = Agora() }); while (l.Count > MaxFatos) l.RemoveAt(0); Salva();
        }
        var g = Gostos.DoFato(fato); // é um gosto? entra também na lista de gostos, que manda nas músicas e nos vídeos
        return "Guardei na memória: “" + fato + "”.";
    }
    // Um gosto mudou ou saiu da lista: a frase guardada sobre ele também sai, para não ficarem duas verdades.
    public static void TiraGosto(string nome, string menos)
    {
        string k = Cerebro.Limpa(nome); if (k == "" || Teste) return; var l = new List<Lembranca>(); lock (trava) l = D.Fatos.ToList();
        var fora = l.Where(x => x.Texto != menos && Gostos.LeFrase(x.Texto).Any(g => Cerebro.Limpa(g.Nome) == k)).ToList(); if (fora.Count > 0) lock (trava) { foreach (var x in fora) D.Fatos.Remove(x); Salva(); }
    }
    public static string Esquece(string oque)
    {
        string gosto = Regex.IsMatch(Cerebro.Limpa(oque), @"\b(gost|ador|odei|detest|curt|prefir)\w*") ? Gostos.TiraDaFrase(oque) : null; if (gosto != null) return "Esqueci: tirei " + gosto + " dos seus gostos.";
        var b = Chaves(oque); if (b.Count == 0) return "Esquecer o quê? Diga um pedaço do que eu guardei, por exemplo “esquece que meu irmão se chama Pedro”.";
        lock (trava)
        {
            var l = D.Fatos; int melhor = l.Count == 0 ? 0 : l.Max(x => Nota(b, x.Texto)); if (melhor == 0 || melhor < Math.Min(2, b.Count)) return "Não achei isso na minha memória. Diga “o que você lembra de mim” para ver o que eu guardei.";
            var fora = l.Where(x => Nota(b, x.Texto) == melhor).ToList(); foreach (var x in fora) l.Remove(x); Salva();
            return fora.Count == 1 ? "Esqueci: “" + fora[0].Texto + "”." : "Esqueci " + fora.Count + " coisas: " + string.Join("; ", fora.Select(x => "“" + x.Texto + "”")) + ".";
        }
    }
    public static string EsqueceTudo() { Gostos.EsqueceTudo(); lock (trava) { D.Fatos.Clear(); D.Conversas.Clear(); Salva(); } return "Pronto, apaguei tudo o que eu lembrava de você e das nossas conversas."; }
    public static string Lista()
    {
        List<Lembranca> l; lock (trava) l = D.Fatos.ToList(); string conv = Cerebro.Dados.SemMemoria ? " Não estou guardando nossas conversas." : "";
        if (l.Count == 0) return Gostos.Resumo() + conv;
        var ult = l.Skip(Math.Max(0, l.Count - 8)).Reverse().ToList();
        return "Eu lembro " + (l.Count == 1 ? "de uma coisa" : "de " + l.Count + " coisas") + (l.Count > ult.Count ? ". As mais novas" : "") + ": " + string.Join("; ", ult.Select(x => "“" + Curto(x.Texto, 90) + "”")) + "." + (Gostos.MaisOuvidos(1).Count > 0 ? " E percebi que você ouve bastante " + string.Join(", ", Gostos.MaisOuvidos(3).Select(x => x.Artista)) + "." : "") + conv;
    }
    public static int QuantosFatos { get { lock (trava) return D.Fatos.Count; } }

    // ---------- o que vocês conversaram ----------
    public static void Conversou(string voce, string iris)
    {
        if (Teste || Vida.Privado || Cerebro.Dados.SemMemoria || string.IsNullOrWhiteSpace(voce)) return;
        lock (trava) { D.Conversas.Add(new Troca { Quando = Agora(), Voce = Curto(voce, 300), Iris = Curto(iris, 300) }); while (d.Conversas.Count > MaxTrocas) d.Conversas.RemoveAt(0); Salva(); }
    }
    // "O que a gente conversou ontem?": diz o que você pediu ou falou naquele dia, sem repetir.
    public static string Conversas(string quando)
    {
        string q = Cerebro.Limpa(quando); DateTime hoje = DateTime.Today, de, ate; string nome;
        if (q == "ontem") { de = hoje.AddDays(-1); ate = hoje; nome = "Ontem"; }
        else if (q == "anteontem") { de = hoje.AddDays(-2); ate = hoje.AddDays(-1); nome = "Anteontem"; }
        else if (q.Contains("semana passada")) { de = hoje.AddDays(-14); ate = hoje.AddDays(-7); nome = "Na semana passada"; }
        else if (q.Contains("semana")) { de = hoje.AddDays(-7); ate = hoje.AddDays(1); nome = "Nesta semana"; }
        else if (q == "hoje") { de = hoje; ate = hoje.AddDays(1); nome = "Hoje"; }
        else { List<Troca> t; lock (trava) t = D.Conversas.ToList(); var u = t.LastOrDefault(x => Data(x.Quando) < DateTime.Now.AddMinutes(-15)) ?? t.LastOrDefault(); if (u == null) return Nada(); de = Data(u.Quando).Date; ate = de.AddDays(1); nome = de == hoje ? "Hoje" : de == hoje.AddDays(-1) ? "Ontem" : "No dia " + de.ToString("d 'de' MMMM", Br); }
        List<Troca> l; lock (trava) l = D.Conversas.Where(x => Data(x.Quando) >= de && Data(x.Quando) < ate).ToList();
        if (l.Count == 0) return Cerebro.Dados.SemMemoria ? "Não estou guardando nossas conversas. Para voltar, diga “pode guardar nossas conversas”." : nome + " a gente não conversou, ou eu ainda não guardava as conversas.";
        var vistos = new HashSet<string>(); var frases = new List<string>();
        foreach (var x in l.AsEnumerable().Reverse()) { string k = Cerebro.Limpa(x.Voce); if (k == "" || !vistos.Add(k)) continue; frases.Add("“" + Curto(x.Voce, 60) + "”"); if (frases.Count == 8) break; }
        frases.Reverse(); return nome + " a gente conversou " + (l.Count == 1 ? "uma vez" : l.Count + " vezes") + ". Você falou: " + string.Join(", ", frases) + ".";
    }
    static string Nada() { return Cerebro.Dados.SemMemoria ? "Não estou guardando nossas conversas." : "Ainda não tenho conversas guardadas."; }

    // Para a ferramenta da IA: procura um assunto no que foi guardado e nas conversas antigas.
    public static string Procura(string assunto)
    {
        var b = Chaves(assunto); List<Lembranca> f; List<Troca> t; lock (trava) { f = D.Fatos.ToList(); t = D.Conversas.ToList(); }
        var fatos = b.Count == 0 ? f.Skip(Math.Max(0, f.Count - 10)).ToList() : f.Where(x => Nota(b, x.Texto) > 0).OrderByDescending(x => Nota(b, x.Texto)).Take(8).ToList();
        var trocas = b.Count == 0 ? new List<Troca>() : t.Select((x, i) => new { x, i, n = Nota(b, x.Voce + " " + x.Iris) }).Where(y => y.n > 0).OrderByDescending(y => y.n).ThenByDescending(y => y.i).Take(5).OrderBy(y => y.i).Select(y => y.x).ToList();
        if (fatos.Count == 0 && trocas.Count == 0) return "Não achei nada sobre isso na memória.";
        var sb = new StringBuilder(); if (fatos.Count > 0) sb.Append("Guardado: " + string.Join("; ", fatos.Select(x => x.Texto + " (" + Dia(x.Quando) + ")")) + ". ");
        if (trocas.Count > 0) sb.Append("Conversas: " + string.Join(" | ", trocas.Select(x => Dia(x.Quando) + ": a pessoa disse “" + Curto(x.Voce, 140) + "” e você respondeu “" + Curto(x.Iris, 140) + "”")));
        return sb.ToString().Trim();
    }
    static string Dia(string q) { DateTime t = Data(q); if (t == DateTime.MinValue) return "?"; return t.Date == DateTime.Today ? "hoje " + t.ToString("HH:mm") : t.Date == DateTime.Today.AddDays(-1) ? "ontem " + t.ToString("HH:mm") : t.ToString("dd/MM HH:mm"); }

    // O pedaço da memória que vai junto com cada pedido para a IA: tudo o que foi guardado (os mais novos primeiro, até um limite)
    // e as conversas antigas que têm a ver com a frase de agora. Se a conversa de agora acabou de começar, vai também o fim da última.
    public static string ParaIa(string frase, bool comecando, ICollection<string> vivas = null) // vivas: o que já está na conversa de agora, para não repetir
    {
        if (Teste) return ""; List<Lembranca> f; List<Troca> t; lock (trava) { f = D.Fatos.ToList(); t = D.Conversas.ToList(); }
        var sb = new StringBuilder(); int tam = 0; var fatos = new List<string>();
        foreach (var x in f.AsEnumerable().Reverse()) { if (tam + x.Texto.Length > 1800) break; fatos.Add(x.Texto); tam += x.Texto.Length; }
        if (fatos.Count == 0) sb.Append("Memória guardada: ainda vazia, você não sabe nada guardado sobre a pessoa. ");
        if (fatos.Count > 0) { fatos.Reverse(); sb.Append("O que a pessoa pediu para você lembrar (memória guardada, a pessoa fala na primeira pessoa): " + string.Join("; ", fatos) + ". "); }
        sb.Append(Gostos.ParaIa()); // o que ela sabe dos gostos dele
        var antigas = t.Where(x => vivas == null || !vivas.Contains(x.Voce)).ToList(); var b = Chaves(frase); var usar = new List<Troca>();
        if (b.Count > 0) usar.AddRange(antigas.Select((x, i) => new { x, i, n = Nota(b, x.Voce + " " + x.Iris) }).Where(y => y.n >= (b.Count == 1 ? 1 : 2)).OrderByDescending(y => y.n).ThenByDescending(y => y.i).Take(3).OrderBy(y => y.i).Select(y => y.x));
        if (comecando) foreach (var x in antigas.Where(x => Data(x.Quando) > DateTime.Now.AddHours(-6)).Reverse().Take(4).Reverse()) if (!usar.Contains(x)) usar.Add(x);
        if (usar.Count > 0) sb.Append("Conversas antigas que podem ajudar (use só se tiverem a ver): " + string.Join(" | ", usar.Select(x => Dia(x.Quando) + ", a pessoa: “" + Curto(x.Voce, 160) + "”; você: “" + Curto(x.Iris, 160) + "”")) + ". ");
        return sb.ToString();
    }

    public static string Faz(Acao a)
    {
        switch (a.Tipo)
        {
            case "memoria-guarda": return Guarda(a.Alvo);
            case "memoria-lista": return Lista();
            case "memoria-esquece": return Esquece(a.Alvo);
            case "memoria-apaga": return EsqueceTudo();
            case "memoria-conversas": return Conversas(a.Alvo);
            case "memoria-procura": return Procura(a.Alvo);
            case "memoria-off": Cerebro.Dados.SemMemoria = true; Cerebro.Salva(); return "Combinado, não guardo mais nossas conversas. O que você pedir para eu lembrar continua guardado.";
            case "memoria-on": Cerebro.Dados.SemMemoria = false; Cerebro.Salva(); return "Combinado, volto a guardar nossas conversas, só aqui no seu computador.";
            default: return "";
        }
    }
}
