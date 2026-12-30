// Procurar de verdade (Garimpo.cs): o que ela entende do pedido, o endereço já filtrado, a leitura dos resultados e a continuação. Nada abre e as páginas são de mentira.
// Com uma pasta no segundo argumento, lê também páginas reais gravadas (site.tsv: nome e endereço de cada link).
using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Text.RegularExpressions;
static class P
{
    static int certas, erradas; static void Ok(string o, bool c, string extra = "") { Console.WriteLine((c ? "ok   " : "FALHOU ") + o + (c || extra == "" ? "" : "  → " + extra)); if (c) certas++; else erradas++; }
    static string Dito(Acao a) { return a == null ? "nada" : a.Tipo + ":" + a.Alvo + (a.Num != 0 ? "#" + a.Num : ""); }
    static KeyValuePair<string, string> K(string n, string u) { return new KeyValuePair<string, string>(n, u); }
    static string Url(string alvo) { return Garimpo.Endereco(Garimpo.Ficha.De(alvo), new List<string>()); }
    static string Aviso(string alvo) { var l = new List<string>(); Garimpo.Endereco(Garimpo.Ficha.De(alvo), l); return string.Join(" ", l); }

    public static int Main(string[] a)
    {
        Environment.SetEnvironmentVariable("IRIS_SEM_IA", "1"); Cerebro.Carrega(AppDomain.CurrentDomain.BaseDirectory);
        // 1. o pedido em partes
        foreach (string x in new[] {
            "Íris, eu quero que você procure para mim vagas no LinkedIn de inteligência artificial postadas a menos de 30 horas=garimpo:linkedin|vagas|inteligência artificial|horas=30",
            "eu quero que você procure para mim vagas no LinkedIn de inteligência artificial postadas há menos de trinta horas.=garimpo:linkedin|vagas|inteligência artificial|horas=30",
            "procura vagas de analista de dados no LinkedIn em São Paulo remotas das últimas 24 horas=garimpo:linkedin|vagas|analista de dados|onde=São Paulo|modo=remoto|horas=24",
            "abre o LinkedIn e procura vagas de engenheiro de dados em Campinas=garimpo:linkedin|vagas|engenheiro de dados|onde=Campinas",
            "vagas de estágio em Marketing em Belo Horizonte=garimpo:linkedin|vagas|estágio em Marketing|onde=Belo Horizonte",
            "tem vaga de desenvolvedor Python remota pra Portugal?=garimpo:linkedin|vagas|desenvolvedor Python|onde=Portugal|modo=remoto",
            "me mostra as 5 melhores vagas de designer no Indeed das últimas 24 horas=garimpo:indeed|vagas|designer|horas=24|quantos=5",
            "procura um notebook gamer no Mercado Livre até 4 mil reais=garimpo:mercadolivre||notebook gamer|max=4000",
            "acha um iPhone 15 usado na OLX em Curitiba até 3.000 reais=garimpo:olx||iPhone 15 usado|onde=Curitiba|max=3000",
            "procura uma cadeira ergonômica na Amazon entre 500 e 900 reais=garimpo:amazon||cadeira ergonômica|min=500|max=900",
            "procura SSD de 1 TB no Mercado Livre de 200 a 400 reais=garimpo:mercadolivre||SSD de 1 TB|min=200|max=400",
            "procura no YouTube vídeos de machine learning postados essa semana com mais de 20 minutos=garimpo:youtube|videos|machine learning|horas=168|dura=2",
            "procura no GitHub projetos de assistente de voz em Python com mais de 500 estrelas=garimpo:github|projetos|assistente de voz|lingua=python|estrelas=500",
            "procura no Google Acadêmico artigos sobre modelos de linguagem publicados depois de 2024=garimpo:academico|artigos|modelos de linguagem|desde=2025",
            "busca notícias sobre a Selic das últimas 24 horas=garimpo:noticias|noticias|Selic|horas=24", "procura um carro na Webmotors até 50 mil=garimpo:webmotors||carro|max=50000",
            "procura voos de São Paulo para Lisboa em março=garimpo:voos|voos|voos de São Paulo para Lisboa em março", "pesquisa no reddit o que falam do RTX 3060 para IA=garimpo:reddit||RTX 3060 para IA",
            // o que continua como era
            "pesquisa bolo de cenoura=pesquisar:bolo de cenoura", "procura gatos no YouTube=youtube-busca:gatos", "abre o LinkedIn=site:linkedin.com", "eu consegui uma vaga de emprego=desconhecido:eu consegui uma vaga de emprego", "tem vaga no estacionamento?=desconhecido:tem vaga no estacionamento?",
            // sem site certo: ela lê e responde; com outro serviço depois: a IA encadeia
            "acha uma receita de bolo de cenoura sem glúten que fique pronta em menos de uma hora=investiga:acha uma receita de bolo de cenoura sem glúten que fique pronta em menos de uma hora#8", "procura notícias do Palmeiras e me manda um resumo por e-mail=desconhecido:procura notícias do Palmeiras e me manda um resumo por e-mail" })
        { int c = x.LastIndexOf(x.Contains("=garimpo:") ? "=garimpo:" : "="); string f = x.Substring(0, c), e = x.Substring(c + 1), r = Dito(Cerebro.Pedido(f)); Ok(f, r == e, r); }
        // 2. continuar
        Garimpo.Guarda(Garimpo.Ficha.De("linkedin|vagas|inteligência artificial|horas=30"), new List<Achado> { new Achado { Titulo = "A", Url = "https://a" }, new Achado { Titulo = "B", Url = "https://b" } });
        foreach (string x in new[] {
            "só as remotas=garimpo:linkedin|vagas|inteligência artificial|modo=remoto|horas=30", "agora em Curitiba=garimpo:linkedin|vagas|inteligência artificial|onde=Curitiba|horas=30", "e no Indeed?=garimpo:indeed|vagas|inteligência artificial|horas=30", "das últimas 24 horas=garimpo:linkedin|vagas|inteligência artificial|horas=24",
            "e de ciência de dados?=garimpo:linkedin|vagas|ciência de dados|horas=30", "só as remotas em São Paulo dessa semana=garimpo:linkedin|vagas|inteligência artificial|onde=São Paulo|modo=remoto|horas=168", "abre a segunda=garimpo:abre#2", "abre a última vaga=garimpo:abre#-1", "abre as duas primeiras=garimpo:abre-varias#2", "quais são as outras=nada", "as outras=garimpo:mais",
            "que horas são=nada", "aumenta o volume=nada", "e amanhã?=nada", "obrigado=nada", "abre o Spotify=nada", "toca uma música=nada", "e como tá o tempo?=nada", "muito bom=nada", "fecha essa aba=nada" })
        { int c = x.LastIndexOf(x.Contains("=garimpo:") ? "=garimpo:" : "="); string f = x.Substring(0, c), e = x.Substring(c + 1), r = Dito(Garimpo.Segue(f, true)); Ok("depois: " + f, r == e, r); }
        Ok("depois de outra coisa, só com o nome", Garimpo.Segue("abre a segunda", false) == null && Dito(Garimpo.Segue("abre a segunda vaga", false)) == "garimpo:abre#2" && Garimpo.Segue("só as remotas", false) == null);
        Garimpo.Guarda(Garimpo.Ficha.De("mercadolivre||notebook gamer|max=4000"), null); foreach (string x in new[] { "até 3 mil=garimpo:mercadolivre||notebook gamer|max=3000", "os mais baratos=garimpo:mercadolivre||notebook gamer|max=4000|ordem=barato", "e na Amazon?=garimpo:amazon||notebook gamer|max=4000" }) { int c = x.LastIndexOf("=garimpo:"); string r = Dito(Garimpo.Segue(x.Substring(0, c), true)); Ok("depois: " + x.Substring(0, c), r == x.Substring(c + 1), r); }
        // 3. o endereço
        foreach (string x in new[] {
            "linkedin|vagas|inteligência artificial|horas=30 https://www.linkedin.com/jobs/search/?keywords=intelig%C3%AAncia%20artificial&location=Brazil&f_TPR=r108000&sortBy=DD",
            "linkedin|vagas|designer|onde=Vitória|modo=remoto https://www.linkedin.com/jobs/search/?keywords=designer&location=Vit%C3%B3ria%2C%20Esp%C3%ADrito%20Santo%2C%20Brasil&f_WT=2&sortBy=R",
            "linkedin|vagas|designer|onde=São Paulo https://www.linkedin.com/jobs/search/?keywords=designer&location=S%C3%A3o%20Paulo%2C%20Brasil&sortBy=R",
            "mercadolivre||notebook gamer|max=4000|ordem=barato https://lista.mercadolivre.com.br/notebook-gamer_OrderId_PRICE_PriceRange_0-4000_NoIndex_True", "amazon||cadeira|min=500|max=900 https://www.amazon.com.br/s?k=cadeira&low-price=500&high-price=900",
            "olx||iPhone 15|onde=Curitiba|max=3000 https://www.olx.com.br/estado-pr?q=iPhone%2015&pe=3000&sf=1", "youtube|videos|machine learning|horas=168|dura=2 https://www.youtube.com/results?search_query=machine%20learning&sp=EgYIAxABGAI%3D", "youtube|videos|machine learning|horas=24 https://www.youtube.com/results?search_query=machine%20learning&sp=EgQIAhAB",
            "github|projetos|voz|lingua=python|estrelas=500 https://github.com/search?q=voz%20language%3Apython%20stars%3A%3E%3D500&type=repositories&s=stars&o=desc", "noticias|noticias|Selic|horas=24 https://www.google.com/search?q=Selic&tbs=qdr%3Ah24&tbm=nws", "webmotors||carro|max=50000 https://www.google.com/search?q=carro%20at%C3%A9%20R%24%2050000%20site%3Awebmotors.com.br" })
        { int c = x.LastIndexOf(" https://"); string r = Url(x.Substring(0, c)); Ok("endereço: " + x.Substring(0, c), r == x.Substring(c + 1), r); }
        Ok("avisa o que o site não filtra", Aviso("indeed|vagas|ia|horas=30").Contains("3 dias") && Aviso("youtube|videos|ia|horas=30").Contains("última semana") && Aviso("olx||moto|horas=24").Contains("não filtra por data") && Aviso("linkedin|vagas|ia|horas=30") == "");
        Ok("nada pessoal vai para o site", !Url(Garimpo.Entende("procura vagas de vendedor no LinkedIn joao@exemplo.com 11987654321", new Acao { Tipo = "pesquisar" }).Alvo).Contains("exemplo") && !Url(Garimpo.Entende("procura vagas de vendedor no LinkedIn joao@exemplo.com 11987654321", new Acao { Tipo = "pesquisar" }).Alvo).Contains("98765"));
        string conta = Garimpo.Conta(Garimpo.Ficha.De("linkedin|vagas|inteligência artificial|horas=30")); Ok("conta o que entendeu", conta == "vagas de inteligência artificial no LinkedIn, no Brasil, das últimas 30 horas", conta);
        // 4. ler a página
        var pag = new List<KeyValuePair<string, string>> { K("Entrar", "https://www.linkedin.com/login"), K("Engenheiro de IA Engenheiro de IA com verificação", "https://www.linkedin.com/jobs/view/4454136356/?eBP=x"), K("Engenheiro de IA", "https://www.linkedin.com/jobs/view/4454136356/?trk=y"), K("Analista de BI Pleno Casa Azul Manaus, AM Seja um dos primeiros a se candidatar Há 1 hora", "https://br.linkedin.com/jobs/view/analista-de-bi-pleno-at-casa-azul-4454136399?position=1"), K("Vendedor de loja", "https://br.linkedin.com/jobs/view/vendedor-de-loja-at-loja-do-ze-4454136400"), K("Cientista de Dados", "https://br.linkedin.com/jobs/view/cientista-de-dados-at-banco-sul-4454136401"), K("Cientista de Dados", "https://br.linkedin.com/jobs/view/cientista-de-dados-at-banco-sul-4454136402"), K("Pessoa Engenheira de ML", "https://br.linkedin.com/jobs/view/pessoa-engenheira-de-ml-at-nuvem-4454136403") };
        var fi = Garimpo.Ficha.De("linkedin|vagas|inteligência artificial|horas=30"); var l = Garimpo.Colhe(pag, fi); string junto = string.Join(" / ", l.Select(x => x.Titulo + "·" + x.Trecho)); Ok("lê as vagas, uma de cada", junto == "Engenheiro de IA· / Analista de BI Pleno·Casa Azul / Vendedor de loja·Loja do Ze / Cientista de Dados·Banco Sul / Pessoa Engenheira de ML·Nuvem", junto);
        l = Garimpo.Colhe(new[] { K("Patrocinado", "https://www.amazon.com.br/sspa/click?u=1"), K("Cadeira ergonômica preta", "https://www.amazon.com.br/Cadeira/dp/B0FR5LSKGW/ref=sr_1"), K("274 classificações", "https://www.amazon.com.br/Cadeira/dp/B0FR5LSKGW/ref=sr_1"), K("R$ 503,40 R$ 529,90", "https://www.amazon.com.br/Cadeira/dp/B0FR5LSKGW/ref=sr_1") }, Garimpo.Ficha.De("amazon||cadeira")); Ok("lê o produto e o preço", l.Count == 1 && l[0].Titulo == "Cadeira ergonômica preta" && l[0].Trecho == "R$ 503,40", l.Count > 0 ? l[0].Titulo + l[0].Trecho : "");
        // 5. tudo junto
        var abriu = new List<string>(); int olhou = 0; Garimpo.Abre = abriu.Add; Garimpo.Espera = 1; Garimpo.Pagina = f => { olhou++; return olhou < 2 ? pag.Take(2).ToList() : pag; }; string perguntou = ""; Garimpo.Escolhe = (p, n) => { perguntou = p; return "{\"boas\":[1,5,4,99]}"; }; List<Achado> links; string fala = Garimpo.Faz(new Acao { Tipo = "garimpo", Alvo = fi.ToString() }, null, () => false, true, out links);
        Ok("abre, lê, escolhe e conta", abriu.Count == 1 && abriu[0].Contains("f_TPR=r108000") && links.Count == 5 && fala.StartsWith("Achei vagas de inteligência artificial no LinkedIn, no Brasil, das últimas 30 horas. As primeiras: Engenheiro de IA; Pessoa Engenheira de ML (Nuvem); Cientista de Dados (Banco Sul)."), fala); Ok("a IA só vê títulos", !perguntou.Contains("http"));
        fala = Garimpo.Faz(Garimpo.Segue("abre a segunda", true), null, () => false, true, out links); Ok("abre a segunda", abriu.Count == 2 && abriu[1].Contains("4454136403"), fala);
        Garimpo.Escolhe = (p, n) => null; Garimpo.Pagina = f => new List<KeyValuePair<string, string>>(); fala = Garimpo.Faz(new Acao { Tipo = "garimpo", Alvo = "indeed|vagas|ia|horas=30" }, null, () => false, true, out links); Ok("não leu nada: diz a verdade", fala.Contains("Não consegui ler") && !fala.Contains("Achei") && fala.Contains("3 dias"), fala);
        // 6. pela IA do computador
        Ok("pela IA", Dito(Garimpo.DaIa("linkedin", "vagas", "cozinheiro", "Santos", 24, 0, 0, "remotas")) == "garimpo:linkedin|vagas|cozinheiro|onde=Santos|modo=remoto|horas=24" && Dito(Garimpo.DaIa("", "vagas", "cozinheiro", "", 0, 0, 0, "")) == "garimpo:linkedin|vagas|cozinheiro" && Garimpo.DaIa("linkedin", "vagas", "", "", 0, 0, 0, "") == null, Dito(Garimpo.DaIa("linkedin", "vagas", "cozinheiro", "Santos", 24, 0, 0, "remotas")));
        if (a.Length > 1) foreach (string p in Directory.GetFiles(a[1], "*.tsv")) { var f = new Garimpo.Ficha { Site = Path.GetFileNameWithoutExtension(p), Coisa = p.Contains("linkedin") ? "vagas" : "", Assunto = "x" }; var r = Garimpo.Colhe(File.ReadAllLines(p).Select(x => x.Split('\t')).Where(x => x.Length > 1).Select(x => K(x[0], x[1])), f); Console.WriteLine("-- " + f.Site + ": " + r.Count); foreach (var x in r.Take(6)) Console.WriteLine("   " + x.Titulo + " · " + x.Trecho); }
        Console.WriteLine(certas + " certas, " + erradas + " erradas"); Environment.Exit(erradas); return erradas;
    }
}
