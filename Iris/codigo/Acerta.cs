// Os pedidos de verdade que ela entendeu errado (registro de 21 a 23/12/2026) e as famílias deles: "a música em 100%" virava busca, "essa música em tela
// cheia" só dava play, "não, fecha o WhatsApp" virava desistência, o lembrete guardava "Coloque nos meus lembretes…". Regra fechada, antes das outras.
using System;
using System.Linq;
using System.Text.RegularExpressions;

public static class Acerta
{
    const RegexOptions I = RegexOptions.IgnoreCase;
    static Acao A(string t, string alvo = "", int n = 0) { return new Acao { Tipo = t, Alvo = alvo, Num = n }; }
    const string Verbo = @"(?:fecha|feche|abre|abra|coloca|coloque|bota|bote|p[õo]e|toca|toque|pausa|pause|aumenta|aumente|abaixa|abaixe|diminui|clica|clique|aperta|pesquisa|pesquise|procura|procure|mostra|mostre|tira|tire|minimiza|maximiza|pula|passa|desce|sobe|escreve|digita|liga|desliga|troca|muda)";

    // ---------- a frase, sem o que atrapalha ----------
    public static string Frase(string s)
    {
        if (string.IsNullOrWhiteSpace(s) || s.Length > 220) return s; string o = s;
        s = Regex.Replace(s, @"^(\W*(?:[ií]ris\W+)?)n[ãa]o\s*[,.!]\s*(?=" + Verbo + @"\s+(?!isso\b|nada\b|mais\b)\S+)", "$1", I); // "não, fecha o WhatsApp" é outro pedido, não uma desistência
        s = Regex.Replace(s, @"[,.!]\s*(?:vai|vamos|anda|bora)\s*[!.]*\s*$", "", I); if (Regex.IsMatch(s, @"^\W*(?:[ií]ris\W+)?(?:pausa|pause|para|pare|tira|abaixa|aumenta|volta|fecha|abre|coloca|minimiza)\b", I)) s = Regex.Replace(s, @"\s+(?:rapidinho|rapid[ãa]o|um instante|um instantinho|um minutinho|um segundinho)\W*$", "", I);
        s = Regex.Replace(s, @"^(\W*(?:e\s+)?)(?:volto|voltou|voltei|vou voltar)\s+(?:l[áa]\s+)?(?:pro|pra|para o|para a|ao)\s+(?=(?:YouTube|Spotify|Chrome|WhatsApp|Discord|Steam|Claude|Cloud|Figma|Blender|navegador|Word|Excel)\W*$)", "$1volta pro ", I); s = Regex.Replace(s, @"^(\W*(?:[ií]ris\W+)?)(?:abro|abrindo|abrisse)\s+(?=(?:o\s+|a\s+)?\w+\W*$)", "$1abre ", I);
        // lembrete: "coloque nos meus lembretes acordar às 7", "coloque e me lembre daqui a uma hora…"
        s = Regex.Replace(s, @"^(\W*(?:[ií]ris\W+)?)(?:coloca|coloque|colocar|bota|bote|p[õo]e|ponha|adiciona|adicione|anota|anote|marca|marque|inclui|inclua|registra)(?:\s+(?:pra mim|para mim|a[íi]))?\s+(?:n[oa]s?|em)\s+(?:minha\s+lista\s+de\s+|meus?\s+|minhas?\s+)?(?:lembretes?|avisos?)(?:\s*[,:])?(?:\s+(?:para|pra|de|que))?(?:\s+eu\s+(?:tenho|preciso|devo)(?:\s+(?:de|que))?)?\s+(?=\S)", "$1me lembra de ", I);
        s = Regex.Replace(s, @"^(\W*(?:[ií]ris\W+)?)(?:coloca|coloque|bota|anota|anote|marca|marque|pega|vem)(?:\s+a[íi])?\s+e\s+(?=me\s+(?:lembra|lembre|avisa|avise)\b)", "$1", I); if (Regex.IsMatch(s, @"^\W*(?:[ií]ris\W+)?me\s+(?:lembr|avis)", I)) s = Regex.Replace(s, @"(\b(?:horas?|minutos?|dias?|semanas?|amanh[ãa]|hoje|noite|tarde|manh[ãa]))\s+(?:para|pra)\s+eu\s+(?=\w+[aeio]r\b)", "$1 de ", I);
        s = Regex.Replace(s, @"^(\W*(?:[ií]ris\W+)?(?:me\s+)?(?:recomend\w+|indi(?:ca|que)|sug[ei]r\w+))\s+(?:pra|para)\s+mim\s+(?=\S)", "$1 ", I); if (Regex.IsMatch(s, @"^\W*(?:[ií]ris\W+)?(?:me\s+)?(?:recomend\w+|indi(?:ca|que)|sug[ei]r\w+)\b.*m[úu]sicas?\b", I)) s = Regex.Replace(s, @"\s+(?:d?no|do|pelo)\s+spotify\W*$", "", I);
        s = Regex.Replace(s, @"^\W*(?:[ií]ris\W+)?(?:me\s+)?(?:faz|fa[çc]a|calcula|calcule)\s+(?:(?:pra|para)\s+mim\s+)?(?:um\s+c[áa]lculo|uma\s+conta|a\s+conta|o\s+c[áa]lculo)(?:\s+(?:pra|para)\s+mim)?\s+(?:de\s+)?(?=[^?]*\d)", "quanto é ", I); s = Regex.Replace(s, @"^\W*\w+\s+(?:pra|para)\s+mim\W+(?:por\s+favor\W+)?(?=quanto\s+(?:que\s+)?(?:é|e|d[áa])\s+\d)", "", I);
        s = Regex.Replace(s, @"^(\W*)quanto\s+(?:que\s+)?(?:é|e|d[áa])\s+(?=\d)", "$1quanto é ", I);
        return Repetida(s) ?? (s.Trim() == "" ? o : s);
    }
    // Falou duas vezes a mesma coisa porque ela não atendeu na primeira: vale uma.
    static string Repetida(string s)
    {
        var p = Regex.Split(s.Trim(), @"\s*[.!?]+\s*").Select(x => Regex.Replace(x, @"^\W*[ií]ris\W+|\W+[ií]ris\W*$", "", I).Trim()).Where(x => x != "").ToArray(); if (p.Length > 1 && p.Length < 6 && p.All(x => Cerebro.Limpa(x) == Cerebro.Limpa(p[0]))) return p[0];
        var w = Regex.Split(s.Trim(), @"\s+"); var k = w.Select(x => Cerebro.Limpa(x)).ToArray(); for (int n = 3; n <= w.Length / 2; n++) { bool igual = true; for (int i = 0; i < n && igual; i++) igual = k[i] == k[n + i]; if (igual && w.Length - 2 * n <= 1 && (w.Length == 2 * n || Regex.IsMatch(k[w.Length - 1], "^(?:alo|oi|iris|ei|ta|ok)$"))) return string.Join(" ", w.Take(n)); } return null;
    }
    static string Limpo(string frase)
    {
        string f = Regex.Replace(Regex.Replace(Cerebro.Limpa(Tocador.Numeros(Regex.Replace(frase ?? "", @"(\d)\s*%", "$1 por cento"))), "[,.!?;:]+", " "), @"\s+", " ").Trim(), a; do { a = f; f = Regex.Replace(f, @"^(?:iris|oi|ei|ok|olha|entao|por favor|pode|voce pode|voce consegue|consegue|da pra|tem como|agora|ai|e|ta|eu quero que voce|quero que voce) (?=\S)", ""); f = Regex.Replace(f, @"(?<=\S) (?:iris|por favor|ai|agora|pra mim|para mim|viu|hein|ta|mesmo)$", ""); } while (a != f); return f;
    }

    // ---------- pedido certo, antes das outras regras ----------
    const string Poe = @"(?:coloca|coloque|colocar|deixa|deixe|deixem?|deixo|bota|bote|poe|ponha|passa|muda|quero|abaixa|abaixe|baixa|aumenta|aumente|sobe|diminui|toca)", Mus = @"(?:(?:o |a )?(?:som |volume )?(?:da |a |essa |dessa |minha )?(?:musica|faixa)|(?:o |no )?spotify)";
    const string VaiPra = @"(?:(?:vai|va|volta|volte|pula|pule|avanca|passa|coloca|coloque|bota|poe|toca|quero|repete|agora)(?: (?:ela|a musica|essa musica|direto|logo|ouvir))* )";
    // Um pedaço da música dito pelo nome. O que a letra não marca (ponte, segunda estrofe), ela diz que não sabe.
    public static Acao Parte(string x)
    {
        if (Regex.IsMatch(x, "^(?:pula|pule|passa|tira|corta|avanca) (?:a |o |essa |esse )?(?:logo )?(?:comeco|comecinho|inicio|introducao|intro)$")) return A("musica-pos", "intro|"); // "pula a intro" é passar dela
        x = Regex.Replace(x, "^" + VaiPra + "?(?:n?[oa] |d[oa] |pr?[oa] |para [oa] )?", ""); if (Regex.IsMatch(x, "^(?:comeco|comecinho|inicio|introducao|intro)$")) return A("musica-pos", "comeco|musica"); if (Regex.IsMatch(x, "^(?:meio|metade)$")) return A("musica-pos", "metade|musica"); if (Regex.IsMatch(x, "^(?:final|fim|finalzinho)$")) return A("musica-pos", "fim|musica");
        if (Regex.IsMatch(x, "^(?:solo|solinho)$")) return A("musica-pos", "marcado|musica|solo"); if (Regex.IsMatch(x, "^(?:primeir[ao] (?:estrofe|verso)|estrofe|parte cantada)$")) return A("musica-pos", "intro|musica"); return Regex.IsMatch(x, "^(?:ponte|pre refrao|(?:segund|terceir|ultim|proxim|outr)[ao] (?:estrofe|verso))$") ? A("fala", "Essa parte a letra não marca. Me diga um pedacinho do que ele canta nela, que eu acho.") : null;
    }
    public static Acao Entende(string frase)
    {
        if (string.IsNullOrWhiteSpace(frase) || frase.Length > 200) return null; string f = Limpo(frase); Match m;
        if ((m = Regex.Match(f, "^(?:" + Poe + " )?" + Mus + @" (?:ai |agora |so |toda )*(?:em |no |na |pra |para |a |ate )(?<n>\d{1,3})(?<p> por cento)?$")).Success && int.Parse(m.Groups["n"].Value) <= 100 && (m.Groups["p"].Success || Regex.IsMatch(f, @"\b(?:som|volume)\b|^(?:abaix|aument|diminu|baix|sobe)")) || (m = Regex.Match(f, "^" + Poe + " " + Mus + @" (?:ai |agora |so )*(?<n>\d{1,3}) por cento$")).Success && int.Parse(m.Groups["n"].Value) <= 100) return A("volume", "musica", int.Parse(m.Groups["n"].Value)); // "a música em 100%"
        if (Regex.IsMatch(f, @"^(?:(?:coloca|coloque|bota|bote|poe|deixa|deixe|quero|quero ver|queria ver|abre|mostra|ver) )?(?:so )?(?:a |essa |esta )?(?:musica|faixa|letra)(?: que (?:ta|esta) tocando)?(?: do spotify)? (?:em |na |no |de )?tela cheia$|^(?:eu )?(?:quero|queria) ver so (?:a |essa )?musica(?: que (?:ta|esta) tocando)?$")) return A("tela-midia", "spotify", 1);
        if (Regex.IsMatch(f, @"^(?:(?:coloca|coloque|bota|bote|poe|toca|toque|volta|recomeca|comeca) )?(?:do comeco|do inicio|do zero) (?:a |essa |esta |dessa )?(?:musica|faixa)$")) return A("musica-pos", "comeco|musica");
        // guardar a que está tocando: "salvar como música favorita", "coloque em curtidas" (a voz escreve "coloquem curtidas")
        if (Regex.IsMatch(f, @"^(?:quero |pode )?(?:salva|salvar|salve|coloca|colocar|coloque|coloquem|bota|bote|poe|adiciona|adicionar|adicione|guarda|guardar|guarde|marca|marcar|marque|joga)(?: (?:ela|essa|esta|essa ai|(?:essa |esta |a )?(?:musica|faixa)(?: que (?:ta|esta) tocando)?|isso))? (?:como|nas?|em|entre as|(?:pr?|par)as?|as) ?(?:(?:minhas?|uma|umas) )?(?:musicas? )?(?:curtidas?|favoritas?|preferidas?)(?: (?:do|no) spotify)?$|^coloquem (?:minhas )?(?:musicas )?curtidas$|^(?:salva|salvar|salve|coloca|coloque|adiciona|adicione|guarda)(?: (?:ela|essa|essa musica|a musica))? (?:nos|em|aos) (?:meus )?favoritos do spotify$") && !Regex.IsMatch(f, @"^(?:coloca|coloque|bota|poe) as (?:minhas )?(?:musicas )?(?:curtidas|favoritas|preferidas)")) return A("musica-pos", "curtir|");
        if (Regex.IsMatch(f, "^(?:a )?proxima (?:moca|musa|musca|music|muzica|musicas)$")) return A("proxima"); // como a voz escreve "próxima música"
        // partes da música: "refrão" sozinho, "vai pro meio da música", "primeira estrofe"
        if ((m = Regex.Match(f, "^" + VaiPra + "?(?:n?o |a[io]? |pr?o |para o )?(?<q>primeiro |segundo |terceiro |ultimo |proximo |outro )?refrao(?: de novo| outra vez)?$")).Success) { string q = m.Groups["q"].Value.Trim(); return A("musica-pos", "marcado||refrao", q == "primeiro" ? 1 : q == "segundo" ? 2 : q == "terceiro" ? 3 : q == "ultimo" ? 99 : q == "proximo" || q == "outro" ? 98 : Regex.IsMatch(f, "^(?:volta|volte|repete)|de novo$|outra vez$") ? -1 : 0); }
        if ((m = Regex.Match(f, "^" + VaiPra + "?(?:n?[oa] |pr?[oa] |para [oa] )?(?<x>.+?) (?:da|dessa|desta|na|nessa) (?:musica|faixa|cancao)$")).Success) { var pm = Parte(Regex.IsMatch(f, "^(?:pula|pule|passa|tira|corta|avanca) ") ? Regex.Replace(f, " (?:da|dessa|desta|na|nessa) (?:musica|faixa|cancao)$", "") : m.Groups["x"].Value); if (pm != null) return pm; }
        if (Regex.IsMatch(f, @"^(?:pausa|pause|para|pare) (?:ela|essa|essa ai|a musica|essa musica)$")) return A("pausar"); if (Regex.IsMatch(f, @"^(?:aperta|aperte|clica|clique|da|de)(?: n?o)?(?: botao)?(?: d[eo])? play$")) return A("tocar");
        if (Regex.IsMatch(f, @"^(?:me (?:diz|fala|conta) )?(?:qual|que|como)(?: (?:e|eh|que e))?(?: o)?(?: (?:nome|titulo))?(?: (?:da|dessa|desta|a|essa|esta|se chama a|chama a|se chama essa))? ?(?:musica|cancao|som)(?: (?:essa|e essa))?(?: que)?(?: (?:voce|vc|ai))?(?: (?:que )?(?:ta|esta) (?:tocando|colocando|passando))$")) return A("musica-qual");
        if ((m = Regex.Match(f, @"^(?:pesquisa|pesquise|procura|procure|busca|busque|acha|ache)(?: pra mim| para mim)? (?:la )?(?:no|dentro do) spotify (?:pel[ao] |por |a |o |uma? )?(?:musica |cancao |banda |cantora? |artista |playlist |album )?(?:chamad[ao] |com o nome (?:de )?|que chama |(?:que )?(?:ela )?(?:e|eh) assim |d[eoa] )?(?<x>.{2,60})$")).Success || (m = Regex.Match(f, @"^(?:pesquisa|pesquise|procura|procure|busca|busque)(?: pra mim| para mim)? (?:pel[ao] |por |a |o |uma? )?(?:musica |cancao |banda |cantora? |artista |playlist |album )?(?:chamad[ao] |com o nome (?:de )?|que chama )?(?<x>.{2,60}?) (?:la )?no spotify$")).Success) return A("spotify-busca", Clima.Original(frase, m.Groups["x"].Value));
        if ((m = Regex.Match(f, @"^(?:pesquisa|pesquise|procura|procure|busca|busque|acha|ache|encontra)(?: pra mim| para mim)? (?:a |uma |aquela |essa )?(?:musica|cancao) (?:no spotify )?(?:(?:que )?(?:ela )?(?:e|eh) assim |que (?:ela )?(?:se )?chama |chamada |com o nome (?:de )?|de nome )?(?<x>.{2,60})$")).Success && !Regex.IsMatch(f, @"\b(?:arquivos?|pastas?|computador|pc|mp3|youtube|video|baix\w+|downloads?|google|internet|parecid\w+|que (?:fala|diz|toca|tocou|eu)|salva|aqui)\b|musica (?:nova|boa|pra|para)\b")) return A("spotify-busca", Clima.Original(frase, Regex.Replace(m.Groups["x"].Value, " no spotify$", "")));
        if ((m = Regex.Match(f, @"^(?:coloca|coloque|poe|bota|adiciona|adicione|marca|marque|anota|anote|registra|soma|conta)(?: ai)?(?: mais)? (?<n>\d{2,4}) ?(?:ml|mililitros)(?: de agua| d agua)?(?: que (?:eu )?(?:bebi|tomei))?$")).Success) return A("agua", "", Math.Min(2000, int.Parse(m.Groups["n"].Value)));
        if (Regex.IsMatch(f, @"^(?:abre|abra|abrir)(?: (?:uma?|a|o))?(?: nova)? (?:guia|aba|janela|navegador|pagina) (?:anonim[ao]|privad[ao])(?: (?:no|do) (?:chrome|navegador|google))?$|^(?:abre|abra) (?:o )?(?:chrome|navegador) (?:no |em )?(?:modo )?(?:anonimo|privado)$")) return A("pc", "anonima");
        if (Regex.IsMatch(f, @"^(?:quais (?:sao )?(?:as )?(?:minhas )?janelas(?: (?:abertas|que (?:eu )?(?:tenho|tem|estao) (?:abertas?|aberto)|estao abertas|eu tenho))?|(?:que|quais) janelas (?:eu )?(?:tenho|estao|tem|ta|tao) (?:abertas?|aberto)|o que (?:eu tenho|ta|esta|tem) aberto)$")) return A("janelas");
        if (Regex.IsMatch(f, @"^(?:vai|va|entra|abre|abra|clica|mostra)(?: la)? (?:no|em|o|pro|para o) (?:meu )?perfil$")) return A("tela-clicar", "perfil", 1);
        if ((m = Regex.Match(f, @"^(?:(?:me )?(?:desenha|mostra|marca|circula|aponta|destaca|acha|diz|fala)(?: (?:pra|para) mim)?(?: (?:n[ao]|aqui n[ao]) (?:minha )?tela)?(?: (?:pra|para) mim)? )?(?:aonde|onde)(?: e que)? (?:ta|esta|tem|aparece)(?: escrito)?(?<e> escrit[ao])?(?: (?:aqui )?(?:n[ao]|aqui n[ao]) (?:minha )?tela)?(?: (?:a palavra|o nome|a frase|o texto))? (?<x>.{2,50}?)(?: (?:aqui )?n[ao] (?:minha )?tela| aqui)?$")).Success && f.Contains("escrit")) { string x = Regex.Replace(m.Groups["x"].Value, @"^(?:escrit[ao] )?(?:a palavra |o nome |a frase |o texto )?", ""); if (x != "") return A("anota", "marca|circulo|" + Clima.Original(frase, x).Replace('|', ' ') + "||"); }
        return null;
    }
    // Só quando nada mais entendeu: "em 20%", "deixa em 100%", "só em 30%" é o som do computador; e o que ela ainda não sabe, sem prometer.
    public static Acao Resto(string frase)
    {
        string f = Limpo(frase); var m = Regex.Match(f, "^(?:" + Poe + @" )?(?:ela |ele |isso |tudo )?(?:ai |agora |so |somente )*(?:em |no |na |pra |para |ate )?(?<n>\d{1,3}) por cento$"); if (m.Success && int.Parse(m.Groups["n"].Value) <= 100) return A("volume", Regex.IsMatch(f, @"\bela\b") ? "musica" : "", int.Parse(m.Groups["n"].Value));
        if (Regex.IsMatch(f, @"^me (?:avisa|avise|fala|fale|chama|chame) (?:quando|assim que|na hora que|logo que) (?!eu\b|for\b|der\b|chegar\b|bater\b|faltar\b).{2,60}\b(?:termina\w*|acaba\w*|fica\w* pront\w+|responde\w*|para\w* de \w+|baixa\w*|chega\w*|carrega\w*)\b.{0,30}$")) return A("fala", "Isso eu ainda não sei fazer: ficar olhando a tela e avisar quando acabar. Posso te lembrar de olhar: diga “me lembra daqui a 5 minutos”.");
        return null;
    }
    // ---------- o alvo, sem as palavras que só explicam ----------
    public static Acao Alvo(Acao r, string frase)
    {
        if (r == null || string.IsNullOrEmpty(r.Alvo)) return r; string x = r.Alvo;
        if (r.Tipo == "tela-clicar" || r.Tipo == "whatsapp-conversa") { x = Regex.Replace(x, @"^.*?\b(?:com|de|sob)\s+(?:o\s+)?(?:nome|t[íi]tulo)\s+(?:de\s+)?(?=\S)|^(?:o\s+)?(?:nome|t[íi]tulo)\s+(?=\S)|^.{0,24}?\b(?:chamad[oa]|que se chama|que chama)\s+(?=\S)", "", I); x = Regex.Replace(x, @"(?<=\S)\s+(?:pra|para)\s+(?:que\s+)?(?:eu|mim|a gente|gente)\s+\S.*$", "", I); if (r.Tipo == "tela-clicar") x = Regex.Replace(x, @"^(?:n?ess[ea]|n?est[ea])\s+(?:m[úu]sica|v[íi]deo|playlist|conversa|bot[ãa]o|link|projeto)\s+(?=\S{2})(?!d[eoa]\b|que\b|com\b|ali\b|a[íi]\b|aqui\b)", "", I); }
        if (r.Tipo == "spotify") x = Regex.Replace(x, @"^(?:a[íi]\s+)?(?:l[áa]\s+)?(?:no|do|pelo|em)\s+spotify\s+(?=\S)", "", I); // "coloca no Spotify a música X"
        if (r.Tipo == "spotify" && Regex.IsMatch(Cerebro.Limpa(x), "^d[oa]s? ") && Regex.IsMatch(Cerebro.Limpa(frase), @"\b(?:umas?|algumas?|outras?|aquelas?|algo) d[oa]s? ")) x = "música " + x; // "coloca uma do Tim Maia": sem o "uma", viraria o nome de uma música
        if (r.Tipo == "fechar") { var m = Regex.Match(Cerebro.Limpa(x), @"^(?<a>\w+) d[oa] (?<b>spotify|youtube|chrome|whatsapp|discord|steam|figma|claude|word|excel)$"); if (m.Success && !Regex.IsMatch(m.Groups["a"].Value, "^(?:aba|guia|conversa|video|musica|playlist|menu|painel|chamada|call|conta|extensao|arquivo|projeto|documento|planilha)$")) x = m.Groups["b"].Value; }
        if (x.Trim().Length > 0) r.Alvo = x.Trim(); return r;
    }
}
