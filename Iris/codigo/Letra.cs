// Achar um pedaço da música (22/12/2026): "vai pra parte que fala …", "pula pro refrão", "pula a introdução", "vai pro solo".
// O tempo de cada verso vem do LRCLIB (site grátis e aberto). Só o nome da música, o artista, o álbum e a duração vão para lá; nada fica gravado.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

public static class Letra
{
    public class Verso { public double T; public string X, O; } static readonly Dictionary<string, string> soltas = new Dictionary<string, string>();
    // a letra sem os tempos (só para saber o idioma), da última busca feita por De()
    public static string Solta(string titulo, string artista, double dura) { Arruma(ref titulo, ref artista); string r; lock (trava) return soltas.TryGetValue(titulo + "|" + artista + "|" + (int)dura, out r) ? r : ""; }
    static readonly Dictionary<string, List<Verso>> guardada = new Dictionary<string, List<Verso>>(); static readonly object trava = new object();
    static object Baixa(string u)
    {
        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; var q = (HttpWebRequest)WebRequest.Create(u); q.Timeout = 9000; q.UserAgent = "Iris/1.0"; using (var r = q.GetResponse()) using (var s = new StreamReader(r.GetResponseStream(), Encoding.UTF8)) return new JavaScriptSerializer { MaxJsonLength = 20000000 }.DeserializeObject(s.ReadToEnd());
    }
    // "Coldplay - Yellow (Official Video)" no YouTube: tira o enfeite e separa o artista.
    public static void Arruma(ref string titulo, ref string artista)
    {
        titulo = Regex.Replace(titulo ?? "", @"\s*[\(\[][^\)\]]*[\)\]]", ""); titulo = Regex.Replace(titulo, @"\s*[|•].*$", ""); artista = Regex.Replace(artista ?? "", @"\s*-\s*(?:Topic|Tópico)$|VEVO$", ""); artista = Regex.Split(artista, @",\s|;|\s(?:feat|ft)\.?\s")[0].Trim();
        var p = Regex.Split(titulo, @"\s+[-–—]\s+"); if (p.Length == 2) { bool versao = Regex.IsMatch(p[1], @"\b(?:remaster\w*|live|ao vivo|ac[uú]stico|acoustic|edit|version|vers[aã]o|mix|remix)\b", RegexOptions.IgnoreCase); if (versao) titulo = p[0]; else if (artista == "" || Cerebro.Limpa(p[0]).Contains(Cerebro.Limpa(artista)) || Cerebro.Limpa(artista).Replace(" ", "").Contains(Cerebro.Limpa(p[0]).Replace(" ", ""))) { artista = p[0]; titulo = p[1]; } else if (Cerebro.Limpa(p[1]).Contains(Cerebro.Limpa(artista))) titulo = p[0]; else { artista = p[0]; titulo = p[1]; } } titulo = titulo.Trim();
    }
    // null = sem internet; vazia = não existe para essa versão.
    public static List<Verso> De(string titulo, string artista, double dura)
    {
        Arruma(ref titulo, ref artista); if (titulo == "") return new List<Verso>(); string k = titulo + "|" + artista + "|" + (int)dura; lock (trava) { List<Verso> v; if (guardada.TryGetValue(k, out v)) return v; }
        object[] l; try { l = Baixa("https://lrclib.net/api/search?track_name=" + Uri.EscapeDataString(titulo) + "&artist_name=" + Uri.EscapeDataString(artista)) as object[]; } catch (Exception) { return null; }
        var bons = (l ?? new object[0]).Cast<Dictionary<string, object>>().Where(x => x.ContainsKey("syncedLyrics") && !string.IsNullOrEmpty(x["syncedLyrics"] as string)).Select(x => new { x, d = Math.Abs(Convert.ToDouble(x["duration"] ?? 0) - dura) }).Where(y => y.d <= 4).OrderBy(y => y.d).ToList(); // outra duração é outra versão: o tempo não bate
        var r = bons.Count == 0 ? new List<Verso>() : Le((string)bons[0].x["syncedLyrics"]); string so = (l ?? new object[0]).Cast<Dictionary<string, object>>().Select(x => x.ContainsKey("plainLyrics") ? x["plainLyrics"] as string : null).FirstOrDefault(x => !string.IsNullOrEmpty(x)) ?? ""; lock (trava) { if (guardada.Count > 40) { guardada.Clear(); soltas.Clear(); } guardada[k] = r; soltas[k] = so; } return r;
    }
    public static List<Verso> Le(string lrc) { var r = new List<Verso>(); foreach (string ln in (lrc ?? "").Split('\n')) { var ts = Regex.Matches(ln, @"\[(\d+):(\d+(?:\.\d+)?)\]"); string x = Cerebro.Limpa(Regex.Replace(ln, @"\[[^\]]*\]|-", " ")).Replace(".", " ").Trim(), cru = Regex.Replace(ln, @"\[[^\]]*\]|<\d+:[\d.]+>|♪", " ").Trim(); foreach (Match m in ts) r.Add(new Verso { T = int.Parse(m.Groups[1].Value) * 60 + double.Parse(m.Groups[2].Value, System.Globalization.CultureInfo.InvariantCulture), X = x, O = cru }); } return r.OrderBy(v => v.T).ToList(); }

    static double Parecido(string a, string b) { if (a == b) return 1; int n = a.Length, m = b.Length; if (n == 0 || m == 0) return 0; var d = new int[n + 1, m + 1]; for (int i = 0; i <= n; i++) d[i, 0] = i; for (int j = 0; j <= m; j++) d[0, j] = j; for (int i = 1; i <= n; i++) for (int j = 1; j <= m; j++) d[i, j] = Math.Min(Math.Min(d[i - 1, j] + 1, d[i, j - 1] + 1), d[i - 1, j - 1] + (a[i - 1] == b[j - 1] ? 0 : 1)); return 1 - d[n, m] / (double)Math.Max(n, m); }
    // Onde ele fala isso: compara com cada verso e com dois versos seguidos, aceitando palavra mal ouvida.
    public static List<double> Onde(List<Verso> l, string dito)
    {
        var q = Cerebro.Limpa((dito ?? "").Replace("-", " ")).Split(' ').Where(w => w != "").ToArray(); var notas = new List<KeyValuePair<double, double>>(); if (q.Length == 0) return new List<double>();
        for (int i = 0; i < l.Count; i++) for (int k = 1; k <= 2 && i + k <= l.Count; k++)
            {
                var p = l.Skip(i).Take(k).SelectMany(v => v.X.Split(' ')).Where(w => w != "").ToArray(); if (p.Length == 0 || l[i].X == "") continue; double melhor = 0; int primeiro = l[i].X.Split(' ').Length;
                for (int s = 0; s < p.Length && s < primeiro; s++) { double t = 0; for (int w = 0; w < q.Length; w++) { double m = 0; for (int z = -1; z <= 1; z++) if (s + w + z >= 0 && s + w + z < p.Length) m = Math.Max(m, Parecido(q[w], p[s + w + z]) - Math.Abs(z) * .05); t += m < .5 ? 0 : m; } melhor = Math.Max(melhor, t / q.Length); }
                notas.Add(new KeyValuePair<double, double>(l[i].T, melhor - (k - 1) * .03));
            }
        if (notas.Count == 0) return new List<double>(); double top = notas.Max(x => x.Value); if (top < (q.Length == 1 ? .85 : .66)) return new List<double>(); return notas.Where(x => x.Value >= top - .06).Select(x => x.Key).Distinct().OrderBy(x => x).ToList();
    }
    // O refrão é o pedaço de versos seguidos que mais se repete. Devolve o começo e o fim de cada vez.
    public static List<Tuple<double, double>> Refroes(List<Verso> l, double fim)
    {
        var v = l.Where(x => x.X != "").ToList(); int n = v.Count, ini = -1, tam = 0; double recuo = 0; double nota = 0; Func<int, int, bool> igual = (a, b) => v[a].X == v[b].X || v[a].X.Length > 8 && Parecido(v[a].X, v[b].X) >= .82;
        for (int i = 0; i < n; i++) for (int j = i + 1; j < n; j++)
            {
                if (!igual(i, j) || i > 0 && igual(i - 1, j - 1)) continue; int t = 0; while (j + t < n && i + t < j && t < 10 && igual(i + t, j + t)) t++; int letras = Enumerable.Range(i, t).Sum(x => v[x].X.Length); if (letras < 18) continue;
                int vezes = 0; for (int k = 0; k + t <= n; ) { bool ok = true; for (int z = 0; z < t && ok; z++) ok = igual(i + z, k + z); if (ok) { vezes++; k += t; } else k++; } double dura = v[Math.Min(n - 1, i + t)].T - v[i].T; double s = Math.Min(vezes, 5) * Math.Sqrt(t) * (dura < 5 ? .4 : 1); if (s > nota + .01) { nota = s; ini = i; tam = t; }
            }
        // Um verso escrito diferente no meio não corta o refrão: se antes dele há pelo menos dois versos que também se repetem, ele começa lá.
        if (ini > 2) { int j = -1; for (int k = 0; k + tam <= n && j < 0; k++) if (k != ini && Math.Abs(k - ini) >= tam && Enumerable.Range(0, tam).All(z => igual(ini + z, k + z))) j = k; if (j > 2) { int a = Math.Min(ini, j), b = Math.Max(ini, j), volta = 0; for (int z = 2; z <= 7 && a - z >= 0 && b - z >= a + tam && igual(a - z, b - z) && v[a].T - v[a - z].T <= 18; z++) volta = z; if (volta >= 3 && !igual(a - 1, b - 1)) { recuo = v[a].T - v[a - volta].T; } } }
        var r = new List<Tuple<double, double>>(); if (ini < 0) return r; for (int k = 0; k + tam <= n; ) { bool ok = true; for (int z = 0; z < tam && ok; z++) ok = igual(ini + z, k + z); if (!ok) { k++; continue; } double ate = k + tam < n ? v[k + tam].T : Math.Min(fim > 0 ? fim : v[n - 1].T + 8, v[n - 1].T + 8); if (r.Count > 0 && v[k].T - r[r.Count - 1].Item2 < 1.5) r[r.Count - 1] = Tuple.Create(r[r.Count - 1].Item1, ate); else r.Add(Tuple.Create(v[k].T, ate)); k += tam; } return recuo > 0 && recuo < 25 ? r.Select(x => Tuple.Create(Math.Max(0, x.Item1 - recuo), x.Item2)).ToList() : r;
    }
    public static double Entrada(List<Verso> l) { var p = l.FirstOrDefault(x => x.X != ""); return p == null ? -1 : p.T; }
    // O maior trecho sem ninguém cantando, no meio da música.
    public static double Solo(List<Verso> l) { double onde = -1, maior = 11; for (int i = 0; i + 1 < l.Count; i++) { if (l[i].X == "") { double d = l[i + 1].T - l[i].T; if (d > maior && i > 0) { maior = d; onde = l[i].T; } } else { double fala = 2 + l[i].X.Length * .09, d = l[i + 1].T - l[i].T - fala; if (d > maior) { maior = d; onde = l[i].T + fala; } } } return onde; }
}
