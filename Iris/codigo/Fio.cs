// O fio da fala (23/12/2026): gente hesita, gagueja, recomeça e muda de ideia no meio da frase. Aqui a fala vira o pedido que a pessoa quis fazer:
//  "é… abre o, abre o Chrome, não, o Spotify"        → "abre o Spotify"
//  "coloca o volume em 30, não, 40"                  → "coloca o volume em 40"
//  "abre o Chrome… deixa, toca uma música"           → "toca uma música"
//  "abre o Chrome, não, esquece"                     → desistiu
// Vale sempre a última correção. Quando não dá para saber o que a correção troca, a frase fica como veio e a IA (ou uma pergunta) resolve.
// O que a pessoa dita (escreve, digita, manda…) não é mexido. Tudo roda aqui, sem custo e sem internet.
using System;
using System.Linq;
using System.Text.RegularExpressions;

public static class Fio
{
    const RegexOptions I = RegexOptions.IgnoreCase;
    const string V = @"(?:abre|abra|abrir|fecha|feche|entra|vai|volta|coloca|coloque|bota|bote|p[õo]e|ponha|deixa|toca|toque|pausa|pause|para|continua|pula|passa|aumenta|aumente|abaixa|abaixe|diminui|diminua|minimiza|maximiza|restaura|mostra|mostre|me mostra|pesquisa|pesquise|procura|procure|busca|busque|liga|ligue|desliga|desligue|tira|tire|clica|clique|escreve|escreva|digita|digite|aperta|salva|salve|copia|cola|seleciona|traz|traga|joga|divide|me lembra|me avisa|me acorda|me diz|me fala|me explica|me recomenda|recomenda|indica|anota|anote|l[êe]|resume|resuma|come[çc]a|inicia|recarrega|atualiza|desce|desça|sobe|suba|manda|mande|envia|avan[çc]a|bloqueia|cria|crie|faz|fa[çc]a|monta|monte|organiza|calcula|traduz|traduza|desenha|circula|marca|sublinha|responde|responda|curte|muda|troca|acessa|instala|apaga|apague|v[êe]|olha|conta|explica|(?:eu )?quero|(?:eu )?queria)";
    const string Pausa = @"(?:\s*(?:,|;|\.{2,}|…|–|—)+\s*)", Fn = @"(?:o|a|os|as|um|uma|no|na|nos|nas|num|numa|do|da|dos|das|de|em|pro|pra|pros|pras|para|com|ao|à|às|que|e|eu|me|meu|minha|meus|minhas|esse|essa|este|esta|aquele|aquela|por|se|voc[êe])";
    const string Num = @"(?:\d+(?:[:h]\d{2}|[.,]\d+|h)?(?: e meia)?|(?:zero|um|uma|dois|duas|tr[êe]s|quatro|cinco|seis|sete|oito|nove|dez|onze|doze|treze|quatorze|catorze|quinze|dezesseis|dezessete|dezoito|dezenove|vinte|trinta|quarenta|cinquenta|sessenta|setenta|oitenta|noventa|cem|meia|meio-dia|meia-noite)(?: e (?:um|uma|dois|duas|tr[êe]s|quatro|cinco|seis|sete|oito|nove|meia))?)";
    const string Unid = @"(?:\s*(?:%|por cento|minutos?|min|horas?|segundos?|reais|mil|milh[õo]es|dias?|meses|m[êe]s|anos?|semanas?|v[íi]deos?|slides?|m[úu]sicas?|p[áa]ginas?|linhas?))";
    const string Dia = @"(?:hoje|amanh[ãa]|depois de amanh[ãa]|segunda|ter[çc]a|quarta|quinta|sexta|s[áa]bado|domingo)(?:[- ]feira)?", Lado = @"(?:esquerda|direita|cima|baixo|meio|centro)", Cor = @"(?:vermelh[oa]|azul|verde|amarel[oa]|rosa|rox[oa]|laranja|branc[oa]|pret[oa]|cinza|marrom)";
    const string Muletas = @"(?:tipo(?: assim)?|sei l[áa]|digamos(?: assim)?|como (?:é )?que (?:é|se )?(?:chama|fala|diz|é)(?: mesmo)?|qual (?:é|era) (?:mesmo )?o nome(?: mesmo)?|esqueci o nome|deixa eu (?:ver|pensar)(?: aqui)?|vamos ver|vejamos|assim|n[ée]|sabe|entendeu)";
    const string Forte = @"(?:quer dizer|ou melhor|melhor dizendo|digo|minto|ali[áa]s|corrigindo|me enganei|errei|falei errado|n[ãa]o (?:[ée]|era) (?:isso|esse|essa)(?: n[ãa]o)?|na verdade)", Fraca = @"(?:n[ãa]o(?:[,\s]+n[ãa]o)*|melhor|desculpa|perd[ãa]o|opa|pera[íi]?|pera a[íi]|espera(?: a[íi])?|calma)";
    static readonly Regex Dita = new Regex(@"^\W*(?:[ií]ris\W+)?(?:(?:pode|consegue|me|por favor|vai l[áa] e) )*(?:escrev[ae]|escrever|digit[ae]|dit[ae]|mand[ae]|envi[ae]|respond[ae]|coment[ae]|traduz|traduza|post[ae]|public[ae]|diz pr[ao]|fala pr[ao]|avisa pr[ao])\b", I);
    static readonly Regex Ensina = new Regex(@"^\W*(?:[ií]ris\W+)?(?:aprend[ae]|quando\b|sempre que|toda vez|vou te ensinar|guarda que|corrige isso|muda o atalho)", I);
    static readonly Regex Troca = new Regex(@"^(?<a>.+?)(?:[\s]*[,.…;!–—-]+\s*(?:(?:" + Forte + "|" + Fraca + @")[\s,.…;!]+)*?(?:" + Fraca + @"\s*[,.…;!–—]+|" + Forte + @"\b\s*[,.…;!–—]*)|\s+(?:quer dizer|ou melhor)\b\s*[,.…]*)\s*(?<n>\S.*)$", I | RegexOptions.Singleline);
    // O ouvido costuma engolir a vírgula depois do "não": "volume em 30, não 40", "abre o Chrome, não o Spotify".
    static readonly Regex TrocaSeca = new Regex(@"^(?<a>(?:[ií]ris\W+)?" + V + @"\s.+?)\s*[,.…;!]+\s*n[ãa]o\s+(?<n>(?:(?:(?:em|pra|para|pro|[àa]s|as|a|o|na|no|do|da|de)\s+)?" + Num + "(?:" + Unid + @")?|(?:o|a|no|na|pro|pra|do|da)\s+[\wÀ-ÿ]+(?:\s+[\wÀ-ÿ]+)?))\s*[.!]?\s*$", I);
    static readonly Regex Larga = new Regex(@"^(?<a>.+?)[\s]*[,.…;!–—-]+\s*(?:(?:(?:ah|melhor|bom|pera[íi]?|opa|quer dizer)[\s,.…]+|n[ãa]o\s*[,.…]+\s*))*(?:esquece(?: isso| tudo)?|deixa(?: (?:pra|para) l[áa]| quieto| isso)?|cancela(?: isso| tudo)?|n[ãa]o precisa(?: mais)?|nada disso|melhor n[ãa]o|desisti|mudei de ideia)(?:\s*[,.…;!]+\s*|\s+(?=" + V + @"\b)|\s*$)(?<n>.*)$", I | RegexOptions.Singleline);

    static string R(string s, string p, string q) { return Regex.Replace(s, p, q, I); }
    static int Pal(string s) { return s.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length; }

    // Sons e muletas que não dizem nada, gaguejos e recomeços.
    static string SemMuleta(string s)
    {
        s = R(s, @"(?<![\w-])(?:[aã]h+n+|h+[ãa]+n*|hu+m+|h+m+|u+h+m*|eh+|é{2,}|éh+|ã+h*n*)(?![\w-])[\s,.…]*", " ");
        s = R(s, @"^\s*é\s*(?:,|\.{2,}|…)+\s*", ""); s = R(s, @"(?<=[,.…]|\b" + Fn + @")\s*é\s*(?:,|\.{2,}|…)+\s*", " "); s = R(s, @"\s*(?:,|\.{2,}|…)+\s*é\s*[.…]*\s*$", "");
        s = R(s, @"(?<=[\wÀ-ÿ])\s*(?:,|\.{2,}|…)+\s*" + Muletas + @"\s*(?:,|\.{2,}|…)+\s*(?!" + V + @"\b|" + Forte + "|" + Fraca + @"\b|esquece|deixa|cancela)(?=[\wÀ-ÿ])", " "); // "aquele negócio, como é que chama, de planilha"
        s = R(s, @"\b(bota|volta|vai|coloca|muda|passa|entra|abre) (?:pro|pra|no|na) (?:o |a )?(?:do|da|o|a) (?=[\wÀ-ÿ])", "$1 no "); // "bota pro… do Spotify"
        for (int i = 0; i < 3; i++) s = R(s, @"(?:(?<=^)|(?<p>[,.…;]+)|(?<=\b" + Fn + @"))\s*\b(?:tipo(?: assim)?|sei l[áa]|digamos(?: assim)?|como (?:é )?que (?:é|se )?(?:chama|fala|diz|é)(?: mesmo)?|qual (?:é|era) (?:mesmo )?o nome(?: mesmo)?|esqueci o nome|deixa eu (?:ver|pensar)(?: aqui)?|vamos ver|vejamos|assim|n[ée]|sabe|entendeu)\b\s*(?:,|;|\.{2,}|…)+\s*", "${p} ");
        s = R(s, @"\s*(?:,|\.{2,}|…)+\s*(?:tipo(?: assim)?|sei l[áa]|ou (?:algo|alguma coisa|sei l[áa])(?: assim)?|alguma coisa assim|essas coisas|n[ée]|t[áa]|sabe|entendeu|viu)\s*[?.!…]*\s*$", "");
        s = R(s, @"\b(\w{2,5})\s*(?:-+|–|\.{2,}|…)\s*(?=\1\w)", ""); s = R(s, @"\b([b-df-hj-np-tv-z]\w?)\s*(?:-+|–|\.{2,}|…|,)\s*(?=\1\w{2})", ""); // "ab- abre", "Spo… Spotify"
        s = R(s, @"\b(" + V + @"|" + Fn + @")((?:\s+[\wÀ-ÿ]+){1,4}?)(?:[\s,.…–-]+\1\2\b)+", "$1$2"); // "abre o, abre o Spotify"
        s = R(s, @"\b(?!(?:para|n[ãa]o)\b)(" + Fn + @"|abre|toca|coloca|bota|mostra|pesquisa|procura|fecha|vai|quero)(?:[\s,.…–-]+\1\b)+", "$1"); s = R(s, @"\b(?:para)(?:[\s,.…–-]+(?=para\s+\w))", ""); // "o o o", "para, para o vídeo"
        s = R(s, @"\b(abr[ae]|fech[ae]|tir[ae]|bot[ae]|mostr[ae]|colo(?:ca|que)|aument[ae]|abaix[ae]|paus[ae]|lig[ae]|deslig[ae])-(o|a|os|as)\b", "$1 $2"); s = R(s, @"(?<=[\wÀ-ÿ])(?:\.+|…)\s+(?=(?:amanh[ãa]|hoje|depois de|(?:[àa]s|as) (?:\d|uma|duas|tr[êe]s|quatro|cinco|seis|sete|oito|nove|dez|onze|doze)|(?:na|no|do|da|dos|das|de|pra|pro|com|em|daqui|segunda|ter[çc]a|quarta|quinta|sexta|s[áa]bado|domingo)\s)[^.?!]*[.!]?\s*$)(?![^.]*\b" + V + @"\b)", " "); // "me lembra de pagar a luz. Amanhã às nove"
        string ant; do { ant = s; s = R(s, @"\b(?:o|a|os|as|um|uma|no|na|do|da|pro|pra)\s*(?:,|\.{2,}|…)+\s*(?=(?:o|a|os|as|um|uma|no|na|do|da|pro|pra|meu|minha|esse|essa|aquele|aquela)\s)", ""); } while (s != ant); // "abre o, a pasta"
        s = R(s, @"\b(?<!(?:e|que|qual|onde)\s)(" + Fn + @")\s*(?:\.{2,}|…|,)+\s*(?=[\wÀ-ÿ])(?!(?:n[ãa]o|quer dizer|ou melhor|esquece|deixa|digo|melhor|na verdade|" + V + @")\b)", "$1 "); // a pausa depois de "o", "pra", "de"
        s = R(s, @"^\s*(?:(?:eu )?(?:quero|queria|preciso)(?: que)?(?: voc[êe])?|voc[êe] pode|pode|(?:abre|abra|coloca|bota|p[õo]e|toca|pesquisa|procura|mostra|faz|cria|liga|manda|tira|mexe|muda|vai|entra|me)(?: (?:o|a|os|as|um|uma|no|na|do|da|pro|pra|isso|aquele|aquela|esse|essa))?)\s*(?:,|\.{2,}|…)+\s*(?=" + V + @"\s+\S)", ""); // começo falso: "coloca… abre o Spotify"
        return R(R(s, @"\s+([,.;!?…])", "$1"), @"\s{2,}", " ").Trim(' ', ',', ';', '–', '—');
    }

    static readonly string[][] Classes = { new[] { "às", @"(?:às|as(?=\s+\d))" }, new[] { "de", @"(?:de|do|da|dos|das)" }, new[] { "em", @"(?:em|no|na|nos|nas|num|numa)" }, new[] { "pra", @"(?:pra|pro|pros|pras|para(?: [oa]s?)?|ao|à)" }, new[] { "com", "com" }, new[] { "art", @"(?:o|a|os|as|um|uma|uns|umas|meu|minha|meus|minhas|esse|essa|este|esta|aquele|aquela)" } };
    const string Fim = @"(?:na|no|nas|nos|em|num|numa|pra|pro|para|às|com|por|at[ée]|e|que|depois|agora|amanh[ãa]|hoje)";

    // Põe a correção no lugar certo do que já tinha sido dito. Null: não dá para saber o que ela troca.
    public static string Encaixa(string antes, string novo)
    {
        antes = antes.Trim().TrimEnd('.', ',', ';', '…', '!', '?', ' ', '-', '–'); novo = novo.Trim(); string fim = Regex.Match(novo, @"[?]\s*$").Value.Trim(); novo = novo.TrimEnd('.', '!', '?', '…', ' ', ','); if (novo == "") return null; if (fim == "" && false) fim = "";
        var verbo = Regex.Match(novo, @"^(?<v>" + V + @")\b\s*(?<r>.*)$", I);
        if (verbo.Success && !(Regex.IsMatch(verbo.Groups["v"].Value, "^(?:para|marca)$", I) && Regex.IsMatch(verbo.Groups["r"].Value, @"^(?:[oa]s?\s|as?\s*\d)", I) && Regex.IsMatch(antes, @"\b(?:para|pra|pro)\b", I)))
        {
            var oracoes = Regex.Matches(antes, @"(?:^|,?\s+e\s+(?:depois\s+)?|,\s+)(?=" + V + @"\b)", I).Cast<Match>().ToList(); string cabeca = oracoes.Count > 1 ? antes.Substring(0, oracoes.Last().Index + oracoes.Last().Length) : ""; string ultima = antes.Substring(cabeca.Length);
            if (verbo.Groups["r"].Value == "") { var u = Regex.Match(ultima, @"^(?:.*?\b)?" + V + @"\b(?<o>.*)$", I); return u.Success ? cabeca + novo + u.Groups["o"].Value + fim : novo + fim; } // "abaixa o volume, não, aumenta"
            var pron = Regex.Match(novo, @"^(?<v>" + V + @")\s+(?:ele|ela|isso|esse|essa|esses|essas)$", I); if (pron.Success) { var u = Regex.Match(ultima, @"^(?:.*?\b)?" + V + @"\b(?<o>\s+\S.*?)(?:,?\s+e)?$", I); if (u.Success) return cabeca + pron.Groups["v"].Value + u.Groups["o"].Value + fim; } // "abre o Spotify e, não, fecha ele"
            return cabeca + novo + fim; // vale só o último pedido
        }
        if (Pal(novo) > 9 || Regex.IsMatch(novo, @"^(?:o que|que|qual|quais|como|quando|onde|quem|se|eu|voc[êe]|isso|n[ãa]o|foi|[ée]|t[áa]|est[áa])\b", I)) return null;
        // número por número, dia por dia, lado por lado, cor por cor
        var n1 = Regex.Match(antes, @"^(?<p>.*(?<![\wÀ-ÿ]))(?<n>" + Num + @")(?![\wÀ-ÿ])(?<u>" + Unid + @"(?![\wÀ-ÿ]))?(?<r>.*)$", I); var n2 = Regex.Match(novo, @"^(?:" + Fn + @"\s+|s[ãa]o\s+|uns\s+|umas\s+)*?(?<n>" + Num + @")(?![\wÀ-ÿ])(?<u>" + Unid + @"(?![\wÀ-ÿ]))?(?<r>.*)$", I);
        bool artigo = n2.Success && Regex.IsMatch(n2.Groups["n"].Value, "^(?:um|uma)$", I) && n2.Groups["r"].Value.Trim() != ""; bool artigo1 = n1.Success && Regex.IsMatch(n1.Groups["n"].Value, "^(?:um|uma)$", I);
        if (n1.Success && n2.Success && !artigo && !artigo1) { string r1 = n1.Groups["r"].Value, r2 = n2.Groups["r"].Value; if (Regex.IsMatch(r2, @"^\s*da\s", I)) r1 = R(r1, @"^\s*da (?:manh[ãa]|tarde|noite)", ""); if (r2.Trim() != "" && r1.Trim() != "" && !Regex.IsMatch(r2, @"^\s*(?:e|da|de|em|na|no)\b", I)) return null; return n1.Groups["p"].Value + n2.Groups["n"].Value + (n2.Groups["u"].Success ? n2.Groups["u"].Value : n1.Groups["u"].Value) + r2 + r1 + fim; }
        foreach (string c in new[] { Dia, Lado, Cor })
        {
            var c1 = Regex.Match(antes, @"^(?<p>.*(?<![\wÀ-ÿ]))" + c + @"(?![\wÀ-ÿ])(?<r>.*)$", I); var c2 = Regex.Match(novo, @"^(?:" + Fn + @"\s+)*(?<c>" + c + @")(?![\wÀ-ÿ])(?<r>.*)$", I);
            if (c1.Success && c2.Success) { string p = c1.Groups["p"].Value; if (c == Lado) { bool fem = Regex.IsMatch(c2.Groups["c"].Value, "a$", I) && !Regex.IsMatch(c2.Groups["c"].Value, "cima", I); var pre = Regex.Match(novo, @"^(?<f>" + Fn + @")\s", I); if (pre.Success) p = R(p, @"\b" + Fn + @"\s+$", "") + pre.Groups["f"].Value + " "; else if (!fem) p = R(p, @"\bna\s+$", Regex.IsMatch(c2.Groups["c"].Value, "cima|baixo", I) ? "em " : "no "); else p = R(p, @"\b(?:no|em)\s+$", "na "); } return p + c2.Groups["c"].Value + c1.Groups["r"].Value + c2.Groups["r"].Value + fim; }
        }
        // "a de imagens", "o do João": troca só o "de…"
        var eli = Regex.Match(novo, @"^(?:o|a|os|as)\s+(?<d>(?:de|do|da|dos|das)\s+.+)$", I); if (eli.Success) { var d1 = Regex.Match(antes, @"^(?<p>.*\s)(?:de|do|da|dos|das)\s(?<r>.*)$", I); return (d1.Success ? d1.Groups["p"].Value : antes + " ") + eli.Groups["d"].Value + fim; }
        foreach (var c in Classes)
        {
            var g = Regex.Match(novo, "^(?<f>" + c[1] + @")\s+(?<x>.+)$", I); if (!g.Success) continue;
            var a = Regex.Match(antes, @"^(?<p>(?:.*(?<![\wÀ-ÿ]))?)" + c[1] + @"\s+(?<m>(?:(?!(?<![\wÀ-ÿ])" + Fim + @"(?![\wÀ-ÿ])).)*)(?<r>.*)$", I);
            if (a.Success && a.Groups["m"].Value.Trim() != "") return a.Groups["p"].Value + novo + (a.Groups["r"].Value == "" ? "" : " " + a.Groups["r"].Value) + fim;
            if (c[0] != "art") return null;
            string nu = g.Groups["x"].Value; var q = Regex.Match(antes, @"^(?<p>.*(?<![\wÀ-ÿ])" + Fn + @")\s+(?<m>\S.*)$", I); if (q.Success) return q.Groups["p"].Value + " " + nu + fim; // "entra no YouTube, não, o Spotify"
            break;
        }
        string nome = novo; // só o nome: "toca Coldplay, não, Queen"
        if (Pal(nome) > 5) return null;
        var fx = Regex.Match(antes, @"^(?<p>.*(?<![\wÀ-ÿ])" + Fn + @")\s+(?<m>(?!" + Fn + @"\s).+)$", I); var vx = Regex.Match(antes, @"^(?<p>(?:.*\s)?(?:" + V + @"|[\wÀ-ÿ]+[aei]r))\s+(?<m>\S.*)$", I); if (!fx.Success && !vx.Success) return null;
        string semArt = R(nome, @"^(?:o|a|os|as)\s+", ""); return (vx.Success && (!fx.Success || vx.Groups["p"].Length > fx.Groups["p"].Length) ? vx.Groups["p"].Value + " " + nome : fx.Groups["p"].Value + " " + semArt) + fim;
    }

    // A frase como a pessoa quis dizer. desistiu: no fim ela largou o pedido.
    public static string Arruma(string frase, out bool desistiu)
    {
        desistiu = false; string s = (frase ?? "").Trim(); if (s.Length < 4 || s.Length > 400 || Ensina.IsMatch(s)) return s; var ps = Cerebro.Limpa(s).Split(' '); if (ps.Length > 2 && ps.Distinct().Count() == 1) return s; bool ditado = Dita.IsMatch(s); string original = s;
        if (ditado) { s = R(s, @"^((?:\W|[ií]ris)*(?:escreve|digita|manda|envia|responde|traduz))(?:[\s,.…]+\1\b)+", "$1"); }
        else s = SemMuleta(s);
        for (int i = 0; i < 5; i++)
        {
            var l = Larga.Match(s);
            if (l.Success && !ditado && Pal(l.Groups["a"].Value) >= 1 && !Regex.IsMatch(l.Groups["a"].Value, @"^\W*(?:n[ãa]o|sim|ok|t[áa]|bom|ah|[ií]ris|beleza)\W*$", I))
            {
                string n = l.Groups["n"].Value.Trim(); if (n == "") { desistiu = true; return s; }
                if (Regex.IsMatch(n, @"^(?:e |ent[ãa]o |s[óo] )?" + V + @"\b", I)) { s = R(n, @"^(?:e |ent[ãa]o |s[óo] )", ""); continue; }
            }
            var m = Troca.Match(s); if (!m.Success && !ditado) m = TrocaSeca.Match(s); if (!m.Success) break; string a = m.Groups["a"].Value.Trim(), novo = m.Groups["n"].Value.Trim();
            { string nv; do { nv = novo; novo = R(novo, @"^(?:" + Forte + "|" + Fraca + @")[\s]*[,.…;!]+\s*(?=\S)", ""); } while (nv != novo); } // "na verdade não, abre a Netflix"
            if (Regex.IsMatch(a, @"^\W*(?:n[ãa]o|sim|ok|t[áa]|bom|ah|opa|olha|[ií]ris|beleza|ent[ãa]o|desculpa|na verdade|(?:ah|ei|oi)\W+[ií]ris)\W*$", I) || Regex.IsMatch(a, @"\b(?:o que|que|palavra|isso|express[ãa]o)$", I)) break;
            if (ditado) { string va = Regex.Match(R(a, @"^\W*(?:[ií]ris\W+)?", ""), @"^\w{4}").Value; if (va == "" || !novo.StartsWith(va, StringComparison.OrdinalIgnoreCase)) break; s = novo; continue; }
            if (Regex.IsMatch(novo, @"^n[ãa]o\s+(?:" + V + @"|precisa|quero)\b[^,]*$", I)) { desistiu = true; return s; }
            var depois = Troca.Match(novo); string resto = ""; if (depois.Success && Regex.IsMatch(depois.Groups["a"].Value, @"\S")) { resto = novo.Substring(depois.Groups["a"].Length); novo = depois.Groups["a"].Value; }
            string junto = Encaixa(a, novo); if (junto == null) break; s = junto + resto;
        }
        s = Regex.Replace(s, @"\s{2,}", " ").Trim(); return s == "" ? original : s;
    }
    static readonly string[] Nh = "zero uma duas tres quatro cinco seis sete oito nove dez onze doze treze quatorze quinze dezesseis dezessete dezoito dezenove vinte".Split(' '); static readonly string[] Min = "meia|30 cinco|5 dez|10 quinze|15 vinte|20 trinta|30 quarenta|40 cinquenta|50".Split(' ');
    // "às nove", "às sete e meia", "às duas e quinze": hora falada vira número, só em lembrete, aviso e agenda.
    public static string Horas(string s)
    {
        if (!Regex.IsMatch(Cerebro.Limpa(s), @"\b(?:lembr|avis|acord|agend|marc|despert|alarme|compromisso|reuniao)")) return s;
        return Regex.Replace(s, @"(?<p>(?<![\wÀ-ÿ])(?:[àa]s|at[ée] [àa]s|pelas|l[áa] pelas|umas)\s+)(?<h>uma|duas|tr[êe]s|quatro|cinco|seis|sete|oito|nove|dez|onze|doze|treze|quatorze|quinze|dezesseis|dezessete|dezoito|dezenove|vinte)(?:\s+e\s+(?<m>meia|cinco|dez|quinze|vinte|trinta|quarenta|cinquenta))?(?![\wÀ-ÿ])(?!\s+(?:minutos|dias|pessoas|coisas|vezes))", m => { int h = Array.IndexOf(Nh, Cerebro.Limpa(m.Groups["h"].Value)); string mm = m.Groups["m"].Success ? Min.First(x => x.StartsWith(Cerebro.Limpa(m.Groups["m"].Value) + "|")).Split('|')[1] : ""; if (h < 0) return m.Value; return m.Groups["p"].Value + h + (mm == "" ? "" : ":" + mm.PadLeft(2, '0')); }, I);
    }
    public static string Arruma(string frase) { bool d; return Arruma(frase, out d); }

    // Parou no meio: a frase ainda vai continuar ("boto pro", "abre o… é…", "coloca o volume em").
    static readonly Regex Aberta = new Regex(@"(?:(?:^|\s)(?:o|a|os|um|uma|no|na|nos|nas|do|da|dos|das|de|em|pro|pra|pros|pras|com|ao|que|e|ou|mas|por|meu|minha|aquele|aquela|tipo|quer dizer|na verdade|ou melhor|sei l[áa]|deixa eu ver|como é que (?:é|chama|fala)|porque|se|ent[ãa]o|(?:ah|hu|h|u)m+|é+h*|[aã]h*n*)|,|\.{3}|…|-)\s*$", I);
    public static bool EmAberto(string texto) { string t = (texto ?? "").Trim(); if (t.EndsWith("?") || t.EndsWith("!") || Regex.IsMatch(t, @"\b(?:liga|desliga|fecha|abre) (?:o|a)$", I) && false) return false; return t != "" && Aberta.IsMatch(t.EndsWith(".") && !t.EndsWith("...") ? t.TrimEnd('.') : t); }
    // A última palavra pede outra ("bota pro", "abre o"): mesmo que as regras achem que dá para fazer, falta o resto.
    public static bool FaltaPalavra(string texto) { return Regex.IsMatch((texto ?? "").Trim(), @"\s(?:o|um|no|na|nos|nas|do|da|dos|das|de|em|pro|pra|pros|pras|com|ao|meu|minha|aquele|aquela)[\s.,…]*$", I); }
    // Duas falas seguidas que são uma só: "Boto pro" + "do Spotify", "abre o Chrome" + "não, o Spotify".
    public static string Junta(string antes, string agora, double segundos)
    {
        if (string.IsNullOrWhiteSpace(antes) || string.IsNullOrWhiteSpace(agora)) return null; string b = R(agora.Trim(), @"^(?:[aã]h+n*|hu+m+|é)[\s,.…]+", ""); bool comando = Regex.IsMatch(b, @"^(?:[ií]ris\W+)?" + V + @"\b", I) || b.EndsWith("?");
        if (EmAberto(antes) && segundos < 12 && !comando) return Arruma(antes.Trim().TrimEnd('.', '…', ',', ' ') + " " + b);
        var c = Regex.Match(b, @"^(?:(?:" + Forte + "|" + Fraca + @")[\s,.…]+)+(?<n>\S.*)$", I); if (!c.Success || segundos > 25 || Dita.IsMatch(antes)) return null; string n = c.Groups["n"].Value;
        if (Regex.IsMatch(n, "^" + V + @"\b\s+\S", I) || Regex.IsMatch(n, "^(?:eu |voc[êe] |isso |foi |est[áa] |t[áa] )", I)) return null; string e = Encaixa(Arruma(antes), n); return e == null || Cerebro.Limpa(e) == Cerebro.Limpa(antes) ? null : e;
    }
    // Fala de algo que está na tela ou que acabou de acontecer sem dizer o nome ("esse botão", "a de cima", "o último").
    static readonly Regex Aponta_ = new Regex(@"\b(?:ess[ea]s?|est[ea]s?|aquel[ea]s?|n?ess[ea]|n?est[ea]|d?ess[ea]|isso|disso|nisso|isto|aquilo|aqui|ali|ai em cima|la em cima|(?:d[eo]|a|o|no|na) (?:cima|baixo|lado|meio|canto)|embaixo|em cima|primeir[oa]|segund[oa]|terceir[oa]|ultim[oa]|outr[oa]|mesm[oa]|el[ea]|del[ea]|botao|icone|campo|aba|menu|na tela)\b");
    public static bool Aponta(string frase) { return Aponta_.IsMatch(Cerebro.Limpa(frase)); }
    // Tem um pedido, uma pergunta ou uma queixa aqui? Um pedaço solto ("é só uma dentro também essas coisas aí") não autoriza mexer em nada.
    static readonly Regex Quer = new Regex(@"\b(?:quero|queria|preciso|precisa|gostaria|da pra|daria|tem como|consegue|conseguiria|pode|poderia|podia|vamos|vamo|bora|ajuda|me [a-z]+|tenta|tente|nao (?:to|estou) (?:conseguindo|achando|ouvindo|vendo)|ta (?:muito|errado|ruim|alto|baixo|escuro|claro|feio|travad\w+)|falta|esqueceu|como|qual|quais|quanto|quantos|quantas|quando|onde|quem|por que|porque|o que|sera)\b".Replace("|como|qual|quais|quanto|quantos|quantas|quando|onde|quem|por que|porque|o que|sera)", ")")), Indaga = new Regex(@"^(?:(?:e|mas|entao|ai|tipo|olha|me (?:diz|fala|explica)|eu quero saber|sabe) )*(?:como|qual|quais|quanto|quantos|quantas|quando|onde|quem|por que|porque|o que|sera|que (?:horas?|dia|musica|filme|e isso))\b");
    static readonly Regex Verbo = new Regex(@"\b(?:abr|fech|entr|coloc|bot|poe|pon|deix|toc|toq|paus|continu|pul|pass|aument|abaix|diminu|minimiz|maximiz|restaur|mostr|pesquis|procur|busc|busq|lig|deslig|tir|clic|cliq|escrev|digit|apert|salv|copi|col|selecion|traz|trag|jog|divid|lembr|avis|acord|anot|resum|comec|inici|recarreg|atualiz|desc|desç|sob|sub|mand|avanc|bloque|cri|faz|fac|mont|organiz|calcul|traduz|desenh|circul|marc|sublinh|respond|curt|mud|troc|acess|instal|apag|envi|recomend|indic|explic|cont|compar|prepar|planej|escolh|arrum|corrig|exclu|delet|remov|adicion|inclu|preench|test|baix|compr|reserv|agend|program|lev|junt|separ|orden|filtr|renome|mov|volt|par|guard|grav|vai|vej|ve|olh|leia|le)(?:a|e|o|ar|er|ir|r|em|am|ue|ua|ei|ou|i|iu|ando|endo|indo|ga|ca|ha|ia)?(?:-(?:me|se|lo|la|os|as|o|a))?\b");
    public static bool TemPedido(string frase) { string f = Cerebro.Limpa(frase); return f != "" && ((frase ?? "").TrimEnd().EndsWith("?") || Quer.IsMatch(f) || Indaga.IsMatch(f) || Verbo.IsMatch(f)); }
}
