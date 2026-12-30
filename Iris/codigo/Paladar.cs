// O gosto de HOJE (22/12/2026): um pedido de "coloque uma música" trazia o que a pessoa escutava antes e não escuta mais.
// Aqui ficam: as frases de quem mudou de gosto, a escolha explicada ("por que você colocou essa?") e a conferência da música que começou.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;

public static partial class Gostos
{
    // Cada música ouvida vale metade depois de três semanas: o que ele ouvia no ano passado não manda mais.
    const double MeiaVida = 21; public static DateTime Hoje { get { return Relogio ?? DateTime.Now; } } public static DateTime? Relogio; // só para as provas
    static double Dias(string quando) { DateTime q; return DateTime.TryParse(quando, out q) ? Math.Max(0, (Hoje - q).TotalDays) : 0; }
    static double Murcha(double dias) { return Math.Pow(.5, dias / MeiaVida); }
    static double Forca(ArtistaOuvido o) { return o.Forca == 0 ? o.Vezes - 1.5 * o.Puladas : o.Forca; }
    static double Peso(ArtistaOuvido o) { return Forca(o) * Murcha(Dias(o.Ultima)); }
    static double PesoDito(Gosto g) { double d = Dias(g.Quando); return d <= 60 ? 6 : Math.Max(d > 900 ? .4 : 1.5, 6 * Math.Pow(.5, (d - 60) / 120)); }
    public static List<string> Conhecidos() { lock (trava) return D.Artistas.Select(x => x.Artista).ToList(); }
    // Artistas que ele anda pulando: se vários são do mesmo estilo, o estilo está em baixa (Achados.Baixa).
    public static List<string> Recusados(int n) { lock (trava) return D.Artistas.Where(x => x.Puladas >= 2 && Dias(x.Ultima) < 45 && Peso(x) < 0).OrderBy(Peso).Take(n).Select(x => x.Artista).ToList(); }

    // ---------- as frases ----------
    const string Hj = @"(?:(?:mas |so que |porem )?(?:hoje(?: em dia)?|agora|atualmente|ultimamente|esses dias|esses tempos|de uns tempos pra ca|faz tempo que) )", Ouco = @"(?:ouco|escuto|ouvi|to ouvindo|to escutando|tou ouvindo|tou escutando|estou ouvindo|estou escutando|ando ouvindo|ando escutando|tenho ouvido|tenho escutado|to curtindo|estou curtindo|curto)";
    static readonly Regex NaoEh = new Regex(@"^(?:(?:o |a |os |as |um |uma )?(?:isso|isto|nada|voce|ele|ela|eles|direito|bem|som|audio|fone|microfone|voz|barulho|jogo|video|musicas?|tudo|algo|muito|mais|aqui|ai|assim|ninguem|mim|te|tua|sua|minha|meu)\b|que |quando |se |porque )");
    static string Nome(string x) { return Regex.Replace(Regex.Replace((x ?? "").Trim(), @"^(?:(?:de|do|da|a|o|as|os|esse|essa|esses|essas|musicas?|estilo|banda|cantora?|dupla|muito|muita|mais|bastante|so|mesmo|tipo|umas|uns) )+(?=\S)", ""), @"(?: (?:mais|nao|mesmo|tambem|demais|sabe|ne|viu|cara|antes|antigamente|agora|hoje|hoje em dia|ultimamente|faz tempo|ha muito tempo|direto|bastante|pra caramba|em dia))+$", "").Trim(); }
    static bool DeOuvir(string x) { return x.Length > 1 && x.Length < 41 && x.Split(' ').Length <= 6 && !NaoEh.IsMatch(x); }
    static bool Conhece(string x) { return Separa(x).All(p => EhEstilo(p.Trim()) || Duplas.Contains(Cerebro.Limpa(p)) || AreaDe("", p.Trim()) == Musica); }
    static string Orig(string frase, string x) { string o = Cerebro.Original(frase, x); return string.IsNullOrWhiteSpace(o) ? x : o; }
    static Acao Mudou(string frase, string x, bool gosta, string area = Musica, bool so = false) { return A("gosto-mudou", area + "|" + (so ? "so" : gosta ? "sim" : "nao") + "|" + Orig(frase, x)); }
    public static Acao Mudanca(string frase)
    {
        if (string.IsNullOrWhiteSpace(frase) || frase.Length > 200) return null; Match m; string x, f = Regex.Replace(Regex.Replace(Cerebro.Limpa(frase), "[,.!?;:]+", " "), @"\s+", " ").Trim(); f = Regex.Replace(f, "^(?:(?:iris|ei|oi|por favor|entao|olha|na verdade|sabe|ah|cara|mano|poxa|e|mas|ai) )+", "");
        // tocar pelo gosto dele, sem dizer o quê
        if (Regex.IsMatch(f, @"^(?:(?:voce )?(?:pode|consegue|quero que voce|queria que voce) )?(?:toca|toque|tocar|coloca|coloque|colocar|bota|bote|botar|poe|ponha|solta|solte|escolhe|escolha|escolher|manda|mande) (?:ai )?(?:pra mim |para mim )?(?:(?:uma?|umas|uns|alguma|algumas|qualquer) (?:boa )?(?:musicas?|musiquinhas?|sonzinho|som|sons)(?: qualquer)?|(?:algo|alguma coisa|qualquer coisa) (?:pra|para|de) (?:eu )?(?:ouvir|escutar|tocar))(?: (?:ai|aqui|pra mim|para mim|pra gente|pra nos|pra (?:eu )?(?:ouvir|escutar|tocar)|boas?|legal|legais|da hora|massa|bacana|top|agora|no spotify|entao|por favor|vai))*$|^(?:toca|toque) (?:(?:algo|alguma coisa|qualquer coisa|um som)(?: (?:ai|pra mim|boa|legal|agora))*|musicas?(?: (?:ai|pra mim|boas?|legal|legais))+)$|^(?:quero|queria|to afim de|to a fim de|vamos) (?:ouvir|escutar) (?:uma? |umas |alguma )?(?:musicas?|som)(?: (?:ai|agora|boas?|legal))*$|^(?:coloca|coloque|toca|toque|bota|escolhe|escolha)(?: ai)?(?: (?:uma|umas|alguma) musicas?| algo| alguma coisa)? (?:pelo|pro|do|no|com o|segundo o|de acordo com o) (?:meu|meus) gostos?(?: (?:de hoje|atual|de agora|musical))*$|^(?:coloca|coloque|toca|toque|bota)(?: ai)? (?:uma|umas|alguma)? ?(?:musicas?|coisa|algo)? ?(?:que|do que) eu (?:tenho|to|estou|ando) (?:ouvido|escutado|ouvindo|escutando)(?: (?:ultimamente|hoje em dia|esses dias|agora|mais))*$")) return A("gosto-toca");
        // a música que está tocando não combina com ele
        const string Esta = @"(?:(?:ess[ea]|est[ea]|isso)(?: (?:ai|aqui))?(?: (?:musica|som|faixa|cantora?|banda|artista))?|a musica|essa que (?:ta|esta) tocando)", Fora = @"(?:nao (?:tem|teve) nada a ver(?: (?:comigo|com (?:o )?meu (?:gosto|estilo)|com o que eu (?:gosto|escuto|ouco|curto)))?|nada a ver(?: comigo)?|nao (?:e|eh|faz)(?: o| a)? (?:meu|minha) (?:estilo|gosto|tipo|praia|cara|vibe)|nao combina comigo|nao e pra mim)";
        if ((Regex.IsMatch(f, @"\b(?:musica|som|faixa|cantora?|banda|artista|tocando|ouco|escuto)\b") || Regex.IsMatch(f, "comigo|gosto|estilo")) && (Regex.IsMatch(f, "^(?:que musica (?:e )?(?:essa )?)?(?:nossa )?(?:" + Esta + " )?" + Fora + "(?: " + Esta + ")?(?: (?:troca|muda|tira|passa|pula|coloca outra|poe outra)(?: (?:isso|ai|a musica|essa|de musica|pra outra))*)?$") || Regex.IsMatch(f, "^(?:troca|muda|tira|passa|pula)(?: (?:isso|ai|a|de|da|essa|musica|som))* " + "(?:" + Esta + " )?" + Fora + "$"))) return A("gosto-musica", "troca|", -1);
        if ((m = Regex.Match(f, "^(?:" + Esta + @" )?(?:e|eh|isso e) (?<x>[a-z][\w -]{1,20}?) (?:e )?(?:eu )?(?:nao|nem) (?:gosto|escuto|ouco|curto|quero)(?: (?:de|disso|desse|mais|isso|estilo|sertanejo|nada))*$")).Success && EhEstilo(Nome(m.Groups["x"].Value))) return A("gosto-musica", "troca|" + Orig(frase, Nome(m.Groups["x"].Value)), -1);
        if (Regex.IsMatch(f, @"^(?:por ?que|pq|qual (?:o )?motivo)(?: (?:e )?que)?(?: foi que)? (?:voce )?(?:escolheu|colocou|botou|tocou|recomendou|pos|ta tocando|esta tocando)(?: (?:pra mim))? (?:ess[ea]|isso|est[ea])(?: (?:musica|som|artista|cantora?|banda|ai))*$")) return A("gosto-porque");
        if (Regex.IsMatch(f, @"^(?:esquece|esqueca|apaga|limpa|zera|ignora|desconsidera) (?:tudo )?(?:o que|as musicas que|os artistas que) eu (?:ouvia|escutava|gostava(?: de ouvir)?|curtia|ouvi|escutei)(?: (?:antes|antigamente|no passado|muito))*$|^(?:zera|reseta|recomeca|limpa|reinicia)(?: o| os| do zero)*(?: meus?)? (?:gostos? musica(?:l|is)|historico de musicas?)$")) return new Acao { Tipo = "gosto-zera", Alvo = "", Pergunta = "Esquecer os artistas que você ouvia antes? O que você me disse que gosta continua guardado." };
        if (Regex.IsMatch(f, @"^(?:(?:me )?(?:diz|fala|conta|mostra) )?(?:o que|quem|quais (?:artistas|musicas|bandas)|que (?:artistas|musicas|estilo|tipo de musica)) (?:e que )?eu (?:tenho|to|estou|ando|venho) (?:ouvido|escutado|ouvindo|escutando)(?: (?:mais|ultimamente|hoje em dia|esses dias|essa semana|agora|recentemente))*$")) return A("vida", "mais-ouvi");
        if (frase.TrimEnd().EndsWith("?")) return null;
        // vídeos: "eu assistia muito Minecraft, hoje não assisto mais", "parei de assistir futebol", "ultimamente tô vendo muito xadrez"
        const string Vid = @"(?:(?:uns |os )?(?:videos?|canais|canal) (?:de |do |da |sobre )?)";
        if ((m = Regex.Match(f, "^(?:eu )?(?:ja )?(?:assistia|via)(?: muito| bastante| direto)? " + Vid + @"?(?<x>.{3,40}?) (?:mas |so que |e )?" + Hj + @"?(?:eu )?(?:nao|nem) (?:assisto|vejo|gosto|curto)(?: mais)?(?: (?:isso|disso|nao))*$")).Success && !NaoEh.IsMatch(m.Groups["x"].Value)) return Mudou(frase, Nome(m.Groups["x"].Value), false, Video);
        if ((m = Regex.Match(f, "^(?:eu )?(?:(?:nao|nem) (?:assisto|vejo) mais|parei de (?:assistir|ver)|(?:enjoei|cansei) de (?:assistir |ver )?(?=videos? )) ?" + Vid + "?(?<x>.{3,40})$")).Success && !NaoEh.IsMatch(m.Groups["x"].Value) && Regex.IsMatch(f, "assist|video|canal")) return Mudou(frase, Nome(m.Groups["x"].Value), false, Video);
        if ((m = Regex.Match(f, "^" + Hj + @"(?:eu )?(?:so )?(?:to|tou|estou|ando|tenho) (?:assistindo|vendo|assistido|visto)(?: (?:muito|muitos|bastante|mais|so))* " + Vid + "(?<x>.{3,40})$")).Success && !NaoEh.IsMatch(m.Groups["x"].Value)) return Mudou(frase, Nome(m.Groups["x"].Value), true, Video);
        // "eu escutava sertanejo, mas hoje não escuto mais", "eu gostava de funk antigamente"
        const string Era = @"(?:ouvia|escutava|curtia|adorava|amava|gostava(?: muito| bastante)? de(?: ouvir| escutar)?|era (?:muito )?fa de|costumava (?:ouvir|escutar))";
        if ((m = Regex.Match(f, @"^(?:(?:antes|antigamente|quando eu era mais novo) )?(?:eu )?(?:ja |so )?(?<v>" + Era + ")(?: (?:muito|bastante|so|direto))* (?<x>.{2,40}?)(?<h> (?:mas |so que |e |porem )?" + Hj + @"?(?:eu )?(?:(?:nao|nem) (?:escuto|ouco|gosto|curto|quero|aguento)(?: mais)?(?: (?:nao|isso|disso|desse|tanto|nada))*|parei|enjoei|cansei|mudei))?$")).Success)
        { x = Nome(m.Groups["x"].Value); bool hoje = m.Groups["h"].Success, antes = Regex.IsMatch(f, @"\b(?:antes|antigamente|no passado|mais novo)\b"); if (DeOuvir(x) && (Conhece(x) || (hoje || antes) && Regex.IsMatch(m.Groups["v"].Value, "ouvi|escut"))) return Mudou(frase, x, false); }
        // "eu nem escuto sertanejo", "não ouço mais Jorge e Mateus", "enjoei de funk", "hoje não escuto mais trap"
        if ((m = Regex.Match(f, "^" + Hj + @"?(?:eu )?(?<v>(?:nao|nem) (?:escuto|ouco|curto|gosto (?:mais )?de|quero(?: mais)?(?: ouvir| escutar)?)|parei de (?:ouvir|escutar|curtir)|parei com|enjoei d[eoa]|cansei d[eoa]|chega de|(?:nao |nunca |para de )(?:me )?(?:toca|toque|tocar|coloca|coloque|colocar|recomenda|recomende|recomendar)) (?<x>.{2,40}?)(?: (?:hoje em dia|nao|mais nao))?$")).Success)
        { x = Nome(m.Groups["x"].Value); bool ouvir = Regex.IsMatch(m.Groups["v"].Value, "escut|ouco|ouvir") && Regex.IsMatch(f, @"\b(?:mais|nem|parei|hoje)\b"); if (DeOuvir(x) && (Conhece(x) || ouvir)) return Mudou(frase, x, false); }
        // "ultimamente eu tô ouvindo muito trap", "voltei a ouvir rock", "hoje em dia só escuto rap"
        if ((m = Regex.Match(f, "^" + Hj + @"?(?:eu )?(?<so>so )?" + Ouco + "(?<so2> so)?(?: (?:muito|muita|bastante|mais|direto))* (?<x>.{2,40})$")).Success && Regex.IsMatch(f, "^" + Hj + @"|\bso\b|\b(?:muito|bastante|direto)\b|ndo\b|tenho")) { x = Nome(m.Groups["x"].Value); if (DeOuvir(x)) return Mudou(frase, x, true, Musica, m.Groups["so"].Success || m.Groups["so2"].Success); }
        if ((m = Regex.Match(f, @"^(?:eu )?(?:voltei|comecei|passei) a (?:ouvir|escutar|curtir|gostar de)(?: (?:muito|mais|bastante))* (?<x>.{2,40})$")).Success) { x = Nome(m.Groups["x"].Value); if (DeOuvir(x)) return Mudou(frase, x, true); }
        return null;
    }

    static string Mudei(string alvo)
    {
        var p = alvo.Split(new[] { '|' }, 3); bool gosta = p[1] != "nao"; var l = Separa(p[2]).Select(x => x.Trim()).Where(x => x != "").Distinct().ToList(); if (l.Count == 0) return "Não entendi de quê.";
        if (p[1] == "so") lock (trava) { foreach (var g in D.Gostos.Where(x => x.Area == Musica && x.Gosta)) g.Quando = Hoje.AddYears(-3).ToString("yyyy-MM-dd HH:mm"); foreach (var o in D.Artistas) o.Forca = Forca(o) * .25; } // continua gostando, mas quase não entra na escolha
        foreach (string x in l) { Marca(p[0], x, gosta); if (!gosta && p[0] == Musica) lock (trava) { string k = Cerebro.Limpa(x); if (D.Artistas.RemoveAll(o => Cerebro.Limpa(o.Artista) == k) > 0) Salva(); } }
        string n = Junta(l.Select(x => EhEstilo(x) ? x.ToLower() : char.ToUpper(x[0]) + x.Substring(1)), 6); if (p[0] == Video) return gosta ? "Anotado: vou trazer mais vídeos de " + n + "." : "Combinado, nada de vídeos de " + n + "."; return gosta ? "Anotado: " + (p[1] == "so" ? "agora vou escolher quase só " : "vou escolher mais ") + n + "." : "Combinado: não coloco mais " + n + ".";
    }
    static string Zera() { lock (trava) { D.Artistas.RemoveAll(x => Dias(x.Ultima) > 14); foreach (var x in d.Artistas) { x.Forca = Math.Max(-3, Math.Min(3, Forca(x))); } Salva(); } return "Pronto, vou escolher só pelo que você ouvir daqui para a frente e pelo que você me disse."; }

    // ---------- por que esta ----------
    static string porque = ""; static DateTime porqueQuando; static readonly HashSet<string> comecou = new HashSet<string>();
    static void Explica(string nome) { bool dito = Lista(Musica, true).Any(x => Cerebro.Limpa(x.Nome) == Cerebro.Limpa(nome)); porqueQuando = DateTime.Now; string n = EhEstilo(nome) ? nome.ToLower() : nome; porque = dito ? "você me disse que gosta de " + n : "você tem ouvido " + n + " nas últimas semanas"; }
    public static string Motivo() { return porque == "" || (DateTime.Now - porqueQuando).TotalMinutes > 2 ? "" : " Escolhi porque " + porque + "."; } // vai junto com o nome da música
    static string PorQue() { return porque == "" || (DateTime.Now - porqueQuando).TotalHours > 3 ? "Essa eu não escolhi pelo seu gosto. Se não combina com você, diga “essa música não é meu estilo”." : "Escolhi porque " + porque + ". Se mudou, me diga, por exemplo, “não escuto mais isso”."; }

    [System.Runtime.InteropServices.DllImport("user32.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)] static extern int GetWindowText(IntPtr h, System.Text.StringBuilder s, int n);
    // ---------- conferir a música que começou ----------
    // O Spotify escreve "Artista - Música" no título da janela enquanto toca.
    public static string ArtistaTocando() { IntPtr h = global::Musica.JanelaSpotify(); if (h == IntPtr.Zero) return ""; var sb = new System.Text.StringBuilder(300); GetWindowText(h, sb, 300); string t = sb.ToString(); int i = t.IndexOf(" - ", StringComparison.Ordinal); return i <= 0 ? "" : t.Substring(0, i).Split(new[] { ", ", ";" }, StringSplitOptions.None)[0].Trim(); }
    // Começou uma de estilo que ele não quer? Passa, até quatro vezes. Devolve quantas passou, ou -1 se nenhuma serviu.
    public static int Vigia(Func<string> agora, Action pula, Func<string, bool> serve, string antes, int espera = 250)
    {
        string visto = antes; for (int n = 0; n <= 4; n++) { string a = ""; for (int i = 0; i < 16; i++) { a = agora(); if (a != "" && (a != visto || i >= 8)) break; Thread.Sleep(espera); } if (a == "" || serve(a)) return n; if (n == 4) break; visto = a; pula(); Thread.Sleep(espera * 2); } return -1;
    }
}
