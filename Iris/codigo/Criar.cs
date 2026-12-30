// Criar coisas de verdade (20/12/2026): planilha do Excel (.xlsx) e documento do Word (.docx) feitos aqui mesmo,
// sem baixar nada (o formato é um zip com XML, montado pelo System.IO.Packaging que já vem no Windows).
//  - "cria uma planilha de gastos do mês", "faz uma tabela no Excel para controlar o estoque", "crie um documento em Excel com as notas"
//  - "cria um documento no Word sobre a história do Brasil", "escreve uma carta no Word pedindo férias"
// A IA dela escolhe as colunas e escreve o texto. Sem IA, usa um modelo pronto. Salva em Documentos\Íris e abre.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

public static partial class Criar
{
    static Acao A(string tipo, string alvo = "", int num = 0) { return new Acao { Tipo = tipo, Alvo = alvo, Num = num }; }
    const string Fazer = @"(?:cria|crie|criar|faz|faca|fazer|monta|monte|montar|gera|gere|gerar|prepara|prepare|preparar|organiza|organize|elabora|elabore|bota|coloca|abre|abra|abrir|me faz|me faca|me cria|me crie|me monta|me monte|me gera|me prepara|preciso de|preciso que voce (?:crie|faca|monte)|quero que voce (?:crie|faca|monte|escreva)|eu quero que voce (?:crie|faca|monte|escreva)|queria que voce (?:crie|faca|monte|escreva)|quero|queria|eu quero|eu queria|escreve|escreva|escrever|redige|redija|me escreve|me escreva)";

    // ---------- entender ----------
    public static Acao Entende(string frase)
    {
        string f = Cerebro.Limpa(frase); Match m;
        f = Regex.Replace(f, @"^((iris|oi|ei|ok|olha|entao|agora|por favor|voce pode|voce consegue|pode|consegue|da pra)\s+)+", "");
        if (Jeito.Palavras(f) > 40) return null;
        if (Regex.IsMatch(f, @"^(abre|abra|abrir|me abre) (a|o|as|os|minha|meu|minhas|meus|aquela|aquele|essa|esse) ")) return null; // abrir uma que já existe
        if (Planos.Ajusta(frase)) return A("planilha", "ajusta|" + frase); if (Planos.Pede(frase) && !Regex.IsMatch(f, @"\b(?:apresentacao|slides?|power ?point|word|docx|documento|texto|redacao)\b")) return A("planilha", frase); // contas de dinheiro (Planos.cs)
        // apresentação: "monta pra mim uma apresentação no PowerPoint sobre plantas", "faz 5 slides de história"
        const string Ap = @"(?:apresentacao|apresentacoes|slides?|power ?point|laminas)";
        if ((m = Regex.Match(f, "^" + Fazer + @"(?: ai| aqui)?(?: pra mim| para mim)? (?:(?:uma|um|uns|umas|a|o|os|as|minha|meu|meus|\w+) )?(?:nova |novo |novos )?" + Ap + @"\b(?: (?<x>.+))?$")).Success && !Regex.IsMatch(f, @"^(?:abre|abra|abrir|bota|coloca|quero|queria) (?:o |os |a )|^(?:abre|abra|abrir)\b|\b(?:novo slide|slide novo|tela cheia|proximo|anterior)\b") && !Regex.IsMatch(f, @"^(?:\w+ )(?:um |1 )slide(?: novo)?$"))
        {
            string cru = Regex.Replace(frase, @"[.!?]+$", ""); var q = Regex.Match(cru, @"\b(?:(?<n>\w+) )?(?:slides?|l[âa]minas?|apresenta[çc][ãa]o|apresenta[çc][õo]es|power ?point)\b(?<x>.*)$", RegexOptions.IgnoreCase | RegexOptions.Singleline); string x = q.Groups["x"].Value.Trim(' ', ','); x = Regex.Replace(x, @"^(?:(?:pra|para) mim|por favor|a[ií])\s+|\s+(?:(?:pra|para) mim|por favor)$", "", RegexOptions.IgnoreCase); string qt = Regex.IsMatch(f, @"\bslides?\b") ? q.Groups["n"].Value : ""; return A("apresentacao", (x + (Regex.IsMatch(Cerebro.Limpa(qt), @"^(?:\d{1,2}|dois|tres|quatro|cinco|seis|sete|oito|nove|dez|doze|quinze)$") ? " com " + qt + " slides" : "")).Trim());
        }
        // planilha: "planilha", "tabela" ou "documento/arquivo do Excel"
        if ((m = Regex.Match(f, "^" + Fazer + @" (?:pra mim |para mim )?(?:uma |um |a |o |minha |meu )?(?:nova |novo )?(?:planilha|planilhas|tabela|tabelinha|controle|documento|arquivo|folha)(?: nova| novo)?(?: (?:no|do|em|pelo|de|la no) excel)?(?:,)?(?: (?:pra mim|para mim))?(?: (?<x>.+))?$")).Success
            && Regex.IsMatch(f, @"\b(planilha|planilhas|tabela|tabelinha|excel)\b") && !Regex.IsMatch(f, @"\b(word|docx)\b"))
            return A("planilha", Assunto(frase, m.Groups["x"].Value));
        if ((m = Regex.Match(f, @"^(?:(?:abre|abra) o excel e )?" + Fazer + @" (?:uma |um )?(?:planilha|tabela)(?: nova)?$")).Success) return A("planilha", "");
        // documento do Word: precisa falar Word (ou docx); "escreve um texto" sozinho continua sendo digitar
        if ((m = Regex.Match(f, "^" + Fazer + @" (?:pra mim |para mim )?(?:uma |um |o |a |meu |minha )?(?:novo |nova )?(?<k>documento|doc|arquivo|texto|carta|relatorio|redacao|resumo|curriculo|contrato|oficio|ata|trabalho|artigo|roteiro|lista|e-?mail|email|discurso|apresentacao escrita|proposta|orcamento|recibo|declaracao|requerimento)(?: novo| nova)?(?: (?:no|do|em|pelo|de|la no) (?:word|docx))(?:,)?(?: (?<x>.+))?$")).Success
            || (m = Regex.Match(f, "^" + Fazer + @" (?:pra mim |para mim )?(?:uma |um |o |a |meu |minha )?(?<k>documento|doc|arquivo|texto|carta|relatorio|redacao|resumo|curriculo|contrato|oficio|ata|trabalho|artigo|roteiro|discurso|proposta|orcamento|recibo|declaracao|requerimento)(?: novo| nova)? (?<x>.+?) (?:no|em|pelo) (?:word|docx)$")).Success
            || (m = Regex.Match(f, "^" + Fazer + @" (?:um |o )?(?<k>documento|arquivo)(?: novo)?(?: (?<x>(?:sobre|falando|explicando|com|de|da|do|para|pra|contando|que fala|resumindo) .+))$")).Success)
        {
            if (Regex.IsMatch(f, @"\bexcel\b|\bplanilha\b|\btabela\b")) return A("planilha", Assunto(frase, m.Groups["x"].Value));
            string k = m.Groups["k"].Value, x = Assunto(frase, m.Groups["x"].Value); k = Jeito.Volta(frase, k);
            if (Regex.IsMatch(Cerebro.Limpa(k), "^(documento|doc|arquivo|texto)$")) k = ""; return A("documento", ((k == "" ? "" : k + " ") + x).Trim());
        }
        if (Regex.IsMatch(f, @"^(?:(?:abre|abra) o word e )?" + Fazer + @" (?:um |uma )?(?:documento|doc|arquivo|texto)(?: novo)?(?: (?:no|do|em) word)$")) return A("documento", "");
        return null;
    }
    // O assunto com acento e maiúscula, sem "de/sobre" sobrando no começo nem "pra mim" no fim.
    static string Assunto(string frase, string limpo)
    {
        string x = Regex.Replace(limpo ?? "", @"^(pra mim|para mim|por favor)\s+", "").Trim(); x = Regex.Replace(x, @"\s+(pra mim|para mim|por favor|ai|agora|rapidinho)$", "").Trim();
        x = Regex.Replace(x, @"\s*\b(no|do|em|pelo|de|la no) (excel|word|docx)$", "").Trim(); x = Regex.Replace(x, @"^(no|do|em|pelo) (excel|word)\s+", "").Trim();
        if (x == "") return "";
        string o = Jeito.Volta(frase, x); return o.Trim().TrimEnd('.', '!', '?');
    }

    // ---------- fazer ----------
    public static string Pasta()
    {
        string p = Environment.GetEnvironmentVariable("IRIS_PASTA_CRIAR");
        if (string.IsNullOrEmpty(p)) p = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Íris");
        Directory.CreateDirectory(p); return p;
    }
    static string Livre(string nome, string ext)
    {
        nome = Regex.Replace(nome ?? "", @"[\\/:*?""<>|\r\n\t]", " "); nome = Regex.Replace(nome, @"\s+", " ").Trim().TrimEnd('.'); if (nome.Length > 60) nome = nome.Substring(0, 60).Trim();
        if (nome == "") nome = ext == ".xlsx" ? "Planilha" : "Documento";
        string p = Path.Combine(Pasta(), nome + ext); for (int i = 2; File.Exists(p); i++) p = Path.Combine(Pasta(), nome + " (" + i + ")" + ext);
        return p;
    }
    static void Abre(string arquivo)
    {
        var tr = Equipe.Meu; if (tr != null) { tr.Arquivo = arquivo; if (!Equipe.PodeAbrir(tr)) return; } // ele já está fazendo outra coisa: não abre por cima, fica no cartão
        if (Environment.GetEnvironmentVariable("IRIS_CRIAR_NAO_ABRE") == "1") return;
        try { Process.Start(new ProcessStartInfo(arquivo) { UseShellExecute = true }); } catch (Exception) { Process.Start("explorer.exe", "/select,\"" + arquivo + "\""); }
    }
    static string Pede(string sistema, string pedido, int max)
    {
        if (Environment.GetEnvironmentVariable("IRIS_SEM_IA") == "1") return null;
        string erro; string r = null;
        try { r = Ia.Texto(sistema, pedido, max); } catch (Exception) { r = null; }
        try { if (string.IsNullOrEmpty(r) && Forte.Tem) r = Forte.Pede(sistema, pedido, "low", out erro); } catch (Exception) { r = null; }
        return r;
    }
    static string Onde(string arquivo)
    {
        string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), p = Path.GetFullPath(arquivo);
        return "Salvei em " + (p.StartsWith(docs + "\\", StringComparison.OrdinalIgnoreCase) ? "Documentos" + p.Substring(docs.Length) : p) + ".";
    }

    // ---------- planilha ----------
    public class Coluna { public string nome { get; set; } public string tipo { get; set; } public string formula { get; set; } public bool total { get; set; } public bool media { get; set; } }
    public class Modelo { public string titulo { get; set; } public List<Coluna> colunas { get; set; } public List<List<object>> linhas { get; set; } }

    const string SistemaPlanilha = "Você monta planilhas do Excel em português do Brasil. Responda SÓ com um JSON, sem explicação, neste formato: " +
        "{\"titulo\":\"...\",\"colunas\":[{\"nome\":\"...\",\"tipo\":\"texto|numero|inteiro|dinheiro|data|hora|porcentagem\",\"formula\":\"\",\"total\":false}],\"linhas\":[[...],[...]]}. " +
        "Regras: de 3 a 8 colunas; de 5 a 12 linhas de exemplo realistas (datas no formato AAAA-MM-DD, horas HH:MM, dinheiro e números sem R$ e com ponto decimal, porcentagem como 0.15). " +
        "Coluna calculada: use \"formula\" com os nomes das colunas entre colchetes, por exemplo \"[Quantidade]*[Preço unitário]\", e deixe o valor dela como null nas linhas. " +
        "Marque \"total\":true nas colunas que faz sentido somar no fim. Todo número que depende de outro é \"formula\", nunca um valor pronto. Datas a partir do mês de hoje, a não ser que a pessoa peça outra época. Os nomes das colunas têm no máximo 3 palavras. Não invente dados pessoais de verdade.";
    public static string Planilha(string assunto, Action<string> aviso)
    {
        string plano = Planos.Faz(assunto); if (plano != null) return plano; Modelo md = null; string fonte = "modelo";
        if (assunto != "")
        {
            if (aviso != null) aviso("Montando a planilha de " + assunto + "…");
            string r = Pede(SistemaPlanilha, "Hoje é " + DateTime.Today.ToString("yyyy-MM-dd") + ". Planilha: " + assunto, 2000); md = LeModelo(r); if (md != null) { fonte = "ia"; Datas(md, assunto); }
        }
        if (md == null) md = Pronto(assunto);
        Totais(md);
        string arquivo = Livre(md.titulo, ".xlsx");
        try { EscreveXlsx(arquivo, md); } catch (Exception e) { return "Não consegui criar a planilha: " + e.Message; }
        Abre(arquivo);
        return "Criei a planilha “" + md.titulo + "” com " + md.colunas.Count + " colunas" + (md.linhas.Count > 0 ? " e " + md.linhas.Count + " linhas de exemplo" : "") + (md.colunas.Any(c => c.total) && md.linhas.Count > 0 ? (md.colunas.Where(c => c.total).All(c => c.media) ? " e a média no fim" : " e o total no fim") : "") + ". " + Onde(arquivo) + (fonte == "modelo" && assunto != "" && Environment.GetEnvironmentVariable("IRIS_SEM_IA") != "1" ? " (Usei um modelo pronto: a IA não respondeu.)" : "");
    }
    // Exemplos com data de anos atrás (o modelo não sabe que dia é hoje): anda tudo para começar neste mês, com a mesma distância entre as linhas.
    public static void Datas(Modelo md, string assunto)
    {
        if (Regex.IsMatch(Cerebro.Limpa(assunto), @"\b(?:20\d\d|19\d\d|historico|passad[oa]s?|antig[oa]s?|nascimento|aniversarios?)\b")) return; var hoje = DateTime.Today;
        for (int c = 0; c < md.colunas.Count; c++) { if (md.colunas[c].tipo != "data") continue; double n; var l = md.linhas.Where(x => c < x.Count && Data(x[c], out n)).ToList(); if (l.Count == 0) continue; Func<List<object>, DateTime> D = x => { double v; Data(x[c], out v); return DateTime.FromOADate(v); }; var pri = l.Min(D); if (l.Max(D) >= new DateTime(hoje.Year, hoje.Month, 1).AddMonths(-2)) continue; int m = (hoje.Year - pri.Year) * 12 + hoje.Month - pri.Month; foreach (var x in l) x[c] = D(x).AddMonths(m).ToString("yyyy-MM-dd"); }
    }
    // O que não faz sentido somar (21/12: a IA somou "Média" e "Saldo"): nota, média e porcentagem viram média no fim;
    // saldo, preço unitário, código, texto e data ficam sem total.
    public static void Totais(Modelo md)
    {
        foreach (var c in md.colunas)
        {
            if (!c.total) continue; string n = Cerebro.Limpa(c.nome);
            if (c.tipo == "texto" || c.tipo == "data" || c.tipo == "hora" && Regex.IsMatch(n, @"\b(inicio|fim|termino|comeco|horario|chegada|saida|entrada|partida)\b") || Regex.IsMatch(n, @"\b(saldo|unitario|unitaria|codigo|telefone|cpf|cep|matricula|ano)\b")) { c.total = false; continue; }
            if (c.tipo == "porcentagem" || Regex.IsMatch(n, @"\b(media|medias|nota|notas|avaliacao|frequencia|aproveitamento|percentual|porcentagem|taxa|temperatura|nivel|idade|cotacao)\b")) c.media = true;
        }
    }
    public static Modelo LeModelo(string r)
    {
        if (string.IsNullOrEmpty(r)) return null;
        int i = r.IndexOf('{'), j = r.LastIndexOf('}'); if (i < 0 || j <= i) return null;
        try
        {
            var md = new JavaScriptSerializer().Deserialize<Modelo>(r.Substring(i, j - i + 1));
            if (md == null || md.colunas == null || md.colunas.Count == 0 || md.colunas.Count > 15) return null;
            md.colunas = md.colunas.Where(c => c != null && !string.IsNullOrWhiteSpace(c.nome)).ToList(); if (md.colunas.Count == 0) return null;
            foreach (var c in md.colunas) { c.nome = c.nome.Trim(); c.tipo = Tipo(c.tipo); if (c.formula != null) c.formula = c.formula.Trim().TrimStart('='); }
            if (md.linhas == null) md.linhas = new List<List<object>>(); md.linhas = md.linhas.Where(l => l != null).Take(60).ToList();
            if (string.IsNullOrWhiteSpace(md.titulo)) md.titulo = "Planilha";
            return md;
        }
        catch (Exception) { return null; }
    }
    static string Tipo(string t)
    {
        t = Cerebro.Limpa(t ?? "");
        if (Regex.IsMatch(t, @"porcent|percent")) return "porcentagem";
        if (Regex.IsMatch(t, @"dinheiro|moeda|monet|reais|\breal\b|preco|valor|currency|^r$")) return "dinheiro";
        if (Regex.IsMatch(t, @"^data|^date")) return "data"; if (Regex.IsMatch(t, @"^hora|^time|horario")) return "hora";
        if (Regex.IsMatch(t, @"inteiro|integer|^int$|quantidade")) return "inteiro"; if (Regex.IsMatch(t, @"numero|number|decimal|float|^num$")) return "numero"; return "texto";
    }
    static Coluna C(string n, string t, bool total = false, string formula = null) { return new Coluna { nome = n, tipo = t, total = total, formula = formula }; }
    static List<object> L(params object[] v) { return v.ToList(); }
    // Modelos prontos, para quando a IA não está ligada.
    public static Modelo Pronto(string assunto)
    {
        string a = Cerebro.Limpa(assunto); var hoje = DateTime.Today; Func<int, string> d = n => new DateTime(hoje.Year, hoje.Month, Math.Min(n, DateTime.DaysInMonth(hoje.Year, hoje.Month))).ToString("yyyy-MM-dd");
        string titulo = Regex.Replace(assunto, @"^((de|do|da|dos|das|pra|para|pro|com|sobre|controlar|controle de|controle do|controle da|controle|acompanhar|organizar|o|a|os|as|meu|minha|meus|minhas|nosso|nossa)\s+)+", "", RegexOptions.IgnoreCase).Trim();
        titulo = titulo == "" ? "Planilha" : char.ToUpper(titulo[0]) + titulo.Substring(1);
        if (Regex.IsMatch(a, @"gasto|despesa|orcamento|financ|conta|dinheiro|mes|mensal|custo"))
            return new Modelo { titulo = titulo, colunas = new List<Coluna> { C("Data", "data"), C("Descrição", "texto"), C("Categoria", "texto"), C("Forma de pagamento", "texto"), C("Valor", "dinheiro", true) },
                linhas = new List<List<object>> { L(d(1), "Aluguel", "Casa", "Pix", 1200), L(d(3), "Mercado", "Alimentação", "Cartão", 385.9), L(d(5), "Internet", "Casa", "Boleto", 99.9), L(d(8), "Combustível", "Transporte", "Cartão", 150), L(d(12), "Farmácia", "Saúde", "Pix", 47.5), L(d(15), "Lanche", "Lazer", "Cartão", 32) } };
        if (Regex.IsMatch(a, @"estoque|produto|inventario|mercadoria|loja"))
            return new Modelo { titulo = titulo, colunas = new List<Coluna> { C("Código", "texto"), C("Produto", "texto"), C("Quantidade", "inteiro", true), C("Preço unitário", "dinheiro"), C("Valor em estoque", "dinheiro", true, "[Quantidade]*[Preço unitário]"), C("Mínimo", "inteiro") },
                linhas = new List<List<object>> { L("P001", "Caneta azul", 120, 1.5, null, 50), L("P002", "Caderno 10 matérias", 35, 24.9, null, 10), L("P003", "Lápis HB", 200, 0.9, null, 80), L("P004", "Borracha", 60, 1.2, null, 30), L("P005", "Mochila", 8, 129.9, null, 3) } };
        if (Regex.IsMatch(a, @"venda|vendas|faturamento|cliente|pedido"))
            return new Modelo { titulo = titulo, colunas = new List<Coluna> { C("Data", "data"), C("Cliente", "texto"), C("Produto", "texto"), C("Quantidade", "inteiro", true), C("Preço unitário", "dinheiro"), C("Total", "dinheiro", true, "[Quantidade]*[Preço unitário]") },
                linhas = new List<List<object>> { L(d(2), "Cliente A", "Produto 1", 3, 49.9, null), L(d(4), "Cliente B", "Produto 2", 1, 199, null), L(d(9), "Cliente C", "Produto 1", 5, 49.9, null), L(d(14), "Cliente A", "Produto 3", 2, 89.5, null) } };
        if (Regex.IsMatch(a, @"nota|notas|escola|prova|boletim|materia|faculdade|aluno"))
            return new Modelo { titulo = titulo, colunas = new List<Coluna> { C("Matéria", "texto"), C("Nota 1", "numero"), C("Nota 2", "numero"), C("Nota 3", "numero"), C("Média", "numero", false, "([Nota 1]+[Nota 2]+[Nota 3])/3") },
                linhas = new List<List<object>> { L("Matemática", 7.5, 8, 6.5, null), L("Português", 8, 7, 9, null), L("História", 9, 8.5, 8, null), L("Física", 6, 7.5, 7, null), L("Inglês", 9.5, 9, 10, null) } };
        if (Regex.IsMatch(a, @"estud|hora|horas|tempo|rotina|agenda"))
            return new Modelo { titulo = titulo, colunas = new List<Coluna> { C("Data", "data"), C("Matéria", "texto"), C("Início", "hora"), C("Fim", "hora"), C("Horas", "numero", true, "([Fim]-[Início])*24"), C("Anotações", "texto") },
                linhas = new List<List<object>> { L(d(1), "Matemática", "19:00", "20:30", null, "Exercícios do capítulo 3"), L(d(2), "Programação", "20:00", "22:00", null, "Projeto"), L(d(3), "Inglês", "18:30", "19:15", null, "Vocabulário") } };
        if (Regex.IsMatch(a, @"treino|academia|exercicio|corrida|dieta|peso"))
            return new Modelo { titulo = titulo, colunas = new List<Coluna> { C("Data", "data"), C("Exercício", "texto"), C("Séries", "inteiro"), C("Repetições", "inteiro"), C("Carga (kg)", "numero"), C("Observação", "texto") },
                linhas = new List<List<object>> { L(d(1), "Supino", 4, 10, 40, ""), L(d(1), "Agachamento", 4, 12, 60, ""), L(d(3), "Remada", 4, 10, 35, ""), L(d(3), "Corrida", 1, 1, 0, "5 km") } };
        if (Regex.IsMatch(a, @"tarefa|afazer|lista|projeto|pendencia"))
            return new Modelo { titulo = titulo, colunas = new List<Coluna> { C("Tarefa", "texto"), C("Responsável", "texto"), C("Prazo", "data"), C("Prioridade", "texto"), C("Situação", "texto") },
                linhas = new List<List<object>> { L("Primeira tarefa", "Eu", d(10), "Alta", "A fazer"), L("Segunda tarefa", "Eu", d(15), "Média", "Fazendo"), L("Terceira tarefa", "Eu", d(20), "Baixa", "Feito") } };
        // genérica
        return new Modelo { titulo = titulo, colunas = new List<Coluna> { C("Item", "texto"), C("Descrição", "texto"), C("Quantidade", "inteiro", true), C("Valor", "dinheiro", true) }, linhas = new List<List<object>>() };
    }

    static string Letra(int i) { string s = ""; i++; while (i > 0) { int r = (i - 1) % 26; s = (char)('A' + r) + s; i = (i - 1) / 26; } return s; }
    static string X(string s) { return SecurityElement.Escape(s ?? "") ?? ""; }
    static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    // Lê um número escrito de qualquer jeito: 1200, "1.200,50", "R$ 32", "15%".
    static bool Numero(object v, out double n)
    {
        n = 0; if (v == null) return false;
        if (v is int || v is long || v is double || v is decimal || v is float) { n = Convert.ToDouble(v, Inv); return true; }
        string s = Convert.ToString(v, Inv).Trim().Replace("R$", "").Replace(" ", ""); bool pct = s.EndsWith("%"); s = s.TrimEnd('%');
        if (Regex.IsMatch(s, @"^-?\d{1,3}(\.\d{3})+(,\d+)?$")) s = s.Replace(".", "").Replace(',', '.'); else if (Regex.IsMatch(s, @"^-?\d+,\d+$")) s = s.Replace(',', '.');
        if (!double.TryParse(s, NumberStyles.Float, Inv, out n)) return false; if (pct) n /= 100; return true;
    }
    static bool Data(object v, out double serial)
    {
        serial = 0; string s = Convert.ToString(v, Inv) ?? ""; DateTime d;
        if (DateTime.TryParseExact(s.Trim(), new[] { "yyyy-MM-dd", "dd/MM/yyyy", "d/M/yyyy", "dd/MM/yy", "yyyy-MM-ddTHH:mm:ss" }, Inv, DateTimeStyles.None, out d)) { serial = d.ToOADate(); return true; }
        return false;
    }
    static bool Hora(object v, out double fracao)
    {
        fracao = 0; var m = Regex.Match(Convert.ToString(v, Inv) ?? "", @"^\s*(\d{1,2})[:h](\d{2})?\s*$"); if (!m.Success) return false;
        int h = int.Parse(m.Groups[1].Value), mi = m.Groups[2].Success ? int.Parse(m.Groups[2].Value) : 0; if (h > 23 || mi > 59) return false;
        fracao = (h * 60 + mi) / 1440.0; return true;
    }
    // estilos (índices de cellXfs): 0 normal, 1 título, 2 cabeçalho, 3 texto, 4 número, 5 dinheiro, 6 data, 7 hora, 8 porcentagem, 9 inteiro, 10 total (rótulo), 11 total número, 12 total dinheiro, 13 total inteiro
    static int Estilo(string tipo, bool total)
    {
        if (total) return tipo == "dinheiro" ? 12 : tipo == "inteiro" ? 13 : 11;
        switch (tipo) { case "numero": return 4; case "dinheiro": return 5; case "data": return 6; case "hora": return 7; case "porcentagem": return 8; case "inteiro": return 9; default: return 3; }
    }
    public static void EscreveXlsx(string arquivo, Modelo md)
    {
        int nc = md.colunas.Count, primeira = 3, ultima = primeira + md.linhas.Count - 1; bool temTotal = md.colunas.Any(c => c.total) && md.linhas.Count > 0;
        var nomes = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase); for (int i = 0; i < nc; i++) if (!nomes.ContainsKey(md.colunas[i].nome)) nomes[md.colunas[i].nome] = i;
        var larg = md.colunas.Select(c => (int)Math.Max(c.tipo == "dinheiro" ? 16 : c.tipo == "data" ? 13 : c.tipo == "numero" ? 12 : 11, c.nome.Length * 1.2 + 6)).ToArray(); var soma = new double[nc];
        var sb = new StringBuilder();
        sb.Append("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><worksheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\">");
        sb.Append("<sheetViews><sheetView workbookViewId=\"0\" showGridLines=\"1\"><pane ySplit=\"2\" topLeftCell=\"A3\" activePane=\"bottomLeft\" state=\"frozen\"/><selection pane=\"bottomLeft\" activeCell=\"A3\" sqref=\"A3\"/></sheetView></sheetViews><sheetFormatPr defaultRowHeight=\"15\"/>");
        var linhasXml = new StringBuilder();
        linhasXml.Append("<row r=\"1\" ht=\"24\" customHeight=\"1\"><c r=\"A1\" t=\"inlineStr\" s=\"1\"><is><t>" + X(md.titulo) + "</t></is></c></row>");
        linhasXml.Append("<row r=\"2\" ht=\"20\" customHeight=\"1\">"); for (int i = 0; i < nc; i++) linhasXml.Append("<c r=\"" + Letra(i) + "2\" t=\"inlineStr\" s=\"2\"><is><t>" + X(md.colunas[i].nome) + "</t></is></c>"); linhasXml.Append("</row>");
        for (int li = 0; li < md.linhas.Count; li++)
        {
            int r = primeira + li; var linha = md.linhas[li]; linhasXml.Append("<row r=\"" + r + "\">");
            for (int i = 0; i < nc; i++)
            {
                var c = md.colunas[i]; string rf = Letra(i) + r; object v = i < linha.Count ? linha[i] : null; int s = Estilo(c.tipo, false);
                string formula = Formula(c.formula, nomes, r);
                if (formula != null) { linhasXml.Append("<c r=\"" + rf + "\" s=\"" + s + "\"><f>" + X(formula) + "</f></c>"); continue; }
                double n;
                if (v == null || Convert.ToString(v, Inv).Trim() == "") { linhasXml.Append("<c r=\"" + rf + "\" s=\"" + s + "\"/>"); continue; }
                if (c.tipo == "data" && Data(v, out n) || c.tipo == "hora" && Hora(v, out n) || (c.tipo == "numero" || c.tipo == "dinheiro" || c.tipo == "inteiro" || c.tipo == "porcentagem") && Numero(v, out n))
                {
                    if (c.tipo == "porcentagem" && n > 1 && n <= 100 && !Convert.ToString(v, Inv).Contains("%")) n /= 100; linhasXml.Append("<c r=\"" + rf + "\" s=\"" + s + "\"><v>" + n.ToString("R", Inv) + "</v></c>");
                    if (c.tipo == "dinheiro" || c.tipo == "numero" || c.tipo == "inteiro") { soma[i] += Math.Abs(n); larg[i] = Math.Max(larg[i], soma[i].ToString("#,0.00", Inv).Length + (c.tipo == "dinheiro" ? 6 : 3)); } // cabe o total ("R$ 1.200,00", sem ####)
                }
                else { string t = Convert.ToString(v, Inv); linhasXml.Append("<c r=\"" + rf + "\" t=\"inlineStr\" s=\"3\"><is><t xml:space=\"preserve\">" + X(t) + "</t></is></c>"); larg[i] = Math.Max(larg[i], Math.Min(50, t.Length + 2)); }
                if (c.tipo == "data") larg[i] = Math.Max(larg[i], 12);
            }
            linhasXml.Append("</row>");
        }
        if (temTotal)
        {
            int r = ultima + 1; linhasXml.Append("<row r=\"" + r + "\" ht=\"18\" customHeight=\"1\">"); bool soMedia = md.colunas.Where(c => c.total).All(c => c.media);
            for (int i = 0; i < nc; i++)
            {
                var c = md.colunas[i]; string rf = Letra(i) + r;
                if (i == 0 && !c.total) { linhasXml.Append("<c r=\"" + rf + "\" t=\"inlineStr\" s=\"10\"><is><t>" + (soMedia ? "Média" : "Total") + "</t></is></c>"); continue; }
                if (c.total) linhasXml.Append("<c r=\"" + rf + "\" s=\"" + (c.media && c.tipo == "porcentagem" ? 8 : Estilo(c.media && c.tipo == "inteiro" ? "numero" : c.tipo, true)) + "\"><f>" + (c.media ? "AVERAGE(" : "SUM(") + Letra(i) + primeira + ":" + Letra(i) + ultima + ")</f></c>");
                else linhasXml.Append("<c r=\"" + rf + "\" s=\"10\"/>");
            }
            linhasXml.Append("</row>");
        }
        sb.Append("<cols>"); for (int i = 0; i < nc; i++) sb.Append("<col min=\"" + (i + 1) + "\" max=\"" + (i + 1) + "\" width=\"" + larg[i] + "\" customWidth=\"1\"/>"); sb.Append("</cols>");
        sb.Append("<sheetData>").Append(linhasXml).Append("</sheetData>");
        string fim = Letra(nc - 1) + Math.Max(2, ultima);
        if (md.linhas.Count > 0) sb.Append("<autoFilter ref=\"A2:" + fim + "\"/>");
        if (nc > 1) sb.Append("<mergeCells count=\"1\"><mergeCell ref=\"A1:" + Letra(nc - 1) + "1\"/></mergeCells>");
        sb.Append("<pageMargins left=\"0.7\" right=\"0.7\" top=\"0.75\" bottom=\"0.75\" header=\"0.3\" footer=\"0.3\"/></worksheet>");

        string aba = Regex.Replace(md.titulo, @"[\[\]:*?/\\']", " ").Trim(); if (aba.Length > 31) aba = aba.Substring(0, 31).Trim(); if (aba == "") aba = "Planilha";
        string livro = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><workbook xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><bookViews><workbookView/></bookViews><sheets><sheet name=\"" + X(aba) + "\" sheetId=\"1\" r:id=\"rId1\"/></sheets>"
            + (md.linhas.Count > 0 ? "<definedNames><definedName name=\"_xlnm._FilterDatabase\" localSheetId=\"0\" hidden=\"1\">'" + X(aba.Replace("'", "''")) + "'!$A$2:$" + Letra(nc - 1) + "$" + Math.Max(2, ultima) + "</definedName></definedNames>" : "")
            + "<calcPr calcId=\"191029\" fullCalcOnLoad=\"1\"/></workbook>";


        if (File.Exists(arquivo)) File.Delete(arquivo);
        using (var pk = Package.Open(arquivo, FileMode.Create))
        {
            var uLivro = new Uri("/xl/workbook.xml", UriKind.Relative); var uAba = new Uri("/xl/worksheets/sheet1.xml", UriKind.Relative); var uEst = new Uri("/xl/styles.xml", UriKind.Relative);
            var pl = pk.CreatePart(uLivro, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet.main+xml", CompressionOption.Normal); Grava(pl, livro);
            var pa = pk.CreatePart(uAba, "application/vnd.openxmlformats-officedocument.spreadsheetml.worksheet+xml", CompressionOption.Normal); Grava(pa, sb.ToString());
            var pe = pk.CreatePart(uEst, "application/vnd.openxmlformats-officedocument.spreadsheetml.styles+xml", CompressionOption.Normal); Grava(pe, Estilos);
            pk.CreateRelationship(uLivro, TargetMode.Internal, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument", "rId1");
            pl.CreateRelationship(new Uri("worksheets/sheet1.xml", UriKind.Relative), TargetMode.Internal, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/worksheet", "rId1");
            pl.CreateRelationship(new Uri("styles.xml", UriKind.Relative), TargetMode.Internal, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles", "rId2");
            pk.PackageProperties.Title = md.titulo; pk.PackageProperties.Creator = "Íris"; pk.PackageProperties.Created = DateTime.Now;
        }
    }
    // 14 a 18: campos amarelos (dinheiro, porcentagem, inteiro, texto, mês); 19 observação; 20 a 22: linhas mês a mês (número, mês, dinheiro); 23 mês com borda
    static readonly string Estilos = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><styleSheet xmlns=\"http://schemas.openxmlformats.org/spreadsheetml/2006/main\">" +
            "<numFmts count=\"4\"><numFmt numFmtId=\"164\" formatCode=\"&quot;R$&quot;\\ #,##0.00\"/><numFmt numFmtId=\"165\" formatCode=\"dd/mm/yyyy\"/><numFmt numFmtId=\"166\" formatCode=\"hh:mm\"/><numFmt numFmtId=\"167\" formatCode=\"mm/yyyy\"/></numFmts>" +
            "<fonts count=\"5\"><font><sz val=\"11\"/><name val=\"Calibri\"/><family val=\"2\"/></font><font><b/><sz val=\"11\"/><name val=\"Calibri\"/><family val=\"2\"/></font><font><b/><sz val=\"15\"/><color rgb=\"FF1F4E78\"/><name val=\"Calibri\"/><family val=\"2\"/></font><font><b/><sz val=\"11\"/><color rgb=\"FFFFFFFF\"/><name val=\"Calibri\"/><family val=\"2\"/></font><font><sz val=\"10\"/><color rgb=\"FF6B6B6B\"/><name val=\"Calibri\"/><family val=\"2\"/></font></fonts>" +
            "<fills count=\"5\"><fill><patternFill patternType=\"none\"/></fill><fill><patternFill patternType=\"gray125\"/></fill><fill><patternFill patternType=\"solid\"><fgColor rgb=\"FF1F4E78\"/><bgColor indexed=\"64\"/></patternFill></fill><fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFDDEBF7\"/><bgColor indexed=\"64\"/></patternFill></fill><fill><patternFill patternType=\"solid\"><fgColor rgb=\"FFFFF2CC\"/><bgColor indexed=\"64\"/></patternFill></fill></fills>" +
            "<borders count=\"2\"><border><left/><right/><top/><bottom/><diagonal/></border><border><left style=\"thin\"><color rgb=\"FFBFBFBF\"/></left><right style=\"thin\"><color rgb=\"FFBFBFBF\"/></right><top style=\"thin\"><color rgb=\"FFBFBFBF\"/></top><bottom style=\"thin\"><color rgb=\"FFBFBFBF\"/></bottom><diagonal/></border></borders>" +
            "<cellStyleXfs count=\"1\"><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\"/></cellStyleXfs><cellXfs count=\"24\">" +
            "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\"/>" +
            "<xf numFmtId=\"0\" fontId=\"2\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyFont=\"1\"/>" +
            "<xf numFmtId=\"0\" fontId=\"3\" fillId=\"2\" borderId=\"1\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"center\" vertical=\"center\" wrapText=\"1\"/></xf>" +
            "<xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyBorder=\"1\"/>" +
            "<xf numFmtId=\"4\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyBorder=\"1\"/>" +
            "<xf numFmtId=\"164\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyBorder=\"1\"/>" +
            "<xf numFmtId=\"165\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"center\"/></xf>" +
            "<xf numFmtId=\"166\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"center\"/></xf>" +
            "<xf numFmtId=\"10\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyBorder=\"1\"/>" +
            "<xf numFmtId=\"3\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyBorder=\"1\"/>" +
            "<xf numFmtId=\"0\" fontId=\"1\" fillId=\"3\" borderId=\"1\" xfId=\"0\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\"/>" +
            "<xf numFmtId=\"4\" fontId=\"1\" fillId=\"3\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\"/>" +
            "<xf numFmtId=\"164\" fontId=\"1\" fillId=\"3\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\"/>" +
            "<xf numFmtId=\"3\" fontId=\"1\" fillId=\"3\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\"/>" +
            "<xf numFmtId=\"164\" fontId=\"1\" fillId=\"4\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\"/><xf numFmtId=\"10\" fontId=\"1\" fillId=\"4\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\"/><xf numFmtId=\"3\" fontId=\"1\" fillId=\"4\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\"/><xf numFmtId=\"0\" fontId=\"1\" fillId=\"4\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"right\"/></xf><xf numFmtId=\"167\" fontId=\"1\" fillId=\"4\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"right\"/></xf><xf numFmtId=\"0\" fontId=\"4\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\"/><xf numFmtId=\"0\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"center\"/></xf><xf numFmtId=\"167\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"center\"/></xf><xf numFmtId=\"164\" fontId=\"0\" fillId=\"0\" borderId=\"0\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\"/><xf numFmtId=\"167\" fontId=\"0\" fillId=\"0\" borderId=\"1\" xfId=\"0\" applyNumberFormat=\"1\" applyFont=\"1\" applyFill=\"1\" applyBorder=\"1\" applyAlignment=\"1\"><alignment horizontal=\"right\"/></xf></cellXfs><cellStyles count=\"1\"><cellStyle name=\"Normal\" xfId=\"0\" builtinId=\"0\"/></cellStyles></styleSheet>";
    // "[Quantidade]*[Preço unitário]" -> "C3*D3". Só deixa número, coluna e + - * / ( ): nada de função perigosa.
    static string Formula(string f, Dictionary<string, int> nomes, int linha)
    {
        if (string.IsNullOrWhiteSpace(f)) return null; bool falhou = false;
        string r = Regex.Replace(f, @"\[([^\]]+)\]", m => { int i; if (nomes.TryGetValue(m.Groups[1].Value.Trim(), out i)) return Letra(i) + linha; falhou = true; return "0"; });
        r = r.Replace(",", ".").Replace(" ", "");
        if (falhou || !Regex.IsMatch(r, @"^[-+*/()0-9.A-Z]+$") || Regex.IsMatch(r, @"[A-Z]{3,}|[A-Z]+(?![A-Z\d])") || !Regex.IsMatch(r, @"[-+*/]") || !Regex.IsMatch(r, @"[A-Z]\d")) return null;
        return r;
    }
    static void Grava(PackagePart p, string xml) { using (var s = p.GetStream(FileMode.Create, FileAccess.Write)) { var b = new UTF8Encoding(false).GetBytes(xml); s.Write(b, 0, b.Length); } }

    // ---------- documento do Word ----------
    const string SistemaTexto = "Você escreve documentos em português do Brasil, claros e bem organizados, prontos para colocar no Word. " +
        "Formato: a primeira linha é o título começando com '# '. Use '## ' para seções, '- ' para itens de lista e **negrito** quando ajudar. " +
        "Sem comentários antes ou depois do texto, sem cercas de código. Não invente dados pessoais de verdade (use [nome], [data] para o que a pessoa vai preencher). " +
        "Compare coisas em tabela: | Coluna | Coluna |, com uma linha | --- | --- | depois do cabeçalho. " +
        "Tamanho: o suficiente para o pedido: uma carta curta tem 3 parágrafos; um trabalho ou relatório tem de 4 a 6 seções, cada uma com 2 parágrafos completos. Só escreva fatos bem conhecidos; na dúvida, não use número, data nem citação.";
    public static string Documento(string assunto, Action<string> aviso)
    {
        string texto = null, titulo = assunto == "" ? "Documento" : Titulo(assunto);
        if (assunto != "")
        {
            if (aviso != null) aviso("Escrevendo o documento: " + assunto + "…");
            texto = Pede(SistemaTexto, "Hoje é " + DateTime.Now.ToString("d 'de' MMMM 'de' yyyy", new CultureInfo("pt-BR")) + ". Escreva: " + assunto, 2800);
            if (texto != null) texto = Regex.Replace(texto.Trim(), @"^```\w*\s*|\s*```$", "");
        }
        bool semIa = string.IsNullOrWhiteSpace(texto);
        if (semIa) texto = "# " + titulo + "\n" + Esqueleto(assunto);
        var m = Regex.Match(texto, @"^\s*#\s+(.+)$", RegexOptions.Multiline); if (m.Success) titulo = m.Groups[1].Value.Trim().Trim('*');
        string arquivo = Livre(titulo, ".docx");
        try { EscreveDocx(arquivo, texto); } catch (Exception e) { return "Não consegui criar o documento: " + e.Message; }
        Abre(arquivo);
        int pal = Regex.Matches(Regex.Replace(texto, @"[#*\-]", " "), @"\w+").Count;
        return "Criei o documento “" + titulo + "”" + (semIa ? (assunto == "" ? "" : " com as partes para você preencher (a IA não respondeu)") : " com " + pal + " palavras") + ". " + Onde(arquivo);
    }
    static string Titulo(string assunto)
    {
        string t = Regex.Replace(assunto, @"^((sobre|falando sobre|falando de|explicando|contando|de|do|da|o|a|os|as|meu|minha|meus|minhas)\s+)+", "", RegexOptions.IgnoreCase).Trim();
        return t.Length == 0 ? "Documento" : char.ToUpper(t[0]) + t.Substring(1);
    }
    // Sem a IA: as partes certas para cada tipo de documento, para ele preencher.
    static string Esqueleto(string assunto)
    {
        string a = Cerebro.Limpa(assunto);
        if (a == "") return "";
        if (Regex.IsMatch(a, @"^carta\b|\boficio\b|\brequerimento\b")) return "[Cidade], [data]\n\nPrezado(a) [nome],\n\n[Escreva aqui o motivo da carta.]\n\n[Escreva aqui o pedido ou os detalhes.]\n\nAtenciosamente,\n\n[Seu nome]";
        if (Regex.IsMatch(a, @"curriculo")) return "## Dados pessoais\n[Nome] • [Cidade] • [Telefone] • [E-mail]\n## Objetivo\n[Cargo ou área que você procura.]\n## Formação\n- [Curso], [Instituição] ([ano])\n## Experiência\n- [Cargo], [Empresa] ([início] a [fim]): [o que você fazia]\n## Habilidades\n- [Habilidade]\n## Idiomas\n- [Idioma]: [nível]";
        if (Regex.IsMatch(a, @"relatorio")) return "## Resumo\n[Em poucas linhas, o que aconteceu.]\n## Dados\n[Os números e fatos.]\n## Análise\n[O que os dados mostram.]\n## Próximos passos\n- [Ação]";
        if (Regex.IsMatch(a, @"\bata\b")) return "**Data:** [data]  **Local:** [local]\n**Participantes:** [nomes]\n## Assuntos\n- [Assunto]\n## Decisões\n- [Decisão]\n## Próximos passos\n- [Responsável]: [tarefa] até [data]";
        return "## Introdução\n[Escreva aqui a introdução.]\n## Desenvolvimento\n[Escreva aqui o conteúdo principal.]\n## Conclusão\n[Escreva aqui a conclusão.]";
    }
    static string Runs(string linha)
    {
        var sb = new StringBuilder(); var partes = Regex.Split(linha, @"(\*\*[^*]+\*\*)");
        foreach (string p in partes)
        {
            if (p == "") continue; bool neg = p.StartsWith("**") && p.EndsWith("**") && p.Length > 4; string t = neg ? p.Substring(2, p.Length - 4) : p;
            sb.Append("<w:r>" + (neg ? "<w:rPr><w:b/></w:rPr>" : "") + "<w:t xml:space=\"preserve\">" + X(t) + "</w:t></w:r>");
        }
        return sb.ToString();
    }
    const string Wns = "xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\"";
    const string Rodape = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><w:ftr " + Wns + "><w:p><w:pPr><w:jc w:val=\"right\"/></w:pPr><w:r><w:rPr><w:color w:val=\"7F7F7F\"/><w:sz w:val=\"20\"/></w:rPr><w:fldChar w:fldCharType=\"begin\"/></w:r><w:r><w:rPr><w:color w:val=\"7F7F7F\"/><w:sz w:val=\"20\"/></w:rPr><w:instrText xml:space=\"preserve\"> PAGE </w:instrText></w:r><w:r><w:fldChar w:fldCharType=\"separate\"/></w:r><w:r><w:rPr><w:color w:val=\"7F7F7F\"/><w:sz w:val=\"20\"/></w:rPr><w:t>1</w:t></w:r><w:r><w:fldChar w:fldCharType=\"end\"/></w:r></w:p></w:ftr>";
    // Listas de verdade do Word: a 1 é de bolinha; cada lista numerada tem a sua, para começar do 1.
    static string Listas(int numeradas)
    {
        Func<int, string, string, string> ab = (id, fmt, tx) => "<w:abstractNum w:abstractNumId=\"" + id + "\"><w:multiLevelType w:val=\"singleLevel\"/><w:lvl w:ilvl=\"0\"><w:start w:val=\"1\"/><w:numFmt w:val=\"" + fmt + "\"/><w:lvlText w:val=\"" + tx + "\"/><w:lvlJc w:val=\"left\"/><w:pPr><w:ind w:left=\"567\" w:hanging=\"340\"/></w:pPr><w:rPr><w:b/><w:color w:val=\"E8803A\"/></w:rPr></w:lvl></w:abstractNum>";
        var s = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><w:numbering " + Wns + ">" + ab(0, "bullet", "•") + ab(1, "decimal", "%1.") + "<w:num w:numId=\"1\"><w:abstractNumId w:val=\"0\"/></w:num>"); for (int i = 1; i <= numeradas; i++) s.Append("<w:num w:numId=\"" + (i + 1) + "\"><w:abstractNumId w:val=\"1\"/><w:lvlOverride w:ilvl=\"0\"><w:startOverride w:val=\"1\"/></w:lvlOverride></w:num>"); return s + "</w:numbering>";
    }
    static string Tabela(List<string[]> t)
    {
        int n = t.Max(x => x.Length), w = 9071 / n; Func<string, string> bd = l => "<w:" + l + " w:val=\"single\" w:sz=\"4\" w:space=\"0\" w:color=\"BFBFBF\"/>"; var s = new StringBuilder("<w:tbl><w:tblPr><w:tblW w:w=\"" + w * n + "\" w:type=\"dxa\"/><w:tblBorders>" + bd("top") + bd("left") + bd("bottom") + bd("right") + bd("insideH") + bd("insideV") + "</w:tblBorders><w:tblLayout w:type=\"fixed\"/><w:tblCellMar><w:left w:w=\"115\" w:type=\"dxa\"/><w:right w:w=\"115\" w:type=\"dxa\"/></w:tblCellMar></w:tblPr><w:tblGrid>" + string.Concat(Enumerable.Repeat("<w:gridCol w:w=\"" + w + "\"/>", n)) + "</w:tblGrid>");
        for (int i = 0; i < t.Count; i++) { s.Append("<w:tr><w:trPr><w:cantSplit/>" + (i == 0 ? "<w:tblHeader/>" : "") + "</w:trPr>"); for (int k = 0; k < n; k++) { string x = k < t[i].Length ? t[i][k] : ""; s.Append("<w:tc><w:tcPr><w:tcW w:w=\"" + w + "\" w:type=\"dxa\"/>" + (i == 0 ? "<w:shd w:val=\"clear\" w:color=\"auto\" w:fill=\"1F4E78\"/>" : i % 2 == 0 ? "<w:shd w:val=\"clear\" w:color=\"auto\" w:fill=\"F2F6FA\"/>" : "") + "<w:vAlign w:val=\"center\"/></w:tcPr><w:p><w:pPr><w:pStyle w:val=\"Celula\"/></w:pPr>" + (i == 0 ? "<w:r><w:rPr><w:b/><w:color w:val=\"FFFFFF\"/></w:rPr><w:t xml:space=\"preserve\">" + X(x.Replace("**", "")) + "</w:t></w:r>" : Runs(x)) + "</w:p></w:tc>"); } s.Append("</w:tr>"); }
        return s + "</w:tbl><w:p/>";
    }
    public static void EscreveDocx(string arquivo, string texto)
    {
        var corpo = new StringBuilder(); bool primeiro = true; var tab = new List<string[]>(); int numLista = 0; bool emNumero = false; Action fechaTab = () => { if (tab.Count > 0) corpo.Append(Tabela(tab)); tab.Clear(); };
        foreach (string l0 in (texto ?? "").Replace("\r", "").Split('\n'))
        {
            string l = l0.TrimEnd(); if (l.Trim() == "") { fechaTab(); continue; } Match m;
            if (Regex.IsMatch(l, @"^\s*(?:[-*_]\s*){3,}$") || Regex.IsMatch(l, @"^\s*\|?\s*:?-{2,}:?\s*(\|\s*:?-{2,}:?\s*)*\|?\s*$")) continue; // "---" (linha do markdown) e a linha de traços das tabelas: no Word não aparecem
            if (Regex.IsMatch(l, @"^\s*\|.*\|\s*$")) { tab.Add(l.Trim().Trim('|').Split('|').Select(x => x.Trim()).ToArray()); primeiro = false; continue; } fechaTab(); bool num = Regex.IsMatch(l, @"^\s*\d+[.)]\s"); if (num && !emNumero) numLista++; emNumero = num;
            if ((m = Regex.Match(l, @"^\s*#\s+(.+)$")).Success && primeiro) corpo.Append("<w:p><w:pPr><w:pStyle w:val=\"Title\"/></w:pPr>" + Runs(m.Groups[1].Value.Trim().Trim('*')) + "</w:p>");
            else if ((m = Regex.Match(l, @"^\s*#{1,2}\s+(.+)$")).Success) corpo.Append("<w:p><w:pPr><w:pStyle w:val=\"Heading1\"/></w:pPr>" + Runs(m.Groups[1].Value.Trim().Trim('*')) + "</w:p>");
            else if ((m = Regex.Match(l, @"^\s*#{3,}\s+(.+)$")).Success) corpo.Append("<w:p><w:pPr><w:pStyle w:val=\"Heading2\"/></w:pPr>" + Runs(m.Groups[1].Value.Trim().Trim('*')) + "</w:p>");
            else if ((m = Regex.Match(l, @"^\s*(?:[-*•]|\d+[.)])\s+(.+)$")).Success) corpo.Append("<w:p><w:pPr><w:pStyle w:val=\"Lista\"/><w:numPr><w:ilvl w:val=\"0\"/><w:numId w:val=\"" + (num ? numLista + 1 : 1) + "\"/></w:numPr></w:pPr>" + Runs(m.Groups[1].Value.Trim()) + "</w:p>");
            else corpo.Append("<w:p>" + Runs(l.Trim()) + "</w:p>");
            primeiro = false;
        }
        fechaTab(); if (corpo.Length == 0) corpo.Append("<w:p/>");
        string doc = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><w:document xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\" xmlns:r=\"http://schemas.openxmlformats.org/officeDocument/2006/relationships\"><w:body>" + corpo +
            "<w:sectPr><w:footerReference w:type=\"default\" r:id=\"rId3\"/><w:pgSz w:w=\"11906\" w:h=\"16838\"/><w:pgMar w:top=\"1701\" w:right=\"1134\" w:bottom=\"1134\" w:left=\"1701\" w:header=\"708\" w:footer=\"708\" w:gutter=\"0\"/></w:sectPr></w:body></w:document>";
        string estilos = "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><w:styles xmlns:w=\"http://schemas.openxmlformats.org/wordprocessingml/2006/main\">" +
            "<w:docDefaults><w:rPrDefault><w:rPr><w:rFonts w:ascii=\"Calibri\" w:hAnsi=\"Calibri\" w:eastAsia=\"Calibri\" w:cs=\"Calibri\"/><w:sz w:val=\"24\"/><w:szCs w:val=\"24\"/><w:lang w:val=\"pt-BR\" w:eastAsia=\"en-US\" w:bidi=\"ar-SA\"/></w:rPr></w:rPrDefault><w:pPrDefault><w:pPr><w:spacing w:after=\"160\" w:line=\"312\" w:lineRule=\"auto\"/></w:pPr></w:pPrDefault></w:docDefaults>" +
            "<w:style w:type=\"paragraph\" w:default=\"1\" w:styleId=\"Normal\"><w:name w:val=\"Normal\"/><w:qFormat/><w:pPr><w:jc w:val=\"both\"/></w:pPr></w:style>" +
            "<w:style w:type=\"paragraph\" w:styleId=\"Title\"><w:name w:val=\"Title\"/><w:basedOn w:val=\"Normal\"/><w:next w:val=\"Normal\"/><w:qFormat/><w:pPr><w:jc w:val=\"left\"/><w:pBdr><w:bottom w:val=\"single\" w:sz=\"12\" w:space=\"8\" w:color=\"E8803A\"/></w:pBdr><w:spacing w:after=\"320\"/></w:pPr><w:rPr><w:b/><w:color w:val=\"1F4E78\"/><w:sz w:val=\"44\"/><w:szCs w:val=\"44\"/></w:rPr></w:style>" +
            "<w:style w:type=\"paragraph\" w:styleId=\"Heading1\"><w:name w:val=\"heading 1\"/><w:basedOn w:val=\"Normal\"/><w:next w:val=\"Normal\"/><w:qFormat/><w:pPr><w:keepNext/><w:jc w:val=\"left\"/><w:spacing w:before=\"320\" w:after=\"120\"/><w:outlineLvl w:val=\"0\"/></w:pPr><w:rPr><w:b/><w:color w:val=\"2E74B5\"/><w:sz w:val=\"30\"/><w:szCs w:val=\"30\"/></w:rPr></w:style>" +
            "<w:style w:type=\"paragraph\" w:styleId=\"Heading2\"><w:name w:val=\"heading 2\"/><w:basedOn w:val=\"Normal\"/><w:next w:val=\"Normal\"/><w:qFormat/><w:pPr><w:keepNext/><w:jc w:val=\"left\"/><w:spacing w:before=\"240\" w:after=\"80\"/><w:outlineLvl w:val=\"1\"/></w:pPr><w:rPr><w:b/><w:color w:val=\"2E74B5\"/><w:sz w:val=\"26\"/><w:szCs w:val=\"26\"/></w:rPr></w:style>" +
            "<w:style w:type=\"paragraph\" w:styleId=\"Lista\"><w:name w:val=\"Lista com marcadores\"/><w:basedOn w:val=\"Normal\"/><w:qFormat/><w:pPr><w:spacing w:after=\"80\"/><w:ind w:left=\"567\" w:hanging=\"283\"/><w:jc w:val=\"left\"/></w:pPr></w:style>" +
            "<w:style w:type=\"paragraph\" w:styleId=\"Celula\"><w:name w:val=\"Texto da tabela\"/><w:basedOn w:val=\"Normal\"/><w:qFormat/><w:pPr><w:spacing w:before=\"60\" w:after=\"60\" w:line=\"240\" w:lineRule=\"auto\"/><w:jc w:val=\"left\"/></w:pPr><w:rPr><w:sz w:val=\"22\"/><w:szCs w:val=\"22\"/></w:rPr></w:style>" +
            "</w:styles>";
        if (File.Exists(arquivo)) File.Delete(arquivo);
        using (var pk = Package.Open(arquivo, FileMode.Create))
        {
            var uDoc = new Uri("/word/document.xml", UriKind.Relative); var uEst = new Uri("/word/styles.xml", UriKind.Relative);
            var pd = pk.CreatePart(uDoc, "application/vnd.openxmlformats-officedocument.wordprocessingml.document.main+xml", CompressionOption.Normal); Grava(pd, doc);
            var pe = pk.CreatePart(uEst, "application/vnd.openxmlformats-officedocument.wordprocessingml.styles+xml", CompressionOption.Normal); Grava(pe, estilos);
            pk.CreateRelationship(uDoc, TargetMode.Internal, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/officeDocument", "rId1");
            pd.CreateRelationship(new Uri("styles.xml", UriKind.Relative), TargetMode.Internal, "http://schemas.openxmlformats.org/officeDocument/2006/relationships/styles", "rId1"); const string wt = "application/vnd.openxmlformats-officedocument.wordprocessingml.", wr = "http://schemas.openxmlformats.org/officeDocument/2006/relationships/";
            Grava(pk.CreatePart(new Uri("/word/numbering.xml", UriKind.Relative), wt + "numbering+xml", CompressionOption.Normal), Listas(numLista)); pd.CreateRelationship(new Uri("numbering.xml", UriKind.Relative), TargetMode.Internal, wr + "numbering", "rId2"); Grava(pk.CreatePart(new Uri("/word/footer1.xml", UriKind.Relative), wt + "footer+xml", CompressionOption.Normal), Rodape); pd.CreateRelationship(new Uri("footer1.xml", UriKind.Relative), TargetMode.Internal, wr + "footer", "rId3");
            var mt = Regex.Match(texto ?? "", @"^\s*#\s+(.+)$", RegexOptions.Multiline); pk.PackageProperties.Title = mt.Success ? mt.Groups[1].Value.Trim() : "Documento"; pk.PackageProperties.Creator = "Íris"; pk.PackageProperties.Created = DateTime.Now;
        }
    }
}
