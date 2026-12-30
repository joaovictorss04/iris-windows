// Pedaços da música (22/12/2026): "vai pra parte que fala …", "próximo refrão", "pula a introdução", "repete só o refrão", "toca essa duas vezes",
// "quando essa acabar, para", "outra desse cantor". Continuação do Tocador.cs; onde cada verso cai vem da Letra.cs.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Automation;
using Windows.Media.Control;

public static partial class Tocador
{
    const int Atras = -1, Outro = 98, Ultimo = 99; // qual das vezes: 0 = a próxima que vier; 1, 2, 3… = a primeira, a segunda…
    static readonly string Qual = @"(?:(?<q>primeir|segund|terceir|quart|proxim|outr|ultim|anterior)[oa]? )?";
    static int Vez(string q, string f) { return q == "primeir" ? 1 : q == "segund" ? 2 : q == "terceir" ? 3 : q == "quart" ? 4 : q == "proxim" || q == "outr" ? Outro : q == "ultim" ? Ultimo : q == "anterior" || Regex.IsMatch(f, "^(?:volta|volte|voltar|retorna)") ? Atras : 0; }
    // f já vem limpa, sem "por favor", "agora", "de novo".
    static Acao Trecho(string f, bool denovo, string dica)
    {
        Match m; int s; Func<string, string, int, Acao> P = (op, nome, n) => A("musica-pos", op + "|" + dica + (nome == "" ? "" : "|" + nome), n); f = Regex.Replace(f, @"\bsegundinhos?\b", "segundos"); f = Regex.Replace(f, @"\bminutinhos?\b", "minutos");
        // repetir só um pedaço, ou a música contando as vezes
        if (Regex.IsMatch(f, @"^(?:fica repetindo|fica so|repete|repita|deixa repetindo|deixa|toca) (?:so|somente|apenas) (?:o |n[oa] )?refrao$|^(?:fica repetindo|deixa repetindo|deixa) o refrao(?: em loop| repetindo)?$|^(?:repete|repita) o refrao (?:sem parar|sempre|em loop)$")) return P("laco", "refrao", 0);
        if (Regex.IsMatch(f, @"^(?:fica repetindo|deixa repetindo) (?:so )?(?:essa|esta|esse|este) (?:parte|pedaco|trecho|pedacinho)$|^(?:repete|repita) (?:so )?(?:essa|esse) (?:parte|pedaco|trecho) (?:sem parar|sempre|em loop)$")) return P("laco", "ponto", 0);
        if ((m = Regex.Match(f, @"^(?:toca|toque|repete|repita|coloca) (?:(?:essa|esta|a)(?: musica| faixa)?|ela) (?:mais )?(?<n>\d) vezes(?: seguidas)?$")).Success && m.Groups["n"].Value != "0") return P("vezes", "", int.Parse(m.Groups["n"].Value));
        if (Regex.IsMatch(f, @"^(?:tira|remove|apaga|descurte) (?:essa|esta|a|ela)(?: musica| faixa)?(?: d[ae]s?(?: minhas)?(?: musicas)? (?:curtidas|favoritas|favoritos))?$") && (f.StartsWith("descurte") || Regex.IsMatch(f, "curtidas|favorit"))) return A("fala", "Tirar das curtidas eu ainda não sei. No Spotify, é clicar no botão verde ao lado do nome dela.");
        // ouvir de novo o que acabou de passar
        if (denovo) f = Regex.Replace(f, " (?:de novo|outra vez|novamente)(?= )", "");
        if (Regex.IsMatch(f, @"^(?:volta|volte|repete|repita|toca|quero ouvir|quero escutar|bota|poe|coloca) (?:essa|esta|esse|este|aquele|aquela|o ultimo|a ultima)(?: ultima| ultimo)? (?:parte|partezinha|pedaco|pedacinho|trecho)$")) return P("volta", "", 15);
        if ((m = Regex.Match(f, "^(?:volta|repete|repita|toca|coloca|poe|bota)(?: " + Ob + @")?(?: n?os)? (?:ultimos|ultimas) (?<t>" + Tp + ")(?: d[aeo] .{3,12})?$")).Success && Segundos(m.Groups["t"].Value, out s)) return Regex.IsMatch(f, " nos ultimos ") ? P("faltam", "", s) : P("volta", "", s);
        if ((m = Regex.Match(f, "^(?:" + Vb + "(?: " + Ob + @")? )?(?:quando )?(?:faltando|faltar|falta) (?<t>" + Tp + @") (?:pra|para|pro)(?: o)? (?:acabar|terminar|fim|final)$")).Success && Segundos(m.Groups["t"].Value, out s)) return P("faltam", "", s);
        if (Regex.IsMatch(f, @"^(?:vai|pula|avanca|adianta)(?: a musica)? quase (?:pro|para o|no|ate o) (?:final|fim)(?: d[ao] .{3,12})?$")) return P("fim", "", 0);
        // do começo, dito de outros jeitos
        if (denovo && Regex.IsMatch(f, "^(?:quero |vou )?(?:ouvir|escutar|bota|poe|coloca|toca)(?: " + Mus + "| ela| essa| a mesma)?$") && (f.Contains(" ") || f == "toca")) return P("comeco", "", 0);
        if (Regex.IsMatch(f, @"^(?:zera|volta) (?:a musica toda|a musica inteira|toda a musica|essa musica toda|a musica)$") && (f.StartsWith("zera") || f.Contains("tod") || f.Contains("inteira")) || Regex.IsMatch(f, "^(?:" + Vb + @") (?:a musica|essa musica|ela|essa|isso) (?:pra|para|a) tocar (?:d[oe]|desde o) (?:comeco|inicio|zero)$|^(?:comeca|comece|recomeca|inicia)(?: " + Ob + ")? d[oe] (?:zero|0)$")) return P("comeco", "", 0);
        // introdução, quando começa a cantar, solo
        if (Regex.IsMatch(f, @"^(?:pula|pule|passa|avanca|tira|corta)(?: logo)? (?:a |essa |o )?(?:introducao|intro|comecinho|instrumental|parte instrumental|comeco)(?: d[ao] musica| dela)?$|^(?:vai|pula|avanca|coloca|bota|poe)(?: a musica| ela)? (?:direto )?(?:pra|para|na|pro|onde|quando|ate)(?: a| o)?(?: (?:parte|hora|momento))?(?: (?:que|em que|onde|quando))? ?(?:ele|ela|eles|elas|o cantor|a cantora)? ?(?:comeca|entra|canta|comecar)(?: a cantar| cantando| a voz| o vocal)?$")) return P("intro", "", 0);
        // refrão e solo contados
        if ((m = Regex.Match(f, "^(?:" + Vb + "(?: " + Ob + @")? )?(?:direto )?(?:pro|para o|no|ao|ate o|o|do|a partir do|na parte do|pra parte do|da parte do) " + Qual + @"(?<n>refrao|solo)(?: (?:que vem|seguinte|anterior|que passou))?(?: d[eao]s? (?:musica|guitarra|bateria|piano|violao|baixo|sax|saxofone|teclado|sanfona))?$")).Success && (Regex.IsMatch(f, "^" + Vb + " ") || m.Groups["q"].Success)) { int v = Vez(m.Groups["q"].Value, f); if (Regex.IsMatch(f, "(?:que vem|seguinte)")) v = Outro; else if (Regex.IsMatch(f, "(?:refrao|solo) (?:anterior|que passou)")) v = Atras; return A("musica-pos", "marcado|" + dica + "|" + m.Groups["n"].Value, v); }
        if (Regex.IsMatch(f, @"^(?:repete|repita|toca|quero ouvir)(?: de novo)?(?: a partir| da parte)? (?:d?o) refrao$")) return A("musica-pos", "marcado|" + dica + "|refrao", denovo || f.StartsWith("rep") ? Atras : 0);
        // pela letra: "vai pra parte que fala eu te amo"
        if ((m = Regex.Match(f, "^(?:" + Vb + "(?: " + Ob + @")? )?(?:direto )?(?:pra|para a|para|pro|na|no|naquela|naquele|aquela|aquele|a partir da|a partir do|a|ate a|desde a|da|de novo na)? ?" + Qual + @"(?:parte|partezinha|pedaco|pedacinho|trecho|hora|momento|verso|ponto) (?:em que|que|onde|quando|do|da) ?(?:(?:ele|ela|eles|elas|o cantor|a cantora|a musica|a letra|se) )?(?:fala|falam|diz|dizem|canta|cantam|falou|disse|cantou|grita|tem|falando|dizendo|cantando)(?: assim| que| a frase| a palavra| tipo)? (?<x>.{2,80})$")).Success && Regex.IsMatch(f, "^" + Vb + " ")) return A("musica-pos", "parte|" + dica + "|" + Regex.Replace(m.Groups["x"].Value.Replace("|", " "), @"^(?:de|do|da) ", ""), Vez(m.Groups["q"].Value, f));
        // para a frente e para trás
        if ((m = Regex.Match(f, @"^(?<v>pula|pule|vai|anda|passa|move|manda|joga|leva|coloca|volta|avanca)(?: " + Mus + @")?(?: (?:pra|para) (?<l>frente|tras))?(?: (?:em|uns|umas|so|mais))* (?<t>" + Tp + @"|um pouco|um pouquinho|um pedaco)(?: (?:(?:pra|para|a) )?(?<l>frente|tras|adiante))?$")).Success && (m.Groups["l"].Success || m.Groups["v"].Value == "volta" || m.Groups["v"].Value == "avanca") || (m = Regex.Match(f, @"^(?<v>rebobina|rebobine|retrocede|recua|recue|volta|volte|avanca|adianta)(?: " + Mus + @")?(?: (?:em|uns|umas|so|mais))*(?: (?<t>" + Tp + @"|um pouco|um pouquinho|um tiquinho|um tico|um pedaco))?$")).Success && (m.Groups["t"].Success || f[0] == 'r'))
        { if (!m.Groups["t"].Success || !Segundos(m.Groups["t"].Value, out s)) s = 10; bool tras = m.Groups["l"].Value == "tras" || !m.Groups["l"].Success && Regex.IsMatch(m.Groups["v"].Value, "^(?:v?ol|re)"); return dica == "musica" ? P(tras ? "volta" : "avanca", "", s) : A("video", tras ? "volta" : "avanca", s); }
        if ((m = Regex.Match(f, @"^da uma (?<v>voltada|voltadinha|adiantada|adiantadinha|avancada)(?: n[ao] (?:musica|video|som))?$")).Success) return dica == "musica" ? P(m.Groups["v"].Value[0] == 'v' ? "volta" : "avanca", "", 10) : A("video", m.Groups["v"].Value[0] == 'v' ? "volta" : "avanca", 10);
        if ((m = Regex.Match(f, "^" + Vb + "(?: " + Ob + @")? (?:pro|no|para o|ate o|a partir do) segundo (?<n>\d{1,4})(?: d[ao] .{3,12})?$")).Success) return P("em", "", int.Parse(m.Groups["n"].Value));
        // várias de uma vez
        if ((m = Regex.Match(f, @"^(?<v>passa|passe|pula|pule|avanca|volta|volte) (?<n>\d{1,2}) (?:musicas|faixas)(?: (?:pra|para) (?:frente|tras))?$")).Success) return A(m.Groups["v"].Value[0] == 'v' ? "anterior" : "proxima", "", Math.Min(15, int.Parse(m.Groups["n"].Value)));
        // parar depois
        if (Regex.IsMatch(f, @"^(?:quando|assim que|depois que|na hora que) (?:essa|esta|a) ?(?:musica|faixa)? (?:acabar|terminar) ?(?:pode |voce )?(?:para|pare|parar|pausa|pause|pausar)(?: (?:tudo|de tocar|a musica|o spotify))?$|^(?:para|pare|pausa|pause)(?: a musica| de tocar| tudo| o spotify)? (?:quando|assim que|depois que) (?:essa|esta|a|ela) ?(?:musica|faixa)? ?(?:acabar|terminar)$|^(?:para|pare|pausa) (?:depois|no (?:final|fim)) (?:dessa|desta)(?: musica| faixa)?$|^(?:deixa |toca )?so mais (?:essa|esta)(?: musica| faixa)? e (?:para|pare|pausa|desliga)$")) return P("parar", "", 0);
        if ((m = Regex.Match(f, @"^(?:para|pare|pausa|pause|desliga) (?:a musica|o som|a playlist|o spotify|de tocar|a musica do spotify) (?:daqui a|daqui|em|depois de|dentro de) (?<t>" + Tp + ")$")).Success && Segundos(m.Groups["t"].Value, out s) || (m = Regex.Match(f, @"^(?:daqui a|daqui|em) (?<t>" + Tp + @") (?:para|pare|pausa|pause|desliga) (?:a musica|o som|a playlist|o spotify|de tocar)$")).Success && Segundos(m.Groups["t"].Value, out s)) return A("musica-pos", "parar|musica", s);
        if (Regex.IsMatch(f, @"^(?:nao (?:precisa|para|pare)(?: parar)? mais(?: a musica)?|cancela a parada(?: da musica)?|pode continuar tocando|deixa continuar tocando)$")) return P("parar-nao", "", 0);
        // o que está tocando
        if (Regex.IsMatch(f, @"^(?:de|em) (?:que|qual) (?:album|disco) (?:e|que e)(?: (?:essa|esta)(?: musica| faixa)?| ela)?$|^(?:qual|que) (?:e )?(?:o )?(?:album|disco) (?:dessa|desta|da)(?: musica| faixa)?$")) return P("album", "", 0);
        if (Regex.IsMatch(f, @"^(?:quanto(?: tempo)?|quantos minutos) (?:tempo )?(?:d[ea] musica )?(?:ja )?(?:foi|passou|tocou)(?: d[ea]ssa musica| da musica| dela)?$") && dica != "") return P("quanto", "", 0);
        if (Regex.IsMatch(f, @"^(?:curte|curta|curtir|favorita|favorite|salva|salve) (?:essa|esta|a)(?: musica| faixa)$|^(?:adiciona|adicione|coloca|bota|poe|salva|guarda) (?:essa|esta|a|ela)(?: musica| faixa)? (?:nas?|em|as|a) (?:minhas )?(?:musicas )?(?:curtidas|favoritas|favoritos)$|^da (?:um )?(?:like|coracao|curtida) n(?:essa|esta|a)(?: musica| faixa)?$")) return P("curtir", "", 0);
        if (Regex.IsMatch(f, @"^(?:toca|toque|coloca|bota|poe|quero(?: ouvir)?)(?: (?:mais|outra|outras|mais uma|uma|outra musica|mais musicas?|so))* (?:d(?:esse|essa|este|esta|o|a) (?:mesm[oa] )?(?:cantor|cantora|artista|banda|dupla|grupo)|dele|dela|deles|delas)$")) return P("artista", "", 0);
        if (Regex.IsMatch(f, @"^(?:toca|toque|coloca|bota|poe|quero(?: ouvir)?)(?: (?:mais|outra|outras|alguma|algo|uma|umas|musicas?|coisas?))* (?:parecid[oa]s?|n?esse estilo|desse estilo|desse tipo|do mesmo estilo|nessa vibe|dessa vibe)(?: (?:com|a) (?:essa|esta|ela)(?: musica)?)?$")) return P("parecida", "", 0);
        // baixinha, de fundo, alta demais
        if (Regex.IsMatch(f, @"^(?:deixa|coloca|bota|poe) (?:a |essa )?(?:musica|som) (?:bem |mais )?(?:baixinh[oa]|de fundo|ambiente|no fundo)$")) return A("volume", "musica", 15); if (Regex.IsMatch(f, @"^(?:a |essa )?musica (?:ta|esta|ficou) (?:muito |bem |um pouco )?alta(?: demais)?$")) return A("volume-passo", "musica", -15); if (Regex.IsMatch(f, @"^(?:a |essa )?musica (?:ta|esta|ficou) (?:muito |bem |um pouco )?baixa(?: demais)?$")) return A("volume-passo", "musica", 15);
        if (Regex.IsMatch(f, @"^(?:coloca|bota|poe|adiciona|joga) (?:na|a) fila |^(?:toca|coloca|bota) depois dess[ae] |\bna fila(?: d[eo] (?:reproducao|spotify))?$") && Regex.IsMatch(f, "^(?:coloca|bota|poe|adiciona|joga|toca)")) return A("fala", "Colocar na fila do Spotify eu ainda não sei. Se quiser, diga “toca” e ela começa agora.");
        return null;
    }

    // ---------- fazer ----------
    static double Qualdas(List<double> l, int vez, double agora)
    {
        if (vez == Ultimo) return l[l.Count - 1]; if (vez >= 1 && vez < 90) return vez <= l.Count ? l[vez - 1] : -1; if (vez == Atras) { var a = l.Where(x => x < agora - 4).ToList(); return a.Count > 0 ? a[a.Count - 1] : l[0]; } var d = l.Where(x => x > agora + 2).ToList(); return d.Count > 0 ? d[0] : vez == Outro ? -1 : l[0];
    }
    static int laco; static bool repetindo; // cada pedido novo encerra a repetição ou a parada que estava valendo
    static async Task<string> NoTrecho(GlobalSystemMediaTransportControlsSession s, string op, int n, string nome)
    {
        TimeSpan fim, p = Agora(s, out fim); string titulo = "", artista = "", album = ""; try { var mp = await s.TryGetMediaPropertiesAsync(); titulo = mp.Title ?? ""; artista = mp.Artist ?? ""; album = mp.AlbumTitle ?? ""; } catch (Exception) { }
        if (op == "album") return album == "" ? "O programa não me diz o álbum dessa." : "É do álbum “" + album + "”" + (artista == "" ? "." : ", de " + artista + "."); if (op == "curtir") return Spotify(s) ? await Task.Run(() => Curte(titulo)) : "Isso eu só sei fazer com música do Spotify.";
        if (op == "artista" || op == "parecida") { string t = titulo, a = artista; Letra.Arruma(ref t, ref a); if (a == "") return "Não consegui ver de quem é essa música."; return await Task.Run(() => Musica.Toca(op == "artista" ? a : a + " rádio")); }
        if (op == "parar-nao") { laco++; return "Combinado, a música continua."; }
        if (op == "parar") { int meu = ++laco; if (n == 0 && fim <= TimeSpan.Zero) return "O programa não me diz quando ela acaba."; var _ = ParaDepois(s, titulo, n, meu); return n == 0 ? "Combinado: quando essa acabar, eu pauso." : "Combinado: pauso a música em " + Extenso(n) + "."; }
        if (op == "vezes") { int meu = ++laco; if (fim <= TimeSpan.Zero) return "O programa não me diz quando ela acaba."; var _ = Repete(s, titulo, 0, fim.TotalSeconds, n - 1, meu); return "Combinado: essa toca " + n + " vezes."; }
        if (op == "faltam") return n >= fim.TotalSeconds ? "Essa só tem " + Hora(fim) + "." : await Faz(s, "em", (int)fim.TotalSeconds - n, "");
        if (op == "laco" && nome == "ponto") { int meu = ++laco; double de = Math.Max(0, p.TotalSeconds - 15), ate = p.TotalSeconds; string r0 = await Faz(s, "em", (int)de, ""); if (r0 == null || !r0.StartsWith("Fui")) return r0; laco = meu; var _ = Repete(s, titulo, de, ate, 1000, meu); return "Repetindo os últimos 15 segundos. Para sair, diga “para de repetir”."; }
        // daqui para baixo precisa saber onde cada verso cai
        string oque = op == "parte" ? "essa parte" : op == "intro" ? "quando começa a cantar" : nome == "solo" ? "o solo" : "o refrão", ajuda = op == "parte" || op == "intro" ? " Me diga o minuto, que eu vou." : " Me diga o minuto ou, quando chegar nele, “marca essa parte como " + (nome == "solo" ? "solo" : "refrão") + "”.";
        var l = await Task.Run(() => Letra.De(titulo, artista, fim.TotalSeconds)); if (l == null) return "Não consegui buscar a letra agora." + ajuda; if (l.Count == 0) return "Não achei a letra dessa versão com os tempos, então não sei onde fica " + oque + "." + ajuda;
        List<double> onde; List<Tuple<double, double>> rf = null; if (op == "parte") onde = Letra.Onde(l, nome); else if (op == "intro") onde = new List<double> { Letra.Entrada(l) }; else if (nome == "solo") onde = new List<double> { Letra.Solo(l) }; else { rf = Letra.Refroes(l, fim.TotalSeconds); onde = rf.Select(x => x.Item1).ToList(); } onde = onde.Where(x => x >= 0).ToList();
        if (onde.Count == 0) return op == "parte" ? "Não achei “" + nome + "” na letra dessa. Me diga outro pedacinho." : "Pela letra, não consegui saber onde fica " + oque + "." + ajuda;
        if (op == "intro" && p.TotalSeconds > onde[0]) return "Ele já começou a cantar."; double t0 = Qualdas(onde, n, p.TotalSeconds); if (t0 < 0) return n == Outro ? "Não tem outro mais para a frente nessa." : onde.Count == 1 ? "Só achei um nessa." : "Só achei " + onde.Count + " nessa."; string r1 = await Faz(s, "em", (int)Math.Max(0, t0 - .3), ""); if (r1 == null || !r1.StartsWith("Fui")) return r1;
        if (op == "laco") { var rr = rf.First(x => x.Item1 == t0); int meu = ++laco; var _ = Repete(s, titulo, Math.Max(0, t0 - .3), rr.Item2, 1000, meu); return "Repetindo só o refrão. Para sair, diga “para de repetir”."; }
        string hora = Hora(TimeSpan.FromSeconds((int)Math.Max(0, t0 - .3))); return op == "parte" ? "Achei: " + hora + "." : op == "intro" ? "Pulei a introdução." : (nome == "solo" ? "Deve ser aqui o solo: " : "Refrão: ") + hora + ".";
    }
    // Próxima e anterior, conferindo pelo nome. No meio da música, o primeiro “anterior” do Spotify só volta ao começo dela: aí aperta de novo.
    public static async Task<string> Troca(GlobalSystemMediaTransportControlsSession s, bool frente, int vezes)
    {
        laco++; int foram = 0; string nome = await Titulo(s) ?? ""; for (int k = 0; k < vezes; k++)
        {
            bool mudou = false; for (int tenta = 0; tenta < 2 && !mudou; tenta++) { if (!(frente ? await s.TrySkipNextAsync() : await s.TrySkipPreviousAsync())) break; for (int i = 0; i < (frente ? 25 : 9) && !mudou; i++) { await Task.Delay(100); string t = await Titulo(s); if (!string.IsNullOrEmpty(t) && t != nome) { mudou = true; nome = t; } } if (frente) break; }
            if (!mudou) break; foram++; if (k + 1 < vezes) await Task.Delay(250);
        }
        return foram == 0 ? frente ? "Pedi a próxima, mas não vi a música mudar." : "Voltei para o começo dela: não tem outra antes." : vezes > 1 && foram < vezes ? "Só consegui " + (frente ? "passar " : "voltar ") + foram + ". Agora: " + nome + "." : (frente ? vezes > 1 ? "Passei " + foram + ". Agora: " : "Próxima: " : vezes > 1 ? "Voltei " + foram + ". Agora: " : "Voltei para ") + nome + ".";
    }
    static string Extenso(int s) { return s % 60 == 0 && s >= 60 ? s / 60 + (s == 60 ? " minuto" : " minutos") : s + " segundos"; }
    static async Task<string> Titulo(GlobalSystemMediaTransportControlsSession s) { try { return (await s.TryGetMediaPropertiesAsync()).Title ?? ""; } catch (Exception) { return null; } }
    // Volta para o começo do pedaço cada vez que ele termina. Para sozinho se ele trocar de música ou for para outro ponto.
    static async Task Repete(GlobalSystemMediaTransportControlsSession s, string titulo, double de, double ate, int vezes, int meu)
    {
        repetindo = true; try
        {
            var limite = DateTime.Now.AddHours(2); bool musicaToda = de < .5 && vezes < 100; int volta = 0;
            while (laco == meu && vezes > 0 && DateTime.Now < limite)
            {
                await Task.Delay(200); if (laco != meu) return; TimeSpan f; double p = Agora(s, out f).TotalSeconds; if (!Toca(s)) continue; if (++volta % 5 == 0) { string t = await Titulo(s); if (t != null && t != titulo) return; }
                if (!musicaToda && (p > ate + 4 || p < de - 4)) return; if (p < ate - (musicaToda ? 1.2 : .1)) continue; if (!await s.TryChangePlaybackPositionAsync(TimeSpan.FromSeconds(de).Ticks)) return; vezes--; await Task.Delay(1500);
            }
        }
        catch (Exception) { }
        finally { if (laco == meu) repetindo = false; }
    }
    static async Task ParaDepois(GlobalSystemMediaTransportControlsSession s, string titulo, int seg, int meu)
    {
        try
        {
            var limite = DateTime.Now.AddSeconds(seg > 0 ? seg : 10800); int volta = 0;
            while (laco == meu) { await Task.Delay(250); if (laco != meu) return; if (seg > 0) { if (DateTime.Now >= limite) { await s.TryPauseAsync(); return; } continue; } if (DateTime.Now > limite) return; TimeSpan f; var p = Agora(s, out f); if (!Toca(s)) continue; if (f > TimeSpan.Zero && (f - p).TotalSeconds < .7 || ++volta % 4 == 0 && (await Titulo(s) ?? titulo) != titulo) { await s.TryPauseAsync(); return; } }
        }
        catch (Exception) { }
    }
    // O botão de curtir da barra do Spotify. "Adicionar à playlist" no lugar dele quer dizer que já está curtida.
    static string Curte(string titulo)
    {
        var h = Musica.JanelaSpotify(); if (h == IntPtr.Zero) return "Abra a janela do Spotify e me peça de novo."; Func<AutomationElement> acha = () => { var raiz = AutomationElement.FromHandle(h); var r = raiz.Current.BoundingRectangle; foreach (AutomationElement e in raiz.FindAll(TreeScope.Descendants, new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button))) try { var c = e.Current; if (c.BoundingRectangle.IsEmpty || c.BoundingRectangle.Top < r.Bottom - 110 || c.BoundingRectangle.Left > r.Left + r.Width / 2) continue; if (Regex.IsMatch(c.Name ?? "", @"^(?:Adicionar|Salvar|Add|Save)\b.*(?:Curtidas|playlist|Liked|biblioteca|Library)", RegexOptions.IgnoreCase)) return e; } catch (Exception) { } return null; };
        try { var b = acha(); if (b == null) return "Não achei o botão de curtir no Spotify."; if (!Regex.IsMatch(b.Current.Name, "Curtidas|Liked|biblioteca|Library", RegexOptions.IgnoreCase)) return "“" + titulo + "” já está nas suas curtidas."; object ip; if (!b.TryGetCurrentPattern(InvokePattern.Pattern, out ip)) return "Não consegui apertar o botão de curtir."; ((InvokePattern)ip).Invoke(); for (int i = 0; i < 15; i++) { Thread.Sleep(200); b = acha(); if (b != null && !Regex.IsMatch(b.Current.Name, "Curtidas|Liked|biblioteca|Library", RegexOptions.IgnoreCase)) return "Curti “" + titulo + "” para você."; } return "Apertei curtir, mas o Spotify não confirmou."; } catch (Exception) { return "Não consegui curtir agora."; }
    }
}
