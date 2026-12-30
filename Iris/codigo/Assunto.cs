// O assunto da conversa (22/12/2026): "abaixa o som do Spotify" … "abaixa mais um pouco" … "só em 30" … "volta como estava".
// Depois de um pedido, as frases curtas continuam falando da mesma coisa: som (do PC ou de um programa), brilho, ponto da música ou do vídeo,
// velocidade, tempo de uma cidade, janela, música. Só regras fechadas: frase que não casa inteira segue o caminho normal.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public static class Assunto
{
    public const int Dura = 240; // segundos em que o assunto continua valendo
    static Acao A(string t, string alvo = "", int n = 0) { return new Acao { Tipo = t, Alvo = alvo, Num = n }; }
    // O valor de antes de cada mudança, para “volta como estava”; e o rumo da última (+1 subiu, -1 desceu), para “mais um pouco”.
    static readonly Dictionary<string, int> antes = new Dictionary<string, int>(); static readonly Dictionary<string, int> rumo = new Dictionary<string, int>();
    public static void Mudou(string coisa, int de, int para) { antes[coisa] = de; if (para != de) rumo[coisa] = para > de ? 1 : -1; }
    public static void Esquece() { antes.Clear(); rumo.Clear(); }
    static int Rumo(string coisa, Acao a) { int r; if (a.Tipo.EndsWith("-passo") && a.Num != 0) return Math.Sign(a.Num); return rumo.TryGetValue(coisa, out r) ? r : 0; }

    const string Pouco = @"(?:so )?(?:mais )?(?:um |bem )?(?:pouco|pouquinho|poquinho|tiquinho|tico|tantinho|bocadinho|cadinho)(?: mais| menos)?", Muito = @"(?:bem|muito|bastante|bem mais|muito mais|mais bastante)(?: mais)?";
    const string Desce = @"abaixa|abaixe|abaixar|abaixou|baixa|baixe|baixar|diminui|diminua|diminuir|desce|desca|reduz|reduza|mais baixo|mais baixinho|menos", Sobe = @"aumenta|aumente|aumentar|sobe|suba|subir|levanta|cresce|mais alto|mais forte";
    static string Limpo(string frase)
    {
        string f = Cerebro.Limpa(Tocador.Numeros(frase)), a; do { a = f; f = Regex.Replace(f, @"^(?:iris|e|agora|entao|ai|ah|oi|ei|ok|ta|bom|nao|hum|hm|poxa|nossa|por favor|pode|voce pode|da pra|consegue|so que|mas|na verdade|melhor|acho que) (?=\S)", ""); f = Regex.Replace(f, @" (?:iris|por favor|ai|entao|agora|pra mim|para mim|ta|tá|viu|ne|la|vai|mesmo|nele|nela|nisso|dele|dela)$", ""); } while (a != f); return f;
    }
    // Quanto: "um pouco" 10, "bem" 25, "mais 15" 15.
    static int Quanto(string f, int padrao) { var n = Regex.Match(f, @"\b(\d{1,3})\b"); if (n.Success) return Math.Min(100, int.Parse(n.Groups[1].Value)); return Regex.IsMatch(f, @"\b(?:pouquinho|poquinho|tiquinho|tico|tantinho|bocadinho|cadinho)\b") ? Math.Max(5, padrao / 2) : Regex.IsMatch(f, @"\b(?:bem|muito|bastante)\b") ? 25 : padrao; }

    public static Acao Segue(string frase, Acao ant)
    {
        if (ant == null || string.IsNullOrWhiteSpace(frase)) return null; if (ant.Tipo == "traducao" && Regex.IsMatch(ant.Alvo ?? "", "^(?:baixo|cima)$")) { var lg = Tradutor.Lugar(frase, true); if (lg != null) return lg; if (Regex.IsMatch(Limpo(frase), "^(?:desfaz|desfaca|volta|nao volta|deixa quieto)$")) return A("traducao", ant.Alvo == "baixo" ? "cima" : "baixo"); } if (Regex.IsMatch(ant.Tipo, "^(?:tocar|proxima|anterior|spotify|spotify-top|spotify-item|gosto-toca|musica-pos)$")) { string fs = Limpo(frase); if (Regex.IsMatch(fs, "^(?:" + Desce + "|" + Sobe + ")(?: " + Pouco + "| " + Muito + ")?$") && !Regex.IsMatch(fs, "^(?:desce|sobe|baixa)")) return A("volume-passo", "", (Regex.IsMatch(fs, "^(?:" + Desce + ")") ? -1 : 1) * Quanto(fs, 10)); } /* acabou de pôr música: "aumenta" é o som, não a letra da página */ var aqui = Lugar.Segue(frase, ant); if (aqui != null) return aqui; string f = Limpo(frase); if (f == "" || f.Split(' ').Length > 11) return null;
        bool som = ant.Tipo == "volume" || ant.Tipo == "volume-passo" || ant.Tipo == "mudo", brilho = ant.Tipo == "brilho";
        if (som || brilho) { var r = Nivel(f, ant, brilho); if (r != null) return r; }
        bool ponto = ant.Tipo == "musica-pos" || ant.Tipo == "video" && Regex.IsMatch(ant.Alvo, "^(?:volta|avanca|comeco)$");
        if (ponto) { var r = Ponto(f, ant); if (r != null) return r; }
        if (ant.Tipo == "video" && Regex.IsMatch(ant.Alvo, "^(?:velocidade|mais-rapido|mais-devagar)$"))
        {
            bool rapido = ant.Alvo == "mais-rapido" || ant.Alvo == "velocidade" && ant.Num > 100;
            if (Regex.IsMatch(f, @"^(?:mais rapido|mais veloz|acelera|acelera mais|aumenta|aumenta mais)(?: um pouco| um pouquinho)?$")) return A("video", "mais-rapido"); if (Regex.IsMatch(f, @"^(?:mais devagar|mais lento|diminui|diminui mais|abaixa|menos|desacelera)(?: um pouco| um pouquinho)?$")) return A("video", "mais-devagar");
            if (Regex.IsMatch(f, "^(?:mais|" + Pouco + ")$")) return A("video", rapido ? "mais-rapido" : "mais-devagar"); if (Regex.IsMatch(f, @"^(?:volta (?:ao |pro |para o )?normal|normal|volta como (?:estava|era|tava))$")) return A("video", "velocidade", 100);
        }
        if (ant.Tipo == "agua") { var ml = Regex.Match(f, @"^(?:(?:foi|foram|era|eram) )?(?:na verdade |so |uns )*(?<n>\d{2,4}) ?(?:ml|mililitros)(?: de agua)?$"); if (ml.Success && ant.Num != 0) return A("agua", "acerta", int.Parse(ml.Groups["n"].Value) - ant.Num); ml = Regex.Match(f, @"^mais (?<n>\d{2,4}) ?(?:ml|mililitros)?(?: de agua)?$"); if (ml.Success) return A("agua", "", int.Parse(ml.Groups["n"].Value)); if (Regex.IsMatch(f, "^(?:mais um copo|mais um|outro copo)$")) return A("agua", "", 200); }
        if (ant.Tipo == "tempo" || ant.Tipo == "tempo-papo" || ant.Tipo == "previsao" || ant.Tipo == "tempo-em") { var r = Clima.Segue(Cerebro.Limpa(frase), frase, ant); if (r != null) return r; }
        { var g = Geral.Segue(Cerebro.Limpa(frase), frase, ant); if (g != null) return g; }
        if (ant.Tipo == "nav" && Regex.IsMatch(ant.Alvo ?? "", "^(?:desce|sobe|rola|descer|subir)") && Regex.IsMatch(f, "^(?:mais|continua|de novo|desce mais|sobe mais|vai descendo|vai|" + Pouco + ")$")) { bool cima = ant.Alvo.StartsWith("s"); if (!(f == "desce mais" && cima) && !(f == "sobe mais" && !cima)) return A("nav", ant.Alvo, ant.Num); }
        bool toca = Regex.IsMatch(ant.Tipo, "^(?:tocar|pausar|proxima|anterior|spotify|spotify-top|spotify-item|gosto-toca|musica-qual|musica-pos)$") || som && Regex.IsMatch(ant.Alvo ?? "", "spotify");
        if (toca && ant.Tipo != "video") { var pt = Acerta.Parte(f); if (pt != null && !(ant.Tipo == "musica-pos" && ant.Alvo.Contains("|video"))) return pt; } // "solo", "no meio", "pro final", logo depois de uma música
        if ((toca || ponto) && Regex.IsMatch(f, @"^(?:do|no|pro|desde o) (?:comeco|inicio)$")) return ant.Tipo == "video" ? A("video", "comeco") : A("musica-pos", "comeco|" + (ponto && ant.Alvo.Contains("|") ? ant.Alvo.Split('|')[1] : "musica"));
        if ((toca || ponto) && Regex.IsMatch(f, @"^(?:quanto falta|falta quanto|falta muito)$")) return A("musica-pos", "quanto|"); if ((toca || ponto) && Regex.IsMatch(f, "^volta tudo$")) return A("musica-pos", "comeco|");
        if (ant.Tipo == "spotify" || ant.Tipo == "spotify-busca") // "coloca um reggae" … "do Bob Marley" … "não, é Peter Tosh" … "a versão ao vivo"
        {
            var mm = Regex.Match(f, @"^(?:(?:coloca|toca|poe|bota|quero)(?: ouvir)? )?(?:um |uma |algo |a |as |umas )?(?:d[oa]s?|de) (?<x>(?!novo\b|comeco\b|inicio\b|la\b|volta\b|lado\b|cima\b|baixo\b|meio\b|final\b|refrao\b|onde\b|youtube\b|mesm[oa]\b).{3,40})$"); if (mm.Success) return A("spotify", Escolha.EhEstilo(mm.Groups["x"].Value) ? (Escolha.EhEstilo(ant.Alvo) ? ant.Alvo + " de " : "") + mm.Groups["x"].Value : "musica de " + mm.Groups["x"].Value);
            mm = Regex.Match(Regex.Replace(Regex.Replace(Cerebro.Limpa(frase), "[,.!?]+", " "), @"\s+", " ").Trim(), @"^(?:(?:iris|nao|mas) )*(?:nao(?: (?:e|eh|era))?|eu (?:falei|disse|pedi|quis dizer)|quis dizer|essa nao(?: (?:e|eh))?)(?: a musica| a banda| o cantor| a cantora| a| o| do| da)? (?<x>[a-z0-9].{2,40})$"); if (mm.Success && !Regex.IsMatch(mm.Groups["x"].Value, @"^(?:isso|iss[oa]|essa|esse|ess[ea]s|outr[oa]|mais|menos|que|muito|bem|bom|boa|legal|top|lind[oa]|otim[oa]|ruim|ela|ele|assim|parar?|sair|pausar?|ver|abrir|por|para|pra|uma?|a primeira|a segunda|primeira|segunda|terceira|ultima|gost\w+|quer\w*|quero|precis\w+|sei|entend\w+|foi|faz|fecha|abre|coloca|toca|tem|da|ta|esta|obrigad\w+|deixa|volta|tira|nao|pode|vai|me|tudo|nada|agora|era|sou|estava|combina|pula|passa|troca|serve|curt\w+|consig\w+|aguent\w+|ouc\w+|escut\w+|preciso|acho|liga|import\w+|adianta|funcion\w+|to|estou)\b")) return A("spotify", mm.Groups["x"].Value);
            mm = Regex.Match(f, @"^(?:(?:coloca|toca|poe|bota|quero|tem)(?: ouvir)? )?(?:n?a )?(?:versao )?(?<x>ao vivo|acustica|remix|slowed|lenta|acelerada|instrumental|karaoke|no piano)(?: dela| dessa)?$"); if (mm.Success && !Regex.IsMatch(ant.Alvo, @"\b(?:ao vivo|acustica|remix|slowed)\b")) return A("spotify", ant.Alvo + " " + mm.Groups["x"].Value);
        }
        if (toca && ant.Tipo != "pausar" && Regex.IsMatch(Cerebro.Limpa(frase).Trim(), @"^(?:iris )?nao (?:gostei|curti)(?: muito)?(?: (?:dessa|dela|disso|dessa musica|dessa ai))?[ ,.]*(?:(?:passa|pula|troca|proxima|coloca outra|poe outra))?$")) return A("proxima");
        if (toca && Regex.IsMatch(f, "^(?:outra|outras|mais uma|mais) d(?:ess|est|el|o |a )")) { var o = Tocador.Entende("toca " + f); if (o != null && o.Alvo.StartsWith("artista")) return o; }
        if (toca)
        {
            if (Regex.IsMatch(f, @"^(?:outra|(?:toca |poe |coloca |bota |quero )?outra(?: musica)?|mais uma|proxima|passa|pula|pula (?:essa|mais uma)|essa nao|nao essa|troca|troca (?:essa|ela)|muda|nao gostei(?: dessa| dela)?)$")) return A("proxima");
            if (Regex.IsMatch(f, @"^(?:volta (?:ela|aquela|a outra|a de antes|uma)|a (?:outra|de antes|anterior)|aquela de antes)$")) return A("anterior");
            if (Regex.IsMatch(f, @"^(?:para|pausa|pare|pause|para (?:ela|isso)|pausa (?:ela|isso))$")) return A("pausar"); if (Regex.IsMatch(f, @"^(?:solta|continua|toca|play|volta a tocar|solta (?:ela|de novo)|pode soltar|toca (?:ela|de novo))$")) return A(ant.Tipo == "pausar" || f != "toca de novo" ? "tocar" : "musica-pos", ant.Tipo == "pausar" || f != "toca de novo" ? "" : "comeco|musica");
            if (Regex.IsMatch(f, @"^(?:de novo|repete|repete ela|outra vez|mais uma vez|toca ela de novo)$") && ant.Tipo != "proxima" && ant.Tipo != "anterior" && ant.Tipo != "musica-pos") return A("musica-pos", "comeco|musica");
        }
        // janela ou programa que acabou de abrir: "maximiza", "fecha ele", "coloca do lado direito"
        if (Regex.IsMatch(ant.Tipo, "^(?:app|janela-app|site-sem-app)$"))
        {
            string nome = ant.Alvo.Split('|')[0]; var m = Regex.Match(f, @"^(?<v>fecha|feche|minimiza|minimize|maximiza|maximize|esconde|traz|coloca|bota|poe|deixa|joga)(?: ele| ela| isso| esse| essa| de volta)?(?<r> (?:em |na |no |do |pra |para |a |o )*(?:tela cheia|lado (?:direito|esquerdo)|direita|esquerda|frente|outro monitor|outra tela))?$");
            if (m.Success && nome != "" && (m.Groups["r"].Success || Regex.IsMatch(m.Groups["v"].Value, "^(?:fech|minimiz|maximiz|escond)")) && !Regex.IsMatch(f, @"^(?:fecha|feche)$")) { var r = Cerebro.Pedido(m.Groups["v"].Value + " o " + nome + m.Groups["r"].Value); if (r != null && (r.Tipo == "janela-app" || r.Tipo == "fechar" || r.Tipo == "fechar-janela")) return r; }
        }
        return null;
    }
    static Acao Nivel(string f, Acao ant, bool brilho)
    {
        string alvo = brilho ? "" : ant.Alvo ?? "", coisa = brilho ? "brilho" : "som:" + alvo; if (!brilho && Regex.IsMatch(f, @"\b(?:do|no) (?:computador|pc|windows|geral)\b|\bgeral\b")) { alvo = ""; coisa = "som:"; f = Regex.Replace(f, @"(?: (?:o som|o volume|o|som|volume))?(?: (?:do|no|o))? (?:computador|pc|windows|geral)\b", "").Trim(); }
        f = Regex.Replace(f, brilho ? @" (?:o |a |do |da )?(?:brilho|tela|monitor)\b" : @" (?:o |a |do |da )?(?:som|volume)(?: (?:da musica|dela|dele))?\b", ""); f = Regex.Replace(f, brilho ? @"^(?:o )?brilho " : @"^(?:o )?(?:som|volume) ", "").Trim();
        Func<int, Acao> passo = n => brilho ? A("brilho", n > 0 ? "mais" : "menos", Math.Abs(n)) : A("volume-passo", alvo, n); Func<int, Acao> em = n => brilho ? A("brilho", "por", n) : A("volume", alvo, n);
        if (Regex.IsMatch(f, "^(?:" + Desce + ")(?: mais)?(?: (?:" + Pouco + "|" + Muito + @"|(?:em |uns |mais )?\d{1,3}(?: por cento)?))?$") && !Regex.IsMatch(f, @"^menos mais")) return passo(-Quanto(f, 10));
        if (Regex.IsMatch(f, "^(?:" + Sobe + ")(?: mais)?(?: (?:" + Pouco + "|" + Muito + @"|(?:em |uns |mais )?\d{1,3}(?: por cento)?))?$")) return passo(Quanto(f, 10));
        if (Regex.IsMatch(f, @"^(?:um pouco|um pouquinho|pouco|bem|muito) (?:menos|mais baixo)$|^" + Pouco + " (?:menos|mais baixo)$")) return passo(-Quanto(f, 10)); if (Regex.IsMatch(f, @"^(?:um pouco|um pouquinho|bem|muito) mais alto$")) return passo(Quanto(f, 10));
        int r = brilho ? ant.Alvo == "menos" ? -1 : ant.Alvo == "mais" ? 1 : Rumo(coisa, ant) : Rumo(coisa, ant);
        if (r != 0 && Regex.IsMatch(f, "^(?:mais|" + Pouco + "|" + Muito + @"|mais \d{1,3}(?: por cento)?|continua|vai mais|pode mais|de novo|outra vez|mais uma vez|ainda (?:ta|esta|e) pouco|foi pouco|quase nada|nao mudou nada|nem mudou)$")) return passo(r * Quanto(f, 10));
        if (r != 0 && Regex.IsMatch(f, @"^(?:exagerou|exagero|foi demais|demais|passou|passou do ponto|nem tanto|tanto nao|e demais|ficou demais|volta um pouco|volta um pouquinho)$")) return passo(-r * 5);
        if (Regex.IsMatch(f, brilho ? @"^(?:(?:ainda )?(?:ta|esta|ficou|continua) |ainda )?(?:muito |bem |um pouco )?(?:claro|forte)(?: ainda| demais)?$" : @"^(?:(?:ainda )?(?:ta|esta|ficou|continua) |ainda )?(?:muito |bem |um pouco )?alto(?: ainda| demais)?$")) return passo(-10);
        if (Regex.IsMatch(f, brilho ? @"^(?:(?:ainda )?(?:ta|esta|ficou|continua) |ainda )?(?:muito |bem |um pouco )?(?:escuro|fraco)(?: ainda| demais)?$" : @"^(?:(?:ainda )?(?:ta|esta|ficou|continua) |ainda )?(?:muito |bem |um pouco )?baixo(?: ainda| demais)?$|^(?:to|estou) ouvindo pouco$")) return passo(10);
        var v = Regex.Match(f, @"^(?:(?:coloca|coloque|deixa|deixe|poe|bota|muda|passa|quero|abaixa|baixa|aumenta|sobe|diminui) )?(?:so |somente )?(?:em |para |pra |no |uns |ate )?(\d{1,3})(?: por cento)?$"); if (v.Success && int.Parse(v.Groups[1].Value) <= 100 && (f.Length > 1)) return em(int.Parse(v.Groups[1].Value));
        v = Regex.Match(f, @"^(?:(?:coloca|deixa|poe|bota|vai|sobe|aumenta|abaixa|diminui) )?(?:tudo |ate )?(?:(?:pro|para o|no|ao|na|pra|para a|pela) )?(?<q>maximo|talo|minimo|metade|tudo|zero)$"); if (v.Success) { string q = v.Groups["q"].Value; return em(q == "metade" ? 50 : q == "minimo" ? 5 : q == "zero" ? 0 : Regex.IsMatch(f, "^(?:abaixa|diminui)") ? 5 : 100); }
        if (Regex.IsMatch(f, @"^(?:volta|deixa|coloca|poe)(?: ele| ela| tudo)? (?:como|do jeito que|no que|ao que|pro que|onde) (?:estava|tava|era)(?: antes)?$|^(?:desfaz|como (?:estava|tava|era)(?: antes)?|volta ao (?:normal|de antes)|volta o de antes)$")) { int n; if (antes.TryGetValue(coisa, out n)) return em(n); }
        if (!brilho && Regex.IsMatch(f, @"^(?:tira tudo|tira|muta|mudo|corta|zera|silencia|deixa (?:no )?mudo)$") && ant.Tipo != "mudo") return A("mudo", alvo); if (ant.Tipo == "mudo" && Regex.IsMatch(f, @"^(?:volta|volta o som|liga|liga de novo|tira do mudo|desmuta|pode voltar|solta)$")) return A("mudo", alvo);
        if (Regex.IsMatch(f, @"^(?:(?:assim|ai|agora|isso)? ?(?:ta|esta|ficou) (?:bom|otimo|perfeito|certo|legal|show)(?: assim)?|perfeito|assim|assim mesmo|deixa assim|boa|isso ai|otimo|bom assim)$")) return A("nada");
        return null;
    }
    static Acao Ponto(string f, Acao ant)
    {
        string op = ant.Tipo == "video" ? ant.Alvo : ant.Alvo.Split('|')[0], dica = ant.Tipo == "video" ? "" : ant.Alvo.Contains("|") ? ant.Alvo.Split('|')[1] : ""; int n0 = ant.Num > 0 ? ant.Num : 10; Func<string, int, Acao> faz = (o, n) => ant.Tipo == "video" ? A("video", o, n) : A("musica-pos", o + "|" + dica, n);
        if ((op == "marcado" || op == "parte") && Regex.IsMatch(f, @"^(?:vai |pula |volta )?(?:pr?[oa] |no |na |o |a )?(?:proxim[oa]|outr[oa]|seguinte|anterior|ultim[oa]|primeir[oa])(?: refrao| parte| vez)?$")) return A("musica-pos", ant.Alvo, Regex.IsMatch(f, "anterior") ? -1 : Regex.IsMatch(f, "ultim") ? 99 : Regex.IsMatch(f, "primeir") ? 1 : 98);
        if (Regex.IsMatch(f, "^(?:de novo|repete|outra vez|mais uma vez|volta)$") && (op == "marcado" || op == "parte")) return A("musica-pos", ant.Alvo, -1);
        bool anda = op == "volta" || op == "avanca"; string outro = op == "volta" ? "avanca" : "volta";
        var m = Regex.Match(f, @"^(?<v>volta|volte|avanca|avance|adianta|pula|vai)?(?: mais)?(?: (?:um pouco|um pouquinho|pouquinho|uns))?(?: (?<n>.+))?$"); int s = 0; bool tem = m.Success && m.Groups["n"].Success && Tocador.Segundos(m.Groups["n"].Value, out s); string verbo = m.Success ? m.Groups["v"].Value : "";
        if (m.Success && verbo != "" && verbo != "vai" && (!m.Groups["n"].Success || tem) && !Regex.IsMatch(f, "^(?:pula|volta)$")) return faz(verbo.StartsWith("volt") ? "volta" : "avanca", tem ? s : 10);
        var mn = Regex.Match(f, @"^(?:so )?mais (?<n>.+)$"); if (anda && mn.Success && Tocador.Segundos(mn.Groups["n"].Value, out s)) return faz(op, s);
        if (anda && Regex.IsMatch(f, "^(?:mais|" + Pouco + @"|de novo|outra vez|mais uma vez|continua|foi pouco|ainda nao|vai mais)$")) return faz(op, Regex.IsMatch(f, "inho") ? Math.Min(n0, 5) : n0);
        if (anda && Regex.IsMatch(f, @"^(?:passou|passou do ponto|passou um pouco|foi demais|demais|exagerou|menos|um pouco menos)$")) return faz(outro, Math.Max(5, n0 / 2));
        return null;
    }
}
