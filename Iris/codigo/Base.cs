// Arrumar uma base de dados (28/12/2026): lê um CSV ou uma planilha do Excel, arruma o que dá para arrumar com certeza e mostra o que mudou.
//  - data em qualquer jeito vira data ("08-01-25", "2025-01-23", "11 de janeiro de 2025"); data que não existe (31/02) fica em branco: ela não inventa outra
//  - nome igual escrito de vários jeitos vira um só ("sao paulo", "São  Paulo", "SÃO PAULO")
//  - número e dinheiro viram número ("359.00", "49,80", "R$ 1.259,80")
//  - valor que falta só é calculado quando a própria base diz quanto é (quantidade × preço, ou o preço que aquele produto sempre tem)
// O arquivo dele nunca é mexido: a base arrumada é outro arquivo, com uma aba que lista cada correção.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml;

public static class Base
{
    // ---------- a tabela ----------
    public class Tabela { public string Arquivo = "", Nome = "", Aba = ""; public List<string> Colunas = new List<string>(); public List<object[]> Linhas = new List<object[]>(); public List<int> Origem = new List<int>(); public string Aviso = ""; public int Coladas; }
    public class Correcao { public int Linha; public string Coluna, Antes, Depois, Porque; }
    public class Limpa
    {
        public Tabela T; public List<string> Tipos = new List<string>(); public List<object[]> Linhas = new List<object[]>(); public List<int> Origem = new List<int>();
        public List<Correcao> Correcoes = new List<Correcao>(); public List<string> Avisos = new List<string>(); public int Calculados, DatasRuins, Iguais, SemValor;
        public int Coluna(string nome) { return T.Colunas.FindIndex(x => string.Equals(x, nome, StringComparison.OrdinalIgnoreCase)); }
    }
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture, Pt = CultureInfo.GetCultureInfo("pt-BR");
    const RegexOptions I = RegexOptions.IgnoreCase;
    static string Sem(string s) { var b = new StringBuilder(); foreach (char c in (s ?? "").Normalize(NormalizationForm.FormD)) if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) b.Append(char.ToLowerInvariant(c)); return b.ToString(); }
    static string Junto(string s) { return Regex.Replace((s ?? "").Replace('\u00A0', ' '), @"\s+", " ").Trim(); }

    // ---------- ler ----------
    public static Tabela Le(string arquivo)
    {
        string ext = Path.GetExtension(arquivo).ToLowerInvariant(); byte[] b; using (var f = new FileStream(arquivo, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete)) { b = new byte[f.Length]; int n = 0, k; while (n < b.Length && (k = f.Read(b, n, b.Length - n)) > 0) n += k; } // lê mesmo com ela aberta no Excel
        Tabela t = b.Length > 3 && b[0] == 'P' && b[1] == 'K' ? DoExcel(b) : ext == ".xls" ? null : DoTexto(b); if (t == null) return null;
        t.Arquivo = arquivo; t.Nome = Path.GetFileNameWithoutExtension(arquivo); return t;
    }
    static string Letras(byte[] b)
    {
        if (b.Length >= 3 && b[0] == 0xEF && b[1] == 0xBB && b[2] == 0xBF) return Encoding.UTF8.GetString(b, 3, b.Length - 3);
        if (b.Length >= 2 && b[0] == 0xFF && b[1] == 0xFE) return Encoding.Unicode.GetString(b, 2, b.Length - 2); if (b.Length >= 2 && b[0] == 0xFE && b[1] == 0xFF) return Encoding.BigEndianUnicode.GetString(b, 2, b.Length - 2);
        try { return new UTF8Encoding(false, true).GetString(b); } catch (ArgumentException) { return Encoding.GetEncoding(1252).GetString(b); } // o Excel brasileiro salva CSV no jeito antigo
    }
    static List<string[]> Corta(string s, char sep, int max)
    {
        var r = new List<string[]>(); var l = new List<string>(); var c = new StringBuilder(); bool asp = false; int i = 0;
        for (; i < s.Length && r.Count < max; i++)
        {
            char x = s[i];
            if (asp) { if (x == '"') { if (i + 1 < s.Length && s[i + 1] == '"') { c.Append('"'); i++; } else asp = false; } else c.Append(x); continue; }
            if (x == '"' && c.ToString().Trim() == "") { c.Clear(); asp = true; continue; } if (x == sep) { l.Add(c.ToString()); c.Clear(); continue; }
            if (x == '\r') continue; if (x == '\n') { l.Add(c.ToString()); c.Clear(); r.Add(l.ToArray()); l.Clear(); continue; } c.Append(x);
        }
        if (r.Count < max && (c.Length > 0 || l.Count > 0)) { l.Add(c.ToString()); r.Add(l.ToArray()); } return r;
    }
    static Tabela DoTexto(byte[] b)
    {
        string s = Letras(b); char sep = ';'; var dito = Regex.Match(s, @"^\s*sep=(.)\r?\n"); if (dito.Success) { sep = dito.Groups[1].Value[0]; s = s.Substring(dito.Length); }
        else { double melhor = 0; foreach (char x in new[] { ';', '\t', ',', '|' }) { var am = Corta(s, x, 40).Where(l => l.Any(v => v.Trim() != "")).ToList(); if (am.Count == 0) continue; var g = am.GroupBy(l => l.Length).OrderByDescending(q => q.Count()).ThenByDescending(q => q.Key).First(); double nota = g.Key < 2 ? 0 : (double)g.Count() / am.Count * Math.Min(g.Key, 30) + (x == ',' ? 0 : .5); if (nota > melhor) { melhor = nota; sep = x; } } }
        var todas = Corta(s, sep, int.MaxValue); return Monta(todas.Select(l => l.Cast<object>().ToArray()).ToList(), sep == ',');
    }
    // Acha o cabeçalho (pode ter um título em cima) e deixa todas as linhas do mesmo tamanho.
    static Tabela Monta(List<object[]> cru, bool virgula)
    {
        Func<object, string> S = v => v == null ? "" : Junto(v is double ? ((double)v).ToString("R", Inv) : v is DateTime ? ((DateTime)v).ToString("dd/MM/yyyy") : (string)v); int cab = -1; int largura = cru.Take(200).Select(l => l.Count(v => S(v) != "")).DefaultIfEmpty(0).Max(); if (largura == 0) return null;
        for (int i = 0; i < Math.Min(cru.Count, 30); i++) { var c = cru[i].Select(S).Where(v => v != "").ToList(); if (c.Count < Math.Max(1, (int)Math.Ceiling(largura * .6))) continue; if (c.Count(v => Regex.IsMatch(v, @"\p{L}") && !Regex.IsMatch(v, @"^R\$|\d{2}[/-]\d{2}")) >= c.Count * .7) { cab = i; break; } if (cab < 0 && i > 5) break; }
        var t = new Tabela(); int primeira = cab + 1; int n = cab >= 0 ? cru[cab].Length : largura; if (cab >= 0) while (n > 1 && S(cru[cab][n - 1]) == "" && cru.Skip(primeira).Take(500).All(l => l.Length < n || S(l[n - 1]) == "")) n--;
        var usados = new HashSet<string>(StringComparer.OrdinalIgnoreCase); for (int k = 0; k < n; k++) { string nome = cab >= 0 && k < cru[cab].Length ? S(cru[cab][k]) : ""; if (nome == "") nome = "Coluna " + (k + 1); string q = nome; for (int v = 2; !usados.Add(q); v++) q = nome + " " + v; t.Colunas.Add(q); }
        for (int i = primeira; i < cru.Count; i++)
        {
            var l = cru[i]; if (l.All(v => S(v) == "")) continue;
            if (virgula && l.Length > n) { var j = l.Select(v => (string)v).ToList(); for (int k = 0; k + 1 < j.Count && j.Count > n; k++) if (Regex.IsMatch(j[k].Trim(), @"^-?(?:R\$ ?)?\d{1,3}(?:\.?\d{3})*$") && Regex.IsMatch(j[k + 1].Trim(), @"^\d{2}$")) { j[k] = j[k].Trim() + "," + j[k + 1].Trim(); j.RemoveAt(k + 1); t.Coladas++; } l = j.Cast<object>().ToArray(); } // 49,80 sem aspas num arquivo separado por vírgula
            var linha = new object[n]; for (int k = 0; k < n && k < l.Length; k++) linha[k] = l[k]; t.Linhas.Add(linha); t.Origem.Add(i + 1);
        }
        return t;
    }
    // Excel por dentro: é um zip com XML. Pega a aba com mais linhas.
    static IEnumerable<XmlElement> Nos(XmlNode n, string nome) { return n.SelectNodes(".//*[local-name()='" + nome + "']").OfType<XmlElement>(); }
    static Tabela DoExcel(byte[] b)
    {
        using (var pk = Package.Open(new MemoryStream(b), FileMode.Open, FileAccess.Read))
        {
            Func<string, XmlDocument> X = p => { var u = new Uri(p, UriKind.Relative); if (!pk.PartExists(u)) return null; var d = new XmlDocument { XmlResolver = null }; using (var s = pk.GetPart(u).GetStream()) d.Load(s); return d; };
            var livro = X("/xl/workbook.xml"); if (livro == null) return null; bool mac = Nos(livro, "workbookPr").Any(e => Regex.IsMatch(e.GetAttribute("date1904"), "^(1|true)$")); var rels = new Dictionary<string, string>(); foreach (var r in pk.GetPart(new Uri("/xl/workbook.xml", UriKind.Relative)).GetRelationships()) rels[r.Id] = PackUriHelper.ResolvePartUri(new Uri("/xl/workbook.xml", UriKind.Relative), r.TargetUri).ToString();
            var textos = new List<string>(); var ss = X("/xl/sharedStrings.xml"); if (ss != null) foreach (XmlElement si in ss.DocumentElement.ChildNodes.OfType<XmlElement>()) textos.Add(string.Concat(Nos(si, "t").Where(e => e.ParentNode.LocalName != "rPh").Select(e => e.InnerText)));
            var datas = new HashSet<int>(); var es = X("/xl/styles.xml"); if (es != null) { var fm = new Dictionary<int, string>(); foreach (XmlElement e in Nos(es, "numFmt")) { int id; if (int.TryParse(e.GetAttribute("numFmtId"), out id)) fm[id] = e.GetAttribute("formatCode"); } var xs = Nos(es, "cellXfs").FirstOrDefault(); int k = 0; if (xs != null) foreach (XmlElement e in xs.ChildNodes.OfType<XmlElement>()) { int id; int.TryParse(e.GetAttribute("numFmtId"), out id); string fc; if (id >= 14 && id <= 17 || id == 22 || fm.TryGetValue(id, out fc) && Regex.IsMatch(Regex.Replace(fc, "\"[^\"]*\"|\\[[^\\]]*\\]|\\\\.", ""), "[dy]", I)) datas.Add(k); k++; } }
            List<object[]> melhor = null; string aba = "";
            foreach (XmlElement sh in Nos(livro, "sheet"))
            {
                string alvo; if (!rels.TryGetValue(sh.GetAttribute("id", Rel), out alvo) || sh.GetAttribute("state") != "" && sh.GetAttribute("state") != "visible") continue; var u = new Uri(alvo, UriKind.Relative); if (!pk.PartExists(u)) continue; var linhas = new List<object[]>();
                using (var s = pk.GetPart(u).GetStream()) using (var r = XmlReader.Create(s, new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null }))
                {
                    var l = new List<object>(); int nl = 0; string tipo = "", v = null, tx = null; int col = -1, est = 0;
                    while (r.Read())
                    {
                        if (r.NodeType == XmlNodeType.Element)
                        {
                            if (r.LocalName == "row") { l = new List<object>(); int q; if (int.TryParse(r.GetAttribute("r"), out q)) { while (linhas.Count < q - 1 && linhas.Count < 2000000) linhas.Add(new object[0]); } nl++; if (r.IsEmptyElement) linhas.Add(new object[0]); }
                            else if (r.LocalName == "c") { string rf = Regex.Match(r.GetAttribute("r") ?? "", "^[A-Z]+").Value; if (rf == "") col++; else { int c = 0; foreach (char x in rf) c = c * 26 + x - 'A' + 1; col = c - 1; } if (l.Count == 0 && rf == "") col = 0; tipo = r.GetAttribute("t") ?? ""; est = 0; int.TryParse(r.GetAttribute("s") ?? "0", out est); v = null; tx = null; }
                            else if (r.LocalName == "v" && !r.IsEmptyElement) { r.Read(); if (r.NodeType == XmlNodeType.Text || r.NodeType == XmlNodeType.SignificantWhitespace) v = r.Value; } else if (r.LocalName == "t" && !r.IsEmptyElement) { r.Read(); if (r.NodeType == XmlNodeType.Text || r.NodeType == XmlNodeType.SignificantWhitespace || r.NodeType == XmlNodeType.Whitespace) tx = (tx ?? "") + r.Value; }
                        }
                        else if (r.NodeType == XmlNodeType.EndElement && r.LocalName == "c")
                        {
                            object o = null; double d; int i; if (tipo == "s") { if (int.TryParse(v, out i) && i < textos.Count) o = textos[i]; } else if (tipo == "inlineStr" || tipo == "str") o = tx ?? v; else if (tipo == "b") o = v == "1" ? "Sim" : "Não"; else if (tipo == "e") o = v; else if (tipo == "d") o = v; else if (v != null && double.TryParse(v, NumberStyles.Float, Inv, out d)) { if (datas.Contains(est) && d > 0 && d < 2958465) o = DateTime.FromOADate(d + (mac ? 1462 : 0)); else o = d; }
                            if (o != null && col >= 0 && col < 400) { while (l.Count <= col) l.Add(null); l[col] = o; }
                        }
                        else if (r.NodeType == XmlNodeType.EndElement && r.LocalName == "row") linhas.Add(l.ToArray());
                    }
                }
                if (sh.GetAttribute("name") == "Dados" && linhas.Count > 1) { melhor = linhas; aba = "Dados"; break; } if (melhor == null || linhas.Count(x => x.Any(y => y != null)) > melhor.Count(x => x.Any(y => y != null))) { melhor = linhas; aba = sh.GetAttribute("name"); }
            }
            if (melhor == null) return null; var t = Monta(melhor, false); if (t != null) t.Aba = aba; return t;
        }
    }

    // ---------- entender um valor ----------
    static readonly Regex Nada = new Regex(@"^(?:|-+|–|—|\.|\?+|n[./ ]?[dai][.]?|n[aã]o (?:informado|consta|tem|sei|h[aá])|null|none|nan|sem (?:valor|informa[cç][aã]o|dado|data)|s/[di]|em branco|vazio|x{2,}|#n/[da]|#valor!|#value!|#ref!|#div/0!|#nome\?|#name\?)$", I);
    static bool Falta(object v) { return v == null || v is string && Nada.IsMatch(Junto((string)v)); }
    static readonly string[] Meses = { "jan", "fev", "mar", "abr", "mai", "jun", "jul", "ago", "set", "out", "nov", "dez" };
    static readonly Regex DataNum = new Regex(@"^(\d{1,2}) ?[/\-. ] ?(\d{1,2}) ?[/\-. ] ?(\d{4}|\d{2})(?:[ T,]+(\d{1,2}):(\d{2})(?::\d{2}(?:[.,]\d+)?)?)?$"), DataIso = new Regex(@"^(\d{4})[/\-.](\d{1,2})[/\-.](\d{1,2})(?:[ T]+(\d{1,2}):(\d{2})(?::\d{2}(?:[.,]\d+)?)?(?:Z|[+-]\d{2}:?\d{2})?)?$"), DataTexto = new Regex(@"^(?:(?:segunda|terca|quarta|quinta|sexta|sabado|domingo)(?:-feira)?,? )?(\d{1,2})[ºo°]? ?(?:de |/|-|\.| )? ?([a-z]{3,9})\.?,? ?(?:de |do |/|-|\.)? ?(\d{4}|\d{2})$"), DataIngles = new Regex(@"^([a-z]{3,9})\.? (\d{1,2})(?:st|nd|rd|th)?,? (\d{4})$");
    // 1 = é data; -1 = tem cara de data, mas esse dia não existe; 0 = não é data.
    public static int LeData(object v, bool americana, out DateTime d, out bool trocada)
    {
        d = DateTime.MinValue; trocada = false; if (v is DateTime) { d = (DateTime)v; return 1; } if (!(v is string)) return 0; string s = Junto((string)v); int dia, mes, ano, h = 0, mi = 0;
        var m = DataIso.Match(s); if (m.Success) { ano = int.Parse(m.Groups[1].Value); mes = int.Parse(m.Groups[2].Value); dia = int.Parse(m.Groups[3].Value); if (m.Groups[4].Success) { h = int.Parse(m.Groups[4].Value); mi = int.Parse(m.Groups[5].Value); } return Faz(ano, mes, dia, h, mi, out d); }
        m = DataNum.Match(s); if (m.Success)
        {
            int a = int.Parse(m.Groups[1].Value), b = int.Parse(m.Groups[2].Value); ano = Ano(m.Groups[3].Value); if (m.Groups[4].Success) { h = int.Parse(m.Groups[4].Value); mi = int.Parse(m.Groups[5].Value); } if (Faz(ano, americana ? a : b, americana ? b : a, h, mi, out d) == 1) return 1;
            if ((americana ? a : b) > 12 && Faz(ano, americana ? b : a, americana ? a : b, h, mi, out d) == 1) { trocada = true; return 1; } return -1; // 01/25/2025: só pode ser 25 de janeiro
        }
        string t = Sem(s); m = DataTexto.Match(t); string nome = m.Success ? m.Groups[2].Value : ""; if (m.Success) { dia = int.Parse(m.Groups[1].Value); ano = Ano(m.Groups[3].Value); } else { m = DataIngles.Match(t); if (!m.Success) return 0; nome = m.Groups[1].Value; dia = int.Parse(m.Groups[2].Value); ano = int.Parse(m.Groups[3].Value); }
        mes = Mes(nome); return mes == 0 ? 0 : Faz(ano, mes, dia, 0, 0, out d);
    }
    static int Mes(string n) { string k = n.Length < 3 ? "" : n.Substring(0, 3); int i = Array.IndexOf(Meses, k); if (i < 0) i = Array.IndexOf(new[] { "", "feb", "", "apr", "may", "", "", "aug", "sep", "oct", "", "dec" }, k); if (i < 0) return 0; return Regex.IsMatch(n, "^(?:jan(?:eiro|uary)?|fev(?:ereiro)?|feb(?:ruary)?|mar(?:co|ch)?|abr(?:il)?|apr(?:il)?|mai(?:o)?|may|jun(?:ho|e)?|jul(?:ho|y)?|ago(?:sto)?|aug(?:ust)?|set(?:embro)?|sep(?:t|tember)?|out(?:ubro)?|oct(?:ober)?|nov(?:embro|ember)?|dez(?:embro)?|dec(?:ember)?)$") ? i + 1 : 0; }
    static int Ano(string s) { int a = int.Parse(s); return s.Length == 4 ? a : a <= (DateTime.Today.Year + 10) % 100 ? 2000 + a : 1900 + a; }
    static int Faz(int a, int m, int d, int h, int mi, out DateTime r) { r = DateTime.MinValue; if (a < 1800 || a > 2200 || m < 1 || m > 12 || d < 1 || d > DateTime.DaysInMonth(a, m) || h > 23 || mi > 59) return -1; r = new DateTime(a, m, d, h, mi, 0); return 1; }
    // 1 = número certo; 2 = pode ser mil ou decimal ("1.234"); 0 = não é número.
    static int LeNumero(object v, out double n, out bool pct)
    {
        n = 0; pct = false; if (v is double) { n = (double)v; return 1; } if (!(v is string)) return 0; string s = Junto((string)v); if (s == "") return 0; bool neg = false; if (Regex.IsMatch(s, @"^\(.*\)$")) { neg = true; s = s.Substring(1, s.Length - 2); } s = Regex.Replace(s, @"R\$|US\$|\$|€|\bBRL\b|\breais\b|\s", "", I); if (s.EndsWith("%")) { pct = true; s = s.TrimEnd('%'); } if (s.EndsWith("-") || s.StartsWith("-")) { neg = !neg; s = s.Trim('-'); } s = s.TrimStart('+'); int r = 1;
        if (Regex.IsMatch(s, @"^\d{1,3}(\.\d{3})+,\d+$") || Regex.IsMatch(s, @"^\d+,\d+$") && !Regex.IsMatch(s, @"^\d{1,3}(,\d{3}){2,}$")) s = s.Replace(".", "").Replace(',', '.'); else if (Regex.IsMatch(s, @"^\d{1,3}(,\d{3})+(\.\d+)?$")) s = s.Replace(",", ""); else if (Regex.IsMatch(s, @"^\d{1,3}(\.\d{3}){2,}$")) s = s.Replace(".", ""); else if (Regex.IsMatch(s, @"^\d{1,3}\.\d{3}$")) r = 2; else if (!Regex.IsMatch(s, @"^\d+(\.\d+)?$|^\.\d+$")) return 0;
        if (!double.TryParse(s, NumberStyles.Float, Inv, out n)) return 0; if (r == 2) n *= 1000; if (neg) n = -n; if (pct) n /= 100; return r;
    }
    static readonly Regex DeCodigo = new Regex(@"\b(?:codigo|cod|id|cpf|cnpj|rg|telefone|celular|fone|cep|nf|nota fiscal|nfe|placa|matricula|sku|ean|barras|n(?:umero|º|o)? d[oa] (?:pedido|nota|venda|cliente))\b"), DeDinheiro = new Regex(@"\b(?:total|valor|preco|custo|faturamento|receita|venda|vendas|salario|desconto|frete|lucro|despesa|gasto|pago|saldo|comissao|imposto|r\$)\b"), DeCidade = new Regex(@"\b(?:cidade|municipio|local|praca)\b");
    public static string Mostra(object v, string tipo)
    {
        if (v == null) return ""; if (v is DateTime) { var d = (DateTime)v; return d.TimeOfDay == TimeSpan.Zero ? d.ToString("dd/MM/yyyy") : d.ToString("dd/MM/yyyy HH:mm"); }
        if (v is double) { double n = (double)v; return tipo == "dinheiro" ? Dinheiro(n) : tipo == "porcentagem" ? (n * 100).ToString("#,0.##", Pt) + "%" : n.ToString("#,0.######", Pt); } return (string)v;
    }
    public static string Dinheiro(double n) { return (n < 0 ? "-" : "") + "R$ " + Math.Abs(n).ToString("#,0.00", Pt); }

    // ---------- que tipo de coisa cada coluna guarda ----------
    static string QualTipo(Tabela t, int c)
    {
        string nome = Sem(t.Colunas[c]); int data = 0, num = 0, pct = 0, reais = 0, quebrado = 0, zero = 0, n = 0; bool hora = false;
        foreach (var l in t.Linhas.Count <= 4000 ? t.Linhas : t.Linhas.Where((x, i) => i % (t.Linhas.Count / 4000 + 1) == 0).ToList())
        {
            object v = l[c]; if (Falta(v)) continue; n++; DateTime d; bool tr, p; double x; int ld = LeData(v, false, out d, out tr); if (ld != 0) { data++; if (ld == 1 && d.TimeOfDay != TimeSpan.Zero) hora = true; continue; }
            if (LeNumero(v, out x, out p) == 0) continue; num++; if (p) pct++; var s = v as string; if (s != null && Regex.IsMatch(s, @"R\$", I)) reais++; if (s != null && Regex.IsMatch(s.Trim(), @"^0\d")) zero++; if (Math.Abs(x - Math.Round(x)) > 1e-9) quebrado++;
        }
        if (n == 0) return "texto"; if (data >= n * .6) return hora ? "datahora" : "data"; if (num < n * .6 || zero > num * .05 && quebrado == 0 || DeCodigo.IsMatch(nome) && quebrado == 0 && reais == 0) return "texto";
        if (pct > num * .5) return "porcentagem"; if (reais > 0 || DeDinheiro.IsMatch(nome) && !Regex.IsMatch(nome, @"\b(?:quantidade|qtd|qtde|itens|unidades)\b")) return "dinheiro"; return quebrado == 0 ? "inteiro" : "numero";
    }

    // ---------- arrumar ----------
    public static Limpa Arruma(Tabela t, Action<string> diz = null)
    {
        var r = new Limpa { T = t }; int n = t.Colunas.Count; for (int c = 0; c < n; c++) r.Tipos.Add(QualTipo(t, c)); if (t.Coladas > 0) r.Avisos.Add(Conta(t.Coladas, "valor estava partido", "valores estavam partidos") + " em duas colunas por causa da vírgula: juntei.");
        for (int i = 0; i < t.Linhas.Count; i++) { r.Linhas.Add(new object[n]); r.Origem.Add(t.Origem[i]); }
        for (int c = 0; c < n; c++)
        {
            string tp = r.Tipos[c]; if (tp == "data" || tp == "datahora") ArrumaDatas(r, c); else if (tp == "texto") ArrumaNomes(r, c); else ArrumaNumeros(r, c);
        }
        TiraTotais(r); Calcula(r); Avisa(r); return r;
    }
    static void Mudou(Limpa r, int i, int c, object antes, object depois, string porque)
    {
        string a = antes == null ? "" : antes is string ? (string)antes : Mostra(antes, r.Tipos[c]); r.Correcoes.Add(new Correcao { Linha = r.Origem[i], Coluna = r.T.Colunas[c], Antes = a, Depois = Mostra(depois, r.Tipos[c]), Porque = porque });
    }
    static void ArrumaDatas(Limpa r, int c)
    {
        int br = 0, us = 0; foreach (var l in r.T.Linhas) { var m = l[c] is string ? DataNum.Match(Junto((string)l[c])) : Match.Empty; if (!m.Success) continue; int a = int.Parse(m.Groups[1].Value), b = int.Parse(m.Groups[2].Value); if (a > 12 && b <= 12) br++; else if (b > 12 && a <= 12) us++; } bool am = us > 0 && br == 0;
        if (am) r.Avisos.Add("Em “" + r.T.Colunas[c] + "” as datas vinham no jeito americano (mês antes do dia). Virei para dia/mês/ano.");
        for (int i = 0; i < r.Linhas.Count; i++)
        {
            object v = r.T.Linhas[i][c]; if (Falta(v)) { if (v != null && Junto((string)v) != "") Mudou(r, i, c, v, null, "não tinha data aqui"); continue; } DateTime d; bool tr; int q = LeData(v, am, out d, out tr);
            if (q == 1) { r.Linhas[i][c] = d; var s = v as string; if (s != null && s != Mostra(d, "data")) Mudou(r, i, c, v, d, tr ? "o mês estava antes do dia" : Junto(s) == Mostra(d, "data") ? "espaço sobrando" : "data em outro formato"); }
            else { double x; bool p; if (v is double && (double)v > 20000 && (double)v < 80000) { d = DateTime.FromOADate((double)v); r.Linhas[i][c] = d; Mudou(r, i, c, v, d, "o Excel guardou a data como número"); continue; } if (q == 0 && LeNumero(v, out x, out p) == 1 && x > 20000 && x < 80000 && x == Math.Floor(x)) { d = DateTime.FromOADate(x); r.Linhas[i][c] = d; Mudou(r, i, c, v, d, "o Excel guardou a data como número"); continue; } Mudou(r, i, c, v, null, q == -1 ? "essa data não existe; não inventei outra" : "não dá para saber que data é essa"); }
        }
    }
    static void ArrumaNumeros(Limpa r, int c)
    {
        var certos = new List<double>(); int virg = 0, ponto = 0; foreach (var l in r.T.Linhas) { double x; bool p; if (Falta(l[c]) || LeNumero(l[c], out x, out p) != 1) continue; certos.Add(Math.Abs(x)); var s = l[c] as string; if (s != null) { if (Regex.IsMatch(s, @",\d{1,2}\D*$")) virg++; else if (Regex.IsMatch(s, @"\.\d{1,2}\D*$")) ponto++; } }
        certos.Sort(); double meio = certos.Count == 0 ? 0 : certos[certos.Count / 2]; string tp = r.Tipos[c]; bool tinhaR = r.T.Linhas.Count(l => l[c] is string && ((string)l[c]).Contains("R$")) > r.T.Linhas.Count / 2;
        for (int i = 0; i < r.Linhas.Count; i++)
        {
            object v = r.T.Linhas[i][c]; if (Falta(v)) continue; double x; bool p; int q = LeNumero(v, out x, out p); if (q == 0) { Mudou(r, i, c, v, null, "não é um número"); r.T.Linhas[i][c] = null; continue; }
            if (q == 2 && ponto > 0 && virg == 0 && meio > 0 && Math.Abs(x) > 0 && Math.Abs(Math.Log(Math.Abs(x) / 1000 / meio)) < Math.Abs(Math.Log(Math.Abs(x) / meio))) x /= 1000; // 1.234 no meio de 1.10 e 2.35 é decimal
            r.Linhas[i][c] = x; var s = v as string; if (s == null) continue; string k = Regex.Replace(Junto(s), @"R\$ ?", ""), certo = x.ToString("#,0.00", Pt), curto = x.ToString("0.00", Pt), solto = x.ToString("0.######", Pt), mil = x.ToString("#,0.######", Pt);
            if (p || k == certo || k == curto || k == solto || k == mil) { if (s.Contains("R$") && !tinhaR || !s.Contains("R$") && tinhaR) Mudou(r, i, c, v, x, "uma linha com R$, outra sem: deixei todas iguais"); else if (s != Junto(s)) Mudou(r, i, c, v, x, "espaço sobrando"); }
            else Mudou(r, i, c, v, x, Regex.IsMatch(k, @"^\d+\.\d{1,2}$") ? "ponto no lugar da vírgula" : "número em outro formato");
        }
    }
    // O mesmo nome escrito de vários jeitos: fica o mais bem escrito que já aparece na base.
    static readonly Dictionary<string, string> Cidades = "São Paulo|Brasília|Goiânia|Belém|Cuiabá|Florianópolis|Maceió|São Luís|Macapá|João Pessoa|Vitória|Teresina|Ribeirão Preto|São José dos Campos|São Bernardo do Campo|Santo André|Niterói|Uberlândia|Maringá|São Gonçalo|Jundiaí|Sorocaba|Santos|Curitiba|Campinas|Guarulhos|Rio de Janeiro|Belo Horizonte|Porto Alegre|Salvador|Recife|Fortaleza|Manaus|Natal|Aracaju|Palmas|Porto Velho|Rio Branco|Boa Vista|Campo Grande|Londrina|Joinville|Blumenau|Osasco|São José|São Vicente|Praia Grande|Guarujá|Cubatão|Taubaté|São Carlos|Araraquara|Piracicaba|Limeira|Bauru|Marília|Presidente Prudente|São José do Rio Preto|Franca|Juiz de Fora|Contagem|Betim|Montes Claros|Caxias do Sul|Pelotas|Canoas|Santa Maria|Feira de Santana|Vitória da Conquista|Ilhéus|Itabuna|Jaboatão dos Guararapes|Olinda|Caruaru|Petrolina|Campina Grande|Mossoró|Anápolis|Aparecida de Goiânia|Vila Velha|Serra|Cariacica|Duque de Caxias|Nova Iguaçu|Petrópolis|Volta Redonda|Foz do Iguaçu|Ponta Grossa|Cascavel|Itajaí|Balneário Camboriú|Chapecó|Criciúma|Diadema|Mauá|Mogi das Cruzes|Suzano|Barueri|Cotia|Itu|Indaiatuba|Americana|Santarém|Ananindeua|Marabá|Imperatriz|Parnaíba|Sobral|Juazeiro do Norte|Dourados|Várzea Grande|Rondonópolis|Sinop".Split('|').ToDictionary(x => Sem(x));
    static readonly HashSet<string> Miudas = new HashSet<string> { "de", "da", "do", "das", "dos", "e", "em", "com", "para", "a", "o" };
    static string Capa(string s) { var p = s.ToLower(Pt).Split(' '); for (int i = 0; i < p.Length; i++) if (p[i] != "" && (i == 0 || !Miudas.Contains(p[i]))) p[i] = char.ToUpper(p[i][0], Pt) + p[i].Substring(1); return string.Join(" ", p); }
    static int Forma(string s) { bool ma = s.Any(char.IsUpper), mi = s.Any(char.IsLower); return ma && !mi ? 0 : mi && !ma ? 1 : s == Capa(s) ? 3 : 2; } // MAIÚSCULA, minúscula, Frase, Título
    static void ArrumaNomes(Limpa r, int c)
    {
        string nome = Sem(r.T.Colunas[c]); bool codigo = DeCodigo.IsMatch(nome), cidade = DeCidade.IsMatch(nome); var cont = new Dictionary<string, int>(); var valores = new string[r.Linhas.Count];
        for (int i = 0; i < valores.Length; i++) { object v = r.T.Linhas[i][c]; if (Falta(v)) { if (v != null && Junto((string)v) != "") Mudou(r, i, c, v, null, "não tinha nada aqui"); continue; } string s = Junto(v is string ? (string)v : v is DateTime ? Mostra(v, "data") : ((double)v).ToString("0.######", Pt)); valores[i] = s; int k; cont.TryGetValue(s, out k); cont[s] = k + 1; }
        int cheias = cont.Values.Sum(); var grupos = cont.GroupBy(x => Regex.Replace(Sem(x.Key), @"[\s._-]+$", "")).ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.Value).ToList()); bool repete = !codigo && cheias > 0 && (grupos.Count <= Math.Max(3, cheias * .5) || cont.Count > grupos.Count) && cont.Keys.Average(x => x.Length) < 45;
        var fica = new Dictionary<string, string>(); if (repete)
        {
            var estilo = cont.GroupBy(x => Forma(x.Key)).Select(g => new { g.Key, N = g.Sum(x => x.Value) }).OrderByDescending(g => g.N).First().Key; if (estilo < 2 && cont.Any(x => Forma(x.Key) >= 2) && cont.Where(x => Forma(x.Key) >= 2).Sum(x => x.Value) >= cheias * .2) estilo = 3;
            foreach (var g in grupos)
            {
                string ci; if (cidade && Cidades.TryGetValue(g.Key, out ci)) { fica[g.Key] = estilo == 0 ? ci.ToUpper(Pt) : estilo == 1 ? ci.ToLower(Pt) : ci; continue; } int tot = g.Value.Sum(x => x.Value); if (g.Value.Count == 1 && (Forma(g.Value[0].Key) == estilo || Forma(g.Value[0].Key) >= 2 || estilo == 2 || g.Value[0].Key.Length <= 3)) { fica[g.Key] = g.Value[0].Key; continue; }
                var ac = g.Value.Where(x => x.Key.Normalize(NormalizationForm.FormD).Any(ch => CharUnicodeInfo.GetUnicodeCategory(ch) == UnicodeCategory.NonSpacingMark)).ToList(); bool usaAcento = ac.Sum(x => x.Value) >= Math.Max(1, tot * .08); var cand = usaAcento ? ac : g.Value; // “São Paulo” ganha de “Sao Paulo” mesmo aparecendo menos
                var bem = cand.Where(x => Forma(x.Key) == estilo || estilo >= 2 && Forma(x.Key) >= 2).OrderByDescending(x => x.Value).ToList(); string s = bem.Count > 0 ? bem[0].Key : cand.OrderByDescending(x => x.Value).First().Key; if (bem.Count == 0) s = estilo == 0 ? s.ToUpper(Pt) : estilo == 1 ? s.ToLower(Pt) : s.Length <= 3 && Forma(s) == 0 ? s : estilo == 2 ? char.ToUpper(s[0], Pt) + s.Substring(1).ToLower(Pt) : Capa(s); fica[g.Key] = Regex.Replace(s, @"[\s._-]+$", "");
            }
        }
        for (int i = 0; i < valores.Length; i++)
        {
            string s = valores[i], f; if (s == null) continue; if (!repete || !fica.TryGetValue(Regex.Replace(Sem(s), @"[\s._-]+$", ""), out f)) f = s; r.Linhas[i][c] = f; object v = r.T.Linhas[i][c]; if (!(v is string) || (string)v == f) continue;
            Mudou(r, i, c, v, f, s == f ? "espaço sobrando" : Sem(s) == Sem(f) ? s.ToLower(Pt) == f.ToLower(Pt) ? "maiúscula e minúscula" : "faltava acento" : "mesmo nome escrito de outro jeito");
        }
        // Parecido demais com um nome comum ("Sao Palo")? Não mexe: só avisa.
        if (repete && grupos.Count <= 400) foreach (var raro in grupos.Where(g => g.Key.Length >= 6 && g.Value.Sum(x => x.Value) <= 3)) { var com = grupos.Where(g => g.Key != raro.Key && Math.Abs(g.Key.Length - raro.Key.Length) <= 1 && g.Value.Sum(x => x.Value) >= 10 && Perto(g.Key, raro.Key)).OrderByDescending(g => g.Value.Sum(x => x.Value)).FirstOrDefault(); if (com.Key != null) r.Avisos.Add("“" + fica[raro.Key] + "” parece “" + fica[com.Key] + "” com erro de digitação. Não mexi: confere você."); }
    }
    static bool Perto(string a, string b) { if (Regex.IsMatch(a + b, @"\d")) return false; int i = 0; while (i < a.Length && i < b.Length && a[i] == b[i]) i++; int j = 0; while (j < a.Length - i && j < b.Length - i && a[a.Length - 1 - j] == b[b.Length - 1 - j]) j++; int x = a.Length - i - j, y = b.Length - i - j; return x <= 1 && y <= 1 || x == 2 && y == 2 && a[i] == b[i + 1] && a[i + 1] == b[i]; }
    // Linha de "Total" no meio ou no fim somaria tudo duas vezes.
    static void TiraTotais(Limpa r)
    {
        for (int i = r.Linhas.Count - 1; i >= 0; i--)
        {
            var l = r.Linhas[i]; int cheios = 0; bool total = false, valor = false; for (int c = 0; c < l.Length; c++) { if (l[c] == null) continue; if (l[c] is string) { if (Regex.IsMatch(Sem((string)l[c]), @"^(?:sub ?)?total(?: geral| do mes| final)?:?$|^soma:?$")) total = true; else cheios++; } else if (l[c] is DateTime) cheios++; else valor = true; }
            if (!total) for (int c = 0; c < l.Length; c++) if (r.T.Linhas[i][c] is string && Regex.IsMatch(Sem(Junto((string)r.T.Linhas[i][c])), @"^(?:sub ?)?total(?: geral)?:?$")) { total = true; break; }
            if (!total || !valor || cheios > 0) continue; int or = r.Origem[i]; r.Correcoes.RemoveAll(x => x.Linha == or); r.Correcoes.Add(new Correcao { Linha = or, Coluna = "(linha inteira)", Antes = "Total", Depois = "", Porque = "linha de total: tirei para não somar duas vezes" }); r.Linhas.RemoveAt(i); r.Origem.RemoveAt(i); r.T.Linhas.RemoveAt(i); r.T.Origem.RemoveAt(i);
        }
    }
    // O que falta só entra quando a base prova quanto é.
    static void Calcula(Limpa r)
    {
        int n = r.Tipos.Count; var nums = Enumerable.Range(0, n).Where(c => Regex.IsMatch(r.Tipos[c], "^(dinheiro|numero|inteiro)$")).ToList(); var ls = r.Linhas; Func<int, int, double> V = (i, c) => ls[i][c] is double ? (double)ls[i][c] : double.NaN; Func<int, bool> dita = i => true;
        Action<int, int, double, string> poe = (i, c, v, pq) => { v = r.Tipos[c] == "inteiro" ? Math.Round(v) : Math.Round(v, 2); ls[i][c] = v; r.Calculados++; Mudou(r, i, c, r.T.Linhas[i][c], v, pq); };
        // quantidade × preço = total
        foreach (int t in nums.Where(c => r.Tipos[c] != "inteiro")) foreach (int q in nums) foreach (int p in nums)
        {
            if (q == p || q == t || p == t || r.Tipos[q] == "dinheiro" || r.Tipos[p] == "inteiro" && r.Tipos[q] != "inteiro") continue; int bate = 0, todos = 0; for (int i = 0; i < ls.Count; i++) { double a = V(i, q), b = V(i, p), d = V(i, t); if (double.IsNaN(a + b + d)) continue; todos++; if (Math.Abs(a * b - d) <= Math.Max(.011, Math.Abs(d) * .0005)) bate++; } if (todos < 5 || bate < todos * .9) continue;
            string pq = r.T.Colunas[q].ToLower(Pt) + " × " + r.T.Colunas[p].ToLower(Pt); int erra = todos - bate; if (erra > 0) { string av = Conta(erra, "linha tem", "linhas têm") + " “" + r.T.Colunas[t] + "” diferente de " + pq + ". Não mexi: confere você."; if (!r.Avisos.Contains(av)) r.Avisos.Add(av); }
            for (int i = 0; i < ls.Count; i++) { double a = V(i, q), b = V(i, p), d = V(i, t); if (double.IsNaN(d) && !double.IsNaN(a + b)) poe(i, t, a * b, "faltava; calculei " + pq); else if (double.IsNaN(b) && !double.IsNaN(a + d) && a != 0) poe(i, p, d / a, "faltava; calculei " + r.T.Colunas[t].ToLower(Pt) + " ÷ " + r.T.Colunas[q].ToLower(Pt)); else if (double.IsNaN(a) && !double.IsNaN(b + d) && b != 0 && Math.Abs(d / b - Math.Round(d / b)) < .001) poe(i, q, d / b, "faltava; calculei " + r.T.Colunas[t].ToLower(Pt) + " ÷ " + r.T.Colunas[p].ToLower(Pt)); }
        }
        // o produto que sempre custa o mesmo (por unidade, se a base tem quantidade)
        var textos = Enumerable.Range(0, n).Where(c => r.Tipos[c] == "texto" && Regex.IsMatch(Sem(r.T.Colunas[c]), @"\b(?:produto|item|servico|mercadoria|descricao|modelo|plano|curso)s?\b")).ToList(); int qt = nums.FirstOrDefault(c => r.Tipos[c] == "inteiro" && Regex.IsMatch(Sem(r.T.Colunas[c]), @"\b(?:quantidade|qtd|qtde|quant|unidades|itens)\b")); bool temQt = nums.Any(c => c == qt) && r.Tipos.Count > qt && r.Tipos[qt] == "inteiro" && Regex.IsMatch(Sem(r.T.Colunas[qt]), @"\b(?:quantidade|qtd|qtde|quant|unidades|itens)\b");
        foreach (int c in textos) foreach (int m in nums.Where(x => r.Tipos[x] == "dinheiro"))
        {
            if (Enumerable.Range(0, ls.Count).All(i => ls[i][m] != null)) continue; bool unit = Regex.IsMatch(Sem(r.T.Colunas[m]), @"\b(?:preco|unitario|unit)\b"), usaQt = temQt && !unit; var g = Enumerable.Range(0, ls.Count).Where(i => ls[i][c] is string).GroupBy(i => (string)ls[i][c]);
            foreach (var x in g) { var u = x.Select(i => usaQt ? V(i, m) / V(i, qt) : V(i, m)).Where(v => !double.IsNaN(v) && !double.IsInfinity(v)).ToList(); if (u.Count < 3) continue; double ref0 = u.OrderBy(v => v).ElementAt(u.Count / 2); if (u.Any(v => Math.Abs(v - ref0) > .011)) continue; foreach (int i in x) if (ls[i][m] == null) { double q = usaQt ? V(i, qt) : 1; if (double.IsNaN(q)) continue; poe(i, m, ref0 * q, "faltava; calculei: " + x.Key + " sempre sai por " + Dinheiro(ref0)); } }
        }
        for (int i = 0; i < ls.Count; i++) foreach (int c in nums) if (ls[i][c] == null) { r.SemValor++; object v = r.T.Linhas[i][c]; if (v is string && Junto((string)v) != "" && !r.Correcoes.Any(x => x.Linha == r.Origem[i] && x.Coluna == r.T.Colunas[c])) Mudou(r, i, c, v, null, "falta o valor e a base não diz quanto é; deixei em branco"); }
    }
    static void Avisa(Limpa r)
    {
        r.DatasRuins = r.Correcoes.Count(x => x.Porque.StartsWith("essa data não existe"));
        var ch = new HashSet<string>(); foreach (var l in r.Linhas) if (!ch.Add(string.Join("\u0001", l.Select(v => v == null ? "" : v is double ? ((double)v).ToString("R", Inv) : v is DateTime ? ((DateTime)v).ToString("s") : (string)v)))) r.Iguais++;
        if (r.Iguais > 0) r.Avisos.Add(Conta(r.Iguais, "linha está repetida igualzinha", "linhas estão repetidas igualzinhas") + ". Não apaguei: pode ser venda de verdade."); if (r.DatasRuins > 0) r.Avisos.Add(Conta(r.DatasRuins, "data não existe", "datas não existem") + ": deixei em branco, sem inventar outra."); if (r.SemValor > 0) r.Avisos.Add(Conta(r.SemValor, "valor ficou", "valores ficaram") + " em branco porque a base não diz quanto é.");
        r.Correcoes = r.Correcoes.OrderBy(x => x.Linha).ToList();
    }
    public static string Conta(int n, string um, string varios) { return n.ToString("#,0", Pt) + " " + (n == 1 ? um : varios); }

    // ---------- quem é o total, a data e os grupos (para o painel) ----------
    public class Papel { public int Valor = -1, Data = -1; public List<int> Grupos = new List<int>(); }
    public static Papel Papeis(Limpa r, string pedido = "")
    {
        var p = new Papel(); int n = r.Tipos.Count; string f = " " + Sem(pedido) + " "; Func<int, string> N = c => Sem(r.T.Colunas[c]); Func<int, bool> dito = c => f.Contains(" " + N(c) + " ");
        p.Data = Enumerable.Range(0, n).Where(c => r.Tipos[c].StartsWith("data")).OrderByDescending(c => r.Linhas.Count(l => l[c] != null)).DefaultIfEmpty(-1).First();
        p.Valor = Enumerable.Range(0, n).Where(c => Regex.IsMatch(r.Tipos[c], "^(dinheiro|numero|inteiro)$")).OrderByDescending(c => (dito(c) ? 100 : 0) + (r.Tipos[c] == "dinheiro" ? 20 : 0) + (Regex.IsMatch(N(c), @"\b(?:total|faturamento|receita|valor da venda|venda|vendas)\b") ? 10 : Regex.IsMatch(N(c), @"\bvalor\b") ? 6 : 0) - (Regex.IsMatch(N(c), @"\b(?:unitario|preco|custo|desconto|frete|imposto|ano|mes|idade)\b") ? 15 : 0)).ThenByDescending(c => r.Linhas.Sum(l => l[c] is double ? Math.Abs((double)l[c]) : 0)).DefaultIfEmpty(-1).First();
        p.Grupos = Enumerable.Range(0, n).Where(c => r.Tipos[c] == "texto" && !DeCodigo.IsMatch(N(c))).Select(c => new { c, d = r.Linhas.Where(l => l[c] != null).Select(l => (string)l[c]).Distinct().Count() }).Where(x => x.d >= 2 && x.d <= Math.Max(12, r.Linhas.Count * .4) && x.d <= 400).OrderByDescending(x => (dito(x.c) ? 100 : 0) + (Regex.IsMatch(N(x.c), @"\b(?:cidade|municipio|loja|filial|regiao|estado|uf|unidade)\b") ? 20 : Regex.IsMatch(N(x.c), @"\b(?:produto|categoria|item|servico|vendedor|canal|departamento|setor)\b") ? 12 : 0) - (x.d > 40 ? 8 : 0)).Select(x => x.c).Take(3).ToList(); return p;
    }
    public static double Soma(Limpa r, int c) { decimal s = 0; foreach (var l in r.Linhas) if (l[c] is double) s += (decimal)Math.Round((double)l[c], 6); return (double)s; }

    // ---------- salvar ----------
    static string Letra(int i) { string s = ""; i++; while (i > 0) { int q = (i - 1) % 26; s = (char)('A' + q) + s; i = (i - 1) / 26; } return s; }
    static string Esc(string s) { var b = new StringBuilder(s.Length + 8); foreach (char c in s) { if (c == '&') b.Append("&amp;"); else if (c == '<') b.Append("&lt;"); else if (c == '>') b.Append("&gt;"); else if (c == '"') b.Append("&quot;"); else if (c >= ' ' || c == '\t' || c == '\n') b.Append(c); } return b.ToString(); }
    const string Ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", Rel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships", Tp = "application/vnd.openxmlformats-officedocument.spreadsheetml.";
    static void Aba(TextWriter w, List<string> cols, List<string> tipos, IEnumerable<object[]> linhas, int n, bool tabela)
    {
        w.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><worksheet xmlns=\"" + Ns + "\" xmlns:r=\"" + Rel + "\"><sheetViews><sheetView workbookViewId=\"0\"" + (tabela ? " tabSelected=\"1\"" : "") + "><pane ySplit=\"1\" topLeftCell=\"A2\" activePane=\"bottomLeft\" state=\"frozen\"/></sheetView></sheetViews><sheetFormatPr defaultRowHeight=\"15\"/><cols>");
        var am = linhas.Take(400).ToList(); for (int c = 0; c < cols.Count; c++) { int k = Math.Max(cols[c].Length + 4, am.Select(l => Mostra(l[c], tipos[c]).Length + 3).DefaultIfEmpty(8).Max()); w.Write("<col min=\"" + (c + 1) + "\" max=\"" + (c + 1) + "\" width=\"" + Math.Min(60, Math.Max(9, k)) + "\" customWidth=\"1\"/>"); }
        w.Write("</cols><sheetData><row r=\"1\">"); for (int c = 0; c < cols.Count; c++) w.Write("<c r=\"" + Letra(c) + "1\" t=\"inlineStr\" s=\"1\"><is><t xml:space=\"preserve\">" + Esc(cols[c]) + "</t></is></c>"); w.Write("</row>"); int i = 1;
        foreach (var l in linhas)
        {
            i++; w.Write("<row r=\"" + i + "\">"); for (int c = 0; c < cols.Count; c++) { object v = l[c]; if (v == null) continue; string rf = Letra(c) + i; if (v is double) w.Write("<c r=\"" + rf + "\" s=\"" + (tipos[c] == "dinheiro" ? 2 : tipos[c] == "porcentagem" ? 5 : tipos[c] == "inteiro" ? 6 : 0) + "\"><v>" + ((double)v).ToString("R", Inv) + "</v></c>"); else if (v is DateTime) w.Write("<c r=\"" + rf + "\" s=\"" + (tipos[c] == "datahora" ? 4 : 3) + "\"><v>" + ((DateTime)v).ToOADate().ToString("R", Inv) + "</v></c>"); else w.Write("<c r=\"" + rf + "\" t=\"inlineStr\"><is><t xml:space=\"preserve\">" + Esc((string)v) + "</t></is></c>"); } w.Write("</row>");
        }
        w.Write("</sheetData>" + (tabela ? "" : "<autoFilter ref=\"A1:" + Letra(cols.Count - 1) + Math.Max(2, i) + "\"/>") + "<pageMargins left=\"0.5\" right=\"0.5\" top=\"0.6\" bottom=\"0.6\" header=\"0.3\" footer=\"0.3\"/>" + (tabela ? "<tableParts count=\"1\"><tablePart r:id=\"rId1\"/></tableParts>" : "") + "</worksheet>");
    }
    public const string NomeDaTabela = "Base";
    public static void Salva(Limpa r, string arquivo)
    {
        if (File.Exists(arquivo)) File.Delete(arquivo); var cols = r.T.Colunas; Action<PackagePart, Action<TextWriter>> G = (p, a) => { using (var s = p.GetStream(FileMode.Create, FileAccess.Write)) using (var w = new StreamWriter(s, new UTF8Encoding(false))) a(w); };
        using (var pk = Package.Open(arquivo, FileMode.Create))
        {
            Func<string, string, PackagePart> P = (u, tipo) => pk.CreatePart(new Uri(u, UriKind.Relative), tipo, CompressionOption.Normal); var livro = P("/xl/workbook.xml", Tp + "sheet.main+xml"); int n = Math.Max(1, r.Linhas.Count);
            var a1 = P("/xl/worksheets/sheet1.xml", Tp + "worksheet+xml"); G(a1, w => Aba(w, cols, r.Tipos, r.Linhas, n, true)); a1.CreateRelationship(new Uri("../tables/table1.xml", UriKind.Relative), TargetMode.Internal, Rel + "/table", "rId1"); string area = "A1:" + Letra(cols.Count - 1) + (n + 1);
            G(P("/xl/tables/table1.xml", Tp + "table+xml"), w => { w.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><table xmlns=\"" + Ns + "\" id=\"1\" name=\"" + NomeDaTabela + "\" displayName=\"" + NomeDaTabela + "\" ref=\"" + area + "\" totalsRowShown=\"0\"><autoFilter ref=\"" + area + "\"/><tableColumns count=\"" + cols.Count + "\">"); for (int c = 0; c < cols.Count; c++) w.Write("<tableColumn id=\"" + (c + 1) + "\" name=\"" + Esc(cols[c]) + "\"/>"); w.Write("</tableColumns><tableStyleInfo name=\"TableStyleMedium2\" showFirstColumn=\"0\" showLastColumn=\"0\" showRowStripes=\"1\" showColumnStripes=\"0\"/></table>"); });
            var tt = new List<string> { "inteiro", "texto", "texto", "texto", "texto" }; G(P("/xl/worksheets/sheet2.xml", Tp + "worksheet+xml"), w => Aba(w, new List<string> { "Linha no original", "Coluna", "Estava", "Ficou", "Por quê" }, tt, r.Correcoes.Take(200000).Select(x => new object[] { (double)x.Linha, x.Coluna, x.Antes, x.Depois == "" ? "(em branco)" : x.Depois, x.Porque }), 0, false));
            var res = new List<object[]> { new object[] { "Arquivo original (não mexi nele)", r.T.Arquivo }, new object[] { "Linhas", r.Linhas.Count.ToString("#,0", Pt) }, new object[] { "Correções", r.Correcoes.Count.ToString("#,0", Pt) } }; foreach (var g in r.Correcoes.GroupBy(x => x.Porque.StartsWith("faltava; calculei") ? "faltava; calculei" : x.Porque).OrderByDescending(g => g.Count())) res.Add(new object[] { "   " + char.ToUpper(g.Key[0], Pt) + g.Key.Substring(1), g.Count().ToString("#,0", Pt) }); foreach (string x in r.Avisos) res.Add(new object[] { "Aviso", x });
            G(P("/xl/worksheets/sheet3.xml", Tp + "worksheet+xml"), w => Aba(w, new List<string> { "Resumo", "" }, new List<string> { "texto", "texto" }, res, 0, false));
            for (int i = 1; i <= 3; i++) livro.CreateRelationship(new Uri("worksheets/sheet" + i + ".xml", UriKind.Relative), TargetMode.Internal, Rel + "/worksheet", "rId" + i); livro.CreateRelationship(new Uri("styles.xml", UriKind.Relative), TargetMode.Internal, Rel + "/styles", "rId4"); pk.CreateRelationship(new Uri("/xl/workbook.xml", UriKind.Relative), TargetMode.Internal, Rel + "/officeDocument", "rId1");
            G(livro, w => w.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><workbook xmlns=\"" + Ns + "\" xmlns:r=\"" + Rel + "\"><bookViews><workbookView/></bookViews><sheets><sheet name=\"Dados\" sheetId=\"1\" r:id=\"rId1\"/><sheet name=\"Correções\" sheetId=\"2\" r:id=\"rId2\"/><sheet name=\"Resumo\" sheetId=\"3\" r:id=\"rId3\"/></sheets></workbook>"));
            G(P("/xl/styles.xml", Tp + "styles+xml"), w => w.Write("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><styleSheet xmlns=\"" + Ns + "\"><numFmts count=\"3\"><numFmt numFmtId=\"164\" formatCode=\"&quot;R$&quot;\\ #,##0.00\"/><numFmt numFmtId=\"165\" formatCode=\"dd/mm/yyyy\"/><numFmt numFmtId=\"166\" formatCode=\"dd/mm/yyyy\\ hh:mm\"/></numFmts><fonts count=\"2\"><font><sz val=\"11\"/><name val=\"Calibri\"/><family val=\"2\"/></font><font><b/><sz val=\"11\"/><color rgb=\"FFFFFFFF\"/><name val=\"Calibri\"/><family val=\"2\"/></font></fonts><fills count=\"3\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill><fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF1F4E78\"/><bgColor indexed=\"64\"/></patternFill></fill></fills><borders count=\"1\"><border><left/><right/><top/><bottom/><diagonal/></border></borders><cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs><cellXfs count=\"7\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/><xf numFmtId=\"0\" fontId=\"1\" fillId=\"2\" borderId=\"0\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\"/><xf numFmtId=\"164\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/><xf numFmtId=\"165\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/><xf numFmtId=\"166\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/><xf numFmtId=\"10\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/><xf numFmtId=\"3\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\"/></cellXfs><cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles></styleSheet>"));
            pk.PackageProperties.Title = r.T.Nome + " (arrumada)"; pk.PackageProperties.Creator = "Íris"; pk.PackageProperties.Created = DateTime.Now;
        }
    }
    // Confere por outro caminho: abre o arquivo que salvou e soma de novo.
    public static double Confere(string arquivo, string coluna) { var t = Le(arquivo); if (t == null) return double.NaN; int c = t.Colunas.FindIndex(x => string.Equals(x, coluna, StringComparison.OrdinalIgnoreCase)); if (c < 0) return double.NaN; decimal s = 0; foreach (var l in t.Linhas) if (l[c] is double) s += (decimal)Math.Round((double)l[c], 6); return (double)s; }

    // ---------- na conversa ----------
    const string Verbo = @"(?:arruma|arrume|arrumar|limpa|limpe|limpar|organiza|organize|corrige|corrija|corrigir|ajeita|ajeite|padroniza|padronize|trata|trate|conserta|conserte|da um jeito n|da uma arrumada n|da uma limpada n)", Oque = @"(?:base(?: de dados)?|planilha|tabela|dados|csv|excel|arquivo de (?:vendas|clientes|produtos|gastos|estoque))";
    static readonly Regex PedePainel = new Regex(@"\b(?:painel|dashboard|dash|graficos?|power ?bi)\b"), PedeMontar = new Regex(@"^(?:(?:monta|monte|faz|faca|cria|crie|gera|gere|prepara|prepare|constroi|quero|preciso de) )(?:pra mim |para mim |me )?(?:um |o |uns |os |meu )?(?:painel|dashboard|dash|graficos?|relatorio)\b(?<x>.*)$");
    // Alvo: "o que procurar|p" (p = com painel).
    public static Acao Entende(string frase)
    {
        string f = Cerebro.Limpa(frase); f = Regex.Replace(f, @"^(?:(?:iris|oi|ei|ok|olha|entao|agora|por favor|voce pode|voce consegue|pode|consegue|da pra|quero que voce|preciso que voce|eu quero que voce) )+", ""); if (f.Length > 220) return null;
        var m = Regex.Match(f, "^" + Verbo + @" ?(?:pra mim |para mim )?(?:o |a |os |as |ess[ea]s? |est[ea]s? |ness[ea]s? |minhas? |meus? |aquel[ea] )*" + Oque + @"\b(?<x>.*)$");
        if (m.Success) { string x = m.Groups["x"].Value; if (Regex.IsMatch(x, @"\b(?:no photoshop|na pasta|a letra|a coluna|as colunas|em ordem|por ordem|alfabetica)\b") && !PedePainel.IsMatch(x)) return null; bool painel = PedePainel.IsMatch(x); x = Regex.Replace(x, @"\b(?:e |,|depois |em seguida |ai )+(?:me )?(?:monta|monte|faz|faca|cria|crie|gera|gere|mostra|mostre|bota|coloca|joga|manda)\b.*$", " "); if (painel) x = Regex.Replace(x, @"\b(?:e |n?o |um |em )?(?:painel|dashboard|dash|graficos?|power ?bi)\b.*$", " "); return new Acao { Tipo = "base", Alvo = Resto(x, m.Value) + (painel ? "|p" : "|") }; }
        m = PedeMontar.Match(f); if (m.Success && Regex.IsMatch(f, @"\bpower ?bi\b|\b(?:da|dess[ea]|dest[ea]|com a|com ess[ea]|d[oa] minha|com os|dos|d[oa]) (?:minha |meus? )?(?:base|planilha|tabela|dados|csv|excel)\b|\b(?:painel|dashboard) (?:das? |de )(?:minhas? )?vendas\b")) return new Acao { Tipo = "base", Alvo = Resto(m.Groups["x"].Value, f) + "|p" };
        return null;
    }
    static string Resto(string x, string tudo)
    {
        x = " " + x + " "; x = Regex.Replace(x, @"\b(?:no|pelo|em) (?:power ?bi|excel)\b|\bpower ?bi\b|\b(?:base(?: de dados)?|planilhas?|tabelas?|dados|csv|excel|painel|dashboard|arquivo)\b|\b(?:pra mim|para mim|por favor|agora|ai|aberta|aqui)\b", " "); x = Regex.Replace(x, @"\b(?:com|a|o|as|os|de|da|do|das|dos|minhas?|meus?|que|esta|ta|est[ea]|ess[ea]|um|uma|e|no|na)\b", " "); x = Junto(Regex.Replace(x, @"[^\w ]", " "));
        if (x == "" && Regex.IsMatch(tudo, @"\b(?:essa|esta|esse|este|nessa|dessa|aberta|aqui)\b")) return "*"; return x; // "*" = a que está aberta no Excel
    }
}
