// Planos de dinheiro com contas de verdade (23/12/2026): comprar casa ou carro, juntar dinheiro, quitar dívida. Nenhum número é inventado pela IA: o que ele não disse vira exemplo
// marcado em amarelo, e o resto é fórmula do Excel (mudou um campo amarelo, tudo recalcula). As contas também são feitas aqui, para ela contar o resultado e para as provas compararem com o Excel.
using System; using System.Collections.Generic; using System.Globalization; using System.Linq; using System.Text; using System.Text.RegularExpressions;
public static class Planos
{
    public class Plano
    {
        public string Tipo, Nome; public double Valor, Entrada, Custos, Guardado, PorMes, Rende, Juros, Meses, Prazo; public bool Fixa; public DateTime Inicio; public List<string> Ditos = new List<string>(), Sobrou = new List<string>(); // Entrada, Custos, Rende e Juros em fração; Juros ao ano (na dívida, ao mês)
        public bool Disse(string x) { return Ditos.Contains(x); }
        // resultados
        public double Precisa { get { return Valor * (Entrada + Custos); } } public double Financia { get { return Valor * (1 - Entrada); } } public double Im { get { return Math.Pow(1 + Juros, 1 / 12.0) - 1; } }
        public int Junta { get { double alvo = Tipo == "meta" ? Valor : Precisa; return Tempo(alvo, Guardado, PorMes, Rende); } }
        public double Primeira { get { return Fixa ? Fixo(Financia, Im, Meses) : Financia / Meses + Financia * Im; } } public double Ultima { get { return Fixa ? Primeira : Financia / Meses * (1 + Im); } }
        public double JurosTotal { get { return Fixa ? Primeira * Meses - Financia : Financia * Im * (Meses + 1) / 2; } }
        public int Quita { get { if (PorMes <= Valor * Juros + .005) return -1; return Juros == 0 ? Cima(Valor / PorMes) : Cima(-Math.Log(1 - Valor * Juros / PorMes) / Math.Log(1 + Juros)); } }
    }
    static int Cima(double x) { return (int)Math.Ceiling(x - 1e-9); }
    static double Fixo(double v, double i, double n) { return i == 0 ? v / n : v * i / (1 - Math.Pow(1 + i, -n)); }
    static int Tempo(double alvo, double tem, double mes, double i) { if (alvo <= tem) return 0; if (i == 0) return mes <= 0 ? -1 : Cima((alvo - tem) / mes); if (mes <= 0 && tem <= 0) return -1; return Cima(Math.Log((alvo * i + mes) / (tem * i + mes)) / Math.Log(1 + i)); }
    public static string Frase = ""; public static DateTime FraseEm; static Plano ultimo; static DateTime ultimoEm = DateTime.MinValue;

    // ---------- entender ----------
    const string Bem = @"casa|casinha|apartamento|ape|ap|imovel|terreno|sobrado|kitnet|sitio|chacara|carro|carrinho|moto|caminhonete|caminhao|veiculo";
    static string Chao(string s) { var b = new StringBuilder(); foreach (char c in (s ?? "").ToLowerInvariant().Normalize(NormalizationForm.FormD)) if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) b.Append(c); return Regex.Replace(b.ToString(), @"\s+", " ").Trim().TrimEnd('.', '!', '?'); }
    public static string Tipo(string frase)
    {
        string f = Chao(frase); if (Regex.IsMatch(f, @"\b(?:mercado|supermercado|lista de compras|gastos|despesas|estoque|vendas|compras do mes)\b") || Regex.IsMatch(f, @"\b(?:controle|lista|registro|acompanhar|controlar) (?:d[aoe]s? |minhas |meus )*(?:dividas|parcelas|compras|emprestimos)\b")) return null;
        if (Regex.IsMatch(f, @"\b(?:quitar|pagar|sair|acabar|me livrar|liquidar)\b.*\b(?:divida|dividas|emprestimo|cartao|cheque especial|financiamento)\b|\bemprestimo\b|\bdivida\b")) return "divida";
        if (Regex.IsMatch(f, @"\b(?:compra|comprar|comprando|financiar|financiamento|financiando|adquirir|conquistar|ter|dar entrada|aquisicao)\b.*\b(?:" + Bem + @")\b|\b(?:casa|ape|apartamento|carro|imovel) proprio?a?\b|\bfinanciamento\b")) return Regex.IsMatch(f, @"\b(?:carro|carrinho|moto|caminhonete|caminhao|veiculo)\b") ? "carro" : "casa";
        if (Regex.IsMatch(f, @"\b(?:juntar|guardar|economizar|poupar|poupanca|investir|investimento|investimentos|reserva de emergencia|meta financeira|juros compostos)\b") || Regex.IsMatch(f, @"\bcomprar (?:um|uma|o|a|meu|minha|outro|outra)\b")) return "meta"; return null;
    }
    // "faz um plano pra comprar uma casa", "simula um financiamento de 200 mil", "quero juntar 10 mil em um ano, faz um plano"
    public static bool Pede(string frase)
    {
        string f = Chao(frase); if (Tipo(f) == null) return false; f = Regex.Replace(f, @"^(?:(?:iris|oi|ei|ok|olha|entao|agora|por favor|voce pode|voce consegue|pode|consegue|da pra|me)[, ]+)+", "");
        return Regex.IsMatch(f, @"^(?:(?:eu )?quero que voce |queria que voce |(?:eu )?(?:quero|queria|preciso de) )?(?:cria|crie|faz|faca|monta|monte|gera|gere|prepara|prepare|elabora|elabore|bola|desenha|calcula|calcule|simula|simule|planeja|planeje|ajuda|ajude|me ajuda|um|uma)\b.{0,30}\b(?:plano|planejamento|simulacao|cronograma|calculo|planejar|financiamento|planilha|compra|emprestimo)\b|^(?:simula|simule|calcula|calcule|planeja|planeje) |\b(?:faz|monta|cria|me faz|me monta) (?:um|o) (?:plano|planejamento|cronograma)(?: (?:pra mim|para mim|disso|ai))?$");
    }
    // Depois de um plano pronto: "coloca a entrada de 50 mil", "e se for em 20 anos?", "muda os juros pra 10%"
    public static bool Ajusta(string frase)
    {
        if (ultimo == null || (DateTime.Now - ultimoEm).TotalMinutes > 15) return false; string f = Chao(frase); if (Regex.IsMatch(f, @"\b(?:volume|som|brilho|timer|alarme|lembrete|lembra|video|musica|minutos?|segundos?|celula|coluna|linha)\b")) return false; if (Regex.IsMatch(f, @"\bparcelas? (?:fixas?|iguais|que (?:diminui|diminuem|cai|caem)|decrescentes?)\b")) return true;
        return Marca(f).Any() && Regex.IsMatch(f, @"\b(?:entrada|juros|prazo|taxa|parcelas?|guardando|guardar|guardo|juntando|guardado|por mes|ao mes|todo mes|anos?|meses|rendimento|rendendo|valor|" + Bem + @"|divida|plano)\b") && Regex.IsMatch(f, @"^(?:(?:iris|nao|entao|agora|mas|e|na verdade|pode)[, ]+)*(?:muda|mude|troca|troque|coloca|coloque|bota|poe|deixa|aumenta|diminui|refaz|refaca|se|considera|usa|com|faz|calcula|a entrada|o valor|o prazo|os juros|a taxa|a casa|o carro|eu (?:tenho|consigo|posso|ja tenho)|ja tenho|tenho|consigo)\b");
    }
    class Num { public double V; public string U, Antes, Depois, Cru; } // U: "%", "anos", "meses", "$"
    static readonly Dictionary<string, int> Ext = "um:1 uma:1 dois:2 duas:2 tres:3 quatro:4 cinco:5 seis:6 sete:7 oito:8 nove:9 dez:10 onze:11 doze:12 treze:13 quatorze:14 catorze:14 quinze:15 dezesseis:16 dezessete:17 dezoito:18 dezenove:19 vinte:20 trinta:30 quarenta:40 cinquenta:50 sessenta:60 setenta:70 oitenta:80 noventa:90 cem:100 cento:100 duzentos:200 trezentos:300 quatrocentos:400 quinhentos:500 seiscentos:600 setecentos:700 oitocentos:800 novecentos:900".Split(' ').ToDictionary(x => x.Split(':')[0], x => int.Parse(x.Split(':')[1]));
    static string Digitos(string f) // "duzentos e cinquenta mil" -> "250 mil"
    {
        string n = string.Join("|", Ext.Keys.OrderByDescending(x => x.Length)); return Regex.Replace(f, @"\b(?:" + n + @")(?: e (?:" + n + @"))*\b(?= (?:mil|milhao|milhoes|reais|anos?|mes|meses|por cento|vezes|e meio))|\b(?:" + n + @")(?: e (?:" + n + @"))+\b", m => m.Value.Split(new[] { " e " }, StringSplitOptions.None).Sum(x => Ext[x]).ToString());
    }
    static List<Num> Marca(string frase)
    {
        string f = Regex.Replace(Digitos(Chao(frase)), @"\bmeio milhao\b", "500 mil"); f = Regex.Replace(f, @"\bmeio ano\b", "6 meses"); var r = new List<Num>();
        foreach (Match m in Regex.Matches(f, @"(?:r\$ ?)?(?<n>\d{1,3}(?:\.\d{3})+(?:,\d+)?|\d+(?:[.,]\d+)?)(?<k> ?(?:milhoes|milhao|mil|mi|k)\b)?(?<r> e (?<rn>\d{1,3})\b(?! ?(?:%|anos?|mes|meses|por cento)))?(?<meio> e meio)?(?<u> ?%| por cento| anos?\b| mes(?:es)?\b| vezes\b| x\b| parcelas\b)?"))
        {
            string c = m.Groups["n"].Value; if (Regex.IsMatch(c, @"^\d{1,3}(?:\.\d{3})+")) c = c.Replace(".", ""); double v; if (!double.TryParse(c.Replace(',', '.'), NumberStyles.Float, CultureInfo.InvariantCulture, out v)) continue; string k = m.Groups["k"].Value.Trim(), u = m.Groups["u"].Value.Trim();
            if (k.StartsWith("milh") || k == "mi") { v *= 1e6; if (m.Groups["meio"].Success) v += 5e5; } else if (k != "") { v *= 1000; if (m.Groups["meio"].Success) v += 500; if (m.Groups["rn"].Success) v += int.Parse(m.Groups["rn"].Value); } else if (m.Groups["meio"].Success) v += .5;
            r.Add(new Num { V = v, Cru = m.Value.Trim(), U = u == "%" || u == "por cento" ? "%" : u.StartsWith("ano") ? "anos" : u != "" ? "meses" : "$", Antes = f.Substring(Math.Max(0, m.Index - 34), Math.Min(34, m.Index)), Depois = f.Substring(m.Index + m.Length, Math.Min(34, f.Length - m.Index - m.Length)) });
        }
        for (int i = 0; i < r.Count; i++) { var ant = i > 0 ? r[i - 1].Cru : null; if (ant != null) { int p = r[i].Antes.LastIndexOf(ant, StringComparison.Ordinal); if (p >= 0) r[i].Antes = r[i].Antes.Substring(p + ant.Length); } var de = i + 1 < r.Count ? r[i + 1].Cru : null; if (de != null) { int p = r[i].Depois.IndexOf(de, StringComparison.Ordinal); if (p >= 0) r[i].Depois = r[i].Depois.Substring(0, p); } }
        return r;
    }
    static bool T(string s, string r) { return Regex.IsMatch(s, r); }
    public static Plano Le(string frase, Plano de = null)
    {
        string f = Chao(frase), t = de != null ? de.Tipo : Tipo(f) ?? Tipo("comprar " + f) ?? "meta"; var p = de ?? new Plano { Tipo = t, Inicio = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(1) }; p.Sobrou.Clear(); double entradaR = -1;
        if (de == null)
        {
            var b = Regex.Match(f, @"\b(?:" + Bem + @")\b"); p.Nome = b.Success ? b.Value == "ap" || b.Value == "ape" ? "apartamento" : b.Value == "imovel" ? "imóvel" : b.Value : t == "casa" ? "casa" : t == "carro" ? "carro" : "";
            if (t == "casa") { p.Valor = 250000; p.Entrada = .2; p.Custos = .05; p.PorMes = 1500; p.Rende = .007; p.Juros = .115; p.Meses = 360; } else if (t == "carro") { p.Valor = 60000; p.Entrada = .2; p.Custos = .04; p.PorMes = 1000; p.Rende = .007; p.Juros = .24; p.Meses = 48; p.Fixa = true; }
            else if (t == "divida") { p.Valor = 5000; p.Juros = T(f, "cartao|cheque") ? .12 : .03; p.PorMes = T(f, "cartao|cheque") ? 900 : 500; p.Nome = T(f, "cartao") ? "dívida do cartão" : T(f, "emprestimo") ? "empréstimo" : "dívida"; } else { p.Valor = 10000; p.PorMes = 500; p.Rende = .007; var c = Regex.Match(f, @"\b(?:comprar|para|pra) (?:um |uma |o |a |meu |minha )(?<o>[a-z ]{3,30}?)(?= (?:de|em|com|por|que|guardando|e|daqui)\b|,|$)"); p.Nome = T(f, "reserva de emergencia") ? "reserva de emergência" : c.Success ? Volta(frase, c.Groups["o"].Value) : ""; }
        }
        foreach (var n in Marca(f))
        {
            string a = n.Antes, d = n.Depois; Action<string> disse = x => { if (!p.Ditos.Contains(x)) p.Ditos.Add(x); };
            if (n.U == "%") { if (T(a, @"rend\w*[^,]*$") || T(d, "^ de rendimento")) { p.Rende = n.V / 100 / (T(d, "^ (?:ao|por) ano") ? 12 : 1); disse("rendimento"); } else if (T(d, "^ de entrada") || T(a, @"\bentrada\b[^,]*$")) { p.Entrada = Math.Min(1, n.V / 100); entradaR = -1; disse("entrada"); } else { bool mes = T(d, @"^ (?:de juros )?(?:ao|por|a) mes|^ a\.?m") || t == "divida" && !T(d, "ano"); double j = n.V / 100; p.Juros = t == "divida" ? (mes ? j : Math.Pow(1 + j, 1 / 12.0) - 1) : mes ? Math.Pow(1 + j, 12) - 1 : j; disse("juros"); } }
            else if (n.U == "anos" || n.U == "meses")
            {
                double q = Math.Round(n.V * (n.U == "anos" ? 12 : 1)); bool junta = t == "meta" || t == "divida" || T(a, @"\b(?:daqui a|comprar em|junt\w+ em|juntar a entrada em|guardando por|compra em)(?: uns| ate)? ?$") && !T(a, @"\b(?:financi\w+|pag\w+|parcel\w+)\b"); if (junta) p.Prazo = q; else { p.Meses = Math.Max(1, Math.Min(420, q)); disse("prazo"); }
            }
            else if (T(d, @"^(?: reais)?,? (?:por|ao|todo|cada|no) mes|^(?: reais)? mensa") || T(a, @"\b(?:por mes|todo mes|mensal|parcelas? de|guardando|guardo|guardar(?: ate)?|pagando|pago|juntando)(?: uns| ate| de)? ?$") && !(t == "meta" && T(a, @"\bguardar(?: uns)? ?$") && !p.Disse("valor"))) { p.PorMes = n.V; disse("por mês"); }
            else if (T(d, @"^(?: reais)? (?:de|na|pra|para a|como) entrada|^(?: reais)? (?:ja )?guardad") || T(a, @"\b(?:entrada|ja tenho|tenho|guardad[oa]s?|juntei|ja juntei|comecando com)\b[^,]{0,14}$")) { if (T(d, @"^(?: reais)? (?:de|na|pra|para a|como) entrada") || T(a, @"\bentrada\b[^,]{0,14}$")) { entradaR = n.V; disse("entrada"); } else { p.Guardado = n.V; disse("guardado"); } }
            else if (n.V >= 50 && !p.Ditos.Contains("valor") || de != null && n.V >= 50) { p.Valor = n.V; disse("valor"); } else if (Math.Abs(n.V - p.Valor) > .5) p.Sobrou.Add(n.Cru);
        }
        if (entradaR >= 0) p.Entrada = Math.Min(1, entradaR / Math.Max(1, p.Valor)); if (T(f, @"parcelas? (?:fixas?|iguais)")) { p.Fixa = true; } else if (T(f, @"parcelas? (?:que )?(?:diminu\w+|cai\w*|caem|decrescentes?)|\bsac\b")) p.Fixa = false;
        if (p.Prazo > 0 && !p.Disse("por mês")) { double alvo = t == "meta" || t == "divida" ? p.Valor : p.Precisa, i = t == "divida" ? p.Juros : p.Rende, x = t == "divida" ? Fixo(p.Valor, i, p.Prazo) : i == 0 ? (alvo - p.Guardado) / p.Prazo : (alvo - p.Guardado * Math.Pow(1 + i, p.Prazo)) * i / (Math.Pow(1 + i, p.Prazo) - 1); p.PorMes = Math.Max(0, Math.Ceiling(x - 1e-6)); }
        return p;
    }
    static string Volta(string frase, string limpo) { try { string o = Jeito.Volta(frase, limpo); return string.IsNullOrWhiteSpace(o) ? limpo : o.Trim().ToLowerInvariant(); } catch (Exception) { return limpo; } }

    // ---------- contar ----------
    static readonly CultureInfo Br = new CultureInfo("pt-BR"); static string R(double v) { return "R$ " + Math.Round(v).ToString("#,0", Br); }
    static string Dura(int m) { int a = m / 12, r = m % 12; string x = a > 0 ? a + (a == 1 ? " ano" : " anos") : "", y = r > 0 || a == 0 ? r + (r == 1 ? " mês" : " meses") : ""; return x != "" && y != "" ? x + " e " + y : x + y; }
    static string Lista(IEnumerable<string> l) { var x = l.ToList(); return x.Count < 2 ? string.Concat(x) : string.Join(", ", x.Take(x.Count - 1)) + " e " + x.Last(); }
    static bool Fem(string n) { return T(Chao(n), "^(?:casa|casinha|kitnet|chacara|moto|caminhonete|divida|reserva)"); }
    public static string Titulo(Plano p) { return p.Tipo == "divida" ? "Plano para quitar " + (Fem(p.Nome) ? "a " : "o ") + p.Nome : p.Tipo == "meta" ? (p.Nome == "" ? "Plano para juntar " + R(p.Valor) : "Plano: " + p.Nome) : "Plano para comprar " + (Fem(p.Nome) ? "a " : "o ") + p.Nome; }
    public static string Resumo(Plano p)
    {
        string s; var falta = new List<string>(); Action<string, string> F = (k, n) => { if (!p.Disse(k)) falta.Add(n); };
        if (p.Tipo == "casa" || p.Tipo == "carro")
        {
            int j = p.Junta; s = "Fiz o plano d" + (Fem(p.Nome) ? "a " : "o ") + p.Nome + " de " + R(p.Valor) + ". " + (j == 0 ? "Você já tem a entrada. " : j < 0 ? "Diga quanto dá para guardar por mês. " : "Guardando " + R(p.PorMes) + " por mês, você junta a entrada e os custos em " + Dura(j) + ". ")
                + (p.Financia < 1 ? "" : "Depois são " + Dura((int)p.Meses) + (p.Fixa ? " com parcela de " + R(p.Primeira) + ". " : ", começando em " + R(p.Primeira) + " e diminuindo. ")); F("valor", "o valor"); F("entrada", "a entrada"); if (p.Prazo <= 0) F("por mês", "quanto guarda por mês"); F("juros", "os juros"); F("prazo", "o prazo");
        }
        else if (p.Tipo == "divida") { int q = p.Quita; s = q < 0 ? "Atenção: pagando " + R(p.PorMes) + " por mês, essa dívida nunca acaba, porque só os juros já dão " + R(p.Valor * p.Juros) + ". " : "Pagando " + R(p.PorMes) + " por mês, você quita " + R(p.Valor) + " em " + Dura(q) + ". "; F("valor", "o valor"); if (p.Prazo <= 0) F("por mês", "quanto paga por mês"); F("juros", "os juros"); }
        else { int j = p.Junta; s = j < 0 ? "Diga quanto dá para guardar por mês. " : "Guardando " + R(p.PorMes) + " por mês, você chega a " + R(p.Valor) + " em " + Dura(j) + ". "; F("valor", "o valor"); if (p.Prazo <= 0) F("por mês", "quanto guarda por mês"); F("rendimento", "o rendimento"); }
        return s + (falta.Count > 0 ? "Usei exemplos para " + Lista(falta) + ": troque nos campos amarelos e tudo recalcula. " : "Mude os campos amarelos e tudo recalcula. ") + (p.Sobrou.Count > 0 ? "Não entendi para que era " + Lista(p.Sobrou) + ". " : "");
    }

    // ---------- planilha ----------
    static string N(double v) { return v.ToString("R", CultureInfo.InvariantCulture); }
    public static List<Criar.Folha> Folhas(Plano p)
    {
        var r = new List<Criar.Folha>(); var a = new Criar.Folha { Nome = "Plano", Larguras = new[] { 36.0, 20, 74 } }; r.Add(a); int l = 1; a.Texto("A1", Titulo(p), 1); a.Altura[1] = 26; Action<string> faixa = t => { l += 2; a.Texto("A" + l, t, 2); a.Texto("B" + l, "", 2); a.Texto("C" + l, "", 2); a.Altura[l] = 20; };
        Func<string, double, int, string, string> E = (n, v, s, nota) => { l++; a.Texto("A" + l, n, 3); a.Numero("B" + l, v, s); a.Texto("C" + l, nota, 19); return "$B$" + l; }; Func<string, string, int, string, string> S = (n, f, s, nota) => { l++; a.Texto("A" + l, n, 3); a.Formula("B" + l, f, s); a.Texto("C" + l, nota, 19); return "$B$" + l; };
        Func<string, string, string> ex = (k, n) => (p.Disse(k) ? "Você disse. " : "Exemplo: troque pelo seu. ") + n; a.Texto("A2", "Mude só os campos amarelos. O resto é conta e se refaz sozinho.", 19); faixa("O que você pode mudar");
        if (p.Tipo == "casa" || p.Tipo == "carro")
        {
            string val = E("Valor " + (Fem(p.Nome) ? "da " : "do ") + p.Nome, p.Valor, 14, ex("valor", "")), ent = E("Entrada", p.Entrada, 15, ex("entrada", "O banco costuma pedir pelo menos 20%.")), cus = E(p.Tipo == "casa" ? "Custos da compra" : "Documentos e seguro", p.Custos, 15, p.Tipo == "casa" ? "Exemplo: ITBI, cartório e avaliação. Confirme na sua cidade." : "Exemplo: transferência, licenciamento e seguro."), gua = E("Já tenho guardado", p.Guardado, 14, ex("guardado", "")), mes = E("Guardo por mês", p.PorMes, 14, p.Prazo > 0 && !p.Disse("por mês") ? "Calculado para juntar em " + Dura((int)p.Prazo) + "." : ex("por mês", "")), ren = E("Rendimento ao mês", p.Rende, 15, ex("rendimento", "Quanto o dinheiro guardado rende. Zero se ficar parado.")),
                jur = E("Juros do financiamento ao ano", p.Juros, 15, ex("juros", "Peça a taxa (CET) no banco.")), pra = E("Prazo em meses", p.Meses, 16, ex("prazo", "30 anos são 360 meses. Até 420.")); l++; a.Texto("A" + l, "Parcela: fixa ou diminui", 3); a.Texto("B" + l, p.Fixa ? "fixa" : "diminui", 17); a.Texto("C" + l, "Escreva “fixa” (Price) ou “diminui” (SAC).", 19); string tip = "$B$" + l, ini = E("Primeiro mês", p.Inicio.ToOADate(), 18, "Quando você começa a guardar."); a.Lista = "B" + (l - 1);
            faixa("O que dá na conta"); string er = S("Entrada em reais", val + "*" + ent, 5, ""), cr = S("Custos em reais", val + "*" + cus, 5, ""), pre = S("Preciso juntar", er + "+" + cr, 12, "Entrada mais os custos."), m1 = S("Meses juntando", Meses(pre, gua, mes, ren), 13, "Até ter a entrada e os custos."), com = S("Mês da compra", "IFERROR(EDATE(" + ini + "," + m1 + "),\"-\")", 23, ""), fin = S("Valor financiado", val + "-" + er, 5, ""), im = S("Juros ao mês", "(1+" + jur + ")^(1/12)-1", 8, "Os juros do ano, divididos do jeito que o banco faz."),
                pri = S("Primeira parcela", "IF(" + tip + "=\"fixa\",IF(" + im + "=0," + fin + "/" + pra + ",PMT(" + im + "," + pra + ",-" + fin + "))," + fin + "/" + pra + "+" + fin + "*" + im + ")", 12, "Sem os seguros e taxas do banco, que variam."); string ult = S("Última parcela", "IF(" + tip + "=\"fixa\"," + pri + "," + fin + "/" + pra + "*(1+" + im + "))", 5, ""), jt = S("Total de juros", "IF(" + tip + "=\"fixa\"," + pri + "*" + pra + "-" + fin + "," + fin + "*" + im + "*(" + pra + "+1)/2)", 5, "Quanto maior a entrada e menor o prazo, menos juros."); S("Total pago", er + "+" + cr + "+" + fin + "+" + jt, 12, "Entrada, custos, valor financiado e juros."); S("Renda para a parcela caber", pri + "/0.3", 5, "A parcela costuma poder ir até 30% da renda da família."); S("Mês em que termina de pagar", "IFERROR(EDATE(" + com + "," + pra + "),\"-\")", 23, "");
            r.Add(Junta("Juntar a entrada", m1, ini, gua, mes, ren, Math.Max(120, p.Junta + 24))); r.Add(Paga("Parcelas", fin, im, pra, com, "IF(Plano!" + tip + "=\"fixa\",Plano!" + pri + "-D{0},Plano!" + fin + "/Plano!" + pra + ")", 420));
        }
        else if (p.Tipo == "divida")
        {
            string val = E("Quanto devo hoje", p.Valor, 14, ex("valor", "")), jur = E("Juros ao mês", p.Juros, 15, ex("juros", "Está na fatura ou no contrato.")), mes = E("Pago por mês", p.PorMes, 14, p.Prazo > 0 && !p.Disse("por mês") ? "Calculado para quitar em " + Dura((int)p.Prazo) + "." : ex("por mês", "")), ini = E("Mês da primeira parcela", p.Inicio.ToOADate(), 18, ""); faixa("O que dá na conta");
            string m1 = S("Meses até quitar", "IF(" + mes + "<=" + val + "*" + jur + "+0.005,\"não quita\",IF(" + jur + "=0,ROUNDUP(" + val + "/" + mes + "-0.000000001,0),ROUNDUP(NPER(" + jur + ",-" + mes + "," + val + ")-0.000000001,0)))", 13, "Se aparecer “não quita”, o pagamento não cobre nem os juros."); S("Mês da última parcela", "IFERROR(EDATE(" + ini + "," + m1 + "-1),\"-\")", 23, ""); S("Total de juros", "IF(ISNUMBER(" + m1 + "),SUM(Pagamentos!D3:D602),\"-\")", 5, "O que você paga além da dívida."); S("Total pago", "IF(ISNUMBER(" + m1 + "),SUM(Pagamentos!F3:F602),\"-\")", 12, ""); S("Juros do primeiro mês", val + "*" + jur, 5, "Pague mais do que isso, senão a dívida cresce.");
            var g = Paga("Pagamentos", val, jur, m1, "EDATE(Plano!" + ini + ",-1)", "MIN(C{0},Plano!" + mes + "-D{0})", 600); r.Add(g);
        }
        else
        {
            string val = E("Quanto quero juntar", p.Valor, 14, ex("valor", "")), gua = E("Já tenho guardado", p.Guardado, 14, ex("guardado", "")), mes = E("Guardo por mês", p.PorMes, 14, p.Prazo > 0 && !p.Disse("por mês") ? "Calculado para chegar lá em " + Dura((int)p.Prazo) + "." : ex("por mês", "")), ren = E("Rendimento ao mês", p.Rende, 15, ex("rendimento", "Zero se o dinheiro ficar parado.")), ini = E("Primeiro mês", p.Inicio.ToOADate(), 18, "Quando você começa a guardar."); faixa("O que dá na conta");
            string m1 = S("Meses até chegar lá", Meses(val, gua, mes, ren), 13, ""); S("Mês em que chego lá", "IFERROR(EDATE(" + ini + "," + m1 + "-1),\"-\")", 23, ""); S("Total que eu guardo", "IFERROR(" + gua + "+" + m1 + "*" + mes + ",\"-\")", 5, "Dinheiro do seu bolso."); S("Total que rende", "SUM('Mês a mês'!E3:E602)", 5, "Dinheiro que veio do rendimento."); S("Vou ter no fim", "SUM('Mês a mês'!D3:E602)+" + gua, 12, ""); r.Add(Junta("Mês a mês", m1, ini, gua, mes, ren, 600));
        }
        return r;
    }
    static string Meses(string alvo, string tem, string mes, string i) { return "IF(" + alvo + "<=" + tem + ",0,IF(AND(" + mes + "<=0,OR(" + i + "=0," + tem + "<=0)),\"guarde algo por mês\",IF(" + i + "=0,ROUNDUP((" + alvo + "-" + tem + ")/" + mes + "-0.000000001,0),ROUNDUP(NPER(" + i + ",-" + mes + ",-" + tem + "," + alvo + ")-0.000000001,0))))"; }
    static Criar.Folha Tabela(string nome, params string[] cab) { var f = new Criar.Folha { Nome = nome, Larguras = cab.Select((c, i) => i == 0 ? 8.0 : i == 1 ? 13 : 19).ToArray(), Congela = 2 }; f.Texto("A1", nome, 1); f.Altura[1] = 26; f.Altura[2] = 20; for (int i = 0; i < cab.Length; i++) f.Texto((char)('A' + i) + "2", cab[i], 2); return f; }
    static Criar.Folha Junta(string nome, string m1, string ini, string gua, string mes, string ren, int linhas)
    {
        var f = Tabela(nome, "Nº", "Mês", "Tinha", "Guardei", "Rendeu", "Fiquei com"); for (int k = 1; k <= linhas; k++) { int l = k + 2; f.Formula("A" + l, "IF(N(Plano!" + m1 + ")>=" + k + "," + k + ",\"\")", 20); f.Formula("B" + l, "IF(A" + l + "=\"\",\"\",EDATE(Plano!" + ini + "," + (k - 1) + "))", 21); f.Formula("C" + l, "IF(A" + l + "=\"\",\"\"," + (k == 1 ? "Plano!" + gua : "F" + (l - 1)) + ")", 22); f.Formula("D" + l, "IF(A" + l + "=\"\",\"\",Plano!" + mes + ")", 22); f.Formula("E" + l, "IF(A" + l + "=\"\",\"\",C" + l + "*Plano!" + ren + ")", 22); f.Formula("F" + l, "IF(A" + l + "=\"\",\"\",C" + l + "+D" + l + "+E" + l + ")", 22); } return f;
    }
    static Criar.Folha Paga(string nome, string saldo, string im, string n, string antes, string abate, int linhas)
    {
        var f = Tabela(nome, "Nº", "Mês", "Devia", "Juros", "Abate da dívida", "Parcela", "Falta pagar"); string data = antes.StartsWith("$") ? "Plano!" + antes : antes; for (int k = 1; k <= linhas; k++) { int l = k + 2; f.Formula("A" + l, "IF(N(Plano!" + n + ")>=" + k + "," + k + ",\"\")", 20); f.Formula("B" + l, "IF(A" + l + "=\"\",\"\",IFERROR(EDATE(" + data + "," + k + "),\"\"))", 21); f.Formula("C" + l, "IF(A" + l + "=\"\",\"\"," + (k == 1 ? "Plano!" + saldo : "G" + (l - 1)) + ")", 22); f.Formula("D" + l, "IF(A" + l + "=\"\",\"\",C" + l + "*Plano!" + im + ")", 22); f.Formula("E" + l, "IF(A" + l + "=\"\",\"\"," + string.Format(abate, l) + ")", 22); f.Formula("F" + l, "IF(A" + l + "=\"\",\"\",D" + l + "+E" + l + ")", 22); f.Formula("G" + l, "IF(A" + l + "=\"\",\"\",ROUND(C" + l + "-E" + l + ",6))", 22); } return f;
    }
    // ---------- fazer ----------
    public static string Faz(string assunto)
    {
        bool ajusta = assunto.StartsWith("ajusta|"); string frase = ajusta ? assunto.Substring(7) : (DateTime.Now - FraseEm).TotalMinutes < 2 && Tipo(Frase) != null ? Frase : assunto; if (!ajusta && Tipo(frase) == null) return null; if (ajusta && ultimo == null) return "Não achei o plano de antes. Peça de novo com os valores.";
        var p = Le(frase, ajusta ? ultimo : null); ultimo = p; ultimoEm = DateTime.Now; string arq = Criar.LivreEm(Titulo(p), ".xlsx"); try { Criar.EscreveLivro(arq, Titulo(p), Folhas(p)); } catch (Exception e) { return "Não consegui criar a planilha: " + e.Message; } Criar.AbreEm(arq); return Resumo(p) + Criar.OndeFica(arq);
    }
}
