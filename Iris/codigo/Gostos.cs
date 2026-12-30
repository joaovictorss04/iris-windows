// O que ele gosta e o que não gosta: música, vídeos e o resto. Fica em gostos.json, só neste PC, ao lado do programa.
// Aprende de três jeitos: do que ele diz ("eu adoro rock"), do que ele marca no painel, e do que ele faz (músicas que ouve até o fim ou pula, vídeos que abre ou recusa).
// O histórico do Chrome não é copiado para cá: serve só na hora de recomendar. "Para de aprender meus gostos" desliga a parte que ela percebe sozinha.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

public class Gosto { public string Area { get; set; } public string Nome { get; set; } public bool Gosta { get; set; } public string Quando { get; set; } }
public class ArtistaOuvido { public string Artista { get; set; } public int Vezes { get; set; } public int Puladas { get; set; } public string Ultima { get; set; } public double Forca { get; set; } } // Forca: ouvidas menos puladas, murchando com o tempo (Paladar.cs)
public class VideoVisto { public string Id { get; set; } public string Canal { get; set; } public string Titulo { get; set; } public int Nota { get; set; } public int Mostrei { get; set; } public string Quando { get; set; } } // Nota: 1 abriu, 2 gostou, -1 recusou
public class CadernoDeGostos { public List<Gosto> Gostos { get; set; } public List<ArtistaOuvido> Artistas { get; set; } public List<VideoVisto> Videos { get; set; } }

public static partial class Gostos
{
    public const string Musica = "musica", Video = "video", Geral = "geral";
    const int MaxGostos = 400, MaxArtistas = 400, MaxVideos = 600;
    static CadernoDeGostos d; static string arquivo; static readonly object trava = new object(); static readonly Random dado = new Random();
    public static int Versao; // muda a cada gosto novo: o painel sabe quando se redesenhar
    public static string Pasta; // só para as provas

    static CadernoDeGostos D
    {
        get
        {
            lock (trava)
            {
                if (d != null) return d; arquivo = Path.Combine(Pasta ?? AppDomain.CurrentDomain.BaseDirectory, "gostos.json");
                try { if (File.Exists(arquivo)) d = new JavaScriptSerializer { MaxJsonLength = 20000000 }.Deserialize<CadernoDeGostos>(File.ReadAllText(arquivo, Encoding.UTF8)); }
                catch (Exception) { try { File.Copy(arquivo, arquivo + ".com-erro", true); } catch (Exception) { } } // não perde o que estava lá
                if (d == null) d = new CadernoDeGostos(); if (d.Gostos == null) d.Gostos = new List<Gosto>(); if (d.Artistas == null) d.Artistas = new List<ArtistaOuvido>(); if (d.Videos == null) d.Videos = new List<VideoVisto>();
                return d;
            }
        }
    }
    static bool Teste { get { return Environment.GetEnvironmentVariable("IRIS_SEM_MEMORIA") == "1"; } }
    static void Salva()
    {
        lock (trava)
        {
            Versao++; if (Teste) return;
            try
            {
                string j = new JavaScriptSerializer { MaxJsonLength = 20000000 }.Serialize(d).Replace("},{", "},\r\n{"); File.WriteAllText(arquivo + ".novo", j, new UTF8Encoding(false));
                if (File.Exists(arquivo)) File.Replace(arquivo + ".novo", arquivo, null); else File.Move(arquivo + ".novo", arquivo);
            }
            catch (Exception) { }
        }
    }
    static string Agora() { return DateTime.Now.ToString("yyyy-MM-dd HH:mm"); }
    public static bool Aprendendo { get { return !Cerebro.Dados.NaoAprender && !Vida.Privado; } }

    // ---------- de que assunto é este gosto ----------
    public static readonly string[] Estilos = { "Sertanejo", "Rock", "Pop", "MPB", "Funk", "Rap", "Trap", "Eletrônica", "Lo-fi", "Pagode", "Samba", "Forró", "Gospel", "Reggae", "Jazz", "Clássica", "Metal", "Indie", "K-pop", "Trilhas de filme" };
    static readonly Regex DeMusica = new Regex(@"^(sertanejo( universitario| raiz)?|modao|rock( nacional| classico| pesado)?|pop( rock)?|mpb|funk( carioca)?|rap( nacional)?|trap|hip.?hop|eletronica|house|techno|edm|lo.?fi|pagode|samba|forro|piseiro|arrocha|axe|brega|gospel|louvor|reggae(ton)?|jazz|blues|bossa nova|(musica )?classica|metal|heavy metal|punk|indie|folk|country|soul|r b|k.?pop|j.?pop|trilhas? (sonoras?|de filmes?)|instrumental|phonk|synthwave)$"),
        CitaMusica = new Regex(@"\b(musicas?|cancao|cancoes|bandas?|cantor(a|es)?|duplas?|playlists?|ouvir|escutar|som d[oae]|albuns|album|estilo musical)\b"), CitaVideo = new Regex(@"\b(videos?|youtube|youtubers?|assistir|canal|canais)\b");
    static readonly HashSet<string> Duplas = new HashSet<string>("jorge e mateus|henrique e juliano|ze neto e cristiano|chitaozinho e xororo|bruno e marrone|zeze di camargo e luciano|victor e leo|maiara e maraisa|simone e simaria|matheus e kauan|marcos e belutti|cesar menotti e fabiano|rick e renner|milionario e jose rico|fernando e sorocaba|munhoz e mariano|joao bosco e vinicius|hugo e guilherme|diego e victor hugo|edson e hudson|claudinho e buchecha|tiao carreiro e pardinho|leandro e leonardo|joao paulo e daniel|gian e giovani|israel e rodolffo|clayton e romario|joao neto e frederico|guilherme e benuto|os barbixas e convidados".Split('|'));
    public static bool EhEstilo(string nome) { return DeMusica.IsMatch(Cerebro.Limpa(nome)); }
    public static string AreaDe(string trecho, string nome)
    {
        string t = Cerebro.Limpa(trecho), n = Cerebro.Limpa(nome); if (CitaVideo.IsMatch(t)) return Video; if (DeMusica.IsMatch(n) || CitaMusica.IsMatch(t) || Duplas.Contains(n)) return Musica;
        lock (trava) { if (D.Artistas.Any(x => Cerebro.Limpa(x.Artista) == n)) return Musica; var g = D.Gostos.FirstOrDefault(x => Cerebro.Limpa(x.Nome) == n); return g != null ? g.Area : Geral; }
    }

    // ---------- guardar, tirar, ver ----------
    public static bool Marca(string area, string nome, bool gosta) { Memoria.TiraGosto(nome, null); return Poe(area, nome, gosta); } // mudou de ideia: a frase antiga sai da memória
    static bool Poe(string area, string nome, bool gosta)
    {
        nome = Regex.Replace(nome ?? "", @"\s+", " ").Trim(' ', '.', ',', ';', '!', '?', '"', '“', '”'); string k = Cerebro.Limpa(nome); if (k.Length < 2 || nome.Length > 60 || k.Split(' ').Length > 8) return false;
        nome = Estilos.FirstOrDefault(x => Cerebro.Limpa(x) == k) ?? char.ToUpper(nome[0]) + nome.Substring(1);
        lock (trava)
        {
            D.Gostos.RemoveAll(x => Cerebro.Limpa(x.Nome) == k && (x.Area == area || x.Area == Geral || area == Geral)); // mudar de ideia vale: o último ganha
            d.Gostos.Add(new Gosto { Area = area, Nome = nome, Gosta = gosta, Quando = Agora() }); while (d.Gostos.Count > MaxGostos) d.Gostos.RemoveAt(0); Salva();
        }
        return true;
    }
    public static bool Tira(string area, string nome)
    {
        string k = Cerebro.Limpa(nome); if (k == "") return false; Memoria.TiraGosto(nome, null);
        lock (trava) { int n = D.Gostos.RemoveAll(x => Cerebro.Limpa(x.Nome) == k && (area == null || x.Area == area)); if (n > 0) Salva(); return n > 0; }
    }
    // "esquece que eu gosto de rock": acha o nome dentro da frase
    public static string TiraDaFrase(string frase)
    {
        string f = " " + Cerebro.Limpa(frase) + " "; foreach (var x in Lista(null, true).Concat(Lista(null, false))) if (f.Contains(" " + Cerebro.Limpa(x.Nome) + " ")) Memoria.TiraGosto(x.Nome, null); lock (trava) { var fora = D.Gostos.Where(x => f.Contains(" " + Cerebro.Limpa(x.Nome) + " ")).ToList(); foreach (var x in fora) d.Gostos.Remove(x); if (fora.Count > 0) Salva(); return fora.Count == 0 ? null : string.Join(", ", fora.Select(x => x.Nome).Distinct()); }
    }
    public static void EsqueceTudo() { lock (trava) { D.Gostos.Clear(); D.Artistas.Clear(); D.Videos.Clear(); Salva(); } }
    public static List<Gosto> Lista(string area, bool gosta) { lock (trava) return D.Gostos.Where(x => (area == null || x.Area == area) && x.Gosta == gosta).Reverse().ToList(); }
    public static int De(string area, string nome) { string k = Cerebro.Limpa(nome); lock (trava) { var g = D.Gostos.LastOrDefault(x => x.Area == area && Cerebro.Limpa(x.Nome) == k); return g == null ? 0 : g.Gosta ? 1 : -1; } }
    static bool Cita(string textoLimpo, string nome) { string n = Cerebro.Limpa(nome); if (n.Length < 2) return false; return Regex.IsMatch(textoLimpo, @"(^| )" + Regex.Escape(n) + (n.Length > 3 ? "s?" : "") + "( |$)"); }
    // Um vídeo ou uma música que fala de algo que ele disse que não gosta.
    public static bool Evita(string area, string texto) { string t = Cerebro.Limpa(texto); foreach (var g in Lista(null, false)) if ((g.Area == area || g.Area == Geral) && Cita(t, g.Nome)) return true; return false; }
    public static string Combina(string area, string texto) { string t = Cerebro.Limpa(texto); foreach (var g in Lista(null, true)) if ((g.Area == area || g.Area == Geral) && Cita(t, g.Nome)) return g.Nome; return null; }

    // ---------- o que ele diz ----------
    const string Nao = @"nao gosto(?: muito| nem um pouco| nada)? d[eoa]s?|nao gosto(?: muito)?|odeio|detesto|nao suporto|nao curto|nao aguento|sou alergic[oa] a", Sim = @"gosto(?: muito| demais| bastante)? d[eoa]s?|gosto(?: muito)?|adoro|amo|curto(?: muito| demais)?|prefiro|sou (?:muito )?fa d[eoa]s?|(?:minha|meu)s? (?:\w+ )?(?:favorit[oa]s?|preferid[oa]s?) (?:e|sao)";
    static readonly Regex Verbo = new Regex(@"\b(?:(?<nao>" + Nao + @")|(?<sim>" + Sim + @"))(?= )");
    // "Eu gosto de rock e sertanejo, mas odeio funk": três gostos. Devolve quantos aprendeu.
    public static List<Gosto> LeFrase(string frase)
    {
        var r = new List<Gosto>(); string bruta = Regex.Replace(frase ?? "", @"\s+", " ").Trim(), f = SemAcento(bruta); var ms = Verbo.Matches(f); if (ms.Count == 0 || bruta.Length > 220 || bruta.EndsWith("?")) return r;
        for (int i = 0; i < ms.Count; i++)
        {
            int ini = ms[i].Index + ms[i].Length, fim = i + 1 < ms.Count ? ms[i + 1].Index : f.Length; string obj = bruta.Substring(ini, fim - ini), ol = f.Substring(ini, fim - ini); bool gosta = ms[i].Groups["sim"].Success;
            if (Regex.IsMatch(ol, @"^\s*(?:de |d[oa] )?(?:quando|que|voce|voces|isso|disso|ele|ela|te|mim|eu)\b")) continue; // "gosto quando…", "gosto que você…": não é um gosto de alguma coisa
            string trecho = ms[i].Value + " " + obj; obj = Regex.Replace(obj, @"[,;.\s]*\b(?:mas|porém|porem|e|só que|so que|também|tambem|eu)?\s*(?:eu)?\s*$", "", RegexOptions.IgnoreCase); obj = Regex.Replace(obj, @"^\s*(?:muito |demais |mais |mesmo |bastante )*(?:d[eoa]s? )?", "", RegexOptions.IgnoreCase); obj = Regex.Replace(obj, @"[,;.]?\s+(?:porque|pra|para|quando|desde|do que|mas|que nem|igual)\b.*$", "", RegexOptions.IgnoreCase);
            foreach (string p in Separa(obj))
            {
                string n = Regex.Replace(p, @"^\s*(?:(?:de |do |da |dos |das |o |a |os |as |um |uma |ouvir |escutar |assistir |ver |muito |músicas? |musicas? |vídeos? |videos? |banda |bandas |cantora? |dupla |estilo |canal |canais |artista |tipo |sobre |com |no youtube )+)(?=\S)", "", RegexOptions.IgnoreCase); n = Regex.Replace(n, @"\s+(?:no youtube|demais|também|tambem|mesmo|né|ne|bastante|muito)$", "", RegexOptions.IgnoreCase).Trim(' ', ',', '.', ';', '!');
                if (Regex.IsMatch(Cerebro.Limpa(n), "^(musicas?|videos?|youtube|clipes?|ouvir|assistir|nada|tudo|isso|muito|)$")) continue; r.Add(new Gosto { Area = AreaDe(trecho, n), Nome = n, Gosta = gosta });
            }
        }
        return r;
    }
    static string SemAcento(string s) { var sb = new StringBuilder(s.Length); foreach (char c in s) { string n = c.ToString().Normalize(NormalizationForm.FormD); sb.Append(char.ToLowerInvariant(n[0])); } return sb.ToString(); } // mesmo tamanho da frase: as posições valem nas duas
    static IEnumerable<string> Separa(string obj)
    {
        foreach (string p in Regex.Split(obj, @"\s*[,;]\s*(?:e\s+|ou\s+|nem\s+)?|\s+(?:nem|ou)\s+(?:de\s+)?", RegexOptions.IgnoreCase))
        {
            string l = Cerebro.Limpa(p); if (l == "") continue; if (Duplas.Contains(l) || !Regex.IsMatch(p, @"\se\s")) { yield return p; continue; }
            foreach (string q in Regex.Split(p, @"\s+e\s+(?:de\s+)?")) if (q.Trim() != "") yield return q;
        }
    }
    // Chamado sempre que algo entra na memória: se for um gosto, entra também aqui.
    public static List<Gosto> DoFato(string fato) { var l = LeFrase(fato); foreach (var g in l) { Memoria.TiraGosto(g.Nome, fato); Poe(g.Area, g.Nome, g.Gosta); } if (l.Any(x => x.Area == Geral)) Classifica(l.Where(x => x.Area == Geral).Select(x => x.Nome).ToList()); return l; }
    // Nome que ela não sabe de que assunto é ("Coldplay"): se a IA já estiver acordada, pergunta para ela, por trás.
    static void Classifica(List<string> nomes)
    {
        if (Teste || Environment.GetEnvironmentVariable("IRIS_SEM_IA") == "1") return;
        System.Threading.Tasks.Task.Run(() => { try { if (!Ia.Acordada) return; foreach (string n in nomes) { string a = AreaPelaIa(n); if (a != Geral) lock (trava) { var g = D.Gostos.LastOrDefault(x => x.Area == Geral && x.Nome == n || x.Area == Geral && Cerebro.Limpa(x.Nome) == Cerebro.Limpa(n)); if (g != null) { g.Area = a; Salva(); } } } } catch (Exception) { } });
    }
    public static string AreaPelaIa(string nome)
    {
        string r = Cerebro.Limpa(Ia.Texto("Classifique o que a pessoa disse de que gosta. Responda uma palavra só: musica (cantor, cantora, artista, banda, estilo musical, música), video (canal ou criador do YouTube) ou outro (comida, esporte, jogo, lugar, hábito, qualquer outra coisa). Exemplos: Anitta = musica; Beyoncé = musica; Felipe Neto = video; lasanha = outro; vôlei = outro.", nome, 6) ?? ""); return r.StartsWith("musica") ? Musica : r.StartsWith("video") ? Video : Geral;
    }

    // ---------- o que ela percebe sozinha: música ----------
    // Contou como ouvida se tocou 40 segundos ou metade; saiu antes de 25 segundos, foi pulada.
    public static void Tocou(string titulo, string artista, double segundos, double duracao)
    {
        if (!Aprendendo || string.IsNullOrWhiteSpace(artista) || Regex.IsMatch(Cerebro.Limpa(artista + " " + titulo), @"^spotify\b|\b(advertisement|anuncio|propaganda)\b")) return;
        bool ouviu = segundos >= 40 || duracao > 30 && segundos >= duracao / 2, pulou = !ouviu && segundos >= 2 && segundos < 25; if (!ouviu && !pulou) return;
        lock (trava)
        {
            string nome = artista.Split(new[] { ", ", ";" }, StringSplitOptions.None)[0].Trim(), k = Cerebro.Limpa(nome); if (k == "") return;
            var o = D.Artistas.FirstOrDefault(x => Cerebro.Limpa(x.Artista) == k); if (o == null) { o = new ArtistaOuvido { Artista = nome }; d.Artistas.Add(o); }
            o.Forca = (o.Ultima == null ? 0 : Peso(o)) + (ouviu ? 1 : -1.5); if (o.Forca == 0) o.Forca = .001; if (ouviu) o.Vezes++; else o.Puladas++; o.Ultima = Hoje.ToString("yyyy-MM-dd HH:mm");
            if (d.Artistas.Count > MaxArtistas) d.Artistas.Remove(d.Artistas.OrderBy(x => x.Vezes).ThenBy(x => x.Ultima).First()); Salva();
        }
    }
    // Pediu pelo nome e tocou: vale um pouco mais que ouvir por acaso. Se ele tinha dito que não gosta, o que ele disse continua valendo.
    public static void Pediu(string nome)
    {
        if (!Aprendendo || string.IsNullOrWhiteSpace(nome) || Evita(Musica, nome)) return; string k = Cerebro.Limpa(nome);
        lock (trava) { var o = D.Artistas.FirstOrDefault(x => Cerebro.Limpa(x.Artista) == k); if (o == null) { o = new ArtistaOuvido { Artista = nome }; d.Artistas.Add(o); } o.Forca = (o.Ultima == null ? 0 : Peso(o)) + 1.2; o.Vezes++; o.Ultima = Hoje.ToString("yyyy-MM-dd HH:mm"); Salva(); }
    }
    public static List<ArtistaOuvido> MaisOuvidos(int n) { lock (trava) return D.Artistas.Where(x => Peso(x) > .15 && De(Musica, x.Artista) >= 0).OrderByDescending(Peso).ThenByDescending(x => x.Ultima).Take(n).ToList(); }
    public static List<ArtistaOuvido> MaisPulados(int n) { lock (trava) return D.Artistas.Where(x => x.Puladas >= 3 && x.Puladas > x.Vezes * 2 && Dias(x.Ultima) < 90 && De(Musica, x.Artista) == 0).OrderByDescending(x => x.Puladas).Take(n).ToList(); }
    // O que tocar quando ele diz "toca algo que eu gosto": o que ele disse vale mais que o que ela percebeu; não repete a última escolha.
    static string ultimaMusica; static readonly List<string> tocadas = new List<string>();
    public static List<string> ParaOuvir(int n)
    {
        var l = Lista(Musica, true).Select(x => new { N = x.Nome, P = PesoDito(x) }).Concat(MaisOuvidos(12).Select(x => new { N = x.Artista, P = Math.Min(6.0, Peso(x)) })).GroupBy(x => Cerebro.Limpa(x.N)).Select(g => new { N = g.First().N, P = g.Sum(x => x.P) }).ToList(); var r = new List<string>();
        while (r.Count < n && l.Count > 0) { double s = l.Sum(x => x.P), q; lock (dado) q = dado.NextDouble() * s; int i = 0; while (i < l.Count - 1 && (q -= l[i].P) > 0) i++; if (l.Count > 1 && r.Count == 0 && l[i].N == ultimaMusica) i = (i + 1) % l.Count; r.Add(l[i].N); l.RemoveAt(i); }
        return r;
    }
    public static string EscolheMusica() { var l = ParaOuvir(9); if (l.Count == 0) return null; l = l.OrderBy(x => tocadas.IndexOf(x)).ToList(); int bom = l.FindIndex(Achados.Serve); if (bom > 0) { string b0 = l[bom]; l.RemoveAt(bom); l.Insert(0, b0); } if (!Achados.Serve(l[0])) return null; ultimaMusica = l[0]; Explica(l[0]); tocadas.Remove(l[0]); tocadas.Add(l[0]); if (tocadas.Count > 8) tocadas.RemoveAt(0); // o que tocou há pouco vai para o fim, e artista de estilo que ele recusou não entra
        return EhEstilo(l[0]) && !Regex.IsMatch(Cerebro.Limpa(l[0]), "lo.?fi|musica") ? "música " + l[0].ToLower() : l[0]; }

    // ---------- o que ela percebe sozinha: vídeos ----------
    public static void MarcaVideo(Video v, int nota) // 1 abriu, 2 gostou, -1 recusou
    {
        if (v == null || nota == 1 && !Aprendendo) return; lock (trava) { var x = Visto(v); if (nota != 1 || x.Nota == 0) x.Nota = nota; x.Quando = Agora(); Salva(); }
    }
    public static void Mostrei(IEnumerable<Video> l) { lock (trava) { foreach (var v in l) Visto(v).Mostrei++; Salva(); } }
    static VideoVisto Visto(Video v)
    {
        var x = D.Videos.FirstOrDefault(y => y.Id == v.Id); if (x == null) { x = new VideoVisto { Id = v.Id, Canal = v.Canal, Titulo = v.Titulo, Quando = Agora() }; d.Videos.Add(x); while (d.Videos.Count > MaxVideos) d.Videos.RemoveAt(0); }
        return x;
    }
    public static List<VideoVisto> Videos() { lock (trava) return D.Videos.Select(x => new VideoVisto { Id = x.Id, Canal = x.Canal, Titulo = x.Titulo, Nota = x.Nota, Mostrei = x.Mostrei, Quando = x.Quando }).ToList(); }

    // ---------- contar para ele e para a IA ----------
    static string Junta(IEnumerable<string> l, int max) { var t = l.Distinct().ToList(); if (t.Count > max) return string.Join(", ", t.Take(max)) + " e mais " + (t.Count - max); return t.Count <= 1 ? string.Join("", t) : string.Join(", ", t.Take(t.Count - 1)) + " e " + t.Last(); }
    static IEnumerable<string> N(string area, bool g) { return Lista(area, g).Select(x => x.Nome); }
    public static string Resumo()
    {
        var p = new List<string>(); var m = N(Musica, true).ToList(); var mn = N(Musica, false).ToList(); var o = MaisOuvidos(3).Select(x => x.Artista).ToList(); var v = N(Video, true).Concat(Youtube.Favoritos()).ToList(); var vn = N(Video, false).Concat(Youtube.Bloqueados()).ToList(); var g = N(Geral, true).ToList(); var gn = N(Geral, false).ToList();
        if (m.Count > 0) p.Add("de música, você gosta de " + Junta(m, 6)); if (mn.Count > 0) p.Add((m.Count > 0 ? "e não gosta de " : "de música, você não gosta de ") + Junta(mn, 6)); if (o.Count > 0) p.Add("percebi que você ouve bastante " + Junta(o, 3));
        if (v.Count > 0) p.Add("de vídeo, você gosta de " + Junta(v, 6)); if (vn.Count > 0) p.Add((v.Count > 0 ? "e não quer ver " : "de vídeo, você não quer ver ") + Junta(vn, 6)); if (g.Count > 0) p.Add("você gosta de " + Junta(g, 6)); if (gn.Count > 0) p.Add((g.Count > 0 ? "e não gosta de " : "você não gosta de ") + Junta(gn, 6));
        if (p.Count == 0) return "Ainda sei pouco dos seus gostos. Me diga, por exemplo, “eu gosto de rock” ou “não gosto de vídeos de terror”, que eu aprendo."; string s = string.Join("; ", p).Replace("; e ", " e "); return char.ToUpper(s[0]) + s.Substring(1) + ".";
    }
    public static string ParaIa()
    {
        if (Teste) return ""; bool nada; lock (trava) nada = D.Gostos.Count == 0 && D.Artistas.Count == 0; if (nada) return ""; var p = new List<string>(); var a = N(null, true).Take(20).ToList(); var b = N(null, false).Take(15).ToList(); var o = MaisOuvidos(5).Select(x => x.Artista).ToList();
        if (a.Count > 0) p.Add("gosta de " + string.Join(", ", a)); if (b.Count > 0) p.Add("NÃO gosta de " + string.Join(", ", b)); if (o.Count > 0) p.Add("ouve bastante " + string.Join(", ", o)); return p.Count == 0 ? "" : "Gostos da pessoa (leve em conta ao sugerir, tocar ou recomendar): " + string.Join("; ", p) + ". ";
    }

    // ---------- as frases ----------
    static Acao A(string tipo, string alvo = "", int num = 0) { return new Acao { Tipo = tipo, Alvo = alvo, Num = num }; }
    static readonly string[] Ordem = { "primeiro", "segundo", "terceiro", "quarto", "quinto", "sexto" };
    public static Acao Entende(string f, string frase) // f: já limpa, sem o nome dela
    {
        Match m; f = Regex.Replace(f, @"^(e |entao |olha |na verdade |sabe )+", "");
        // a música que está tocando
        if (Regex.IsMatch(f, @"^(eu )?(gostei|gosto|adorei|adoro|amei|amo|curti|curto)( muito| demais)? (dessa|essa|desta|esta|desse|esse) (musica|faixa|som|cantor|cantora|banda|artista)( ai| aqui| que (ta|esta) tocando)?$|^(essa|esta) musica e (muito )?(boa|top|otima|linda|massa|daora|incrivel|sensacional)( demais)?$")) return A("gosto-musica", "", 1);
        if (Regex.IsMatch(f, @"^(eu )?(nao gostei|nao gosto|nao curti|nao curto|odiei|odeio|detestei|detesto)( muito| nada)? (dessa|essa|desta|esta|desse|esse) (musica|faixa|som|cantor|cantora|banda|artista)( ai| aqui| que (ta|esta) tocando)?$|^(essa|esta) musica e (muito )?(ruim|chata|horrivel|pessima)( demais)?$|^(nao toca|nunca mais toca|para de tocar) (mais )?(essa|esse) (musica|cantor|cantora|banda|artista)( mais| de novo)?$")) return A("gosto-musica", "", -1);
        // os vídeos que ela recomendou
        if ((m = Regex.Match(f, @"^(eu )?(?<s>gostei|adorei|curti|nao gostei|nao curti|odiei|nao quero)( muito)?( d[eo]| esse)? ?(o )?(?<n>primeiro|segundo|terceiro|quarto|quinto|sexto) (video|que voce (mostrou|recomendou))$")).Success) return A("gosto-video", "", (Array.IndexOf(Ordem, m.Groups["n"].Value) + 1) * (m.Groups["s"].Value.StartsWith("n") || m.Groups["s"].Value == "odiei" ? -1 : 1));
        if (Regex.IsMatch(f, @"^((me )?(mostra|manda|recomenda|traz|quero|da) )?(outros|mais|novos) videos$|^(troca|atualiza|muda) (os |esses |as recomendacoes de )?videos( recomendados)?$|^(eu )?nao gostei (desses|dos) videos$|^(eu )?nao gostei de nenhum( video| desses videos)?$|^(tem )?outras (recomendacoes|sugestoes)( de video)?$")) return Videos("outros");
        // assuntos de vídeo
        if ((m = Regex.Match(f, @"^(eu )?(nao gosto|odeio|detesto|nao curto|nao suporto|nao quero( mais)?|para de (me )?(mostrar|recomendar)|nao (me )?(mostra|recomenda)( mais)?)( muito)?( de)?( ver| assistir)?( mais)?( os| esses)? videos? (de|sobre|com) (?!canal)(?<t>.+)$")).Success) return A("gosto-nao", Video + "|" + Cerebro.Original(frase, m.Groups["t"].Value));
        if ((m = Regex.Match(f, @"^(eu )?(gosto|adoro|amo|curto)( muito)?( de)?( ver| assistir)?( os)? videos? d[oe] canal( d[oae])? (?<t>.+)$")).Success) return A("canal-gosto", Cerebro.Original(frase, m.Groups["t"].Value));
        if ((m = Regex.Match(f, @"^(eu )?(gosto|adoro|amo|curto|gosto muito|quero( ver)? mais|(me )?(mostra|recomenda) mais)( muito)?( de)?( ver| assistir)?( os)? videos? (de|sobre|com|do|da) (?!canal)(?<t>.+)$")).Success) return A("gosto-sim", Video + "|" + Cerebro.Original(frase, m.Groups["t"].Value));
        if (!Regex.IsMatch(f, @"\b(canal|canais|novos?|legais|bons?|youtube)$") && (m = Regex.Match(f, @"^(voce )?(pode |consegue )?(me )?(recomenda|recomende|recomendar|indica|indique|indicar|sugere|sugira|sugerir|separa|separe) (pra eu ver )?(uns |alguns |um |\w+ )?videos? (de|sobre) (?<t>(?!hoje|agora|canal|musicas? que).+)$")).Success) { var pv = Videos(Cerebro.Original(frase, m.Groups["t"].Value)); pv.Num = Youtube.Quantos(f); return pv; }
        // tocar do gosto dele
        if (Regex.IsMatch(f, @"^(toca|toque|coloca|bota|poe|escolhe|recomenda|sugere|indica|quero ouvir)( ai)? (alguma coisa|algo|uma musica|umas musicas|musicas|musica|um som)( ai)? (que eu (gosto|goste|curto|curta|vou gostar|va gostar|gostaria)|do meu gosto|pro meu gosto|(que tenha |com )?(a )?minha cara|da minha cara)$|^(escolhe|recomenda|sugere|indica)( ai)? (uma musica|algo|alguma coisa|um som)( pra| para)?( eu| mim)?( ouvir| escutar)$|^(escolhe|recomenda|sugere|indica) uma musica( ai)?$|^(toca|coloca|bota)( ai)? (o )?que eu gosto$|^me surpreende( com uma musica)?$")) return A("gosto-toca");
        // ver, tirar, parar de aprender
        if (Regex.IsMatch(f, @"^((me )?(mostra|mostre|diz|fala|conta|lista|quais sao|quais) )?(os )?meus gostos( musicais| de musica| de video)?$|^(o que|do que|de que) (e que )?eu (nao )?(gosto|curto)$|^(o que|que) (e que )?voce (ja )?(sabe|aprendeu)( sobre| de| dos| do)?( os| o)? (meus gostos|meu gosto|mim|o que eu gosto|que eu gosto)$|^voce (sabe|conhece) (do que eu gosto|o que eu gosto|meus gostos|meu gosto)$") && !Regex.IsMatch(f, "voce sabe (de|sobre) mim$")) return A("gosto-lista");
        if ((m = Regex.Match(f, @"^(tira|remove|apaga|esquece) (?<t>.+) (dos|do) meus? gostos?$")).Success) return A("gosto-tira", Cerebro.Original(frase, m.Groups["t"].Value));
        if (Regex.IsMatch(f, @"^(para|pare|parar|nao precisa|nao quero que voce) (de )?(aprend\w+|observ\w+|guard\w+)( mais)?( os)? (meus gostos|meu gosto|o que eu (gosto|ouco|escuto|vejo|assisto)|sobre mim)$")) return A("gosto-off");
        if (Regex.IsMatch(f, @"^(pode |volta a |voltar a |pode voltar a )(aprend\w+)( os)? (meus gostos|meu gosto|o que eu (gosto|ouco|escuto|vejo|assisto)|sobre mim)( de novo)?$")) return A("gosto-on");
        return null;
    }
    static Acao Videos(string assunto) { return new Acao { Tipo = "videos", Alvo = assunto, Num = 6, Pergunta = Cerebro.Dados.PodeVerYoutube ? null : "Posso ver seu histórico do YouTube no Chrome?" }; }

    // Faz o que não precisa da tela. "atual" é a música que está tocando: "título|artista".
    public static string Faz(Acao a, string atual)
    {
        string[] p = a.Alvo.Split(new[] { '|' }, 2);
        switch (a.Tipo)
        {
            case "gosto-sim": Marca(p[0], p[1], true); return "Anotado: vou procurar mais vídeos de " + p[1] + ".";
            case "gosto-nao": Marca(p[0], p[1], false); return "Combinado, nada de vídeos de " + p[1] + ".";
            case "gosto-lista": return Resumo();
            case "gosto-tira": { string t = TiraDaFrase(a.Alvo); return t == null ? "Não achei “" + a.Alvo + "” nos seus gostos." : "Tirei " + t + " dos seus gostos."; }
            case "gosto-off": Cerebro.Dados.NaoAprender = true; Cerebro.Salva(); return "Combinado, não reparo mais no que você ouve e abre. Só guardo o que você me disser.";
            case "gosto-on": Cerebro.Dados.NaoAprender = false; Cerebro.Salva(); return "Combinado, volto a reparar no que você ouve e abre, só aqui no seu computador.";
            case "gosto-musica":
            {
                string[] q = (atual ?? "").Split('|'); if (q.Length < 2 || q[1].Trim() == "") return "Não tem nenhuma música tocando agora."; string art = q[1].Split(new[] { ", ", ";" }, StringSplitOptions.None)[0].Trim(); Marca(Musica, art, a.Num > 0); if (a.Num < 0 && p.Length > 1 && EhEstilo(p[1])) { Marca(Musica, p[1], false); return "Anotado: " + art + " e " + p[1].ToLower() + " não são com você."; } if (a.Num < 0 && p.Length > 1) return "Anotado, " + art + " não é com você.";
                return a.Num > 0 ? "Anotado, você gosta de " + art + "." : "Anotado, " + art + " não é com você. Passei para a próxima.";
            }
            case "gosto-video":
            {
                int i = Math.Abs(a.Num) - 1; var l = Youtube.Ultimos; if (i < 0 || i >= l.Count) return "Não achei esse vídeo na minha lista."; MarcaVideo(l[i], a.Num > 0 ? 2 : -1); return a.Num > 0 ? "Anotado, mais vídeos como “" + Curto(l[i].Titulo) + "”." : "Anotado, menos vídeos como “" + Curto(l[i].Titulo) + "”.";
            }
            case "gosto-toca": { string q = EscolheMusica(); if (q != null) return global::Musica.Toca(q); porque = "é a lista do que você mais tem repetido no Spotify"; porqueQuando = DateTime.Now; string rl = global::Musica.TocaMaisOuvidas(true); if (rl.StartsWith("Tocando")) return rl; porque = ""; return "Ainda não sei o que você gosta de ouvir hoje. Me diga um artista ou um estilo, por exemplo: “ultimamente eu tô ouvindo trap”."; }
            case "gosto-mudou": return Mudei(a.Alvo); case "gosto-porque": return PorQue(); case "gosto-zera": return Zera();
            default: return "";
        }
    }
    public static string Curto(string s) { s = Regex.Replace(Regex.Replace(s ?? "", @"[\p{Cs}\u2600-\u27BF\uFE0F\u200D]+|#\w+", " "), @"\s+", " ").Trim(); return s.Length > 46 ? s.Substring(0, 45).TrimEnd() + "…" : s; }
}
