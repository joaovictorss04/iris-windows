// Recomenda vídeos: canais favoritos, canais que ele mais assiste, parecidos com o que ele viu e assuntos de que ele disse que gosta.
// Do histórico do Chrome, a consulta pede só endereços youtube.com/watch. Nada é copiado nem guardado: título e canal vêm da página pública do YouTube e ficam só na memória, enquanto ela está aberta.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Xml.Linq;

public class Video { public string Id, Titulo, Canal, CanalId; public DateTime Quando; public byte[] Foto; public string Duracao = "", Motivo = ""; public double Pontos, Vistas; public int Origem; }

public static class Youtube
{
    [DllImport("winsqlite3.dll")] static extern int sqlite3_open_v2(byte[] arq, out IntPtr db, int modo, IntPtr vfs);
    [DllImport("winsqlite3.dll")] static extern int sqlite3_prepare_v2(IntPtr db, byte[] sql, int n, out IntPtr st, IntPtr resto);
    [DllImport("winsqlite3.dll")] static extern int sqlite3_step(IntPtr st);
    [DllImport("winsqlite3.dll")] static extern IntPtr sqlite3_column_text(IntPtr st, int c);
    [DllImport("winsqlite3.dll")] static extern int sqlite3_column_bytes(IntPtr st, int c);
    [DllImport("winsqlite3.dll")] static extern int sqlite3_finalize(IntPtr st);
    [DllImport("winsqlite3.dll")] static extern int sqlite3_close(IntPtr db);
    static byte[] U(string s) { return Encoding.UTF8.GetBytes(s + "\0"); }

    internal static List<string> Vistos()
    {
        string raiz = Environment.GetEnvironmentVariable("IRIS_HISTORICO_TESTE"); var arquivos = new List<string>();
        if (!string.IsNullOrEmpty(raiz)) arquivos.Add(raiz);
        else
        {
            string p = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Google\Chrome\User Data");
            if (Directory.Exists(p)) arquivos.AddRange(Directory.GetDirectories(p).Where(x => Path.GetFileName(x) == "Default" || Path.GetFileName(x).StartsWith("Profile ")).Select(x => Path.Combine(x, "History")).Where(File.Exists).OrderByDescending(File.GetLastWriteTime));
        }
        var l = new List<string>();
        foreach (string a in arquivos)
        {
            IntPtr db, st; string uri = "file:///" + Uri.EscapeUriString(a.Replace('\\', '/')).Replace("#", "%23").Replace("?", "%3F") + "?mode=ro&immutable=1";
            if (sqlite3_open_v2(U(uri), out db, 0x41, IntPtr.Zero) != 0) { sqlite3_close(db); continue; } // 0x41: só leitura
            if (sqlite3_prepare_v2(db, U("SELECT url FROM urls WHERE url LIKE 'https://www.youtube.com/watch?v=%' ORDER BY last_visit_time DESC LIMIT 4000"), -1, out st, IntPtr.Zero) == 0)
            {
                while (sqlite3_step(st) == 100) { var b = new byte[sqlite3_column_bytes(st, 0)]; Marshal.Copy(sqlite3_column_text(st, 0), b, 0, b.Length); Match m = Regex.Match(Encoding.UTF8.GetString(b), @"[?&]v=([\w-]{11})"); if (m.Success) l.Add(m.Groups[1].Value); }
                sqlite3_finalize(st);
            }
            sqlite3_close(db);
        }
        return l.Distinct().ToList();
    }

    internal static byte[] Baixa(string url)
    {
        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; ServicePointManager.DefaultConnectionLimit = 12;
        var q = (HttpWebRequest)WebRequest.Create(url); q.Timeout = 9000; q.ReadWriteTimeout = 9000; q.UserAgent = "Mozilla/5.0 (compatible; Iris/1.0)"; q.AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate; q.Headers["Accept-Language"] = "pt-BR,pt;q=0.9";
        using (var r = q.GetResponse()) using (var s = r.GetResponseStream()) using (var m = new MemoryStream()) { s.CopyTo(m); return m.ToArray(); }
    }
    static T Tenta<T>(Func<T> f) where T : class { try { return f(); } catch (Exception) { return null; } }

    static string Canal(string id) { return Sobre(id).Canal; } // nome do canal de um vídeo já visto
    static string CanalId(string id) // o código do canal de um vídeo, pela página do vídeo
    {
        return IdNaPagina(Encoding.UTF8.GetString(Baixa("https://www.youtube.com/watch?v=" + id)));
    }
    internal static string IdNaPagina(string t)
    {
        Match m = Regex.Match(t, "\"externalChannelId\":\"(UC[\\w-]{22})\""); if (!m.Success) m = Regex.Match(t, "\"videoDetails\":\\{.*?\"channelId\":\"(UC[\\w-]{22})\"", RegexOptions.Singleline);
        return m.Success ? m.Groups[1].Value : null;
    }
    // Os últimos vídeos de um canal: pela página dele e, se ela não vier, pela lista pública (que o YouTube às vezes nega: tenta três vezes).
    internal static List<Video> DoCanal(string canal)
    {
        var l = Tenta(() => DaPagina(canal)); if (l != null && l.Count > 0) return l;
        for (int i = 0; i < 3; i++) { l = Tenta(() => DaLista(canal)); if (l != null) return l; System.Threading.Thread.Sleep(300); } return null;
    }
    static List<Video> DaPagina(string canal)
    {
        object p = Dados(Encoding.UTF8.GetString(Baixa("https://www.youtube.com/channel/" + canal + "/videos"))); var dono = Acha(p, "channelMetadataRenderer").FirstOrDefault(); string nome = dono == null ? "" : Convert.ToString(V(dono, "title")); if (nome == "") return null;
        var l = Parecidos(p).Take(15).ToList(); foreach (Video v in l) { v.Canal = nome; v.CanalId = canal; } return l;
    }
    static List<Video> DaLista(string canal)
    {
        XNamespace a = "http://www.w3.org/2005/Atom", y = "http://www.youtube.com/xml/schemas/2015"; XDocument x; using (var s = new MemoryStream(Baixa("https://www.youtube.com/feeds/videos.xml?channel_id=" + canal))) x = XDocument.Load(s);
        return x.Root.Elements(a + "entry").Where(e => !((string)e.Element(a + "link").Attribute("href")).Contains("/shorts/"))
            .Select(e => new Video { Id = (string)e.Element(y + "videoId"), Titulo = (string)e.Element(a + "title"), Canal = (string)e.Element(a + "author").Element(a + "name"), CanalId = canal, Quando = DateTime.Parse((string)e.Element(a + "published"), null, System.Globalization.DateTimeStyles.AdjustToUniversal) }).ToList();
    }

    // ---------- o gosto dele: canais que não quer ver e canais favoritos (entram na frente) ----------
    public static List<string> Favoritos() { return Fav.Select(NomeFav).ToList(); } public static List<string> Bloqueados() { return Bloq.ToList(); }
    public static List<Video> Ultimos = new List<Video>(); // os últimos que apareceram no painel
    static List<string> Bloq { get { if (Cerebro.Dados.CanaisBloqueados == null) Cerebro.Dados.CanaisBloqueados = new List<string>(); return Cerebro.Dados.CanaisBloqueados; } }
    static List<string> Fav { get { if (Cerebro.Dados.CanaisFavoritos == null) Cerebro.Dados.CanaisFavoritos = new List<string>(); return Cerebro.Dados.CanaisFavoritos; } } // "UC…|Nome"
    static string NomeFav(string f) { int i = f.IndexOf('|'); return i < 0 ? f : f.Substring(i + 1); }
    public static bool Bloqueado(string canal) { return canal != null && Bloq.Any(x => Cerebro.Limpa(x) == Cerebro.Limpa(canal)); }
    static bool Igual(string a, string b) { a = Cerebro.Limpa(a); b = Cerebro.Limpa(b); return a != "" && b != "" && (a == b || (b.Length >= 4 && a.Contains(b)) || (a.Length >= 4 && b.Contains(a))); }

    public static string NaoGosto(string canal)
    {
        var v = Ultimos.FirstOrDefault(x => Igual(x.Canal, canal)); string nome = v != null ? v.Canal : canal.Trim();
        if (!Bloqueado(nome)) Bloq.Add(nome); Fav.RemoveAll(f => Igual(NomeFav(f), nome)); Cerebro.Salva(); Gostos.Tira(Gostos.Video, nome); if (v == null) Gostos.Marca(Gostos.Video, nome, false); // sem canal conhecido com esse nome, vale também como assunto
        return "Combinado, não mostro mais vídeos de " + nome + ".";
    }
    public static string Gosto(string canal) { return Gosto(Ultimos.FirstOrDefault(x => Igual(x.Canal, canal)), canal); }
    public static string Gosto(Video v, string canal)
    {
        string id = v != null ? v.CanalId : null, nome = v != null ? v.Canal : canal.Trim();
        if (id == null && v != null) id = Tenta(() => CanalId(v.Id));
        if (id == null && Cerebro.Dados.PodeVerYoutube) // procura o canal nos vídeos que ele já viu
        {
            string[] rec = Vistos().Take(40).ToArray(), nomes = new string[rec.Length];
            Parallel.For(0, rec.Length, new ParallelOptions { MaxDegreeOfParallelism = 8 }, i => nomes[i] = Tenta(() => Canal(rec[i])));
            int j = Array.FindIndex(nomes, x => x != null && Igual(x, canal)); if (j >= 0) { nome = nomes[j]; id = Tenta(() => CanalId(rec[j])); }
        }
        if (id == null) return "Não achei o canal “" + canal.Trim() + "” nos vídeos que você assistiu. Quando ele aparecer na aba Vídeos, clique com o botão direito e escolha “Gosto desse canal”.";
        Bloq.RemoveAll(x => Cerebro.Limpa(x) == Cerebro.Limpa(nome)); Fav.RemoveAll(f => f.StartsWith(id + "|")); Fav.Add(id + "|" + nome); Cerebro.Salva();
        return "Anotado, " + nome + " passa na frente nos vídeos que eu recomendo.";
    }
    public static string Esquece(string canal)
    {
        int b = Bloq.RemoveAll(x => Igual(x, canal)), f = Fav.RemoveAll(x => Igual(NomeFav(x), canal)); if (b + f == 0) return "“" + canal.Trim() + "” não estava nem nos bloqueados nem nos favoritos."; Cerebro.Salva();
        return b > 0 ? "Pronto, " + canal.Trim() + " pode voltar a aparecer." : "Pronto, tirei " + canal.Trim() + " dos favoritos.";
    }
    public static string Lista()
    {
        string g = Fav.Count == 0 ? "nenhum" : string.Join(", ", Fav.Select(NomeFav)), n = Bloq.Count == 0 ? "nenhum" : string.Join(", ", Bloq);
        return "Canais de que você gosta: " + g + ". Canais que eu não mostro: " + n + ".";
    }

    // ---------- as páginas do YouTube: parecidos e busca ----------
    internal static IEnumerable<Dictionary<string, object>> Acha(object o, string chave)
    {
        var d = o as Dictionary<string, object>; if (d != null) { foreach (var x in d) { if (x.Key == chave && x.Value is Dictionary<string, object>) yield return (Dictionary<string, object>)x.Value; foreach (var y in Acha(x.Value, chave)) yield return y; } yield break; }
        var l = o as object[]; if (l != null) foreach (object x in l) foreach (var y in Acha(x, chave)) yield return y;
    }
    internal static object V(object o, params object[] caminho) { foreach (object c in caminho) { var d = o as Dictionary<string, object>; var l = o as object[]; if (c is string) { if (d == null || !d.TryGetValue((string)c, out o)) return null; } else { if (l == null || (int)c >= l.Length) return null; o = l[(int)c]; } } return o; }
    internal static object Dados(string pagina)
    {
        int i = pagina.IndexOf("var ytInitialData = "); if (i < 0) return null; i += 20; int f = pagina.IndexOf(";</script>", i); if (f < 0) return null;
        return new JavaScriptSerializer { MaxJsonLength = 40000000, RecursionLimit = 400 }.DeserializeObject(pagina.Substring(i, f - i));
    }
    // "há 3 semanas", "há 2 anos": quando saiu, mais ou menos
    internal static DateTime Ha(string t)
    {
        Match m = Regex.Match(Cerebro.Limpa(t), @"(\d+) ?(seg|min|hora|h\b|dia|sem|mes|ano)"); if (!m.Success) return DateTime.MinValue; int n = int.Parse(m.Groups[1].Value); string u = m.Groups[2].Value; DateTime g = DateTime.UtcNow;
        return u == "ano" ? g.AddDays(-365 * n) : u == "mes" ? g.AddDays(-30 * n) : u == "sem" ? g.AddDays(-7 * n) : u == "dia" ? g.AddDays(-n) : g;
    }
    internal static double Vistas(string t) { Match m = Regex.Match(Cerebro.Limpa(t), @"([\d.]+(?: \d+)?) ?(mi|bi|mil)?\b"); if (!m.Success) return 0; string s = m.Groups[2].Value, n = m.Groups[1].Value; double v; if (s == "") n = n.Replace(".", "").Replace(" ", ""); else n = n.Replace(" ", "."); if (!double.TryParse(n, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out v)) return 0; return v * (s == "mil" ? 1e3 : s == "mi" ? 1e6 : s == "bi" ? 1e9 : 1); }
    internal static int Segundos(string d) { if (!Regex.IsMatch(d ?? "", @"^\d+(:\d\d)+$")) return 0; int s = 0; foreach (string p in d.Split(':')) s = s * 60 + int.Parse(p); return s; }
    internal static List<Video> Parecidos(object pagina)
    {
        var r = new List<Video>(); foreach (var x in Acha(pagina, "lockupViewModel"))
        {
            if (Convert.ToString(V(x, "contentType")) != "LOCKUP_CONTENT_TYPE_VIDEO") continue; object md = V(x, "metadata", "lockupMetadataViewModel"), li = V(md, "metadata", "contentMetadataViewModel", "metadataRows");
            var v = new Video { Id = Convert.ToString(V(x, "contentId")), Titulo = Convert.ToString(V(md, "title", "content")), Canal = Convert.ToString(V(li, 0, "metadataParts", 0, "text", "content")) };
            var b = Acha(V(md, "image"), "browseEndpoint").FirstOrDefault(); if (b != null) v.CanalId = Convert.ToString(V(b, "browseId")); foreach (object linha in (li as object[]) ?? new object[0]) foreach (object pt in (V(linha, "metadataParts") as object[]) ?? new object[0]) { string tx = Convert.ToString(V(pt, "text", "content")), al = Convert.ToString(V(pt, "accessibilityLabel")); if (tx.StartsWith("há ")) v.Quando = Ha(tx); else if (al.Contains("visualiza")) v.Vistas = Vistas(tx); }
            foreach (var s in Acha(V(x, "contentImage"), "thumbnailBadgeViewModel")) { string q = Convert.ToString(V(s, "text")); if (Segundos(q) > 0) v.Duracao = q; } if (v.Id.Length == 11 && v.Titulo != "") r.Add(v);
        }
        return r;
    }
    static List<Video> Busca(string assunto, bool recentes)
    {
        object p = Dados(Encoding.UTF8.GetString(Baixa("https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(assunto) + (recentes ? "&sp=EgQIBBAB" : "&sp=EgIQAQ%253D%253D")))); var r = new List<Video>(); // só vídeos; "recentes": deste mês
        foreach (var x in Acha(p, "videoRenderer"))
        {
            var v = new Video { Id = Convert.ToString(V(x, "videoId")), Titulo = string.Concat(((V(x, "title", "runs") as object[]) ?? new object[0]).Select(y => Convert.ToString(V(y, "text")))), Canal = Convert.ToString(V(x, "ownerText", "runs", 0, "text")), CanalId = Convert.ToString(V(x, "ownerText", "runs", 0, "navigationEndpoint", "browseEndpoint", "browseId")), Duracao = Convert.ToString(V(x, "lengthText", "simpleText")) };
            v.Quando = Ha(Convert.ToString(V(x, "publishedTimeText", "simpleText"))); v.Vistas = Vistas(Convert.ToString(V(x, "viewCountText", "simpleText"))); if (v.Id.Length == 11 && v.Titulo != "") r.Add(v);
        }
        return r;
    }

    // ---------- o que ele costuma ver ----------
    class Info { public string Canal, Titulo; }
    static readonly Dictionary<string, Info> infos = new Dictionary<string, Info>();
    static Info Sobre(string id)
    {
        Info i; lock (infos) if (infos.TryGetValue(id, out i)) return i;
        var d = (Dictionary<string, object>)new JavaScriptSerializer().DeserializeObject(Encoding.UTF8.GetString(Baixa("https://www.youtube.com/oembed?format=json&url=https%3A%2F%2Fwww.youtube.com%2Fwatch%3Fv%3D" + id)));
        i = new Info { Canal = Convert.ToString(d["author_name"]), Titulo = Convert.ToString(d["title"]) }; lock (infos) infos[id] = i; return i;
    }
    static readonly HashSet<string> Comuns = new HashSet<string>("para|como|mais|este|esta|esse|essa|isso|voce|voces|quando|onde|porque|sobre|entre|depois|antes|agora|hoje|ontem|muito|muita|todos|todas|tudo|nada|cada|pela|pelo|pelos|pelas|dele|dela|deles|seus|suas|minha|meus|nosso|nossa|fazer|fazendo|feito|video|videos|canal|oficial|official|music|clipe|lyrics|letra|audio|completo|completa|parte|episodio|temporada|novo|nova|novos|novas|melhor|melhores|maior|maiores|primeiro|primeira|segundo|segunda|with|this|that|your|from|what|have|full|live|vivo|shorts|2020|2021|2022|2023|2024|2025|2026|2027|aqui|assim|ainda|mesmo|sempre|nunca|contra|sendo|estao|estava|foram|pode|quem|qual|quais|dias|anos|horas|minutos|vezes|coisas|coisa|gente|cara|react|reagindo|reaction|incrivel|top|brasil|mundo|vida|reais|dentro|fora|sem|fiz|vai|vou|tem|uma|dos|das|nos|nas|por|que|com|and|the|how|for|you|legendado|dublado|portugues".Split('|'));
    internal static string[] Palavras(string titulo) { return Cerebro.Limpa(Regex.Replace(titulo ?? "", @"#\w+", " ")).Split(' ').Select(x => x.Trim('.', '-', '+')).Where(x => x.Length >= 4 && !Comuns.Contains(x) && Regex.IsMatch(x, "[a-z]")).Distinct().ToArray(); }
    static List<Info> costuma = new List<Info>();
    // Assuntos que se repetem nos títulos do que ele viu, para os botões da aba Vídeos.
    public static List<string> Assuntos(int n)
    {
        var r = Gostos.Lista(Gostos.Video, true).Select(x => x.Nome).Take(n).ToList(); List<Info> c; lock (infos) c = costuma.ToList();
        // primeiro os pares de palavras ("buraco negro"), depois as palavras soltas; singular e plural contam juntos
        var achados = new List<KeyValuePair<string, double>>(); var formas = new Dictionary<string, string>(); var canais = new Dictionary<string, HashSet<string>>(); var vezes = new Dictionary<string, double>();
        foreach (var v in c)
        {
            var ps = Regex.Split(Regex.Replace(v.Titulo, @"#\w+", " "), @"[^\p{L}\p{N}]+").Where(x => x != "").ToArray(); var ja = new HashSet<string>();
            for (int k = 0; k < ps.Length; k++)
            {
                if (Serve(ps[k], 5)) Conta(Raiz(ps[k]), ps[k], v.Canal, 1, ja, formas, canais, vezes);
                if (k + 1 < ps.Length && Serve(ps[k], 3) && Serve(ps[k + 1], 4)) Conta(Raiz(ps[k]) + " " + Raiz(ps[k + 1]), ps[k] + " " + ps[k + 1], v.Canal, 1.6, ja, formas, canais, vezes);
            }
        }
        foreach (var x in vezes.Where(x => canais[x.Key].Count >= 2 && x.Value >= (x.Key.Contains(" ") ? 3.2 : 3)).OrderByDescending(x => x.Value * Math.Sqrt(canais[x.Key].Count)))
        {
            if (r.Count >= n) break; string nome = formas[x.Key]; var meus = new HashSet<string>(x.Key.Split(' ')); if (Gostos.Evita(Gostos.Video, nome) || r.Any(y => Cerebro.Limpa(y).Split(' ').Select(Raiz).Any(meus.Contains))) continue; r.Add(char.ToUpper(nome[0]) + nome.Substring(1).ToLower());
        }
        return r;
    }
    static bool Serve(string p, int min) { string l = Cerebro.Limpa(p); return l.Length >= min && !Comuns.Contains(l) && !Regex.IsMatch(l, @"^\d|^(facil|faceis|aprenda|passo|iniciantes?|basico|curso|aula|tutorial|receita|documentario|historia|como|que|uma|dos|das|nos|por|sem|mais|dia|ano|real)$"); }
    static string Raiz(string p) { string l = Cerebro.Limpa(p); return l.Length > 4 && l.EndsWith("s") ? l.Substring(0, l.Length - 1) : l; }
    static void Conta(string k, string forma, string canal, double peso, HashSet<string> ja, Dictionary<string, string> formas, Dictionary<string, HashSet<string>> canais, Dictionary<string, double> vezes) { if (!ja.Add(k)) return; Soma(vezes, k, peso); string f; if (!formas.TryGetValue(k, out f) || forma.Length < f.Length) formas[k] = forma; HashSet<string> h; if (!canais.TryGetValue(k, out h)) canais[k] = h = new HashSet<string>(); h.Add(canal); }

    // ---------- a recomendação ----------
    public static string Motivo = ""; public static DateTime Feito; public static string FeitoDe = "";
    static List<Video> reserva = new List<Video>();
    public const int Maximo = 12;
    static readonly string[] Numerais = { "um", "dois", "tres", "quatro", "cinco", "seis", "sete", "oito", "nove", "dez", "onze", "doze" };
    // "me recomende 5 vídeos", "uns dez vídeos legais", "quero ver 8 sugestões de vídeo". Sem número: 6.
    // “procura 4 vídeos pra eu assistir”, sem dizer de quê: é recomendação, não uma busca com essas palavras.
    public static bool PedeLista(string f) { return Regex.IsMatch(f, @"^(?:(?:iris|por favor|agora|entao|pode|voce pode) )*(?:pesquis\w+|procur\w+|busc\w+|ach[ae]|encontr[ae])(?: (?:ai|pra mim|para mim))* (?:(?:\d{1,2}|uns|alguns|um|dois|tres|quatro|cinco|seis|sete|oito|nove|dez) )?videos?(?: (?:novos?|bo[nm]s?|legais|legal|interessantes?))?(?:(?: que)?(?: (?:no|do) youtube)| (?:pra|para) (?:eu |mim )?(?:assistir|ver)| (?:pra|para) mim| agora| hoje)*$"); }
    // “coloca um vídeo pra mim no YouTube”: sem dizer qual. Ela escolhe.
    public static bool PedeUm(string f) { return Regex.IsMatch(f, @"^(?:(?:iris|por favor|agora|entao|pode|voce pode|e|ai|me) )*(?:coloc[ae]|coloque|bot[ae]|poe|toc[ae]|toque|roda|pass[ae]|escolh[ae]|abr[ae])(?: (?:ai|pra mim|para mim))* (?:um|algum|qualquer|um outro|outro) video(?: (?:qualquer|legal|bom|bacana|interessante|novo|ai))?(?:(?: (?:que eu (?:goste|curta|va gostar)|do meu gosto))|(?: (?:no|do) youtube)| (?:pra|para) (?:eu |mim )?(?:assistir|ver)| (?:pra|para) mim| ai| agora)*$"); }
    public static int Quantos(string f)
    {
        var m = Regex.Match(f, @"\b(?<n>\d{1,2}|um|uma|dois|duas|" + string.Join("|", Numerais.Skip(2)) + @")(?: [\p{L}]+){0,2}? (?:videos?|sugest\w*|opc\w*|recomendac\w*)\b"); if (!m.Success) return 6; string q = m.Groups["n"].Value; int n;
        if (!int.TryParse(q, out n)) n = q == "uma" ? 1 : q == "duas" ? 2 : Array.IndexOf(Numerais, q) + 1; return Math.Max(1, Math.Min(Maximo, n));
    }
    public static List<Video> Recomenda(int n) { return Recomenda(n, null); }
    // ---------- dois assuntos (28/12/2026): “6 vídeos de clima e inteligência artificial” = dois de cada, e dois que cruzam ----------
    public static string Frase = ""; // o que ela diz da última lista: “Dois de cada, e dois que cruzam.”
    static readonly string[] Sinonimos = { "inteligencia artificial|chatgpt|machine learning|aprendizado de maquina|robo|deepmind|openai", "clima|climatic|aquecimento global|temperatura|meteorolog|el nino", "futebol|gol|campeonato|brasileirao|copa", "dinheiro|financ|investi|economia|renda", "programacao|programar|programador|codigo|python|javascript", "carro|automov|automotiv", "comida|receita|culinari|cozinha", "exercicio|treino|academia|musculacao" };
    // Os dois assuntos do pedido; null = é um assunto só. Quem confirma é o próprio YouTube: “Tom e Jerry” aparece colado nos títulos, “clima e inteligência artificial” não.
    public static string[] Dois(string assunto)
    {
        string a = Regex.Replace(assunto ?? "", @"\[\w+\]", "").Trim(); a = Regex.Replace(a, @"^(?:sobre|de) ", "", RegexOptions.IgnoreCase); var p = Regex.Split(a, @"\s+e\s+(?:sobre\s+|de\s+|também\s+(?:de|sobre)\s+)?|\s*,\s*", RegexOptions.IgnoreCase).Select(x => x.Trim()).Where(x => x != "").ToArray(); return p.Length == 2 && p.All(x => x.Length >= 2 && x.Split(' ').Length <= 4) ? p : null;
    }
    static bool Fala(string titulo, string assunto)
    {
        string t = " " + Regex.Replace(Cerebro.Limpa(titulo), @"[^a-z0-9]+", " ") + " ", s = Cerebro.Limpa(assunto); if (Regex.IsMatch(s, "^(?:ia|ias|ai)$")) s = "inteligencia artificial"; var g = Sinonimos.FirstOrDefault(x => x.Split('|').Any(y => (" " + s + " ").Contains(" " + y))); if (g != null && (g.Split('|').Any(y => y.Length > 4 ? t.Contains(" " + y) : t.Contains(" " + y + " ") || t.Contains(" " + y + "s ")) || g.StartsWith("inteligencia") && Regex.IsMatch(titulo, @"\b(?:IAs?|AI)\b"))) return true; /* só maiúsculo: “ia” e “aí” também são palavras comuns */ var w = s.Split(' ').Where(x => x.Length > 2 && !Regex.IsMatch(x, "^(?:dos?|das?|que|com|para|sobre|por)$")).Select(Raiz).ToList(); return w.Count > 0 && w.All(x => t.Contains(" " + x)) || w.Count == 0 && t.Contains(" " + s + " ");
    }
    static readonly string[] Quantia = { "nenhum", "um", "dois", "três", "quatro", "cinco", "seis", "sete", "oito", "nove", "dez", "onze", "doze" };
    // Quantos de cada: um terço para cada lado e um terço que cruza; a sobra vai primeiro para os assuntos.
    public static int[] Reparte(int n) { if (n == 1) return new[] { 0, 0, 1 }; if (n == 2) return new[] { 1, 1, 0 }; int k = n / 3, s = n % 3; return new[] { k + (s > 0 ? 1 : 0), k + (s > 1 ? 1 : 0), k }; }
    // Junta as três partes e conta o que conseguiu. nx, ny, nc: quantos ele pediu de cada; se faltar de um lado, completa com os outros.
    public static List<Video> Cruza(List<Video> bons, string x, string y, int n, out string frase)
    {
        foreach (var v in bons) { bool a = Fala(v.Titulo, x), b = Fala(v.Titulo, y); v.Motivo = a && b ? "Cruza os dois" : a ? Bonito(x) : b ? Bonito(y) : ""; } bons = bons.Where(v => v.Motivo != "").ToList(); // o que não fala de nenhum dos dois no título fica de fora: o YouTube mistura coisas
        var q = Reparte(n); var gx = Varia(bons.Where(v => v.Motivo == Bonito(x)).ToList(), n, true); var gy = Varia(bons.Where(v => v.Motivo == Bonito(y)).ToList(), n, true); var gc = Varia(bons.Where(v => v.Motivo == "Cruza os dois").ToList(), n, true); int a1 = Math.Min(q[0], gx.Count), b1 = Math.Min(q[1], gy.Count), c1 = Math.Min(q[2], gc.Count);
        while (a1 + b1 + c1 < n) { if (a1 < gx.Count && (a1 <= b1 || b1 >= gy.Count)) a1++; else if (b1 < gy.Count) b1++; else if (c1 < gc.Count) c1++; else break; } Func<int, string> z = k => Quantia[Math.Min(12, k)];
        if (a1 + b1 + c1 == 0) frase = ""; else if (c1 == 0) frase = a1 == b1 ? char.ToUpper(z(a1)[0]) + z(a1).Substring(1) + " de cada. Não achei nenhum que cruzasse os dois." : Conta(a1, x) + " e " + Conta(b1, y).ToLower() + ". Não achei nenhum que cruzasse os dois."; else if (a1 == 0 && b1 == 0) frase = c1 == 1 ? "Este cruza os dois." : "Estes cruzam os dois."; else if (a1 == b1) frase = char.ToUpper(z(a1)[0]) + z(a1).Substring(1) + " de cada, e " + z(c1) + (c1 == 1 ? " que cruza." : " que cruzam."); else frase = Conta(a1, x) + ", " + Conta(b1, y).ToLower() + " e " + z(c1) + (c1 == 1 ? " que cruza." : " que cruzam.");
        return gx.Take(a1).Concat(gy.Take(b1)).Concat(gc.Take(c1)).ToList();
    }
    static string Conta(int n, string assunto) { string q = Quantia[Math.Min(12, n)]; return char.ToUpper(q[0]) + q.Substring(1) + " de " + assunto; }
    static string Bonito(string s) { return s.Length < 2 ? s : char.ToUpper(s[0]) + s.Substring(1); }
    public static List<Video> Recomenda(int n, string assunto)
    {
        int ateMin = 0, maisMin = 0; bool outros = false, soNovos = false; if (assunto != null) { foreach (Match mt in Regex.Matches(assunto, @"\[(ate|mais|outros|novo)(\d*)\]")) { string tg = mt.Groups[1].Value; if (tg == "ate") ateMin = int.Parse(mt.Groups[2].Value); else if (tg == "mais") maisMin = int.Parse(mt.Groups[2].Value); else if (tg == "outros") outros = true; else soNovos = true; } assunto = Regex.Replace(assunto, @"\[\w+\]", "").Trim(); } // tamanho e novidade vêm junto do assunto
        Motivo = ""; if (assunto == "outros" || assunto == "") assunto = null; List<string> vistos = Vistos(); var favs = Fav.ToList(); var querer = Gostos.Lista(Gostos.Video, true).Select(x => x.Nome).ToList();
        if (assunto == null && vistos.Count == 0 && favs.Count == 0 && querer.Count == 0) { Motivo = "Ainda não sei do que você gosta: não achei vídeos do YouTube no histórico do Chrome. Me diga, por exemplo, “gosto de vídeos de tecnologia”."; return new List<Video>(); }
        var ja = new HashSet<string>(vistos); string[] rec = vistos.Take(45).ToArray(); var inf = new Info[rec.Length]; var paralelo = new ParallelOptions { MaxDegreeOfParallelism = 10 };
        Parallel.For(0, rec.Length, paralelo, i => inf[i] = Tenta(() => Sobre(rec[i]))); lock (infos) costuma = inf.Where(x => x != null).ToList();
        // quanto ele vê de cada canal e de cada assunto; o mais recente vale mais
        var pCanal = new Dictionary<string, double>(); var pPalavra = new Dictionary<string, double>();
        for (int i = 0; i < rec.Length; i++) { if (inf[i] == null || Bloqueado(inf[i].Canal)) continue; double p = 1 / (1 + i / 12.0); Soma(pCanal, Cerebro.Limpa(inf[i].Canal), p); foreach (string w in Palavras(inf[i].Titulo).Select(Raiz).Distinct()) Soma(pPalavra, w, p); }
        var memoria = Gostos.Videos(); foreach (var x in memoria) { if (x.Nota == 0) continue; double p = x.Nota == 2 ? 1.6 : x.Nota == 1 ? .8 : -1.6; Soma(pCanal, Cerebro.Limpa(x.Canal), p); foreach (string w in Palavras(x.Titulo).Select(Raiz).Distinct()) Soma(pPalavra, w, p * .6); }
        var lembro = memoria.GroupBy(x => x.Id).ToDictionary(g => g.Key, g => g.First()); var todos = new Dictionary<string, Video>(); object trava = new object();
        Action<IEnumerable<Video>, double, string, int> junta = (l, pontos, motivo, origem) => { if (l == null) return; lock (trava) foreach (Video v in l) { Video a; if (todos.TryGetValue(v.Id, out a)) { a.Pontos += .7 + pontos * .25; if (a.Quando == DateTime.MinValue) a.Quando = v.Quando; if (a.Duracao == "") a.Duracao = v.Duracao; if (a.Vistas == 0) a.Vistas = v.Vistas; if (origem < a.Origem) { a.Origem = origem; a.Motivo = motivo; } continue; } v.Pontos = pontos; v.Motivo = motivo; v.Origem = origem; todos[v.Id] = v; } };
        var tarefas = new List<Action>();
        Frase = ""; string[] dois = Dois(assunto); if (dois != null) { var colado = Tenta(() => Busca(assunto, false)) ?? new List<Video>(); string jx = Cerebro.Limpa(dois[0]), jy = Cerebro.Limpa(dois[1]); if (colado.Take(12).Count(v => Regex.IsMatch(Cerebro.Limpa(v.Titulo.Replace("&", " e ").Replace(" and ", " e ")), Regex.Escape(jx) + @"\s+e\s+" + Regex.Escape(jy))) >= 5) dois = null; else junta(colado, 2.4, "", 1); }
        if (dois != null) foreach (string parte in new[] { dois[0], dois[1], dois[0] + " " + dois[1] }) { string q = parte; tarefas.Add(() => junta(Tenta(() => Busca(q, true)), 3.2, "", 1)); tarefas.Add(() => junta(Tenta(() => Busca(q, false)), 2.4, "", 1)); }
        else if (assunto != null) { string q = assunto; tarefas.Add(() => junta(Tenta(() => Busca(q, true)), 3.2, "Novo sobre " + q, 1)); tarefas.Add(() => junta(Tenta(() => Busca(q, false)), 2.4, "Sobre " + q, 1)); }
        else
        {
            foreach (string f in favs.OrderBy(x => Guid.NewGuid()).Take(8)) { string id = f.Split('|')[0], nome = NomeFav(f); tarefas.Add(() => junta(Tenta(() => DoCanal(id)), 4, "Canal favorito", 0)); }
            // um vídeo recente de cada canal que ele mais vê: dele saem as novidades do canal e os parecidos
            var sementes = Enumerable.Range(0, rec.Length).Where(i => inf[i] != null && !Bloqueado(inf[i].Canal) && pCanal[Cerebro.Limpa(inf[i].Canal)] > 0).GroupBy(i => Cerebro.Limpa(inf[i].Canal)).OrderByDescending(g => pCanal[g.Key]).Take(8).ToList();
            double maior = sementes.Count == 0 ? 1 : pCanal[sementes[0].Key];
            foreach (var g in sementes)
            {
                int i = g.Min(); double peso = pCanal[g.Key] / maior; string canal = inf[i].Canal, titulo = Gostos.Curto(inf[i].Titulo); bool fav = favs.Any(f => Igual(NomeFav(f), canal));
                tarefas.Add(() => { string t = Tenta(() => Encoding.UTF8.GetString(Baixa("https://www.youtube.com/watch?v=" + rec[i]))); if (t == null) return; string c = IdNaPagina(t); if (c != null && !fav) junta(Tenta(() => DoCanal(c)), 1.6 + 2 * peso, "Você assiste " + canal, 1); object o = Tenta(() => Dados(t)); if (o == null) return;
                    // "parecido" para o YouTube às vezes é só o que está em alta: sem nenhuma palavra em comum com o que ele viu, vale bem menos
                    var dele = new HashSet<string>(Palavras(inf[i].Titulo).Select(Raiz)); var par = Parecidos(o); string mot = "Parecido com “" + titulo + "”"; junta(par.Where(v => Palavras(v.Titulo).Any(x => dele.Contains(Raiz(x))) || Cerebro.Limpa(v.Canal) == g.Key), 1.2 + 1.2 * peso, mot, 2); junta(par, -1.6, mot, 3); });
            }
            foreach (string q in querer.OrderBy(x => Guid.NewGuid()).Take(4)) { string g = q; tarefas.Add(() => junta(Tenta(() => Busca(g, true)), 2.8, "Você gosta de " + g, 1)); }
        }
        Parallel.ForEach(tarefas, paralelo, x => x());
        double topo = pPalavra.Count == 0 ? 1 : Math.Max(1, pPalavra.Values.Max()); DateTime agora = DateTime.UtcNow; var bons = new List<Video>();
        foreach (Video v in todos.Values)
        {
            VideoVisto m; lembro.TryGetValue(v.Id, out m); int seg = Segundos(v.Duracao); if (ja.Contains(v.Id) || m != null && m.Nota != 0 || Bloqueado(v.Canal) || Gostos.Evita(Gostos.Video, v.Titulo + " " + v.Canal)) continue;
            if (seg > 0 && seg < 75 || ateMin > 0 && (seg == 0 || seg > ateMin * 60 + 30) || maisMin > 0 && seg < maisMin * 60 || soNovos && (v.Quando == DateTime.MinValue || (agora - v.Quando).TotalDays > 21) || outros && (pCanal.ContainsKey(Cerebro.Limpa(v.Canal)) || favs.Any(fv => Igual(NomeFav(fv), v.Canal))) || Regex.IsMatch(v.Titulo, @"#shorts?\b", RegexOptions.IgnoreCase) || v.Origem >= 2 && seg == 0) continue; // curtinhos, transmissões e listas ficam de fora
            double c; if (pCanal.TryGetValue(Cerebro.Limpa(v.Canal), out c)) v.Pontos += Math.Max(-4, Math.Min(1.5, c * .5)); double w = Palavras(v.Titulo).Select(Raiz).Distinct().Sum(x => { double q; return pPalavra.TryGetValue(x, out q) ? q / topo : 0; }); v.Pontos += Math.Max(-2, Math.Min(2, w));
            string g = Gostos.Combina(Gostos.Video, v.Titulo); if (g != null && assunto == null) { v.Pontos += 1.5; v.Motivo = "Você gosta de " + g; }
            if (v.Quando != DateTime.MinValue) { double dias = (agora - v.Quando).TotalDays; v.Pontos += dias < 3 ? 1.6 : dias < 14 ? 1.1 : dias < 60 ? .5 : dias > 1500 ? -1.4 : dias > 700 ? -.8 : 0; }
            if (v.Vistas > 0 && v.Origem != 0) v.Pontos += Math.Max(-1, Math.Min(1, (Math.Log10(v.Vistas) - 4) / 2)); if (m != null) v.Pontos -= Math.Min(4, .9 * m.Mostrei); // o que já apareceu e ele não quis abrir perde a vez
            bons.Add(v);
        }
        string frase = ""; var r = dois != null ? Cruza(bons, dois[0], dois[1], n, out frase) : Varia(bons, n + 12, assunto != null); if (r.Count == 0) { Motivo = todos.Count == 0 ? "O YouTube não respondeu agora." : ateMin + maisMin > 0 ? "Não achei vídeos desse tamanho para você agora." : "Não achei vídeos novos para você."; return r; }
        reserva = r.Skip(n).ToList(); r = r.Take(n).ToList(); PoeFotos(r); Ultimos = r; Feito = DateTime.Now; FeitoDe = assunto ?? ""; Frase = frase; Gostos.Mostrei(r); return r;
    }
    static void Soma(Dictionary<string, double> d, string k, double v) { double a; d.TryGetValue(k, out a); d[k] = a + v; }
    // Escolhe variando: o mesmo canal e a mesma origem perdem força a cada vez que entram.
    static List<Video> Varia(List<Video> l, int n, bool assunto)
    {
        var r = new List<Video>(); var canal = new Dictionary<string, double>(); var motivo = new Dictionary<string, double>(); var resto = l.ToList();
        while (r.Count < n && resto.Count > 0)
        {
            Video m = null; double melhor = double.MinValue; foreach (Video v in resto) { double c, o; canal.TryGetValue(Cerebro.Limpa(v.Canal), out c); motivo.TryGetValue(v.Motivo, out o); double p = v.Pontos - 1.8 * c * c - (assunto ? 0 : .7 * o + .8 * r.Count(x => Ligados(x, v))); if (p > melhor) { melhor = p; m = v; } }
            resto.Remove(m); if (r.Any(x => Cerebro.Limpa(x.Titulo) == Cerebro.Limpa(m.Titulo))) continue; Soma(canal, Cerebro.Limpa(m.Canal), 1); Soma(motivo, m.Motivo, 1); r.Add(m);
        }
        return r;
    }
    static bool Ligados(Video a, Video b) { return Palavras(a.Titulo).Select(Raiz).Intersect(Palavras(b.Titulo).Select(Raiz)).Any(); } // o mesmo assunto: para não encher a lista de uma coisa só
    static void PoeFotos(IEnumerable<Video> l) { Parallel.ForEach(l, v => { if (v.Foto == null) v.Foto = Tenta(() => Baixa("https://i.ytimg.com/vi/" + v.Id + "/mqdefault.jpg")); }); }
    // Ele recusou um vídeo: entra o próximo da fila no lugar.
    public static Video Troca(Video sai)
    {
        Video e; lock (infos) { e = reserva.FirstOrDefault(v => !Bloqueado(v.Canal) && !Gostos.Evita(Gostos.Video, v.Titulo + " " + v.Canal) && !(Ultimos.Count(x => x != sai && x.Canal == v.Canal) > 1)); if (e != null) reserva.Remove(e); }
        if (e != null) PoeFotos(new[] { e }); // a capa vem antes: o vídeo novo só entra na lista completo
        lock (infos) { int i = Ultimos.IndexOf(sai); var l = Ultimos.ToList(); if (i >= 0) { if (e != null) l[i] = e; else l.RemoveAt(i); } Ultimos = l; }
        if (e != null) Gostos.Mostrei(new[] { e }); return e;
    }
}
