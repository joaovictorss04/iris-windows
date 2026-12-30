// O jeito de falar no dia a dia (20/12/2026, aprendido com o uso de verdade): antes das regras, arruma o que o Whisper escreveu
// e entende os pedidos curtos do dia a dia que as regras antigas deixavam passar ("Paus o vídeo!", "Dá play no vídeo",
// "Abre o meu WhatsApp, ires", "quando for 6.34 você manda um alerta", "que hora que a pizzaria abre").
// Também separa quando ele fala COM ela ("Íris, abre o YouTube") de quando fala DELA ("testa a Íris", "a tela da Íris").
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

public static class Jeito
{
    const RegexOptions I = RegexOptions.IgnoreCase;
    static Acao A(string tipo, string alvo = "", int num = 0, string pergunta = null) { return new Acao { Tipo = tipo, Alvo = alvo, Num = num, Pergunta = pergunta }; }
    public static int Palavras(string s) { string l = Cerebro.Limpa(s); return l == "" ? 0 : l.Split(' ').Length; }

    // ---------- arrumar a frase ----------
    // O nome dela como o Whisper costuma escrever (com e sem acento, "ires", "irís").
    const string Nome = @"(?:h?[iíìy]r[iíey]s|[iíì]ris|h?[ií]sis|[ií]riz)"; // o mesmo do NomeDela da Janela, mais "iriz"
    // Palavras que, logo antes do nome, mostram que ele está falando DELA e não com ela.
    const string Antes = @"(?:da|na|a|à|pra|para|com|sem|de|do|dessa|nessa|essa|esta|desta|minha|sua|tua|nossa|o|ao|que|tipo|sobre|testar|testa|teste|testando|testou|usar|usa|usando|ensinar|ensina|ensinando|ensine|programar|programando|melhorar|melhora|melhorando|deixar|deixa|ver|vi|viu|abrir|abri|fechar|fechei)";
    static readonly Regex NomeR = new Regex(@"\b" + Nome + @"\b", I);

    // A mesma frase dita duas vezes seguidas (ele repetiu porque ela demorou, ou o Whisper dobrou): fica uma vez só.
    static string SemRepeticao(string s)
    {
        var partes = Regex.Split(s, @"(?<=[.!?…,;])\s+"); if (partes.Length < 2) return s;
        var l = new List<string>(); string ant = null;
        foreach (string p in partes) { string k = Cerebro.Limpa(p); if (k != "" && k == ant) continue; l.Add(p); ant = k; }
        return l.Count == partes.Length ? s : string.Join(" ", l).TrimEnd(',', ';', ' ');
    }
    // Fala que se repete ("O que a gente fez? O que a gente fez? O que a gente fez?", "YouTube, Facebook, Instagram, Instagram, Facebook"):
    // o Whisper escreve assim quando o som vem de longe ou do fundo (visto no registro de 20/12). Não é pedido.
    public static bool Repetida(string frase)
    {
        string f = Cerebro.Limpa(NomeR.Replace(frase ?? "", " ")); var w = f.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (w.Length >= 5 && w.Distinct().Count() * 2 <= w.Length) return true;
        var partes = Regex.Split(frase ?? "", @"[.!?…;,]+").Select(p => Cerebro.Limpa(p)).Where(p => p.Split(' ').Length >= 3).ToList();
        return partes.Count != partes.Distinct().Count();
    }

    public static string Prepara(string frase)
    {
        string s = (frase ?? "").Trim();
        if (s == "") return s;
        s = Regex.Replace(s, @"\b(?:ires|íres|irís|iriz|íriz|hiris|híris|irys|írys)\b", "Íris", I); // o nome mal ouvido
        s = SemRepeticao(s); // "Abre o YouTube. Abre o YouTube." fica uma vez só
        s = Regex.Replace(s, @"^(\s*)(toca|abre|abra|pausa|para|fecha|aumenta|abaixa|diminui|pula|volta|liga|desliga|coloca|bota|põe|poe|pesquisa|procura|mostra)(?:[\s,]+\2\b)+", "$1$2", I); // "toca toca toca a música": gaguejou no verbo
        // o nome no fim, como vocativo ("abre o YouTube, Íris"), mas não "a tela da Íris"
        s = Regex.Replace(s, @"(?<!\b" + Antes + @")[\s,]+(?:(?:ei|oi|ô)\s+)?" + Nome + @"[\s.!?,…]*$", "", I);
        // o nome no começo ("Íris, ...", "Ei, Íris, ...", "Oi Íris ...")
        s = Regex.Replace(s, @"^\s*(?:(?:ei|oi|ô|ó|olá|ola|fala|e aí|e ai|hey|bom dia|boa tarde|boa noite)[\s,!]+)?" + Nome + @"\b[\s,.!:;…]*(?=\S)", "", I);
        // rodeios do começo que não mudam o pedido
        for (int i = 0; i < 4; i++)
        {
            string antes = s;
            s = Regex.Replace(s, @"^\s*(?:faz o seguinte|faça o seguinte|faz assim|é o seguinte|o seguinte|vamos fazer (?:um|uma) (?:teste|coisa|experiência)(?: já| agora| aqui| rapidinho)?|vamos testar(?: uma coisa)?|deixa eu (?:te )?(?:pedir|falar) (?:uma coisa|um negócio)|me faz um favor|faz um favor(?: pra mim)?|só uma coisa|uma coisa)\b[\s,.!:;…]*", "", I);
            s = Regex.Replace(s, @"^\s*(?:tá|ta|tá bom|ta bom|tá bem|beleza|blz|ok|okay|certo|então|entao|bom|é|eh|ah|ahn|hum|hmm|humm|tipo|olha só|olha|escuta|ei|oi|ô|ó|pô|po|cara|nossa|ufa|enfim|pronto)(?:[\s]*[,.!:;…]+)\s*(?=\S)", "", I); // só com vírgula depois: "tá muito alto" continua igual
            s = Regex.Replace(s, @"^\s*(?:por favor|pfv|pf)[\s,]+(?=\S)", "", I);
            if (s == antes) break;
        }
        // erros comuns do ouvido
        s = Regex.Replace(s, @"\bpaus\b", "pausa", I);                       // "Paus o vídeo!"
        s = Regex.Replace(s, @"\b(\d),(\d{1,2})(?=\s?(?:x|vezes)\b)|(\bvelocidade\D{0,12}\d),(\d)", m => m.Groups[1].Success ? m.Groups[1].Value + "." + m.Groups[2].Value : m.Groups[3].Value + "." + m.Groups[4].Value, I); // "põe em 1,5x": a vírgula sumia na limpeza
        s = Regex.Replace(s, @"\b(?:plei|pley)\b", "play", I);
        s = Regex.Replace(s, @"\blembrantes\b", "lembretes", I); s = Regex.Replace(s, @"\blembrante\b", "lembrete", I);
        s = Regex.Replace(s, @"\b(?:spot|spotfy|espotifai|spotifai)\b", "Spotify", I);
        s = Regex.Replace(s, @"\b(?:iutube|iutubi|youtub|yotube)\b", "YouTube", I);
        s = Regex.Replace(s, @"\b(?:uatsap|uatizap|watsapp|whatsap|whats app|zapzap)\b", "WhatsApp", I);
        s = Regex.Replace(s, @"^(\s*)abril\s+(?:e|o)\s+(?=\S+(?:\s+\S+){0,2}[\s.!?]*$)", "$1abre o ", I); // "Abril e Spotify" (21/12): o Whisper ouviu o mês no lugar de "abre o"
        // hora escrita com ponto ("6.34", "18.30") quando a frase fala de hora
        if (Regex.IsMatch(s, @"\b(?:quando|às|as|alerta|avis\w*|lembr\w*|alarme|hora|horas|despert\w*|marca|agenda|meia)\b", I))
            s = Regex.Replace(s, @"\b([01]?\d|2[0-3])\.([0-5]\d)\b(?!\s*(?:%|por cento|reais|real|kg|km|mb|gb))", "$1:$2", I);
        return s.Trim().TrimEnd(',', ';');
    }

    // ---------- a porta de entrada (no começo do Cerebro.Basico) ----------
    // Só pedidos curtos e claros: se nada aqui servir, segue o caminho de sempre.
    public static Acao Pedido(string frase)
    {
        string f = Sem(Cerebro.Limpa(frase)); if (f == "") return null;
        return TelaMidia.Pedido(f) ?? Video(f) ?? Horario(frase, f) ?? Descanso(f) ?? Conta(frase) ?? Dias(f) ?? Criar.Entende(frase) ?? Fato(frase, f);
    }
    // "quantos anos tem o Lula", "quanto custa um iPhone", "quem ganhou o jogo": abre a pesquisa (dólar e euro já têm habilidade própria) (antes caía na idade dela ou a IA chutava).
    public static Acao Fato(string frase, string f)
    {
        if (Palavras(f) > 14 || Regex.IsMatch(f, @"\b(voce|tu|vc|iris|sua|seu)\b")) return null;
        if (!Regex.IsMatch(f, @"^(quantos anos (tem|tinha|faz)|qual (e )?a idade d[oae]|quando (foi que )?(nasceu|morreu)|quanto (custa|custam|ta custando|esta custando)|qual (e )?o (preco|valor) d[oae]|quem ganhou o jogo|quanto (ta|esta|ficou|foi) o jogo|qual (foi |e )?o placar)\b")) return null;
        return A("pesquisar", (frase ?? "").Trim().TrimEnd('?', '.', '!'));
    }
    // O que é feito aqui (chamado no Acontece, antes dos outros).
    public static bool Sabe(Acao a) { return a != null && (a.Tipo == "conta" || a.Tipo == "dias" || a.Tipo == "musica-qual" || a.Tipo == "planilha" || a.Tipo == "apresentacao" || a.Tipo == "documento" || a.Tipo == "video" && (a.Alvo == "comeco" || a.Alvo == "tela-cheia" || a.Alvo == "sai-tela-cheia")); }
    public static bool Demora(Acao a) { return a.Tipo == "planilha" || a.Tipo == "documento" || a.Tipo == "apresentacao"; }
    public static string Aviso(Acao a) { return a.Tipo == "apresentacao" ? "Montando os slides" + (Criar.Tema(a.Alvo) == "" ? "" : " sobre " + Criar.Tema(a.Alvo)) + "…" : a.Alvo.StartsWith("ajusta|") ? "Refazendo o plano…" : a.Tipo == "planilha" ? "Criando a planilha" + (a.Alvo == "" ? "" : " de " + a.Alvo) + "…" : "Escrevendo o documento" + (a.Alvo == "" ? "" : ": " + a.Alvo) + "…"; }
    public static string Faz(Acao a, string faixa)
    {
        switch (a.Tipo)
        {
            case "conta": return a.Alvo;
            case "dias": return Faltam(a.Alvo, DateTime.Today);
            case "musica-qual":
                {
                    var p = (faixa ?? "").Split('|'); string t = p[0].Trim(), ar = p.Length > 1 ? p[1].Trim() : "";
                    return t == "" ? "Não tem nada tocando agora." : "Está tocando “" + t + "”" + (ar != "" ? ", de " + ar : "") + ".";
                }
            case "apresentacao": return Criar.Apresentacao(a.Alvo, null);
            case "planilha": return Criar.Planilha(a.Alvo, null);
            case "documento": return Criar.Documento(a.Alvo, null);
            case "video":
                if (a.Alvo == "comeco") return Videos.Tecla("0", "Voltei para o começo do vídeo.");
                if (a.Alvo == "tela-cheia") return Videos.Tecla("f", "Coloquei em tela cheia.");
                if (a.Alvo == "sai-tela-cheia") return Videos.Tecla("escape", "Saí da tela cheia.");
                break;
        }
        return null;
    }

    // O pedido que veio ANTES do nome ("abre o YouTube, Íris"): a última frase antes dele, se for um pedido curto que ela entende.
    public static string PedidoAntes(string antes)
    {
        var partes = Regex.Split(antes ?? "", @"(?<=[.!?…])\s+"); string u = partes[partes.Length - 1].Trim(' ', ',', '-', ';');
        int n = Palavras(u); if (n == 0 || n > 14) return null;
        if (ComecaComoPedido(Cerebro.Limpa(u))) return u;
        Acao a = Cerebro.Compreende(u); return a.Tipo == "desconhecido" || a.Tipo == "nao-achei" || a.Tipo == "nada" ? null : u;
    }

    // ---------- falou DELA ou COM ela? ----------
    // Devolve onde começa o pedido (o índice do nome usado como chamado) ou -1 quando o nome só apareceu falando dela
    // ("faz uns testes dentro da Íris", "a Íris tá ficando boa", "testa a Íris"). Sem o nome no texto, devolve -2.
    public static int Chamada(string texto)
    {
        var ms = NomeR.Matches(texto ?? ""); if (ms.Count == 0) return -2;
        foreach (Match m in ms) if (!Mencao(texto, m)) return m.Index;
        return -1;
    }
    public static bool Mencao(string texto, Match m)
    {
        string antes = texto.Substring(0, m.Index);
        if (Regex.IsMatch(antes, @"[,.!?;:…]\s*$") || antes.Trim() == "") return false; // começo da fala ou depois de uma pausa: é chamado
        if (Regex.IsMatch(antes, @"\b(fecha|feche|abre|abra|esconde|esconda|minimiza|desliga|reinicia|silencia|cala)\s+(a\s+)?$", I)) return false; // "fecha a Íris" é uma ordem para ela
        return Regex.IsMatch(antes, @"\b" + Antes + @"\s*$", I);
    }

    // ---------- pedidos curtos de vídeo e música ----------
    // f já limpo (sem acento, minúsculo), sem rodeios no começo e no fim.
    public static string Sem(string f)
    {
        f = Regex.Replace(f, @"^((oi|ei|ok|olha|entao|por favor|pode|voce pode|voce consegue|consegue|da pra|agora|ai|e|me faz um favor|so)\s+)+", "");
        f = Regex.Replace(f, @"^(\w+) (ai|la|pra mim|para mim|rapidinho|por favor)( (?=\S))", "$1$3"); // "pausa aí o vídeo" = "pausa o vídeo"
        return Regex.Replace(f, @"(\s+(pra mim|para mim|por favor|ai|agora|rapidinho|ai pra mim|pfv|de novo|logo))+$", "").Trim();
    }
    const string Midia = @"(musica|musiquinha|som|spotify|video|videozinho|youtube|filme|serie|episodio|audio|podcast|live|aula)";
    public static Acao Video(string f)
    {
        Match m;
        if (Regex.IsMatch(f, @"^(pausa|pause|pausar|para|pare|parar|da (um |uma )?(pause|pausa)|segura|congela)( (o|a|esse|essa|este|esta|isso|tudo))?( " + Midia + @")?$") && !Regex.IsMatch(f, @"^(segura|congela)$")) return A("pausar");
        if (Regex.IsMatch(f, @"^(para|pare|parar) de (tocar|passar|rodar)( (o|a) " + Midia + ")?$")) return A("pausar");
        if (Regex.IsMatch(f, @"^((da|dar|de|aperta|aperte|apertar|clica no|clica em|bota|poe|coloca|solta)( o| um)? play|play|despausa|despause|despausar|tira (do|o) pause|continua|continue|continuar|retoma|retome|volta a (tocar|passar|rodar)|solta|solte)( (no|na|o|a|esse|essa|este|esta|nesse|nessa|neste|nesta|isso))?( " + Midia + @")?( (no|do|da|na) (youtube|spotify|aula|video))?$")) return A("tocar");
        if (Regex.IsMatch(f, @"^((vai|passa|pula|avanca|bota|coloca|poe|toca)( pro| para o| pra| para a| o| a)? )?(proximo|proxima) (video|musica|faixa|episodio|som)$|^(passa|avanca|troca|muda)( esse| este| essa| esta| o| a| de)? (musica|faixa|som)$")) return A("proxima");
        if (Regex.IsMatch(f, @"^((volta|voltar|volte)( pro| para o| pra| para a| o| a)? )?(video|musica|faixa|episodio) anterior$|^(volta|voltar|volte)( a| uma| pra| para a)? (musica|faixa)$")) return A("anterior");
        // voltar e avançar: "volta um pouquinho", "adianta um minuto", "volta 10 segundos"
        if ((m = Regex.Match(f, @"^(?<v>volta|volte|voltar|retrocede|recua|avanca|avance|adianta|adiante|pula|pule|passa)( (?:o|a|esse|essa|este|esta|nesse|nessa) (?:video|aula|filme|episodio|musica))?( (uns|umas|tipo|cerca de|mais ou menos|uns poucos))?( (?<q>um pouquinho|um pouco|um tiquinho|um minuto|meio minuto|dois minutos|tres minutos|cinco minutos|(?<n>\d{1,3}) (?<u>segundos?|minutos?)))( (o|do|no) video| (a|da) aula| (o|do) filme)?$")).Success)
        {
            string q = m.Groups["q"].Value; int s = q.StartsWith("um p") || q.StartsWith("um t") ? 10 : q == "um minuto" ? 60 : q == "meio minuto" ? 30 : q == "dois minutos" ? 120 : q == "tres minutos" ? 180 : q == "cinco minutos" ? 300 : int.Parse(m.Groups["n"].Value) * (m.Groups["u"].Value.StartsWith("min") ? 60 : 1);
            bool volta = Regex.IsMatch(m.Groups["v"].Value, "^(volt|retroc|recua)"); if (!volta && Regex.IsMatch(m.Groups["v"].Value, "^(pula|pule|passa)") && s < 5) return null;
            return A("video", volta ? "volta" : "avanca", s);
        }
        if (Regex.IsMatch(f, @"^(volta|voltar|volte|retrocede|recua) (o video|a aula|o filme)$")) return A("video", "volta", 10);
        if (Regex.IsMatch(f, @"^(volta|voltar|volte|vai) (pro|para o|ao) (comeco|inicio) (do|da) (video|aula|filme)$|^(comeca|recomeca) (o video|a aula) do (comeco|inicio)$")) return A("video", "comeco");
        // tela cheia do vídeo (o "f" do YouTube) e sair dela
        if (Regex.IsMatch(f, @"^((coloca|poe|bota|deixa) )?(o |esse )?(video|filme|youtube|player) (em|na) tela cheia$|^tela cheia (no|do|nesse) (video|youtube|filme)$")) return A("video", "tela-cheia");
        if (Regex.IsMatch(f, @"^(sai|sair|tira|volta)( da| de)? tela cheia( do video| no video)?$")) return A("video", "sai-tela-cheia");
        // velocidade: "coloca na velocidade 1.5", "velocidade 2x", "volta a velocidade normal"
        if ((m = Regex.Match(f, @"^((coloca|poe|bota|deixa|muda|volta|voltar|aumenta|diminui)( o video)?( a| o| na| no| em| para| pra| pro)? )?(a )?velocidade( do video)?( (em|no|na|para|pra|pro|pra o|de))? ?(?<v>normal|\d+([.,]\d+)?|um e meio|1 e meio|um ponto cinco|dois|duas vezes|meio)( ?x| vezes)?$")).Success)
        {
            string v = m.Groups["v"].Value; double x = v == "normal" ? 1 : v.Contains("meio") && v != "meio" || v.Contains("ponto cinco") ? 1.5 : v == "meio" ? .5 : v.StartsWith("dois") || v.StartsWith("duas") ? 2 : double.Parse(v.Replace(',', '.'), CultureInfo.InvariantCulture);
            if (x > 0 && x <= 2) return A("video", "velocidade", (int)Math.Round(x * 100));
        }
        if (Regex.IsMatch(f, @"^(volta|voltar|deixa|coloca|poe)( a| o| na| no)? (velocidade|video) (ao |no |pro |para o |pra )?normal$")) return A("video", "velocidade", 100);
        // sem dizer "velocidade": "coloca o YouTube em 1.25" (21/12: ia para o Spotify), "deixa o vídeo em 2x", "põe em 1,5x"
        if ((m = Regex.Match(f, @"^(coloca|coloque|poe|bota|deixa|deixe|muda|mude|passa|acelera)( o| esse| este| a)? (video|youtube|filme|aula|player|videozinho)( do youtube)? (em|na|no|pra|para|pro) (?<v>\d+([.,]\d+)?)( ?x| vezes)?$|^(coloca|coloque|poe|bota|deixa|deixe|muda|mude|passa)( em| na| no| pra| para| pro)? (?<v>\d+([.,]\d+)?) ?(x|vezes)$")).Success)
        {
            double x = double.Parse(m.Groups["v"].Value.Replace(',', '.'), CultureInfo.InvariantCulture);
            if (x >= .25 && x <= 2) return A("video", "velocidade", (int)Math.Round(x * 100));
        }
        if (Regex.IsMatch(f, @"^(deixa|deixe|coloca|poe|bota|faz|faca)( o video| esse video| este video| a aula| o filme| ele| isso)? (mais (devagar|lento|lenta|devagarinho)|em camera lenta)$")) return A("video", "mais-devagar");
        if (Regex.IsMatch(f, @"^(deixa|deixe|coloca|poe|bota|faz|faca)( o video| esse video| este video| a aula| o filme| ele| isso)? mais (rapido|rapida|depressa|acelerado|acelerada)$")) return A("video", "mais-rapido");
        // que música é essa
        if (Regex.IsMatch(f, @"^(que|qual) (e )?(a )?(musica|som|cancao|faixa) (e essa|e esta|e que ta tocando|e que esta tocando|ta tocando|esta tocando|e essa que ta tocando)( agora)?$|^o que (que )?(ta|esta) tocando( agora)?$|^qual (e )?o nome (dessa|desta|da) musica$|^quem canta (essa|esta|isso)( musica)?$|^(que|qual) musica e essa$")) return A("musica-qual");
        return null;
    }

    // ---------- "que horas a pizzaria abre?" vira pesquisa (a IA pequena inventava o horário) ----------
    public static Acao Horario(string frase, string f)
    {
        Match m;
        if ((m = Regex.Match(f, @"^(ve|veja|olha|confere|confira|pesquisa|procura|busca|me diz|me fala|sabe me dizer|voce sabe)?( pra mim| para mim| ai)?( por favor)?( se)? ?(que hora|que horas|qual (e )?o horario|qual horario|ate que horas|a que horas|que horario)( que)? (?<x>.+?) (abre|fecha|funciona|atende|comeca|termina|abrem|fecham|funcionam|fica aberta|fica aberto|ficam abertas|ficam abertos|esta aberta|esta aberto|ta aberta|ta aberto)( hoje| amanha| agora| no domingo| no sabado| aos domingos| aos sabados| de domingo| de sabado| nos feriados| no feriado)?$")).Success
            || (m = Regex.Match(f, @"^(ve|veja|olha|confere)?( pra mim| para mim)? ?(que hora|que horas|a que horas|ate que horas)( que)? (abre|fecha|funciona|atende|abrem|fecham)( hoje| amanha| agora)? (?<x>.+)$")).Success
            || (m = Regex.Match(f, @"^(?<x>.+?) (abre|fecha|funciona|atende) (que horas|ate que horas|a que horas)( hoje| amanha| no domingo| no sabado)?$")).Success)
        {
            string x = Regex.Replace(m.Groups["x"].Value, @"^(o|a|os|as) ", ""); if (x.Split(' ').Length > 12) return null;
            return A("pesquisar", "horário de funcionamento " + Volta(frase, x));
        }
        return null;
    }
    // O trecho da frase original (com acento e maiúscula) que dá o mesmo que "limpo".
    public static string Volta(string frase, string limpo)
    {
        if (limpo == "") return ""; string[] p = (frase ?? "").Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < p.Length; i++) for (int j = p.Length; j > i; j--) { string t = string.Join(" ", p.Skip(i).Take(j - i)).Trim().Trim('.', '!', '?', ',', ';', ':'); if (Cerebro.Limpa(t) == limpo) return t; }
        return limpo;
    }

    // ---------- tela de bloqueio dela (o modo descanso) ----------
    public static Acao Descanso(string f)
    {
        if (Palavras(f) > 14) return null;
        // Mudar a tela de bloqueio abre as configurações do Windows.
        if (Regex.IsMatch(f, @"^(?:muda|mudar|altera|alterar|configura|configurar|troca|trocar) (?:a )?tela de bloqueio(?: do windows)?$")) return null;
        if (Regex.IsMatch(f, @"\btela de (bloqueio|descanso|espera)( da iris| dela| sua| tua)?\b|\bprotetor de tela\b|\btela (da|com a) pintura\b") && !Regex.IsMatch(f, @"\b(bloqueia|bloquear|trava|travar|desliga|tira|fecha|sai)\b")) return A("descanso");
        return null;
    }

    // ---------- contas ("quanto é 15 vezes 32") ----------
    static readonly Dictionary<string, double> Num = new Dictionary<string, double> { { "zero", 0 }, { "um", 1 }, { "uma", 1 }, { "dois", 2 }, { "duas", 2 }, { "tres", 3 }, { "quatro", 4 }, { "cinco", 5 }, { "seis", 6 }, { "sete", 7 }, { "oito", 8 }, { "nove", 9 }, { "dez", 10 }, { "onze", 11 }, { "doze", 12 }, { "treze", 13 }, { "quatorze", 14 }, { "catorze", 14 }, { "quinze", 15 }, { "dezesseis", 16 }, { "dezessete", 17 }, { "dezoito", 18 }, { "dezenove", 19 }, { "vinte", 20 }, { "trinta", 30 }, { "quarenta", 40 }, { "cinquenta", 50 }, { "sessenta", 60 }, { "setenta", 70 }, { "oitenta", 80 }, { "noventa", 90 }, { "cem", 100 }, { "cento", 100 }, { "duzentos", 200 }, { "trezentos", 300 }, { "quatrocentos", 400 }, { "quinhentos", 500 }, { "mil", 1000 } };
    public static Acao Conta(string frase)
    {
        string f = Regex.Replace(frase ?? "", @"(\d)\.(\d{3})\b", "$1$2"); f = Regex.Replace(f, @"(\d),(\d)", "$1.$2");
        f = Cerebro.Limpa(f.Replace("×", " vezes ").Replace("÷", " dividido por ").Replace("*", " vezes ").Replace("/", " dividido por ").Replace("^", " elevado a ").Replace("%", " por cento "));
        f = Regex.Replace(f, @"\s+(pra mim|para mim|por favor|ai|rapidinho)$", "");
        string e = Verbo(f);
        if (e == null)
        {
            var m = Regex.Match(f, @"^(quanto|quantos|quantas) (e|da|sao|fica|ficam|seria|deu)( a conta( de)?)? (?<e>.+)$"); if (!m.Success) m = Regex.Match(f, @"^(calcula|calcule|faz a conta( de)?|faca a conta( de)?|me diz quanto (e|da))( pra mim)? (?<e>.+)$"); if (!m.Success) return null;
            e = m.Groups["e"].Value.Trim();
        }
        e = Partes(e); if (!Regex.IsMatch(e, @"\d|\b(" + string.Join("|", Num.Keys) + @")\b")) return null;
        if (!Regex.IsMatch(e, @"\b(mais|menos|vezes|x|multiplicado|dividido|sobre|por cento|elevado|ao quadrado|ao cubo|raiz)\b|%|\d\s*[-+]\s*\d")) return null;
        double r; string txt; if (!Calcula(e, out r, out txt)) return null;
        return A("conta", txt + " = " + Bonito(r));
    }
    const string N1 = @"\d+(?:\.\d+)?";
    // Conta pedida com o verbo (21/12: "divide 1200 por 7 pra mim" ficava quieta): vira a conta escrita. Os dois números são obrigatórios,
    // então "divide a tela" e "tira o YouTube da tela cheia" não entram aqui.
    static string Verbo(string f)
    {
        Match m;
        if ((m = Regex.Match(f, @"^(?:divide|divida|dividir|reparte|reparta)(?: a conta de| o valor de| o total de)? (?<a>" + N1 + @")(?: reais| real)? (?:por|entre|pra|para)(?: as| os)? (?<b>" + N1 + @")(?: pessoas| pessoa| partes| parte| reais)?$")).Success) return m.Groups["a"].Value + " dividido por " + m.Groups["b"].Value;
        if ((m = Regex.Match(f, @"^(?:multiplica|multiplique|multiplicar) (?<a>" + N1 + @") (?:por|vezes|x) (?<b>" + N1 + @")$")).Success) return m.Groups["a"].Value + " vezes " + m.Groups["b"].Value;
        if ((m = Regex.Match(f, @"^(?:soma|some|somar|adiciona|adicione)(?: os numeros| os valores)? (?<l>" + N1 + @"(?:(?: e| com| mais|,)? " + N1 + @")+)$")).Success) return string.Join(" mais ", Regex.Matches(m.Groups["l"].Value, N1).Cast<Match>().Select(x => x.Value));
        if ((m = Regex.Match(f, @"^(?:subtrai|subtraia|subtrair|tira|tire|diminui|diminua) (?<b>" + N1 + @") (?:de|do|da) (?<a>" + N1 + @")$")).Success) return m.Groups["a"].Value + " menos " + m.Groups["b"].Value;
        if (Regex.IsMatch(f, @"^(?:qual (?:e )?)?(?:o |a )?(?:dobro|triplo|metade|terca parte|quarta parte) (?:de|do|da) " + N1 + "$")) return Partes(f);
        return null;
    }
    // "o dobro de 25" -> "2 vezes 25", "a metade de 350" -> "350 dividido por 2"
    static string Partes(string e)
    {
        return Regex.Replace(e, @"^(?:qual (?:e )?)?(?:o |a )?(?<k>dobro|triplo|metade|terca parte|quarta parte) (?:de|do|da) (?<a>" + N1 + ")", m => { string k = m.Groups["k"].Value, a = m.Groups["a"].Value; return k == "dobro" ? "2 vezes " + a : k == "triplo" ? "3 vezes " + a : a + " dividido por " + (k == "metade" ? "2" : k == "terca parte" ? "3" : "4"); });
    }

    // ---------- "quantos dias faltam pro Natal?" (21/12: a IA respondeu 12; eram 4) ----------
    // Guarda a data (não a resposta): a conta dos dias é feita na hora de responder.
    static readonly string[] Meses = { "janeiro", "fevereiro", "marco", "abril", "maio", "junho", "julho", "agosto", "setembro", "outubro", "novembro", "dezembro" };
    public static Acao Dias(string f)
    {
        var m = Regex.Match(f, @"^(?:quantos|quantas) (?:dias|semanas)(?: ainda)? (?:faltam|falta|tem|temos|restam|resta)(?: ainda)? (?:pro|pra|para o|para a|para|ate o|ate a|ate|pra o|pra a) (?<x>.+)$");
        if (!m.Success) m = Regex.Match(f, @"^(?:falta|faltam|tem) quantos dias (?:pro|pra|para o|para a|para|ate o|ate a|ate) (?<x>.+)$");
        if (!m.Success) m = Regex.Match(f, @"^quanto tempo(?: ainda)? falta (?:pro|pra|para o|para a|para|ate o|ate a|ate) (?<x>.+)$");
        if (!m.Success) return null;
        DateTime d; string nome; if (!Data(Regex.Replace(m.Groups["x"].Value.Trim(), @"^(o|a|os|as) ", ""), DateTime.Today, out d, out nome)) return null;
        return A("dias", d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + "|" + nome);
    }
    public static string Faltam(string alvo, DateTime hoje)
    {
        var p = (alvo ?? "").Split('|'); DateTime d; if (!DateTime.TryParseExact(p[0], "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out d)) return null;
        string nome = p.Length > 1 && p[1] != "" ? p[1] : "essa data"; var pt = new CultureInfo("pt-BR"); int n = (int)(d - hoje.Date).TotalDays;
        string quando = pt.DateTimeFormat.GetDayName(d.DayOfWeek) + ", " + d.ToString(d.Year == hoje.Year ? "dd/MM" : "dd/MM/yyyy", pt);
        if (n == 0) return char.ToUpper(nome[0]) + nome.Substring(1) + " é hoje!";
        if (n < 0) return "Já passou: foi há " + (-n) + (n == -1 ? " dia" : " dias") + " (" + quando + ").";
        return (n == 1 ? "Falta 1 dia" : "Faltam " + n + " dias") + " para " + nome + " (" + (n == 1 ? "amanhã, " : "") + quando + ").";
    }
    static DateTime Proximo(DateTime hoje, int mes, int dia) { var d = new DateTime(hoje.Year, mes, Math.Min(dia, DateTime.DaysInMonth(hoje.Year, mes))); return d < hoje ? new DateTime(hoje.Year + 1, mes, Math.Min(dia, DateTime.DaysInMonth(hoje.Year + 1, mes))) : d; }
    static DateTime Movel(DateTime hoje, Func<int, DateTime> quando) { var d = quando(hoje.Year); return d < hoje ? quando(hoje.Year + 1) : d; }
    static DateTime Domingo(int ano, int mes, int n) { var d = new DateTime(ano, mes, 1); while (d.DayOfWeek != DayOfWeek.Sunday) d = d.AddDays(1); return d.AddDays(7 * (n - 1)); }
    public static DateTime Pascoa(int ano) // algoritmo de Meeus/Jones/Butcher (calendário gregoriano)
    {
        int a = ano % 19, b = ano / 100, c = ano % 100, d = b / 4, e = b % 4, f = (b + 8) / 25, g = (b - f + 1) / 3, h = (19 * a + b - d - g + 15) % 30, i = c / 4, k = c % 4, l = (32 + 2 * e + 2 * i - h - k) % 7, m = (a + 11 * h + 22 * l) / 451;
        return new DateTime(ano, (h + l - 7 * m + 114) / 31, (h + l - 7 * m + 114) % 31 + 1);
    }
    static bool Data(string x, DateTime hoje, out DateTime d, out string nome)
    {
        d = hoje; nome = ""; Match m;
        switch (x)
        {
            case "natal": d = Proximo(hoje, 12, 25); nome = "o Natal"; return true;
            case "vespera de natal": case "noite de natal": d = Proximo(hoje, 12, 24); nome = "a véspera de Natal"; return true;
            case "ano novo": case "reveillon": case "virada": case "virada do ano": case "proximo ano": case "ano que vem": d = new DateTime(hoje.Year + 1, 1, 1); nome = "o Ano-Novo"; return true;
            case "fim do ano": case "final do ano": d = new DateTime(hoje.Year, 12, 31); nome = "o fim do ano"; return true;
            case "pascoa": d = Movel(hoje, Pascoa); nome = "a Páscoa"; return true;
            case "carnaval": d = Movel(hoje, y => Pascoa(y).AddDays(-47)); nome = "o Carnaval"; return true;
            case "sexta feira santa": case "sexta santa": d = Movel(hoje, y => Pascoa(y).AddDays(-2)); nome = "a Sexta-feira Santa"; return true;
            case "corpus christi": d = Movel(hoje, y => Pascoa(y).AddDays(60)); nome = "o Corpus Christi"; return true;
            case "dia das maes": d = Movel(hoje, y => Domingo(y, 5, 2)); nome = "o Dia das Mães"; return true;
            case "dia dos pais": d = Movel(hoje, y => Domingo(y, 8, 2)); nome = "o Dia dos Pais"; return true;
            case "dia das criancas": d = Proximo(hoje, 10, 12); nome = "o Dia das Crianças"; return true;
            case "dia dos namorados": d = Proximo(hoje, 6, 12); nome = "o Dia dos Namorados"; return true;
            case "tiradentes": d = Proximo(hoje, 4, 21); nome = "Tiradentes"; return true;
            case "dia do trabalho": case "dia do trabalhador": d = Proximo(hoje, 5, 1); nome = "o Dia do Trabalho"; return true;
            case "independencia": case "sete de setembro": d = Proximo(hoje, 9, 7); nome = "o 7 de Setembro"; return true;
            case "finados": case "dia de finados": d = Proximo(hoje, 11, 2); nome = "Finados"; return true;
            case "fim de semana": case "final de semana": d = hoje.DayOfWeek == DayOfWeek.Sunday ? hoje : hoje.AddDays(((int)DayOfWeek.Saturday - (int)hoje.DayOfWeek + 7) % 7); nome = "o fim de semana"; return true;
        }
        if ((m = Regex.Match(x, @"^(?:dia )?(?<d>\d{1,2})(?: de (?<m>" + string.Join("|", Meses) + @"))?$")).Success && (m.Groups["m"].Success || x.StartsWith("dia ")))
        {
            int dia = int.Parse(m.Groups["d"].Value); if (dia < 1 || dia > 31) return false;
            if (m.Groups["m"].Success) { int mes = Array.IndexOf(Meses, m.Groups["m"].Value) + 1; if (dia > (mes == 2 ? 29 : DateTime.DaysInMonth(2026, mes))) return false; d = Proximo(hoje, mes, dia); nome = "o dia " + dia + " de " + Meses[mes - 1].Replace("marco", "março"); return true; }
            for (int k = 0; k < 13; k++) { var mm = new DateTime(hoje.Year, hoje.Month, 1).AddMonths(k); if (dia <= DateTime.DaysInMonth(mm.Year, mm.Month) && new DateTime(mm.Year, mm.Month, dia) >= hoje) { d = new DateTime(mm.Year, mm.Month, dia); break; } }
            nome = "o dia " + dia + (d.Month != hoje.Month ? " de " + Meses[d.Month - 1].Replace("marco", "março") : ""); return true;
        }
        if ((m = Regex.Match(x, @"^(?:(?:o|a) )?(?:proximo |proxima )?(?<w>domingo|segunda|terca|quarta|quinta|sexta|sabado)(?: feira)?$")).Success)
        {
            int w = Array.IndexOf(new[] { "domingo", "segunda", "terca", "quarta", "quinta", "sexta", "sabado" }, m.Groups["w"].Value);
            d = hoje.AddDays((w - (int)hoje.DayOfWeek + 7) % 7); nome = new[] { "o domingo", "a segunda-feira", "a terça-feira", "a quarta-feira", "a quinta-feira", "a sexta-feira", "o sábado" }[w]; return true;
        }
        return false;
    }
    public static string Bonito(double r)
    {
        if (double.IsInfinity(r) || double.IsNaN(r)) return "não dá (divisão por zero)";
        var pt = new CultureInfo("pt-BR"); return Math.Abs(r - Math.Round(r)) < 1e-9 && Math.Abs(r) < 1e15 ? Math.Round(r).ToString("#,0", pt) : r.ToString("#,0.####", pt);
    }
    // Conta simples, sem eval: números, + - * /, potência, "por cento de", raiz e parênteses.
    public static bool Calcula(string e, out double r, out string txt)
    {
        r = 0; txt = "";
        string s = " " + e + " ";
        s = Regex.Replace(s, @"\b(\d+(\.\d+)?) (por cento|%) de\b", "$1 % "); s = s.Replace("%", " % ");
        s = Regex.Replace(s, @"\braiz( quadrada)? de\b", " R "); s = Regex.Replace(s, @"\bao quadrado\b", " ^ 2 "); s = Regex.Replace(s, @"\bao cubo\b", " ^ 3 ");
        s = Regex.Replace(s, @"\b(multiplicado por|vezes|x)\b", " * "); s = Regex.Replace(s, @"\b(dividido por|dividido|sobre)\b", " / "); s = Regex.Replace(s, @"\bmais\b", " + "); s = Regex.Replace(s, @"\bmenos\b", " - "); s = Regex.Replace(s, @"\belevado (a|ao)\b", " ^ ");
        s = Regex.Replace(s, @"\babre parenteses\b", " ( "); s = Regex.Replace(s, @"\bfecha parenteses\b", " ) ");
        // números por extenso simples: "vinte e cinco" -> 25
        s = Regex.Replace(s, @"\b(" + string.Join("|", Num.Keys) + @")( e (" + string.Join("|", Num.Keys) + @"))*\b", mm => { double t = 0; foreach (string w in mm.Value.Split(' ')) { double v; if (Num.TryGetValue(w, out v)) { if (v == 1000) t = (t == 0 ? 1 : t) * 1000; else t += v; } } return " " + t.ToString(CultureInfo.InvariantCulture) + " "; });
        s = Regex.Replace(s, @"\b(e|de|o|a|que|quanto|da)\b", " ");
        var tok = Regex.Matches(s, @"\d+(\.\d+)?|[-+*/^()%R]").Cast<Match>().Select(x => x.Value).ToList();
        if (tok.Count < 2 || Regex.Replace(s, @"\d+(\.\d+)?|[-+*/^()%R\s]", "").Trim() != "") return false;
        int i = 0; try { r = Soma(tok, ref i); if (i != tok.Count) return false; } catch (Exception) { return false; }
        // do jeito que se escreve no Brasil: "1.250,50 + 349,50", "20% de 350", "√ 16"
        txt = string.Join(" ", tok.Select(x => Regex.IsMatch(x, @"^\d") ? Escrito(x) : x)).Replace(" ( ", " (").Replace(" )", ")").Replace("*", "×").Replace("/", "÷").Replace("R ", "√").Replace(" %", "%");
        txt = Regex.Replace(txt, @"%\s+(?=[\d(√])", "% de ");
        return true;
    }
    static string Escrito(string n)
    {
        var p = n.Split('.'); long inteiro; if (!long.TryParse(p[0], out inteiro)) return n;
        return inteiro.ToString("#,0", new CultureInfo("pt-BR")) + (p.Length > 1 ? "," + p[1] : "");
    }
    static double Soma(List<string> t, ref int i) { double v = Produto(t, ref i); while (i < t.Count && (t[i] == "+" || t[i] == "-")) { string o = t[i++]; double w = Produto(t, ref i); v = o == "+" ? v + w : v - w; } return v; }
    static double Produto(List<string> t, ref int i) { double v = Potencia(t, ref i); while (i < t.Count && (t[i] == "*" || t[i] == "/" || t[i] == "%")) { string o = t[i++]; if (o == "%") { if (i < t.Count && Regex.IsMatch(t[i], @"^[\d(R]")) { double w = Potencia(t, ref i); v = v / 100 * w; } else v = v / 100; continue; } double x = Potencia(t, ref i); v = o == "*" ? v * x : v / x; } return v; }
    static double Potencia(List<string> t, ref int i) { double b = Unario(t, ref i); if (i < t.Count && t[i] == "^") { i++; double ex = Potencia(t, ref i); return Math.Pow(b, ex); } return b; }
    static double Unario(List<string> t, ref int i) { if (t[i] == "-") { i++; return -Unario(t, ref i); } if (t[i] == "+") { i++; return Unario(t, ref i); } if (t[i] == "R") { i++; return Math.Sqrt(Unario(t, ref i)); } if (t[i] == "(") { i++; double v = Soma(t, ref i); if (t[i] != ")") throw new FormatException(); i++; return v; } return double.Parse(t[i++], CultureInfo.InvariantCulture); }

    // ---------- fala comprida que não é pedido ----------
    // Uma fala longa só vale como pedido se começa como pedido ("abre…", "me lembra…", "quero que você…").
    public static bool ComecaComoPedido(string f)
    {
        f = Regex.Replace(f, @"^((iris|oi|ei|ok|olha|entao|por favor|agora|e|ai|bom|beleza|ta|tipo|cara|so)\s+)+", "");
        return Regex.IsMatch(f, @"^(me |pode |poderia |consegue |voce pode |voce consegue |quero que voce |eu quero que voce |queria que voce |eu queria que voce |preciso que voce |faz |faca |abre |abra |fecha |feche |toca |toque |coloca |coloque |bota |poe |liga |desliga |mostra |mostre |pesquisa |procura |busca |cria |crie |monta |monte |escreve |escreva |manda |mande |anota |anote |lembra |lembre |agenda |marca |avisa |avise |aprende |aprenda |quando eu |sempre que |toda vez que |abaixa |aumenta |diminui |pausa |pula |volta |vai |entra |inicia |comeca |para |pare |tira |calcula |explica |traduz |resume |le |leia |divide |organiza |limpa |esvazia |bloqueia |reinicia |suspende |minimiza |maximiza )");
    }
}
