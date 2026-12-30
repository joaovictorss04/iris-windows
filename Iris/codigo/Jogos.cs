// Quiz e dicas de filme, série e livro com conteúdo fixo: a IA pequena errava fatos ("Tubarão" como filme leve, pergunta sem a resposta certa).
// Entende só diz o que foi pedido; quem muda o placar é Faz.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public static class Jogos
{
    static readonly Random sorte = new Random(); static DateTime quizEm = DateTime.MinValue, dicaEm = DateTime.MinValue; static string tema = "", coisa = "", estilo = ""; static int certas, feitas; static string[] atual; static string[] ordem;
    static readonly HashSet<string> usadas = new HashSet<string>();
    static bool Jogando { get { return atual != null && (DateTime.Now - quizEm).TotalSeconds < 240; } }
    static bool Dicando { get { return coisa != "" && (DateTime.Now - dicaEm).TotalSeconds < 180; } }
    static Acao A(string alvo) { return new Acao { Tipo = "vida", Alvo = "jogo|" + alvo }; }

    // tema|pergunta|certa|errada|errada
    static readonly string[][] Perguntas = @"historia|Em que ano o Brasil ficou independente de Portugal?|1822|1889|1500
historia|Quem proclamou a República no Brasil?|Marechal Deodoro|Dom Pedro II|Getúlio Vargas
historia|Em que ano a escravidão foi abolida no Brasil?|1888|1822|1930
historia|Em que ano terminou a Segunda Guerra Mundial?|1945|1918|1939
historia|Em que ano caiu o Muro de Berlim?|1989|1961|1975
historia|Que povo construiu Machu Picchu?|Incas|Maias|Astecas
historia|Quem foi o primeiro homem a pisar na Lua?|Neil Armstrong|Yuri Gagarin|Buzz Aldrin
historia|Qual foi a primeira capital do Brasil?|Salvador|Rio de Janeiro|São Paulo
historia|Em que país começou a Revolução Industrial?|Inglaterra|França|Alemanha
historia|Em que ano começou a Revolução Francesa?|1789|1822|1917
geografia|Qual é a capital da Austrália?|Camberra|Sydney|Melbourne
geografia|Qual é o maior país do mundo em território?|Rússia|Canadá|China
geografia|Qual é o maior oceano?|Pacífico|Atlântico|Índico
geografia|Em que continente fica o deserto do Saara?|África|Ásia|Oceania
geografia|Qual é o maior estado do Brasil?|Amazonas|Pará|Minas Gerais
geografia|Qual é a capital do Canadá?|Ottawa|Toronto|Vancouver
geografia|Qual é a montanha mais alta do mundo?|Everest|K2|Aconcágua
geografia|Que país tem o formato de uma bota?|Itália|Grécia|Portugal
ciencia|Qual planeta fica mais perto do Sol?|Mercúrio|Vênus|Marte
ciencia|Qual é o maior planeta do Sistema Solar?|Júpiter|Saturno|Terra
ciencia|Qual é o maior órgão do corpo humano?|Pele|Fígado|Pulmão
ciencia|Que gás as plantas absorvem para fazer fotossíntese?|Gás carbônico|Oxigênio|Hélio
ciencia|Quantos ossos tem um adulto?|206|180|300
ciencia|Qual destes animais é mamífero?|Baleia|Tubarão|Pinguim
ciencia|Quem criou a teoria da relatividade?|Einstein|Newton|Galileu
ciencia|Qual é o símbolo químico do ouro?|Au|Ag|Fe
cultura|Quem escreveu Dom Casmurro?|Machado de Assis|José de Alencar|Jorge Amado
cultura|Quem pintou a Mona Lisa?|Leonardo da Vinci|Michelangelo|Van Gogh
cultura|Quem dirigiu Titanic e Avatar?|James Cameron|Steven Spielberg|Christopher Nolan
cultura|Quem criou a Turma da Mônica?|Mauricio de Sousa|Ziraldo|Monteiro Lobato
cultura|Quem escreveu Romeu e Julieta?|Shakespeare|Camões|Victor Hugo
cultura|Qual é o nome do Homem de Ferro?|Tony Stark|Steve Rogers|Bruce Banner
cultura|Em que país nasceu o Super Mario?|Japão|Estados Unidos|Coreia do Sul
cultura|Quantos jogadores de cada time ficam em quadra no vôlei?|6|5|7".Replace("\r", "").Split('\n').Select(x => x.Split('|')).ToArray();

    // coisa|estilo|títulos
    static readonly string[][] Titulos = @"filme|leve|O Auto da Compadecida;Esqueceram de Mim;De Volta para o Futuro;Os Caça-Fantasmas;Minha Mãe é uma Peça
filme|acao|Mad Max: Estrada da Fúria;John Wick;Top Gun: Maverick;Gladiador;Homem de Ferro
filme|suspense|Ilha do Medo;Garota Exemplar;Corra!;Entre Facas e Segredos
filme|terror|Invocação do Mal;Um Lugar Silencioso;O Iluminado;It: A Coisa
filme|romance|Questão de Tempo;La La Land;Diário de uma Paixão;Orgulho e Preconceito
filme|ficcao|Interestelar;Matrix;A Chegada;Blade Runner 2049
filme|drama|À Procura da Felicidade;Cidade de Deus;Um Sonho de Liberdade;O Show de Truman
filme|animacao|Divertida Mente;Homem-Aranha no Aranhaverso;Shrek;Viva: A Vida é uma Festa;A Viagem de Chihiro
serie|leve|Brooklyn Nine-Nine;The Office;Friends;Eu, a Patroa e as Crianças
serie|suspense|Breaking Bad;Dark;Sherlock;Mindhunter
serie|ficcao|Black Mirror;The Mandalorian;Stranger Things
serie|acao|The Last of Us;The Boys;Demolidor
serie|drama|This Is Us;The Crown;Chernobyl
anime|leve|Spy x Family;One Punch Man;Haikyuu
anime|acao|Fullmetal Alchemist: Brotherhood;Demon Slayer;Jujutsu Kaisen
anime|suspense|Death Note;Monster;Steins;Gate
livro|leve|O Pequeno Príncipe;O Guia do Mochileiro das Galáxias;O Auto da Compadecida
livro|suspense|E Não Sobrou Nenhum;Garota Exemplar;O Silêncio dos Inocentes
livro|ficcao|1984;Duna;Admirável Mundo Novo
livro|acao|O Hobbit;Harry Potter e a Pedra Filosofal;Percy Jackson e o Ladrão de Raios
livro|drama|Dom Casmurro;Capitães da Areia;A Menina que Roubava Livros
livro|aprender|Sapiens;Hábitos Atômicos;O Homem Mais Rico da Babilônia".Replace("Steins;Gate", "Steins Gate").Replace("\r", "").Split('\n').Select(x => x.Split('|')).ToArray();

    static readonly string[][] Jeitos = { new[] { "leve", @"leves?|engracad[oa]s?|comedia|divertid[oa]s?|pra rir|para rir|feliz|tranquil[oa]" }, new[] { "acao", @"acao|aventura|luta|agitad[oa]|heroi|herois|fantasia" }, new[] { "suspense", @"suspense|misterio|tens[oa]|policial|crime|investigacao" }, new[] { "terror", @"terror|medo|assustador[a]?|horror" }, new[] { "romance", @"romance|romantic[oa]|amor" }, new[] { "ficcao", @"ficcao(?: cientifica)?|espaco|futuro|futurista" }, new[] { "drama", @"drama|dramatic[oa]|triste|emocionante|pra chorar|para chorar|classic[oa]" }, new[] { "animacao", @"animacao|desenho|infantil|pra crianca|para crianca|familia" }, new[] { "aprender", @"aprender|dinheiro|autoajuda|habitos|ciencia|conhecimento" } };
    static readonly Dictionary<string, string> Nomes = new Dictionary<string, string> { { "leve", "leve" }, { "acao", "de ação" }, { "suspense", "de suspense" }, { "terror", "de terror" }, { "romance", "de romance" }, { "ficcao", "de ficção" }, { "drama", "de drama" }, { "animacao", "de animação" }, { "aprender", "para aprender" } };
    static string Jeito_(string f) { foreach (var j in Jeitos) if (Regex.IsMatch(f, @"\b(?:" + j[1] + @")\b")) return j[0]; return ""; }

    public static Acao Entende(string frase)
    {
        string f = Regex.Replace(Cerebro.Limpa(frase), @"^(?:(?:iris|oi|ei|entao|agora|acho que e|acho que|eu acho que|e|eh|hum|ah(?= .)|por favor) )+(?=\S)", ""); if (f == "") return null; Match m;
        if (Regex.IsMatch(f, @"\b(?:quiz|perguntas e respostas|trivia)\b") && !Regex.IsMatch(f, @"\b(?:pesquisa|procura|abre|site|video|youtube|para|chega|sai|cancela|word|documento)\b") && f.Split(' ').Length <= 10) return A("comeca|" + (Regex.IsMatch(f, "historia") ? "historia" : Regex.IsMatch(f, "geografia") ? "geografia" : Regex.IsMatch(f, "ciencias?|biologia") ? "ciencia" : Regex.IsMatch(f, "cultura|cinema|filme|arte") ? "cultura" : ""));
        if (Regex.IsMatch(f, @"^(?:(?:vamos|bora|quero|joga|jogar|brinca|brincar|sabe|voce|de|um|uma|o|a|no|faz) )+(?:jogo da velha|jogo da forca|forca|stop|xadrez|dama|truco|verdade ou desafio)(?: comigo)?$")) return new Acao { Tipo = "fala", Alvo = "Esse eu ainda não sei jogar. Sei fazer quiz: diga “faz um quiz comigo”." };
        if (Regex.IsMatch(f, @"^(?:(?:vamos|bora|quero|joga|jogar|brinca|brincar|de|um|algum|alguma coisa) )+(?:jogo|brincar|jogar|jogo)(?: com voce| comigo)?$|^(?:joga|brinca) (?:alguma coisa )?comigo$")) return A("comeca|");
        if (Jogando)
        {
            if (Regex.IsMatch(f, @"^(?:chega|para|pare|parei|cansei|acabou|sai|encerra|termina|nao quero mais)(?: (?:de|o|do|com o|por hoje|jogar|brincar|quiz|jogo))*$|^(?:para|sai|cancela|encerra) (?:o |do )?(?:quiz|jogo)$")) return A("fim"); if (Regex.IsMatch(f, @"^(?:nao sei|sei la|pula|passa|proxima|proxima pergunta|pula essa|desisto)$")) return A("resposta|?"); if (Regex.IsMatch(f, @"^(?:repete|repete a pergunta|qual era a pergunta|como e|de novo)$")) return A("repete"); if (Regex.IsMatch(f, @"^(?:quantas (?:eu )?acertei|quanto ta o placar|placar|meus pontos)$")) return A("placar");
            if ((m = Regex.Match(f, @"^(?:(?:e )?(?:a )?(?:letra|alternativa|opcao|resposta)(?: e)?(?: a)? )?(?<l>a|ah|b|be|c|ce|se|primeira|segunda|terceira|um|dois|tres|1|2|3)$|^a (?<l>primeira|segunda|terceira|b|be|c|ce)$")).Success) { string l = m.Groups["l"].Value; bool escrita = ordem.Any(x => Cerebro.Limpa(x) == l); if (!escrita) return A("resposta|" + (Regex.IsMatch(l, "^(?:a|ah|primeira|um|1)$") ? 0 : Regex.IsMatch(l, "^(?:b|be|segunda|dois|2)$") ? 1 : 2)); }
            for (int i = 0; i < 3; i++) { string o = Cerebro.Limpa(ordem[i]); if (f == o || f.Split(' ').Length <= 7 && Regex.IsMatch(f, @"\b" + Regex.Escape(o) + @"\b") || o.Contains(" ") && f.Length > 4 && o.EndsWith(" " + f)) return A("resposta|" + i); }
        }
        if (!Regex.IsMatch(f, @"\b(?:youtube|videos?|netflix|abre|pesquisa|procura)\b") && f.Split(' ').Length <= 12 && ((m = Regex.Match(f, @"^(?:que|qual) (?<c>filme|serie|livro|anime)s? (?:bo[am] )?(?:e que )?(?:(?:eu|voce|posso|devo) )*(?:assisto|assistir|vejo|ver|leio|ler|recomenda|indica|me indica|me recomenda|sugere)\b")).Success || (m = Regex.Match(f, @"^(?:(?:me )?(?:indica|indique|recomenda|recomende|sugere|sugira|da uma dica de|escolhe)|quero (?:ver|assistir|ler)|to afim de (?:ver|ler))(?: ai)? (?:(?:um|uma|uns|umas|algum|alguma|a|\d+) )?(?:bo[amn]s? )?(?<c>filme|serie|livro|anime)s?(?: (?:pra|para|de|d[oa]|bo[amn]s?|mais|bem|que|leves?|legal|legais|engracad[oa]s?|divertid[oa]s?|romantic[oa]s?|triste)\b.*)?$")).Success)) return A("dica|" + m.Groups["c"].Value + "|" + Jeito_(f));
        if (Dicando) { if (Regex.IsMatch(f, @"^(?:outr[oa]s?|mais (?:um|uma|uns|umas|opcoes)|(?:me )?(?:da|indica|recomenda) (?:outr[oa]s?|mais)|ja (?:vi|assisti|li)(?: (?:esses?|essas?|todos|todas|tudo))?|nao gostei|nenhum(?:a)?(?: desses| dessas)?)(?: (?:filme|serie|livro|anime)s?)?$")) return A("dica|" + coisa + "|" + estilo); if (Regex.IsMatch(f, @"^(?:algo|alguma coisa|um|uma|prefiro|quero|de|mais|pode ser|coisa|agora)\b") && f.Split(' ').Length <= 6 && !Regex.IsMatch(f, @"\b(?:musica|som|volume|toca)\b") && Jeito_(f) != "") return A("dica|" + coisa + "|" + Jeito_(f)); if (f == Jeito_(f)) return A("dica|" + coisa + "|" + f); }
        return null;
    }

    static string Pergunta()
    {
        var l = Perguntas.Where(x => (tema == "" || x[0] == tema) && !usadas.Contains(x[1])).ToList(); if (l.Count == 0) { atual = null; return "Acabaram as minhas perguntas" + (tema == "" ? "" : " desse assunto") + ". " + Placar(); }
        atual = l[sorte.Next(l.Count)]; usadas.Add(atual[1]); ordem = atual.Skip(2).OrderBy(x => sorte.Next()).ToArray(); quizEm = DateTime.Now; return Escrita();
    }
    static string Escrita() { return atual[1] + " a) " + ordem[0] + "; b) " + ordem[1] + "; c) " + ordem[2] + "."; }
    static string Placar() { return "Você acertou " + certas + " de " + feitas + "."; }

    public static string Faz(string[] p) // p[0] = "jogo"
    {
        switch (p[1])
        {
            case "comeca": tema = p[2]; certas = feitas = 0; foreach (var q in Perguntas) if (tema == "" || q[0] == tema) usadas.Remove(q[1]); return "Valendo! " + Pergunta();
            case "fim": { atual = null; string s = Placar(); return feitas == 0 ? "Tudo bem, paramos por aqui." : "Paramos por aqui. " + s; }
            case "repete": if (atual == null) return "Não tem quiz agora."; quizEm = DateTime.Now; return Escrita(); case "placar": quizEm = DateTime.Now; return Placar();
            case "resposta": { if (atual == null) return "Não tem quiz agora. Diga “faz um quiz comigo”."; int n; bool ok = int.TryParse(p[2], out n) && ordem[n] == atual[2]; string certa = atual[2]; feitas++; if (ok) certas++; return (ok ? "Acertou! " : p[2] == "?" ? "Era " + certa + ". " : "Não foi dessa vez: era " + certa + ". ") + Pergunta(); }
            case "dica":
                {
                    coisa = p[2]; estilo = p[3]; dicaEm = DateTime.Now; var l = Titulos.Where(x => x[0] == coisa && (estilo == "" || x[1] == estilo)).ToList(); bool fem = coisa == "serie"; string nome = coisa == "serie" ? "série" : coisa;
                    if (l.Count == 0) return "Não tenho " + nome + " " + Nomes[estilo] + " na minha lista. Tente: " + string.Join(", ", Titulos.Where(x => x[0] == coisa).Select(x => Nomes[x[1]])) + ".";
                    Func<List<string[]>> livres = () => l.SelectMany(x => x[2].Split(';').Select(y => new[] { x[1], y })).Where(x => !usadas.Contains(coisa + x[1])).OrderBy(x => sorte.Next()).ToList(); var o = livres(); if (o.Count == 0) { foreach (var x in l) foreach (string y in x[2].Split(';')) usadas.Remove(coisa + y); return "Desse estilo eu já falei tudo o que conheço. Quer outro? Tenho: " + string.Join(", ", Titulos.Where(x => x[0] == coisa && x[1] != estilo).Select(x => Nomes[x[1]])) + "."; }
                    var e = estilo != "" ? o.Take(3).ToList() : o.GroupBy(x => x[0]).Take(3).Select(g => g.First()).ToList(); foreach (var x in e) usadas.Add(coisa + x[1]);
                    return (e.Count == 1 ? "Vai de " : "Escolhi: ") + string.Join("; ", e.Select(x => "“" + x[1] + "”" + (estilo == "" ? ", " + Nomes[x[0]] : ""))) + ". " + (estilo == "" ? "Quer algum estilo? Diga, por exemplo, “algo mais leve”." : "Se já conhece, diga “" + (fem ? "outra" : "outro") + "”.");
                }
        }
        return "Isso eu ainda não sei jogar.";
    }
    // Prova: cada linha é uma conversa, falas separadas por " | ". "=certa" responde certo.
    public static string Prova(string[] linhas)
    {
        var sb = new System.Text.StringBuilder(); foreach (string li in linhas.Where(x => x.Trim() != "")) { atual = null; coisa = ""; sb.AppendLine("======"); foreach (string x in li.Split('|')) { string fr = x.Trim(); if (fr == "=certa") fr = "letra " + "abc"[Array.IndexOf(ordem, atual[2])]; else if (fr == "=texto") fr = "acho que é " + atual[2]; Acao a = Cerebro.Compreende(fr); sb.AppendLine(fr + " → " + (a.Alvo.StartsWith("jogo|") ? Vida.Faz(a, "") : "[" + a.Tipo + " " + a.Alvo + "]")); } }
        foreach (var q in Perguntas) if (q.Length != 5 || q.Skip(2).Distinct().Count() != 3) sb.AppendLine("FALHA pergunta " + q[1]); return sb.ToString();
    }
}
