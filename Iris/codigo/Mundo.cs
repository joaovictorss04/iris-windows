// "Compara a temperatura do mundo em 1975 e hoje" e depois "e projeta os próximos 10 anos" (28/12/2026).
// Os números são medidos, não inventados: ERA5 (Copernicus, dia a dia desde 1940) e, para conferir ou se ele cair, HadCRUT5 (Met Office, ano a ano desde 1850).
// A projeção é uma tendência simples, e a Íris testa antes de mostrar: volta a cada ano do passado, projeta só com o que se sabia ali e mede quanto errou.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;

public static class Mundo
{
    static readonly CultureInfo Pt = CultureInfo.GetCultureInfo("pt-BR"), In = CultureInfo.InvariantCulture;
    static string ultimo = ""; static DateTime quando; // o último relatório: “e projeta os próximos 10 anos” é sobre ele
    // ---------- entender ----------
    const string Lugar = @"temperaturas?(?: media)?(?: global)? (?:do|no|da|na|de todo o|do nosso) (?:mundo|planeta|terra|globo|mundo todo|mundo inteiro)|temperatura (?:media )?(?:global|mundial)|aquecimento global";
    static readonly Regex Tema = new Regex(@"\b(?:" + Lugar + @")\b"), Verbo = new Regex(@"\b(?:compar\w+|relatorio|grafico|projet\w+|projecao|preve\w*|estim\w+|mostra|monta|como (?:era|mudou|vai (?:ser|ficar)|ficou)|quanto (?:subiu|mudou|aumentou|vai (?:subir|aumentar)))\b"),
        Quanto = new Regex(@"^(?:(?:iris|e|me (?:diz|mostra|fala)|quero saber) )*(?:quanto (?:o |a )?(?:mundo|planeta|terra) (?:ja )?(?:esquentou|aqueceu)|(?:o |a )?(?:mundo|planeta|terra) (?:ja )?(?:esquentou|aqueceu) quanto)\b"), Frente = new Regex(@"\b(?:(?:n?os )?proximos (?<n>\d{1,2}|dez|vinte|trinta|cinco|quinze) anos|(?:daqui a|em|mais|pros?|para) (?<n>\d{1,2}|dez|vinte|trinta|cinco|quinze) anos|ate (?<ate>20[2-6]\d))\b"),
        Segue = new Regex(@"^(?:(?:e|agora|entao|iris|tambem|ai) )*(?:(?:me )?(?:projet[ae]|preve|estim[ae]|calcul[ae]|mostr[ae]|faz a projecao|coloca a projecao)\b.*|(?:como (?:vai ser|vai ficar|fica|sera)|e )?(?: ?n?os proximos|daqui a)\b.*)$");
    static int Num(string s) { int n; if (int.TryParse(s, out n)) return n; return s == "cinco" ? 5 : s == "dez" ? 10 : s == "quinze" ? 15 : s == "vinte" ? 20 : s == "trinta" ? 30 : 10; }
    static int Anos(string f) { var m = Frente.Match(f); return !m.Success ? 0 : Math.Max(1, Math.Min(30, m.Groups["ate"].Success ? int.Parse(m.Groups["ate"].Value) - DateTime.Now.Year : Num(m.Groups["n"].Value))); }
    // “1975|0|10”: de um ano, até outro (0 = hoje), projetando 10 anos (0 = sem projeção).
    public static Acao Entende(string frase)
    {
        string f = Cerebro.Limpa(frase ?? ""); int n = Anos(f); if (f.Split(' ').Length > 24) return null;
        if (!Tema.IsMatch(f) && !Quanto.IsMatch(f)) { if (n == 0 || !Segue.IsMatch(f) || Ultimo == "" || Regex.IsMatch(f, @"\b(?:vendas?|dinheiro|gastos?|clientes?|alunos?|preco|lucro|agenda|tarefas?)\b")) return null; var u = Ultimo.Split('|'); return new Acao { Tipo = "mundo", Alvo = u[0] + "|" + u[1] + "|" + n }; }
        if (!Quanto.IsMatch(f) && !Verbo.IsMatch(f)) return null; bool projeta = Regex.IsMatch(f, @"\b(?:projet\w+|projecao|preve\w*|estim\w+|vai (?:ser|ficar|subir|aumentar)|proximos)\b"); if (!projeta) n = 0; else if (n == 0) n = 10;
        var a = Regex.Matches(Regex.Replace(f, @"\bate 20[2-6]\d\b", projeta ? " " : "$0"), @"\b(1[89]\d\d|20\d\d)\b").Cast<Match>().Select(m => int.Parse(m.Value)).Where(x => x <= DateTime.Now.Year).Distinct().OrderBy(x => x).ToList(); int de = a.Count > 0 ? a[0] : 1975, ate = a.Count > 1 && a[a.Count - 1] < DateTime.Now.Year ? a[a.Count - 1] : 0; if (de == DateTime.Now.Year) de = 1975; return new Acao { Tipo = "mundo", Alvo = de + "|" + ate + "|" + n };
    }
    public static string Ultimo { get { return (DateTime.Now - quando).TotalMinutes < 20 ? ultimo : ""; } set { ultimo = value; quando = DateTime.Now; } }

    // ---------- os dados ----------
    public class Medidas { public SortedDictionary<int, double> Ano = new SortedDictionary<int, double>(); public Dictionary<int, double?[]> Mes = new Dictionary<int, double?[]>(); public double?[] MesNormal; public Dictionary<int, List<double>> Dia = new Dictionary<int, List<double>>(); public double Normal; public bool Diferenca; public DateTime Ate; public string Fonte = "", Url = ""; public int Fechado; } // Fechado: o último ano que já dá para contar inteiro
    const string Era = "https://sites.ecmwf.int/data/climatepulse/data/series/era5_daily_series_2t_global.csv", Had = "https://www.metoffice.gov.uk/hadobs/hadcrut5/data/HadCRUT.5.1.0.0/analysis/diagnostics/HadCRUT.5.1.0.0.analysis.summary_series.global.monthly.csv";
    public static Func<string, string> Busca = Baixa; // nas provas, arquivos guardados
    static string Baixa(string url)
    {
        string g = Path.Combine(Path.GetTempPath(), "iris-mundo-" + (url == Era ? "era5" : "had") + ".csv"); try { if (File.Exists(g) && (DateTime.Now - File.GetLastWriteTime(g)).TotalHours < 20 && new FileInfo(g).Length > 3000) return File.ReadAllText(g); } catch (IOException) { }
        var w = (HttpWebRequest)WebRequest.Create(url); w.UserAgent = "Mozilla/5.0"; w.Timeout = w.ReadWriteTimeout = 25000; w.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate; string s; using (var r = w.GetResponse()) using (var l = new StreamReader(r.GetResponseStream(), Encoding.UTF8)) s = l.ReadToEnd(); try { File.WriteAllText(g, s); } catch (IOException) { } return s;
    }
    public static Medidas LeEra(string csv)
    {
        var m = new Medidas { Fonte = "ERA5, do Copernicus (serviço europeu do clima)", Url = "https://pulse.climate.copernicus.eu/" }; var soma = new Dictionary<int, double[]>(); var conta = new Dictionary<int, int[]>(); var normal = new double[12]; var nn = new int[12]; var desvio = new Dictionary<int, List<double>>();
        foreach (string l in csv.Split('\n')) { var c = l.Split(','); DateTime d; double t, cl; if (c.Length < 4 || !DateTime.TryParseExact(c[0], "yyyy-MM-dd", In, DateTimeStyles.None, out d) || !double.TryParse(c[1], NumberStyles.Float, In, out t) || !double.TryParse(c[2], NumberStyles.Float, In, out cl)) continue; int a = d.Year, k = d.Month - 1; if (!soma.ContainsKey(a)) { soma[a] = new double[12]; conta[a] = new int[12]; m.Dia[a] = new List<double>(); desvio[a] = new List<double>(); } soma[a][k] += t; conta[a][k]++; m.Dia[a].Add(t); desvio[a].Add(t - cl); if (a >= 1991 && a <= 2020) { normal[k] += t; nn[k]++; } if (d > m.Ate) m.Ate = d; }
        if (m.Dia.Count < 60 || nn.Any(x => x == 0)) return null; m.MesNormal = normal.Select((x, i) => (double?)(x / nn[i])).ToArray(); m.Normal = normal.Sum() / nn.Sum();
        foreach (int a in soma.Keys) { int dias = m.Dia[a].Count; m.Mes[a] = soma[a].Select((x, i) => conta[a][i] >= 20 ? (double?)(x / conta[a][i]) : null).ToArray(); if (dias >= 365) m.Ano[a] = m.Dia[a].Average(); else if (dias >= 330) m.Ano[a] = m.Normal + desvio[a].Average(); } // faltando poucos dias, o ano já vale: a diferença para o normal quase não muda mais
        m.Fechado = m.Ano.Keys.Max(); return m;
    }
    public static Medidas LeHad(string csv)
    {
        var m = new Medidas { Fonte = "HadCRUT5, do Met Office (serviço de clima do Reino Unido)", Url = "https://www.metoffice.gov.uk/hadobs/hadcrut5/", Diferenca = true, MesNormal = Enumerable.Repeat((double?)0, 12).ToArray() };
        foreach (string l in csv.Split('\n')) { var c = l.Split(','); DateTime d; double v; if (c.Length < 2 || !DateTime.TryParseExact(c[0], "yyyy-MM", In, DateTimeStyles.None, out d) || !double.TryParse(c[1], NumberStyles.Float, In, out v)) continue; if (!m.Mes.ContainsKey(d.Year)) m.Mes[d.Year] = new double?[12]; m.Mes[d.Year][d.Month - 1] = v; if (d > m.Ate) m.Ate = d; } if (m.Mes.Count < 100) return null;
        for (int k = 0; k < 12; k++) { double n = Enumerable.Range(1991, 30).Average(a => m.Mes[a][k].Value); foreach (var x in m.Mes.Values) x[k] -= n; } // tudo contado a partir da média de 1991 a 2020, como no outro
        foreach (var x in m.Mes) if (x.Value.All(v => v != null)) m.Ano[x.Key] = x.Value.Average().Value; m.Fechado = m.Ano.Keys.Max(); return m; // este serviço atrasa meses: ano incompleto não entra
    }

    // ---------- a projeção e o teste ----------
    public const int Janela = 30; // a tendência olha os últimos 30 anos, o tamanho que a meteorologia usa para falar de clima
    static double[] Reta(SortedDictionary<int, double> s, int fim) { double mx = 0, my = 0, a = 0, b = 0; for (int x = fim - Janela + 1; x <= fim; x++) { mx += x; my += s[x]; } mx /= Janela; my /= Janela; for (int x = fim - Janela + 1; x <= fim; x++) { a += (x - mx) * (s[x] - my); b += (x - mx) * (x - mx); } return new[] { my - a / b * mx, a / b }; }
    public class Teste { public double Erro, Parado, Vies; public double[] Folga; public int Vezes, De; }
    // Volta a cada ano do passado, finge que não sabe o que veio depois, projeta e compara com o que aconteceu de verdade.
    public static Teste Testa(SortedDictionary<int, double> s, int fim, int n)
    {
        int ini = Math.Max(1985, s.Keys.Min() + Janela - 1); var e = new List<double>(); var parado = new List<double>(); var q = new double[n + 1]; var c = new int[n + 1]; int vezes = 0; for (int o = ini; o < fim; o++) { var r = Reta(s, o); double dez = Enumerable.Range(o - 9, 10).Average(x => s[x]); vezes++; for (int k = 1; k <= n && o + k <= fim; k++) { double d = s[o + k] - (r[0] + r[1] * (o + k)); e.Add(d); parado.Add(Math.Abs(s[o + k] - dez)); q[k] += d * d; c[k]++; } }
        var t = new Teste { Erro = e.Average(x => Math.Abs(x)), Parado = parado.Average(), Vies = e.Average(), Vezes = vezes, De = ini, Folga = new double[n + 1] }; double antes = 0; for (int k = 1; k <= n; k++) { double f = c[k] >= 8 ? 1.645 * Math.Sqrt(q[k] / c[k]) : antes * 1.05; t.Folga[k] = antes = Math.Max(antes, f); } return t; // a folga vem dos erros que ela cometeu: em cada 10 vezes, umas 9 caem dentro
    }

    static string Mais(double d) { return Math.Abs(d).ToString("0.00", Pt) + " °C " + (d >= 0 ? "mais quente" : "mais frio"); }
    static string G(double v) { return v.ToString("0.00", Pt) + " °C"; }
    static string Fala(double v, bool dif) { return !dif ? G(v) : Math.Abs(v).ToString("0.00", Pt) + " °C " + (v >= 0 ? "acima" : "abaixo") + " da média de 1991 a 2020"; }
    public static string Faz(string alvo, Trabalho t)
    {
        var p = alvo.Split('|').Select(int.Parse).ToArray(); int de = p[0], ate = p[1], n = p[2]; Ultimo = alvo; if (n > 0) t.Plano("Buscar os dados", "Comparar os anos", "Projetar os próximos " + n + " anos", "Testar contra o passado|por minha conta", "Montar o relatório"); else t.Plano("Buscar os dados", "Comparar os anos", "Conferir com outra medição|por minha conta", "Montar o relatório");
        t.Vai(0, "Buscando as medições do mundo…"); Medidas era = null, had = null; try { era = LeEra(Busca(Era)); } catch (WebException) { } catch (IOException) { } t.Olha(); try { had = LeHad(Busca(Had)); } catch (WebException) { } catch (IOException) { } t.Olha(); var m = era ?? had; if (m == null) { t.Falhou(0); return "Não consegui buscar as medições agora: estou sem internet, ou os serviços de clima não responderam."; }
        if (de < m.Ano.Keys.Min()) { if (had != null && had.Ano.ContainsKey(de)) m = had; else { t.Falhou(0); return "Não consegui: as medições começam em " + m.Ano.Keys.Min() + ". Escolha um ano dali para cá."; } } if (ate == 0 || ate > m.Fechado && m.Dia.Count == 0) ate = m.Dia.Count > 0 ? m.Ate.Year : m.Fechado; if (de >= ate) de = Math.Max(m.Ano.Keys.Min(), ate - 50);

        t.Vai(1, "Comparando " + de + " e " + ate + "…"); double x, y; string quandoAte = ""; if (m.Dia.ContainsKey(ate) && m.Dia[ate].Count < 365) { int dias = m.Dia[ate].Count; y = m.Dia[ate].Average(); x = m.Dia[de].Take(dias).Average(); quandoAte = ", até " + m.Ate.ToString("d 'de' MMMM", Pt); } else { x = m.Ano[de]; y = m.Ano[ate]; } double dif = y - x; // ano que ainda não acabou só se compara com os mesmos dias do outro
        string confere = ""; bool? bate = null; var outra = m == era ? had : null; if (outra != null && outra.Mes.ContainsKey(de) && outra.Mes.ContainsKey(ate))
        {
            var ms = Enumerable.Range(0, 12).Where(k => outra.Mes[ate][k] != null && outra.Mes[de][k] != null && m.Mes[ate][k] != null && m.Mes[de][k] != null).ToList(); if (ms.Count > 0) { double d1 = ms.Average(k => (m.Mes[ate][k] - m.Mes[de][k]).Value), d2 = ms.Average(k => (outra.Mes[ate][k] - outra.Mes[de][k]).Value), longe = Math.Abs(d1 - d2); bate = longe < .25; confere = (ms.Count == 12 ? "Outra medição, a do Met Office, deu " + Mais(d2) : "O Met Office, que mede à parte, só tem " + ate + " até " + Pt.DateTimeFormat.GetMonthName(ms.Last() + 1) + ". Nesses meses ele deu " + Mais(d2) + ", e esta medição, " + Mais(d1)) + (longe < .1 ? ". Bateu." : bate.Value ? ". Ficou perto: " + G(longe) + " de diferença entre as duas." : ". As duas não bateram, então trate o número com cuidado."); } // só os mesmos meses: metade de um ano não se compara com o ano inteiro
        }
        var q = new StringBuilder(); string f = m.Diferenca ? "+C" : "C"; if (m.Diferenca) { q.Append(Relatorio.Numero("Em " + de, Relatorio.Valor(x, "+C"), "em relação à média de 1991 a 2020")); q.Append(Relatorio.Numero("Em " + ate + quandoAte, Relatorio.Valor(y, "+C"), "em relação à média de 1991 a 2020")); } else { q.Append(Relatorio.Numero("Média do mundo em " + de, G(x), quandoAte == "" ? "" : "nos mesmos dias do ano")); q.Append(Relatorio.Numero("Média do mundo em " + ate, G(y), quandoAte == "" ? "" : quandoAte.Substring(2))); }
        q.Append(Relatorio.Numero("Diferença", Relatorio.Valor(dif, "+C"), confere == "" ? "" : "<span class='" + (bate.Value ? "certo'>✓ " : "aviso'>! ") + Relatorio.E(confere) + "</span>"));
        if (m.Mes.ContainsKey(de) && m.Mes.ContainsKey(ate)) { var nm = Pt.DateTimeFormat; q.Append(Relatorio.Linhas("", "Mês a mês", m.Diferenca ? "Quanto cada mês ficou acima ou abaixo da média de 1991 a 2020." : "Média do mundo inteiro. Os meses do meio do ano são mais quentes porque há mais terra no hemisfério norte.", Enumerable.Range(1, 12).Select(i => nm.GetAbbreviatedMonthName(i).TrimEnd('.')).ToList(), new List<Relatorio.Serie> { new Relatorio.Serie { Nome = ate.ToString(), Y = m.Mes[ate], Cor = 2 }, new Relatorio.Serie { Nome = de.ToString(), Y = m.Mes[de], Cor = 1 }, new Relatorio.Serie { Nome = "média de 1991 a 2020", Y = m.MesNormal, Referencia = true } }, f, nomes: Enumerable.Range(1, 12).Select(i => nm.GetMonthName(i)).ToList())); }

        string fala = "", teste = ""; double[] reta = null; Teste tt = null; if (n > 0)
        {
            t.Vai(2, "Projetando os próximos " + n + " anos…"); if (m.Fechado - m.Ano.Keys.Min() < Janela + 20) { t.Falhou(2); return "Não consegui projetar: faltam anos medidos."; } reta = Reta(m.Ano, m.Fechado); t.Olha(); t.Vai(3, "Testando contra o passado…"); tt = Testa(m.Ano, m.Fechado, n); double fim = reta[0] + reta[1] * (m.Fechado + n), folga = tt.Folga[n]; bool presta = tt.Erro < tt.Parado;
            teste = "Voltei " + tt.Vezes + " vezes no tempo, de " + tt.De + " para cá, e projetei só com o que se sabia em cada ano. Errei em média " + G(tt.Erro) + "; repetir a média dos últimos dez anos erraria " + G(tt.Parado) + ". " + (presta ? "" : "Então esta projeção não é melhor que repetir o passado: não se apoie nela. ") + (Math.Abs(tt.Vies) > .02 ? "Ela costumou errar para " + (tt.Vies > 0 ? "menos: o mundo esquentou mais do que a linha dizia." : "mais: o mundo esquentou menos do que a linha dizia.") : "");
            var anos = Enumerable.Range(Math.Min(de, m.Fechado - 30), m.Fechado + n - Math.Min(de, m.Fechado - 30) + 1).ToList(); int corte = anos.IndexOf(m.Fechado); double?[] med = anos.Select(a => m.Ano.ContainsKey(a) && a <= m.Fechado ? (double?)m.Ano[a] : null).ToArray(), pro = anos.Select(a => a > m.Fechado ? (double?)(reta[0] + reta[1] * a) : null).ToArray(), lo = anos.Select((a, i) => a > m.Fechado ? pro[i] - tt.Folga[a - m.Fechado] : null).ToArray(), hi = anos.Select((a, i) => a > m.Fechado ? pro[i] + tt.Folga[a - m.Fechado] : null).ToArray(); pro[corte] = null;
            q.Append(Relatorio.Linhas("", "De " + anos[0] + " a " + (m.Fechado + n), "Média de cada ano" + (m.Diferenca ? ", em relação à média de 1991 a 2020" : "") + ". A faixa mostra onde o valor deve cair em umas 9 de cada 10 vezes.", anos.Select(a => a.ToString()).ToList(), new List<Relatorio.Serie> { new Relatorio.Serie { Nome = "medido", Y = med, Cor = 1 }, new Relatorio.Serie { Nome = "projeção", Y = pro, Baixo = lo, Alto = hi, Cor = 2, Pontilhada = true } }, f, corte: corte, corteNome: "projeção", passo: 10)); q.Append(Relatorio.Quadro("", "<h2><span class='" + (presta ? "certo'>✓ Testei" : "aviso'>! Testei") + " contra o passado</span></h2><p>" + Relatorio.E(teste) + "</p><p>Ela supõe que o ritmo dos últimos " + Janela + " anos continua: " + Relatorio.Valor(reta[1] * 10, "+C") + " a cada dez anos." + (Math.Abs(m.Ano[m.Fechado] - reta[0] - reta[1] * m.Fechado) > .08 ? " " + m.Fechado + " ficou " + G(Math.Abs(m.Ano[m.Fechado] - reta[0] - reta[1] * m.Fechado)) + (m.Ano[m.Fechado] > reta[0] + reta[1] * m.Fechado ? " acima" : " abaixo") + " dessa linha; a projeção segue a linha, não o último ano." : "") + " Não leva em conta vulcões, El Niño nem mudanças na poluição.</p>"));
            fala = " Se o ritmo continuar, em " + (m.Fechado + n) + " a média deve ficar em " + (m.Diferenca ? "uns " + Fala(fim, true) : "uns " + fim.ToString("0.0", Pt) + " °C") + ", entre " + Relatorio.Valor(fim - folga, f) + " e " + Relatorio.Valor(fim + folga, f) + ". " + (presta ? "Testei contra o passado: errei em média " + G(tt.Erro) + "." : "Testei contra o passado e ela não foi bem: não se apoie nela.");
        }
        else t.Vai(2, "Conferindo com outra medição…");
        t.Olha(); t.Vai(n > 0 ? 4 : 3, "Montando o relatório…"); string rod = "Dados: <a href='" + m.Url + "'>" + Relatorio.E(m.Fonte) + "</a>, baixados em " + DateTime.Now.ToString("d 'de' MMMM 'de' yyyy", Pt) + (outra != null ? ". Conferido com <a href='" + had.Url + "'>" + Relatorio.E(had.Fonte) + "</a>" : "") + ". Os números dos últimos dias ainda podem mudar um pouco. Montado pela Íris."; string titulo = n > 0 ? "A temperatura do mundo: " + de + ", " + ate + " e os próximos " + n + " anos" : "A temperatura do mundo: " + de + " e " + ate;
        string arq = Path.Combine(Criar.Pasta(), "Temperatura do mundo " + de + " e " + ate + (n > 0 ? " mais " + n + " anos" : "") + ".html"); Relatorio.Salva(arq, Relatorio.Pagina(titulo, "Em " + ate + quandoAte + ", o mundo está " + Mais(dif) + " do que em " + de + (quandoAte == "" ? "" : ", nos mesmos dias") + ".", q.ToString(), rod)); t.Arquivo = arq; Criar.AbreEm(arq);
        return "Em " + de + " a média do mundo foi " + Fala(x, m.Diferenca) + "; em " + ate + quandoAte + ", " + Fala(y, m.Diferenca) + ". Ficou " + Mais(dif) + ". " + (n > 0 ? fala.Trim() + (bate == false ? " " + confere : "") + " " : confere == "" ? "" : confere + " ") + "Pronto" + (n > 0 || bate == true ? ", e conferido" : "") + ". " + Criar.OndeFica(arq);
    }
}
