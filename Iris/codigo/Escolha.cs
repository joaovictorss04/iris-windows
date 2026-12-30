// Escolher a música certa (23/12/2026). "Coloca um reggae do Bob Marley" abria a busca certa, mas ela apertava o primeiro "Tocar" da janela: o da
// biblioteca dele ou o da busca anterior, que fica um instante na tela. Aqui: (1) o que ele quer — cantor, estilo, música, álbum ou playlist;
// (2) nota para cada resultado; (3) qual serve; (4) a conferência do que começou a tocar. Só regras, sem tela: Musica.cs é quem lê e aperta.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

public static class Escolha
{
    public class Quero { public string Busca = "", Titulo = "", Artista = "", Estilo = "", Tipo = "", Versao = ""; public bool Musica; /* Tipo: "", "playlist" ou "album"; Musica: ele disse "a música X" */ }
    public class Achado { public string Titulo = "", Tipo = "", Botao = ""; public List<string> Quem = new List<string>(); public int Ordem; public object E; public bool Tocando; public string Dono { get { return string.Join(", ", Quem.Take(2)); } } }
    public class Item { public string Tipo, Nome; public object E; }

    // ---------- (1) o que ele quer ----------
    const string Generos = @"sertanej[oa]s?|sofrencia|modao|modoes|rock|pop|mpb|funks?|rap|trap|hip ?hop|eletronicas?|house|techno|edm|dubstep|drum and bass|lo ?-?fi|pagodes?|sambas?|forro|piseiro|pisadinha|arrocha|axe|brega|gospel|louvor(?:es)?|adoracao|reggae|regue|regui|reggaeton|dub|ska|jazz|blues|bossa(?: nova)?|classicas?|orquestra|opera|metal|punk|indie|folk|country|soul|r ?(?:&|n|e)? ?b|disco|k ?-?pop|j ?-?pop|instrumenta(?:l|is)|phonk|synthwave|grunge|emo|frevo|maracatu|baiao|xote|salsa|bachata|tango|bolero|kizomba|afrobeats?|amapiano|drill|chill|chillout|flashbacks?|bregafunk|tecnobrega|vaporwave|city pop|enredo|capoeira";
    const string Climas = @"calm[oa]s?|tranquil[oa]s?|relaxantes?|animad[oa]s?|agitad[oa]s?|alegres?|felizes|feliz|tristes?|romantic[oa]s?|antig[oa]s?|velh[oa]s?|internaciona(?:l|is)|naciona(?:l|is)|brasileir[oa]s?|gring[oa]s?|american[oa]s?|frances[oa]s?|italian[oa]s?|espanhol[oa]s?|latin[oa]s?|japones[oa]s?|corean[oa]s?|african[oa]s?|arabes?|celtas?|medieva(?:l|is)|epic[oa]s?|infanti(?:l|s)|natalin[oa]s?|junin[oa]s?|gauch[oa]s?|nordestin[oa]s?|caipiras?|acustic[oa]s?|ambientes?|sensua(?:l|is)|motivaciona(?:l|is)|melancolic[oa]s?|leves?|pesad[oa]s?|suaves?|dancantes?|virais|viral";
    const string Momentos = @"academia|treino|treinar|malhar|correr|corrida|estudar|estudo|estudos|trabalhar|trabalho|dormir|sono|relaxar|descansar|meditar|meditacao|yoga|foco|focar|concentrar|concentracao|ler|leitura|cozinhar|limpar(?: a)? casa|faxina|dirigir|estrada|viagem|viajar|carro|festa|balada|churrasco|praia|verao|piscina|natal|ano novo|reveillon|carnaval|festa junina|sao joao|casamento|aniversario|amor|sofrer|chorar|dancar|jogar|jogo|gamer|jantar|bar|barzinho|boteco|cafe da manha|acordar|banho|namorar|crianca|criancas|bebe|igreja|filmes?|cinema|novelas?|series?|animes?|desenhos?|videogames?|tiktok|momento|agora|hoje|sucesso|epoca|infancia|adolescencia|roca|fazenda|velho oeste|faroeste|guerra|suspense|terror|halloween";
    const string Decada = @"(?:anos? |decada (?:de )?)(?:19|20)?\d0(?: (?:e|a) \d0)?|(?:de |dos )?(?:19|20)\d\d";
    static readonly Regex So = new Regex("^(?:(?:" + Generos + "|" + Climas + "|" + Momentos + "|" + Decada + @"|carioca|universitario|raiz|classicos?|pesado|melodico|melody|consciente|ostentacao|roots|nova|novos?|novas?|bons?|boas?|melhores|top|hits?|sucessos?|mais tocad[oa]s|de|do|da|dos|das|pra|para|com|e|em|no|na|eu|a|o|os|as|um|uma|musicas?|playlist|the best|bem|muito|mais|baixinho|gente) ?)+$");
    static readonly Regex TemEstilo = new Regex(@"\b(?:" + Generos + "|" + Climas + "|" + Momentos + "|" + Decada + @")\b");
    public static bool EhEstilo(string x) { x = Cerebro.Limpa(x); return x != "" && (Gostos.EhEstilo(x) || So.IsMatch(x) && TemEstilo.IsMatch(x)); }
    public static IEnumerable<string> GenerosDe(string x) { return Regex.Matches(Cerebro.Limpa(x), @"\b(?:" + Generos + @")\b").Cast<Match>().Select(m => m.Value).Where(Gostos.EhEstilo).Distinct().ToList(); }
    static bool Genero(string x) { return Regex.IsMatch(x, "^(?:" + Generos + @")(?: (?:carioca|universitario|raiz|classico|nacional|internacional|pesado|melody|roots|nova|bom|antigo|das antigas))*$"); }

    const string Coisa = @"musicas?|musiquinhas?|musicona|som|sons|sonzinho|sonzeira|cancao|cancoes|faixas?|hits?|sucessos?|algo|alguma coisa|qualquer coisa|qualquer (?:uma|musica)|alguma|coisas?|uma|um|umas|uns";
    static string Tira(string f)
    {
        string a; do { a = f; f = Regex.Replace(f, @"^(?:(?:pra|para) (?:tocar|mim|gente|nos)|tocar|ai|entao|agora|logo|aquel[ea]s?|algum|alguns|algumas?|umas?|uns?|um|o|a|os|as|boa|boas|bom|belo|bela) (?=\S)", ""); f = Regex.Replace(f, @"(?<=\S) (?:(?:la )?(?:no|do|pelo) spotify|(?:pra|para) (?:mim|gente|nos|(?:eu |a gente )?(?:ouvir|escutar|curtir|tocar))|por favor|por gentileza|ai|agora|entao|vai|viu|iris|hein|ta|beleza)$", ""); } while (a != f); return f.Trim();
    }
    static string Nome(string x) { string a; x = (x ?? "").Trim(); do { a = x; x = Regex.Replace(x, @"^(?:(?:a|o|os|as) )?(?:cantora?|banda|artista|dupla|grupo|mc da|dj da|compositora?|rapper) (?=\S)|^(?:o|a|os|as) (?=\S)", ""); x = Regex.Replace(x, @"(?<=\S) (?:qualquer(?: uma?)?|aleatoria|mesmo|bem famosa|famosa|mais famosa|das antigas|antigas?|boas?)$", ""); } while (a != x); return Conhecido(x.Trim()); }
    // Nome que a voz escreveu diferente: "em Dila", "Indola" → Indila; "Bobby Marley" → Bob Marley. Só artistas que ele já ouviu ou muito conhecidos.
    static readonly string[] Famosos = "bob marley|indila|coldplay|frank sinatra|the stranglers|the beatles|michael jackson|queen|ac/dc|metallica|nirvana|guns n roses|linkin park|imagine dragons|eminem|drake|rihanna|beyonce|adele|bruno mars|ed sheeran|the weeknd|billie eilish|dua lipa|lady gaga|shakira|post malone|travis scott|kendrick lamar|kanye west|snoop dogg|50 cent|tupac|daft punk|pink floyd|led zeppelin|red hot chili peppers|arctic monkeys|the rolling stones|elton john|elvis presley|abba|bon jovi|u2|oasis|radiohead|gorillaz|twenty one pilots|system of a down|slipknot|iron maiden|black sabbath|lana del rey|taylor swift|ariana grande|justin bieber|charlie brown jr|legiao urbana|raul seixas|tim maia|roberto carlos|racionais mc s|matue|teto|wiu|veigh|filipe ret|orochi|xamã|emicida|projota|hungria|marilia mendonca|jorge e mateus|henrique e juliano|gusttavo lima|zeca pagodinho|alcione|cartola|seu jorge|jorge ben jor|caetano veloso|gilberto gil|djavan|marisa monte|elis regina|tom jobim|chico buarque|cassia eller|cazuza|barao vermelho|titas|paralamas do sucesso|capital inicial|skank|jota quest|natiruts|armandinho|maneva|planta e raiz|o rappa|chimarruts|anitta|ludmilla|iza|gloria groove|pabllo vittar|luan santana|ana castela|tiao carreiro e pardinho|chitaozinho e xororo|vivaldi|beethoven|mozart|bach|chopin|hans zimmer|avicii|alok|vintage culture|david guetta|calvin harris|marshmello|alan walker|peter tosh|jimmy cliff|ub40|damian marley|ziggy marley|soja|shaggy|sean paul|bad bunny|daddy yankee|luis fonsi|bts|blackpink|stray kids|the mamas & the papas|eagles|america|creedence clearwater revival|dire straits|the police|sting|phil collins|a-ha|tears for fears|depeche mode|the cure|joy division|new order|david bowie|prince|madonna|whitney houston|stevie wonder|marvin gaye|ray charles|louis armstrong|nat king cole|miles davis|john coltrane|ella fitzgerald|amy winehouse|norah jones".Split('|').Select(x => string.Join(" ", Palavras(x))).ToArray();
    static string Junto(string x) { return Nomes.Chave(x).Replace(" ", ""); }
    static string Conhecido(string x)
    {
        if (x.Length < 4) return x; string k = Junto(x); IEnumerable<string> l = Famosos; try { l = Gostos.MaisOuvidos(40).Select(o => Cerebro.Limpa(o.Artista)).Concat(Famosos); } catch (Exception) { } var todos = l.ToList(); if (todos.Contains(x)) return x;
        var m = todos.Where(n => n.Length > 3).Select(n => new { n, p = Nomes.Parecido(k, Junto(n)) }).OrderByDescending(o => o.p).FirstOrDefault(); return m != null && m.p >= .82 && Math.Abs(m.n.Length - x.Length) <= 3 ? m.n : x;
    }
    // "Hotel California ao vivo", "a versão acústica de Creep": a versão pedida sai do nome e entra na nota.
    static readonly string[][] Versoes = { new[] { "ao vivo|live", "ao vivo live" }, new[] { "acustic[oa]|acoustic", "acustico acustica acoustic" }, new[] { "remix(?:ad[oa])?", "remix mix" }, new[] { "slowed(?: reverb)?|lent[oa]|desacelerad[oa]", "slowed slow reverb" }, new[] { "sped up|speed up|acelerad[oa]|rapid[oa]", "sped speed nightcore" }, new[] { "instrumental", "instrumental" }, new[] { "karaoke|playback", "karaoke playback instrumental" }, new[] { "(?:no |de )?piano", "piano" } };
    static string SemVersao(string f, Quero q)
    {
        foreach (var v in Versoes) { var m = Regex.Match(f, @"^(?<x>.{3,}?) (?:n?a )?(?:(?:versao|vers) )?(?:" + v[0] + ")$"); if (!m.Success) m = Regex.Match(f, @"^(?:versao|remix) (?:" + v[0] + @")? ?d[eoa]s? (?:musica )?(?<x>.{3,})$"); if (!m.Success || Regex.IsMatch(m.Groups["x"].Value, "^(?:musicas?|algo|som|uma|um)$") || EhEstilo(m.Groups["x"].Value)) continue; q.Versao = v[1]; return m.Groups["x"].Value; } return f;
    }
    static string Pedido(Quero q) { return q.Busca + " " + q.Versao; }
    static bool TemVersao(Quero q, string titulo) { var t = Palavras(titulo); string tt = " " + string.Join(" ", t) + " "; return q.Versao.Split(' ').Any(w => w.Length > 2 && w != "vivo" && w != "mix" && t.Contains(w)) || q.Versao.StartsWith("ao vivo") && tt.Contains(" ao vivo "); }
    static Quero Q(Quero q) { q.Busca = (q.Titulo != "" ? (q.Titulo + " " + q.Artista) : q.Artista != "" ? q.Artista : q.Estilo).Trim(); if (q.Tipo == "playlist" && q.Titulo != "") q.Busca = q.Titulo; if (q.Versao != "" && q.Titulo != "") q.Busca += " " + (q.Versao.StartsWith("ao vivo") ? "ao vivo" : q.Versao.Split()[0]); return q; }

    public static Quero Le(string pedido)
    {
        string f = Regex.Replace(Regex.Replace(Cerebro.Limpa(pedido), "[,.!?;:]+", " "), @"\s+", " ").Trim(); string cru = f; f = Tira(f); Match m; var q = new Quero(); if ((m = Regex.Match(f, "^d[eoa]s? (?<x>.{2,})$")).Success && Regex.IsMatch(cru, @"\b(?:umas?|algumas?|outras?|as?|aquelas?) d[eoa]s? ")) f = "musica " + f; /* "coloca uma do Tim Maia" */ f = SemVersao(f, q);
        if ((m = Regex.Match(f, @"^(?:playlist|lista)(?: de musicas?)?(?: (?:chamada|com o nome|de|do|da|dos|das|com|pra|para|que chama))? (?<x>.+)$")).Success) { q.Tipo = "playlist"; string x = m.Groups["x"].Value; if (EhEstilo(x)) q.Estilo = x; else q.Titulo = x; return Q(q); }
        if ((m = Regex.Match(f, @"^(?:album|disco|cd|lp)(?: (?:chamado|com o nome))? (?<x>.+)$")).Success) { q.Tipo = "album"; string x = m.Groups["x"].Value; var de = Regex.Match(x, @"^(?<t>.+) (?:d[eoa]s?|by) (?<a>.+)$"); if ((Regex.IsMatch(x, "^d[eoa]s? "))) q.Artista = Nome(Regex.Replace(x, "^d[eoa]s? ", "")); else if (de.Success) { q.Titulo = de.Groups["t"].Value; q.Artista = Nome(de.Groups["a"].Value); } else q.Titulo = x; return Q(q); }
        if ((m = Regex.Match(f, @"^(?:cantora?|banda|artista|dupla|grupo) (?<x>.+)$")).Success) { q.Artista = Nome(m.Groups["x"].Value); return Q(q); }
        // "a primeira/última/melhor música do X", "as mais tocadas do X"
        if ((m = Regex.Match(f, @"^(?:(?:primeira|ultima|melhor|melhores|principa(?:l|is)|mais (?:famosas?|tocadas?|ouvidas?|conhecidas?)|top|the best|sucessos|hits|classicos) ?)+(?:" + Coisa + @")?(?: (?:mais (?:famosas?|tocadas?|ouvidas?|conhecidas?)))? d[eoa]s? (?<x>.+)$")).Success) { string x = m.Groups["x"].Value; if (EhEstilo(x)) q.Estilo = x; else q.Artista = Nome(x); return Q(q); }
        if ((m = Regex.Match(f, "^(?:" + Coisa + ")(?: (?:" + Coisa + "))*(?: (?<x>.+))?$")).Success && (m.Groups["x"].Success || Regex.IsMatch(f, "^(?:" + Coisa + ")$")))
        {
            string x = m.Groups["x"].Value, cabeca = f.Substring(0, f.Length - x.Length).Trim(); if (x == "") { q.Estilo = "mais tocadas"; return Q(q); }
            if ((m = Regex.Match(x, @"^(?:que (?:se )?chama|chamad[ao]|com o nome(?: de)?|de nome|intitulad[ao]) (?<t>.+)$")).Success) { q.Musica = true; return Divide(q, m.Groups["t"].Value); }
            if ((m = Regex.Match(x, @"^d[eoa]s? (?<a>.+?) (?:que (?:se )?chama|chamad[ao]|com o nome(?: de)?|de nome|intitulad[ao]) (?<t>.+)$")).Success) { q.Musica = true; q.Titulo = Tira(m.Groups["t"].Value); q.Artista = Nome(m.Groups["a"].Value); return Q(q); }
            if ((m = Regex.Match(x, @"^(?:(?:n?o|d[oe]|com|de|em)? ?(?:estilo|vibe|clima|pegada|ritmo|genero)|(?:meio|bem|tipo|estilo)) (?:de |do |da )?(?<x>.+)$")).Success) { q.Estilo = Tira(m.Groups["x"].Value); return Q(q); }
            if ((m = Regex.Match(x, @"^(?<l>d[eoa]s?|pra|para) (?<x>.+)$")).Success)
            {
                string y = m.Groups["x"].Value, l = m.Groups["l"].Value; var de = Regex.Match(y, @"^(?<e>.+?) d[eoa]s? (?<a>.+)$"); if (de.Success && Genero(de.Groups["e"].Value) && !EhEstilo(de.Groups["a"].Value)) { q.Artista = Nome(de.Groups["a"].Value); return Q(q); }
                if (EhEstilo(y) || l.StartsWith("p") || Regex.IsMatch(y, @"^(?:filme|novela|serie|jogo|anime|desenho|comercial|propaganda|trilha|abertura|tema|tik ?tok|momento)\b")) { q.Estilo = (l.StartsWith("p") || Regex.IsMatch(y, "^(?:" + Momentos + ")$|^(?:filme|novela|serie|jogo|anime|desenho)") ? "musica " + l + " " : "") + y; return Q(q); }
                q.Artista = Nome(y); return Q(q);
            }
            if (x == "ao vivo") { q.Estilo = "musicas ao vivo"; return Q(q); } if (EhEstilo(x)) { q.Estilo = Regex.IsMatch(x, "^(?:" + Climas + "|classicas?|eletronicas?|instrumenta(?:l|is))$") ? (x.EndsWith("s") ? "musicas " : "musica ") + x : x; return Q(q); } if (DoGenero(q, x)) return Q(q);
            q.Musica = Regex.IsMatch(cabeca, "musica|cancao|faixa|som"); return Divide(q, x);
        }
        if ((m = Regex.Match(f, @"^(?:estilo|vibe|clima|tipo) (?:de |do |da )?(?<x>.+)$")).Success) { q.Estilo = m.Groups["x"].Value; return Q(q); }
        if (DoGenero(q, f)) return Q(q);
        if (EhEstilo(f)) { q.Estilo = Regex.Replace(f, @" (?:bom|boa|bons|boas|qualquer|legal)$", ""); return Q(q); }
        return Divide(q, f);
    }
    // "um reggae do Bob Marley", "rock dos anos 80", "um funk do bom"
    static bool DoGenero(Quero q, string f)
    {
        var m = Regex.Match(f, @"^(?<e>.+?) (?:d[eoa]s?|com) (?<a>.+)$"); if (!m.Success || !Genero(m.Groups["e"].Value)) return false; string a = m.Groups["a"].Value; if (EhEstilo(a) || Regex.IsMatch(a, "^(?:bom|brabo|bons|boa|antigamente|qualidade|raiz)$")) q.Estilo = EhEstilo(a) ? f : m.Groups["e"].Value; else q.Artista = Nome(a); return true;
    }
    // "Dernière Danse da Indila", "Tempo Perdido - Legião Urbana": título e cantor. "Garota de Ipanema" fica inteiro: quem decide é a nota.
    static Quero Divide(Quero q, string x)
    {
        x = Tira(x); var m = Regex.Match(x, @"^(?<t>.+) (?:d[oa]s?|by|com|na voz d[eoa]|-) (?<a>.+)$"); if (!m.Success) m = Regex.Match(x, @"^(?<t>.+) de (?<a>.+)$");
        if (m.Success) { string a = Nome(m.Groups["a"].Value); if (Famoso(a)) { q.Titulo = m.Groups["t"].Value.Trim(); q.Artista = a; return Q(q); } }
        q.Titulo = Famoso(Conhecido(x)) ? Conhecido(x) : x; return Q(q);
    }
    static bool Famoso(string a) { try { if (Gostos.MaisOuvidos(40).Any(o => Cerebro.Limpa(o.Artista) == a)) return true; } catch (Exception) { } return Famosos.Contains(a); }

    // ---------- (2) nota ----------
    static readonly Regex Versao = new Regex(@"\b(?:remix(?:es)?|mix|slowed|slow|sped|speed|reverb|nightcore|cover|covers|karaoke|playback|instrumental|piano|8d|live|ao vivo|acustic[oa]|acoustic|arrocha|versao|version|funk|mtg|mashup|tribut[eo]|lullaby|loop|demo|remake|edit|orchestral|bass boosted|piseiro|best part|x)\b"); // "Version" sozinha também aparece na original: pesa pouco
    static string[] Palavras(string x) { return Regex.Replace(Cerebro.Limpa(x), @"[^a-z0-9 ]", " ").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); }
    static readonly HashSet<string> Fracas = new HashSet<string>("the a o os as e and de do da dos das um uma of feat ft".Split(' '));
    // Quanto de "quer" está em "tem" (0 a 1), aceitando a grafia que a voz inventa. Sobra no resultado desconta pouco.
    public static double Casa(string quer, string tem)
    {
        var a = Palavras(quer); var b = Palavras(Regex.Replace(tem ?? "", @"\((?:feat|ft|with|com)\.? [^)]*\)|\s-\s(?:(?:20|19)\d\d )?(?:remaster(?:ed|izado)?|single version|mono version|radio edit|original).*$", " ", RegexOptions.IgnoreCase)); if (a.Length == 0 || b.Length == 0) return 0; string ja = Junto(string.Join(" ", a)), jb = Junto(string.Join(" ", b)); if (ja == jb && ja != "" || string.Join(" ", a) == string.Join(" ", b)) return 1;
        var fa = a.Where(w => !Fracas.Contains(w)).ToArray(); if (fa.Length == 0) fa = a; var fb = b.Where(w => !Fracas.Contains(w)).ToArray(); if (fb.Length == 0) fb = b; double soma = 0; int usadas = 0; var livres = fb.ToList();
        foreach (string w in fa) { double melhor = 0; string qual = null; foreach (string z in livres) { double p = w == z ? 1 : w.Length < 3 || z.Length < 3 || Regex.IsMatch(w + z, @"\d") ? 0 : Math.Max(Nomes.Parecido(Junto(w), Junto(z)), w.Length > 3 && z.Length > 3 && (z.StartsWith(w) || w.StartsWith(z)) ? .88 : 0); if (p > melhor) { melhor = p; qual = z; } } if (melhor >= .7 || melhor >= .58 && w[0] == qual[0] && fa.Length > 1) { soma += melhor; usadas++; livres.Remove(qual); } }
        double r = soma / fa.Length; if (r > 0) r -= Math.Min(.25, .05 * (fb.Length - usadas)); double inteiro = Nomes.Parecido(ja, jb); return Math.Max(0, Math.Max(r, inteiro >= .8 ? inteiro - .02 : 0));
    }
    static double Dele(string artista, Achado a) { return a.Quem.Count == 0 ? 0 : a.Quem.Select((x, i) => Casa(artista, x) - (i > 0 ? .04 : 0)).Max(); }
    static double Mexida(string pedido, string titulo) { string p = Cerebro.Limpa(pedido), t = Cerebro.Limpa(titulo); double d = 0; foreach (Match m in Versao.Matches(t)) if (!Regex.IsMatch(p, @"\b" + m.Value + @"\b")) d += Regex.IsMatch(m.Value, "^(?:version|versao|edit|mix)$") ? 8 : 22; return Math.Min(d, 45); }
    static bool EhSpotify(Achado a) { return a.Quem.Any(x => Cerebro.Limpa(x) == "spotify"); }
    // De 0 a mais ou menos 110. Abaixo de 45 não serve: melhor dizer que não achou do que tocar outra coisa.
    public const double Serve = 45;
    public static double Nota(Quero q, Achado a) { double n = Nota1(q, a); return n > 0 && q.Versao != "" ? n + (TemVersao(q, a.Titulo) ? 22 : -14) : n; }
    static double Nota1(Quero q, Achado a)
    {
        if (a.E == null && a.Botao == "" || Regex.IsMatch(a.Tipo, "^(?:Podcast|Epis|Perfil|Programa|Audiolivro|Gênero)")) return 0; bool mus = a.Tipo == "Música", lista = a.Tipo == "Playlist", art = a.Tipo == "Artista", alb = Regex.IsMatch(a.Tipo, "^(?:Álbum|Single|EP|Compila)"); double ordem = Math.Min(12, a.Ordem * .45), topo = a.Ordem == 0 ? 7 : 0, mexe = Mexida(Pedido(q), a.Titulo);
        if (q.Tipo == "playlist") { if (!lista) return 0; double c = q.Titulo != "" ? Casa(q.Titulo, a.Titulo) : Math.Max(Casa(q.Estilo, a.Titulo), EhSpotify(a) ? .55 : 0); return c < .5 ? 0 : 95 * c + topo - ordem + (EhSpotify(a) ? 8 : 0); }
        if (q.Tipo == "album") { if (!alb) return 0; double ct = q.Titulo == "" ? 1 : Casa(q.Titulo, a.Titulo), ca = q.Artista == "" ? 1 : Dele(q.Artista, a); return ct < .6 || ca < .6 ? 0 : 100 * Math.Min(ct, ca) - ordem * .5 - mexe * .5 - (a.Tipo == "Single" ? 10 : 0); }
        if (q.Titulo != "" && q.Artista != "") { double ct = Casa(q.Titulo, a.Titulo), ca = Dele(q.Artista, a); if (mus && ct >= .6) return 100 * ct * (ca >= .65 ? 1 : .55) + topo - ordem - mexe; return art && Casa(q.Artista, a.Titulo) > .8 ? 46 : 0; } // sem a música, toca o cantor
        if (q.Artista != "") return DoArtista(q.Artista, a, topo, ordem, mexe);
        if (q.Estilo != "") return DoEstilo(q.Estilo, a, topo, ordem);
        // Disse só um nome: pode ser música, cantor, os dois juntos ou uma playlist. Vale a melhor leitura.
        double n = 0; string x = q.Titulo, tudo = a.Titulo + " " + string.Join(" ", a.Quem); double igual = Casa(x, a.Titulo);
        if (mus && igual >= .62) n = 100 * igual + topo - ordem - mexe + (q.Musica ? 6 : 0);
        if (alb && igual >= .8) n = Math.Max(n, 82 * igual - ordem - mexe); if (lista && igual >= .8) n = Math.Max(n, (q.Musica ? 60 : 78) * igual + topo - ordem);
        foreach (Match m in Regex.Matches(x, @" (?:d[eoa]s?|by|com|-) | ")) { string t = x.Substring(0, m.Index), r = x.Substring(m.Index + m.Length); if (t == "" || r == "" || !mus) continue; double ct = Casa(t, a.Titulo), ca = Dele(r, a), ci = Casa(r, a.Titulo), cb = Dele(t, a); bool liga = m.Value != " "; if (ct >= .65 && ca >= .75) n = Math.Max(n, 100 * (ct * .6 + ca * .4) + topo - ordem - mexe - (liga ? 0 : 2)); if (!liga && ci >= .65 && cb >= .75) n = Math.Max(n, 98 * (ci * .6 + cb * .4) + topo - ordem - mexe); }
        if (art && Casa(x, a.Titulo) >= .8 || Dele(x, a) >= .8) n = Math.Max(n, DoArtista(x, a, topo, ordem, mexe) - (q.Musica && igual < .9 ? 4 : 0)); return n;
    }
    static double DoArtista(string quem, Achado a, double topo, double ordem, double mexe)
    {
        double noNome = Casa(quem, a.Titulo), dele = Dele(quem, a); if (a.Tipo == "Artista") return noNome >= .7 ? 100 * noNome : 0; if (a.Tipo == "Playlist") { if (noNome < .75 && !Regex.IsMatch(Cerebro.Limpa(a.Titulo), @"\b" + Regex.Escape(quem) + @"\b") || Regex.IsMatch(Cerebro.Limpa(a.Titulo), @"\b(?:cover|tribut[eo]|karaoke|parecid|tipo|estilo)\b")) return 0; return (EhSpotify(a) && Regex.IsMatch(a.Titulo, "^This Is", RegexOptions.IgnoreCase) ? 96 : 66) - ordem * .5; }
        if (dele < .7) return 0; return (a.Tipo == "Música" ? 76 : 62) * dele + topo - ordem - mexe * .5;
    }
    static double DoEstilo(string estilo, Achado a, double topo, double ordem)
    {
        string e = Regex.Replace(Cerebro.Limpa(estilo), @"^(?:musicas?) (?:de |do |da |pra |para )?", ""), t = Cerebro.Limpa(a.Titulo); double c = Casa(e, a.Titulo); int fora = Regex.Matches(t, @"\b(?:sertanejo|arrocha|funk|forro|piseiro|pagode|samba|rock|rap|trap|reggae|jazz|gospel|infantil|eletronica|metal|mpb|axe|brega|pop)\b").Cast<Match>().Select(m => m.Value).Distinct().Count(w => !Regex.IsMatch(Cerebro.Limpa(estilo), @"\b" + w));
        if (a.Tipo == "Playlist") { double n = 0; if (c >= .5) n = 84 * c + topo * 1.6; else if (EhSpotify(a)) n = 58; else if (a.Ordem == 0) n = 60; if (n == 0) return 0; n += (EhSpotify(a) ? 10 : 0) - ordem - fora * 14; if (Gostos.Lista(Gostos.Musica, false).Any(g => { string no = Cerebro.Limpa(g.Nome); return no.Length > 3 && t.Contains(no) && !Cerebro.Limpa(estilo).Contains(no); })) n -= 40; return n; }
        if (a.Tipo == "Álbum") return c >= .8 ? 50 * c - ordem : 0; return 0;
    }
    public static List<Achado> Ordena(Quero q, IEnumerable<Achado> l) { return l.Select(a => new { a, n = Nota(q, a) }).Where(x => x.n >= Serve).OrderByDescending(x => x.n).ThenBy(x => x.a.Ordem).Select(x => x.a).ToList(); }

    // Nenhuma playlist do estilo ("música do filme O Rei Leão"): a primeira música que o Spotify trouxe para essa busca.
    public static Achado Reserva(Quero q, IEnumerable<Achado> l) { return q.Estilo == "" || q.Tipo != "" ? null : l.Take(6).FirstOrDefault(a => a.Tipo == "Música"); }

    // ---------- os resultados, na ordem em que o Spotify mostra ----------
    static readonly Regex OTipo = new Regex(@"^(?:Explícito |Explicit |E )?(?<t>Música|Playlist|Álbum|Single|EP|Compilação|Artista|Podcast|Episódio|Perfil|Programa|Audiolivro|Gênero|Song|Album|Artist|Genre|Profile|Episode|Show)(?: •| Mais opções| More options|$)");
    static string EmPortugues(string t) { return t == "Song" ? "Música" : t == "Album" ? "Álbum" : t == "Artist" ? "Artista" : t == "Genre" ? "Gênero" : t == "Profile" ? "Perfil" : t; }
    public static List<Achado> Linhas(IEnumerable<Item> itens)
    {
        var l = new List<Achado>(); Achado a = null; Action guarda = () => { if (a != null && (a.Botao != "" || a.E != null)) { a.Ordem = l.Count; l.Add(a); } };
        foreach (var i in itens)
        {
            string n = Regex.Replace(i.Nome ?? "", @"\s+", " ").Trim(); if (n == "") continue; if (i.Tipo == "Group") { guarda(); a = new Achado { Titulo = n }; continue; } Match m; if (i.Tipo == "Button" && (m = Regex.Match(n, @"^(?:Tocar|Play|Pausar|Pause) (?<t>.+) (?:de|by) (?<d>.+)$")).Success && (a == null || a.Botao != "" || !n.EndsWith(" " + a.Titulo))) { guarda(); a = new Achado { Titulo = m.Groups["t"].Value, Tipo = "Música", Botao = n, E = i.E, Tocando = n.StartsWith("Paus") }; a.Quem.Add(m.Groups["d"].Value); continue; } /* na página de um cantor, álbum ou playlist: "Tocar Jamming de Bob Marley" */ if (a == null) continue;
            if (i.Tipo == "Button" && Regex.IsMatch(n, @"^(?:Tocar|Play|Pausar|Pause)(?: \S|$)")) { if (a.Botao == "" ) { a.Botao = n; a.E = i.E; a.Tocando = Regex.IsMatch(n, "^Paus"); } continue; }
            if (i.Tipo == "Button" && (m = Regex.Match(n, @"^(?<t>.+) (?:De|By) (?<d>.+)$")).Success && m.Groups["t"].Value.Trim() == a.Titulo && a.Tipo == "") { a.Tipo = "Playlist"; a.Quem.Add(m.Groups["d"].Value); continue; } // cartões da página de um estilo
            if (i.Tipo == "Hyperlink") { if (n != a.Titulo && !a.Quem.Contains(n)) a.Quem.Add(n); continue; } if ((m = OTipo.Match(n)).Success && a.Tipo == "") a.Tipo = EmPortugues(m.Groups["t"].Value);
        }
        guarda(); return l;
    }

    // ---------- (4) começou a certa? "Artista - Título" vem do nome da janela do Spotify ----------
    public static bool Confere(Quero q, Achado a, string artista, string titulo)
    {
        if (artista == "" && titulo == "") return false; if (a != null && a.Tipo == "Música") return Casa(a.Titulo, titulo) >= .7; string quem = q.Artista; if (quem == "" && a != null && a.Tipo == "Artista") quem = a.Titulo; if (quem != "") return Casa(quem, artista) >= .6 || Casa(quem, titulo) >= .8 || a != null && a.Tipo == "Álbum"; return true;
    }

    // ---------- o que está na tela do Spotify: "toca a primeira", "a segunda música", "a de cima" ----------
    static readonly string[] Pos = { "primeir", "segund", "terceir", "quart", "quint", "sext", "setim", "oitav", "non", "decim" };
    const string Por = @"(?:clica|clique|clicar|aperta|aperte|da play|de play|dar play|toca|toque|tocar|coloca|coloque|colocar|bota|bote|poe|ponha|solta|solte|seleciona|escolhe|escolha|quero|e|eh|pode ser|abre|abra)";
    public static Acao Entende(string frase)
    {
        string f = Regex.Replace(Regex.Replace(Cerebro.Limpa(frase), "[,.!?;:]+", " "), @"\s+", " ").Trim(), z; do { z = f; f = Regex.Replace(f, @"^(?:iris|nao|eu(?= quero)|e|entao|agora|ai|por favor|eu quero que voce|quero que voce|voce pode|pode) (?=\S)", ""); f = Regex.Replace(f, @"(?<=\S) (?:iris|por favor|pra mim|para mim|ai|agora|vai|hein|no spotify|do spotify|da tela|da lista|na tela|da busca|que apareceu|dos resultados|la)$", ""); } while (z != f);
        const string It = @"(?<i>musica|faixa|playlist|album|artista|cantora?)"; Match m = Regex.Match(f, "^(?:" + Por + @" )?(?:(?:pra|para) tocar |tocar )?(?:em |na |no |a |o |ess[ae] |est[ae] )*(?<p>primeir|segund|terceir|quart|quint|sext|setim|oitav|non|decim|ultim)[ao] " + It + "$"); if (!m.Success) m = Regex.Match(f, "^(?:" + Por + @" )(?:(?:pra|para) tocar )?(?:em |na |no |a |o |ess[ae] )*" + It + @" (?:numero )?(?<n>\d{1,2})$"); if (!m.Success && (m = Regex.Match(f, "^(?:" + Por + @" )(?:n?ess[ae] |na |no |a |o )?" + It + @" (?:la )?(?:de cima|do topo|mais em cima)$")).Success) return new Acao { Tipo = "spotify-item", Alvo = m.Groups["i"].Value, Num = 1 };
        if (!m.Success) return null; int n; if (m.Groups["n"].Success) n = int.Parse(m.Groups["n"].Value); else { string p = m.Groups["p"].Value; n = p == "ultim" ? -1 : Array.IndexOf(Pos, p) + 1; } return n == 0 || n > 60 ? null : new Acao { Tipo = "spotify-item", Alvo = m.Groups["i"].Value, Num = n };
    }
    public static Achado DaTela(List<Achado> l, string item, int n)
    {
        string t = Regex.IsMatch(item, "^(?:musica|faixa)$") ? "Música" : item == "playlist" ? "Playlist" : item == "album" ? "Álbum" : "Artista"; var s = l.Where(a => a.Tipo == t || t == "Música" && a.Tipo == "").ToList(); if (s.Count == 0) return null; return n == -1 ? s[s.Count - 1] : n <= s.Count ? s[n - 1] : null;
    }

    // ---------- prova ----------
    // Cada linha: pedido, cantor, título, estilo, tipo (vazio = não importa). Na pasta: as telas colhidas da busca, uma por arquivo.
    public static void Prova(string entrada, string saida)
    {
        var o = new StringBuilder(); foreach (string l in File.ReadAllLines(entrada, Encoding.UTF8)) { if (l.Trim() == "" || l[0] == '#') continue; var p = l.Split('\t'); if (p[0] == "tela") { var itens = File.ReadAllLines(Path.Combine(Path.GetDirectoryName(Path.GetFullPath(entrada)), p[1]), Encoding.UTF8).Skip(1).Select(x => x.Split('\t')).Select(x => new Item { Tipo = x[0], Nome = x[1], E = x }).ToList(); var ls = Linhas(itens); var q = Le(p[2]); var bons = Ordena(q, ls); o.AppendLine("tela\t" + p[2] + "\t" + string.Join(" || ", bons.Take(3).Select(b => b.Tipo + ": " + b.Titulo + " / " + b.Dono + " (" + Nota(q, b).ToString("0") + ", " + b.Ordem + "º)"))); } else { string alvo = p[0]; if (p[0] == "frase") { Acao ac = Cerebro.Compreende(p[1]); p[0] = p[1]; alvo = ac.Tipo == "spotify" ? ac.Alvo : null; if (alvo == null) { o.AppendLine(p[1] + "\t!" + ac.Tipo + ":" + ac.Alvo); continue; } } var q = Le(alvo); o.AppendLine(p[0] + "\t" + q.Artista + "\t" + q.Titulo + "\t" + q.Estilo + "\t" + q.Tipo + "\t" + q.Busca); } } File.WriteAllText(saida, o.ToString(), new UTF8Encoding(true));
    }
}
