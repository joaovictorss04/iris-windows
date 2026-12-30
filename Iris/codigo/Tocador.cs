// O tocador (22/12/2026): em que ponto a música ou o vídeo está, voltar, avançar, ir para um minuto, repetir, aleatório, e o som de cada programa.
// Usa o controle de mídia do próprio Windows, então vale para Spotify, navegador e o que mais avisar o que está tocando; não rouba a janela da frente.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Windows.Media.Control;

public static partial class Tocador
{
    static Acao A(string t, string alvo = "", int n = 0) { return new Acao { Tipo = t, Alvo = alvo, Num = n }; }
    // ---------- números e tempos ----------
    static readonly Dictionary<string, int> N = new Dictionary<string, int> { { "zero", 0 }, { "um", 1 }, { "uma", 1 }, { "dois", 2 }, { "duas", 2 }, { "tres", 3 }, { "três", 3 }, { "quatro", 4 }, { "cinco", 5 }, { "seis", 6 }, { "sete", 7 }, { "oito", 8 }, { "nove", 9 }, { "dez", 10 }, { "onze", 11 }, { "doze", 12 }, { "treze", 13 }, { "quatorze", 14 }, { "catorze", 14 }, { "quinze", 15 }, { "dezesseis", 16 }, { "dezessete", 17 }, { "dezoito", 18 }, { "dezenove", 19 }, { "vinte", 20 }, { "trinta", 30 }, { "quarenta", 40 }, { "cinquenta", 50 }, { "sessenta", 60 }, { "setenta", 70 }, { "oitenta", 80 }, { "noventa", 90 }, { "cem", 100 } };
    static readonly string Un = "um|uma|dois|duas|tr[eê]s|quatro|cinco|seis|sete|oito|nove", Dz = "vinte|trinta|quarenta|cinquenta|sessenta|setenta|oitenta|noventa", Ou = "dez|onze|doze|treze|quatorze|catorze|quinze|dezesseis|dezessete|dezoito|dezenove|cem|zero";
    // Números por extenso viram algarismos; "um/uma" sozinho só antes de minuto, segundo ou hora. "1:20" vira "1 minuto e 20 segundos".
    public static string Numeros(string s)
    {
        s = Regex.Replace(s ?? "", @"\b(\d{1,2}):([0-5]\d)(?::([0-5]\d))?\b", m => m.Groups[3].Success ? m.Groups[1].Value + " hora e " + m.Groups[2].Value + " minutos e " + m.Groups[3].Value + " segundos" : m.Groups[1].Value + " minuto e " + m.Groups[2].Value + " segundos"); s = Regex.Replace(s, @"(\d)\s*%", "$1 por cento");
        s = Regex.Replace(s, @"\b(" + Dz + @")\s+e\s+(" + Un + @")\b", m => (N[m.Groups[1].Value.ToLower()] + N[m.Groups[2].Value.ToLower()]).ToString(), RegexOptions.IgnoreCase); s = Regex.Replace(s, @"\b(" + Dz + "|" + Ou + @"|dois|duas|tr[eê]s|quatro|cinco|seis|sete|oito|nove)\b", m => N[m.Value.ToLower()].ToString(), RegexOptions.IgnoreCase);
        return Regex.Replace(s, @"\b(?:um|uma)(?=\s+(?:minut|segund|hora))", "1", RegexOptions.IgnoreCase);
    }
    const string Tp = @"(?:(?:\d{1,2} horas?(?: e )?)?(?:\d{1,3} minutos?(?: e (?:meio|\d{1,2}(?: segundos?)?))?|\d{1,4} segundos?)|\d{1,2} horas?|meio minuto|minuto \d{1,3}(?: e \d{1,2}(?: segundos?)?)?)";
    public static bool Segundos(string f, out int s)
    {
        s = 0; f = Regex.Replace(f.Trim(), @"^(?:uns |umas |mais |cerca de )+", ""); if (!Regex.IsMatch(f, "^" + Tp + "$")) return false; if (f == "meio minuto") { s = 30; return true; }
        var h = Regex.Match(f, @"(\d+) hora"); if (h.Success) s += int.Parse(h.Groups[1].Value) * 3600; var m = Regex.Match(f, @"(\d+) minuto|minuto (\d+)"); if (m.Success) s += int.Parse(m.Groups[1].Success ? m.Groups[1].Value : m.Groups[2].Value) * 60;
        if (Regex.IsMatch(f, " e meio$")) s += 30; else { var g = Regex.Match(f, @"(\d+) segundo|(?:minutos?|minuto \d+) e (\d+)$"); if (g.Success) s += int.Parse(g.Groups[1].Success ? g.Groups[1].Value : g.Groups[2].Value); } return true;
    }

    // ---------- entender ----------
    const string Mus = @"(?:(?:a|o|essa|esta|esse|na|da|dessa|nessa|do|no|minha) )?(?:musica|musiquinha|faixa|cancao|som|spotify|podcast)", Vid = @"(?:(?:a|o|essa|esta|esse|este|na|da|dessa|nessa|do|no|desse|nesse) )?(?:video|videozinho|aula|filme|youtube|episodio|serie|live)", Ob = "(?:" + Mus + "|" + Vid + "|ela|ele|isso|essa|esse|tudo|a mesma)", Vb = @"(?:coloca|coloque|colocar|poe|bota|bote|botar|volta|volte|voltar|vai|va|toca|toque|tocar|deixa|deixe|passa|pula|pule|retorna|manda|joga|leva|recomeca|recomece|comeca|comece|comecar|reinicia|reinicie|inicia|inicie|avanca|avance|adianta|quero|quero ouvir|escutar|ouvir|quero escutar|puxa)";
    static readonly Regex Outra = new Regex(@"\b(?:pagina|site|tela|volume|brilho|velocidade|lista|conversa|texto|documento|arquivo|lembrete|alarme|foco|timer|temporizador|som em|reuniao)\b");
    public static Acao Entende(string frase)
    {
        string f = Cerebro.Limpa(Numeros(frase)), a; bool denovo = Regex.IsMatch(f, @"\b(?:de novo|outra vez|novamente|mais uma vez)\b"); do { a = f; f = Regex.Replace(f, @"^(?:iris|oi|ei|ok|olha|entao|por favor|pode|voce pode|voce consegue|consegue|da pra|tem como|agora|ai|e|so) (?=\S)", ""); f = Regex.Replace(f, @" (?:iris|por favor|ai|agora|pra mim|para mim|de novo|outra vez|novamente|mais uma vez|rapidinho)$", ""); } while (a != f);
        if (f.Split(' ').Length > 14) return null; var som = Som(f); if (som != null) return som; if (Outra.IsMatch(f)) return null; Match m; int s; string dica = Regex.IsMatch(f, @"\b(?:musica|musiquinha|faixa|cancao|som|spotify|podcast)\b") ? "musica" : Regex.IsMatch(f, @"\b(?:video|videozinho|aula|filme|youtube|episodio|serie|live)\b") ? "video" : ""; Func<string, int, Acao> P = (op, n) => A("musica-pos", op + "|" + dica, n);
        var tr = Trecho(f, denovo, dica); if (tr != null) return tr;
        // do começo
        if (Regex.IsMatch(f, "^(?:" + Vb + " )?(?:" + Ob + @" )?(?:tocar |a tocar )?(?:pro|para o|ao|no|do|desde o|la no|la do|la pro|pelo) (?:comeco|comecinho|inicio|zero)(?: (?:d[aeo]|dessa|desse|n[ao]) .{2,20})?$") && (Regex.IsMatch(f, "^" + Vb) || dica != "") && !Regex.IsMatch(f, @"(?:comeco|inicio) d[aeo] (?!" + "(?:musica|musiquinha|faixa|som|video|aula|filme|episodio|podcast|spotify|youtube|serie|live)" + ")") || Regex.IsMatch(f, "^(?:recomeca|recomece|reinicia|reinicie|comeca|comece)(?: " + Ob + ")?$") && (denovo || f.StartsWith("re") && dica != "" || f == "recomeca")
            || denovo && Regex.IsMatch(f, @"^(?:toca|toque|repete|repita|coloca|poe|bota|escuta) (?:" + Mus + "|ela|essa|a mesma|esse video|o video)$")) return dica == "video" ? A("video", "comeco") : P("comeco", 0);
        // repetir e aleatório (antes de “repete essa música” virar outra coisa)
        if (Regex.IsMatch(f, @"^(?:deixa|coloca|poe|bota)(?: " + Ob + @")? (?:repetindo|(?:no|em|pra|para) (?:repeat|loop|replay|repetir|repeticao))(?: sempre| sem parar)?$|^(?:repete|repita) (?:" + Mus + @"|ela|essa) (?:sempre|sem parar|em loop)$|^(?:liga|ativa) (?:a repeticao|o repeat|o loop)$|^fica repetindo(?: " + Ob + ")?$")) return P("repete", 0);
        if (Regex.IsMatch(f, @"^(?:para|pare) de repetir(?: " + Ob + @")?$|^(?:desliga|desativa|tira) (?:a repeticao|o repeat|o loop|do repeat|do loop)$")) return P("repete-nao", 0);
        if (Regex.IsMatch(f, @"^(?:liga|ativa|coloca|poe|bota|deixa|toca)(?: " + Ob + @")?(?: o| no| em)?(?: modo)? (?:aleatorio|shuffle|embaralhado)$|^(?:embaralha|mistura)(?: (?:as musicas|a playlist|tudo|a lista))?$|^toca (?:tudo )?(?:em ordem aleatoria|fora de ordem)$")) return P("aleatorio", 0);
        if (Regex.IsMatch(f, @"^(?:desliga|desativa|tira|para)(?: o| do| no)?(?: modo)? (?:aleatorio|shuffle)$|^toca (?:em|na) ordem(?: normal)?$")) return P("aleatorio-nao", 0);
        // perguntas
        if (Regex.IsMatch(f, @"^(?:quanto|quantos minutos|quanto tempo) (?:tempo )?(?:falta|faltam)(?: (?:pra|para))? (?:acabar|terminar)(?: " + Ob + ")?$|^(?:em|a) (?:que|qual) (?:minuto|parte|ponto) (?:que )?(?:esta|ta)(?: " + Ob + ")?$|^(?:quanto tempo|quantos minutos) (?:tem|dura) " + Ob + "$")) return P("quanto", 0);
        // marcar um pedaço
        if ((m = Regex.Match(f, @"^(?:marca|marque|guarda|salva|grava) (?:esse|este|essa|esta|o|a|aqui) ?(?:ponto|pedaco|parte|momento|trecho|minuto)?(?: d[ao] (?:musica|video))?(?: (?:como|que e|e)(?: o| a)? (?<n>.{2,24}))?$")).Success && (Regex.IsMatch(f, @"\b(?:ponto|pedaco|parte|trecho|momento)\b") && (dica != "" || !m.Groups["n"].Success || Regex.IsMatch(f, "refrao|solo|parte boa")))) return A("musica-pos", "marca|" + dica + "|" + (m.Groups["n"].Success ? m.Groups["n"].Value : "ponto"));
        if ((m = Regex.Match(f, "^" + Vb + "(?: " + Ob + @")? (?:pro|para o|no|na|pra|para a|direto pro|ate o|naquele|naquela|aquele|aquela|pelo) (?<n>refrao|solo|parte boa|parte|pedaco|trecho|ponto|drop|batida)(?: (?:que )?(?:eu )?(?:marquei|guardei|salvei|marcado|marcada|boa|preferida))?(?: d[ao] (?:musica|video))?$")).Success) { string q = m.Groups["n"].Value; return A("musica-pos", "marcado|" + dica + "|" + (Regex.IsMatch(q, "^(?:parte|pedaco|trecho|ponto)$") ? "ponto" : q)); }
        // ir para um minuto
        if ((m = Regex.Match(f, "^" + Vb + "(?: " + Ob + @")? (?<p>pro|pros|para o|para os|no|nos|em|aos|pra|para|a partir d[eo]|a partir dos|desde o|ate o|de|do|dos|la pro|la no) (?<t>" + Tp + ")(?: (?:d[ao]|n[ao]|dessa|desse) .{3,12})?$")).Success && Segundos(m.Groups["t"].Value, out s))
        { if (m.Groups["p"].Value == "em" && Regex.IsMatch(f, "^(?:volta|volte|avanca|avance|adianta|pula)") && !m.Groups["t"].Value.StartsWith("minuto")) return P(f.StartsWith("volt") ? "volta" : "avanca", s); return P("em", s); }
        if (dica != "" && Regex.IsMatch(f, "^" + Vb + "(?: " + Ob + @")? (?:pra|na|para a|pela|ate a) metade\b")) return P("metade", 0); if (dica != "" && Regex.IsMatch(f, "^" + Vb + "(?: " + Ob + @")? (?:pro|no|para o|ate o) (?:final|fim|finalzinho)\b")) return P("fim", 0);
        // voltar e avançar dizendo "música" ("volta 10 segundos da música", "adianta a música 20 segundos", "volta um pouco a música")
        if (dica == "musica" && (m = Regex.Match(f, @"^(?<v>volta|volte|retrocede|avanca|avance|adianta|pula|passa)(?: " + Mus + @")?(?: (?:em|uns|umas|so|mais))*(?: (?<t>" + Tp + @"|um pouco|um pouquinho|um pedaco|um pedacinho))(?: " + Mus + ")?$")).Success) { if (!Segundos(m.Groups["t"].Value, out s)) s = 10; return P(m.Groups["v"].Value[0] == 'v' || m.Groups["v"].Value.StartsWith("ret") ? "volta" : "avanca", s); }
        if ((m = Regex.Match(f, @"^(?<v>volta|volte|retrocede|avanca|avance|adianta)(?: (?:em|uns|so|mais))* (?<t>" + Tp + ")$")).Success && Segundos(m.Groups["t"].Value, out s) && !m.Groups["t"].Value.StartsWith("minuto")) return A("video", m.Groups["v"].Value[0] == 'v' || m.Groups["v"].Value.StartsWith("ret") ? "volta" : "avanca", s);
        if ((m = Regex.Match(f, @"^(?<v>volta|volte|avanca|adianta)(?: so| mais)*(?: (?:um pedaco|um pedacinho|mais um pouco|mais um pouquinho))$")).Success) return A("video", m.Groups["v"].Value[0] == 'v' ? "volta" : "avanca", 10);
        return null;
    }
    // "o som do Spotify em 10%", "abaixa o volume do YouTube", "aumenta o Spotify um pouco", "muta o Discord"
    const string Apps = @"spotify|spot|youtube|chrome|navegador|google|discord|steam|whatsapp|zap|telegram|edge|firefox|opera|brave|vlc|teams|zoom|twitch|netflix|claude|obs|jogo";
    static Acao Som(string f)
    {
        var m = Regex.Match(f, @"\b(?:som|volume|audio) (?:do|da|no|de) (?<a>" + Apps + @")\b"); bool forte = m.Success; if (!m.Success) m = Regex.Match(f, @"^(?:abaixa|abaixe|baixa|diminui|diminua|aumenta|aumente|sobe|muta|desmuta|silencia)(?: um pouco| um pouquinho| mais)? (?:o |a )?(?<a>spotify|spot|youtube|discord|twitch)\b"); if (!m.Success || Regex.IsMatch(f, @"^(?:abre|abra|toca|toque|pesquisa|procura|configura|fecha)\b|\be (?:abre|toca|pausa|fecha)\b")) return null;
        string app = m.Groups["a"].Value; app = app == "spot" ? "spotify" : app == "zap" ? "whatsapp" : Regex.IsMatch(app, "^(?:youtube|google|navegador|twitch|netflix)$") ? "chrome" : app; string r = f.Remove(m.Groups["a"].Index, m.Groups["a"].Length);
        if (Regex.IsMatch(r, @"\b(?:muta|mudo|desmuta|silencia|tira|corta)\b")) return A("mudo", app); var n = Regex.Match(r, @"\b(\d{1,3})\b"); bool sobe = Regex.IsMatch(r, @"\b(?:aumenta|aumente|aumentar|sobe|suba|mais alto)\b"), desce = Regex.IsMatch(r, @"\b(?:abaixa|abaixe|abaixar|baixa|baixe|diminui|diminua|desce|mais baixo|menos)\b");
        if (n.Success && !((sobe || desce) && Regex.IsMatch(r, @"\bem \d"))) return A("volume", app, Math.Min(100, int.Parse(n.Value))); if (Regex.IsMatch(r, @"\bmetade\b")) return A("volume", app, 50); if (Regex.IsMatch(r, @"\b(?:maximo|talo)\b")) return A("volume", app, 100); if (Regex.IsMatch(r, @"\bminimo\b")) return A("volume", app, 5);
        if (sobe || desce) return A("volume-passo", app, (sobe ? 1 : -1) * (n.Success ? int.Parse(n.Value) : Regex.IsMatch(r, @"\b(?:bem|muito|bastante)\b") ? 25 : 10)); if (Regex.IsMatch(r, @"\b(?:muito )?alto\b")) return A("volume-passo", app, -10); if (Regex.IsMatch(r, @"\b(?:muito )?baixo\b")) return A("volume-passo", app, 10); return null;
    }

    // ---------- som de um programa só ----------
    [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class Enumerador { }
    [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IEnum { int f0(); [PreserveSig] int Padrao(int fluxo, int papel, out IAparelho a); }
    [Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IAparelho { [PreserveSig] int Ativa(ref Guid id, int ctx, IntPtr p, [MarshalAs(UnmanagedType.IUnknown)] out object o); }
    [Guid("77AA99A0-1BD6-484F-8BC7-2C654C9A9B6F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IGerente { int f0(); int f1(); [PreserveSig] int Lista(out ILista l); }
    [Guid("E2F5BB11-0570-40CA-ACDD-3AA01277DEE8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface ILista { [PreserveSig] int Quantas(out int n); [PreserveSig] int Pega(int i, out ISessao s); }
    [Guid("bfb7ff88-7239-4fc9-8fa2-07c950be9c6d"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface ISessao { int f0(); int f1(); int f2(); int f3(); int f4(); int f5(); int f6(); int f7(); int f8(); int f9(); int f10(); [PreserveSig] int Pid(out uint p); }
    [Guid("87CE5498-68D6-44E5-9215-6DA47EF883D8"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IVol { [PreserveSig] int Poe(float v, ref Guid g); [PreserveSig] int Le(out float v); [PreserveSig] int PoeMudo([MarshalAs(UnmanagedType.Bool)] bool m, ref Guid g); [PreserveSig] int LeMudo([MarshalAs(UnmanagedType.Bool)] out bool m); }
    static List<IVol> Sessoes(string app)
    {
        var r = new List<IVol>(); IAparelho ap; if (((IEnum)new Enumerador()).Padrao(0, 1, out ap) != 0) return r; Guid id = typeof(IGerente).GUID; object o; if (ap.Ativa(ref id, 23, IntPtr.Zero, out o) != 0) return r; ILista l; int n; if (((IGerente)o).Lista(out l) != 0 || l.Quantas(out n) != 0) return r;
        for (int i = 0; i < n; i++) try { ISessao s; uint p; if (l.Pega(i, out s) != 0) continue; s.Pid(out p); if (p == 0) continue; string nome; using (var q = Process.GetProcessById((int)p)) nome = Cerebro.Limpa(q.ProcessName).Replace(" ", ""); if (nome.Contains(app) || app == "edge" && nome.Contains("msedge")) r.Add((IVol)s); } catch (Exception) { } return r;
    }
    static string Bonito(string app) { return app == "chrome" ? "navegador" : app == "whatsapp" ? "WhatsApp" : char.ToUpper(app[0]) + app.Substring(1); }
    // Muda só o programa. passo: soma; senão, põe em n.
    public static string Volume(string app, int n, bool passo)
    {
        string pedido = app; var l = Sessoes(app == "musica" ? "spotify" : app); if (app == "musica") { app = "spotify"; if (l.Count == 0 || Process.GetProcessesByName("Spotify").Length == 0) { l = Sessoes("chrome"); app = "chrome"; } } if (l.Count == 0) return "Não achei som do " + Bonito(app) + " agora. Ele está tocando?"; float v; l[0].Le(out v); int de = (int)Math.Round(v * 100), para = Math.Max(0, Math.Min(100, passo ? de + Passo(de, n) : n)); Guid g = Guid.Empty; foreach (var s in l) { s.Poe(para / 100f, ref g); if (para > 0 && n != 0) s.PoeMudo(false, ref g); }
        l[0].Le(out v); int ficou = (int)Math.Round(v * 100); Assunto.Mudou("som:" + pedido, de, para); return Math.Abs(ficou - para) > 2 ? "Não consegui: o " + Bonito(app) + " ficou em " + ficou + "." : "Som do " + Bonito(app) + " em " + para + ".";
    }
    public static string Mudo(string app) { var l = Sessoes(app); if (l.Count == 0) return "Não achei som do " + Bonito(app) + " agora. Ele está tocando?"; bool m; l[0].LeMudo(out m); Guid g = Guid.Empty; foreach (var s in l) s.PoeMudo(!m, ref g); return "Som do " + Bonito(app) + (m ? " ligado." : " desligado."); }
    public static int Passo(int de, int n) { return n < 0 && n >= -10 && de <= 20 ? Math.Min(-3, n / 2) : n; } // perto do zero, desce mais devagar

    // ---------- ponto da música ou do vídeo ----------
    static string Hora(TimeSpan t) { return t.TotalHours >= 1 ? (int)t.TotalHours + ":" + t.Minutes.ToString("00") + ":" + t.Seconds.ToString("00") : (int)t.TotalMinutes + ":" + t.Seconds.ToString("00"); }
    static TimeSpan Agora(GlobalSystemMediaTransportControlsSession s, out TimeSpan fim)
    {
        var tl = s.GetTimelineProperties(); fim = tl.EndTime - tl.StartTime; var p = tl.Position; if (Toca(s) && tl.LastUpdatedTime.Year > 2000) { double r = 1; try { r = s.GetPlaybackInfo().PlaybackRate ?? 1; } catch (Exception) { } var d = DateTimeOffset.Now - tl.LastUpdatedTime; if (d.TotalSeconds > 0 && d.TotalHours < 12) p += TimeSpan.FromSeconds(d.TotalSeconds * r); } if (fim > TimeSpan.Zero && p > fim) p = fim; return p;
    }
    static bool Toca(GlobalSystemMediaTransportControlsSession s) { try { return s.GetPlaybackInfo().PlaybackStatus == GlobalSystemMediaTransportControlsSessionPlaybackStatus.Playing; } catch (Exception) { return false; } }
    static bool Spotify(GlobalSystemMediaTransportControlsSession s) { return (s.SourceAppUserModelId ?? "").IndexOf("spotify", StringComparison.OrdinalIgnoreCase) >= 0; }
    static bool Navegador(GlobalSystemMediaTransportControlsSession s) { return Regex.IsMatch(s.SourceAppUserModelId ?? "", "chrome|edge|firefox|opera|brave|vivaldi|308046B0AF4A39CB", RegexOptions.IgnoreCase); }
    // De qual ele está falando: o que ele citou; senão o do assunto; senão o que está tocando.
    public static GlobalSystemMediaTransportControlsSession Escolhe(GlobalSystemMediaTransportControlsSessionManager midia, string dica, string assunto)
    {
        if (midia == null) return null; var l = midia.GetSessions().ToList(); if (l.Count == 0) return null; if (dica == "") dica = assunto; var toca = l.Where(Toca).ToList(); GlobalSystemMediaTransportControlsSession r = null;
        if (dica == "musica") r = l.FirstOrDefault(s => Spotify(s) && Toca(s)) ?? toca.FirstOrDefault() ?? l.FirstOrDefault(Spotify); else if (dica == "video") r = toca.FirstOrDefault(Navegador) ?? l.FirstOrDefault(Navegador) ?? toca.FirstOrDefault(s => !Spotify(s)); return r ?? (toca.Count == 1 ? toca[0] : null) ?? midia.GetCurrentSession() ?? l[0];
    }
    // Prova: só mexe na mídia de prova, achada pelo título; das outras, conta só o que elas deixam fazer.
    public static async Task<string> Prova(string titulo, string ops)
    {
        var midia = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync(); var sb = new System.Text.StringBuilder(); GlobalSystemMediaTransportControlsSession minha = null;
        foreach (var s in midia.GetSessions()) { var c = s.GetPlaybackInfo().Controls; string t = ""; try { t = (await s.TryGetMediaPropertiesAsync()).Title; } catch (Exception) { } if (t == titulo) minha = s; sb.AppendLine((t == titulo ? "MINHA " : "") + s.SourceAppUserModelId.Split('!')[0] + ": toca " + Toca(s) + ", ponto " + c.IsPlaybackPositionEnabled + ", repetir " + c.IsRepeatEnabled + ", aleatório " + c.IsShuffleEnabled + ", anterior " + c.IsPreviousEnabled); }
        if (minha == null) return sb + "não achei a mídia de prova"; foreach (string o in ops.Split(',')) { var p = o.Split('#'); if (p[0] == "espera") { await Task.Delay(int.Parse(p[1]) * 1000); TimeSpan fx; sb.AppendLine("depois de " + p[1] + " s: " + Hora(Agora(minha, out fx)) + (Toca(minha) ? " tocando" : " pausado")); continue; } if (p[0] == "play") { await minha.TryPlayAsync(); await Task.Delay(500); continue; } sb.AppendLine(o + " → " + (await Faz(minha, p[0], p.Length > 1 ? int.Parse(p[1]) : 0, p.Length > 2 ? p[2] : "ponto") ?? "(jeito antigo)")); await Task.Delay(300); } return sb.ToString();
    }
    // null = este caminho não serve (quem chamou tenta o jeito antigo, pelas teclas do YouTube).
    public static async Task<string> Faz(GlobalSystemMediaTransportControlsSession s, string op, int n, string nome)
    {
        if (s == null) return null; if (Regex.IsMatch(op, "^(?:parte|intro|laco|vezes|faltam|parar|parar-nao|album|curtir|artista|parecida)$")) return await NoTrecho(s, op, n, nome); bool repetia = repetindo; if (op != "quanto" && op != "marca") { laco++; repetindo = false; } TimeSpan fim, p = Agora(s, out fim); bool toca = Toca(s); var info = s.GetPlaybackInfo(); string q = Spotify(s) ? "o Spotify" : "o programa";
        if (op == "quanto") return fim <= TimeSpan.Zero ? "O programa não me diz o tempo." : "Está em " + Hora(p) + " de " + Hora(fim) + ". Faltam " + Hora(fim - p) + ".";
        if (op == "repete-nao" && repetia) return "Parei de repetir."; if (op == "repete" || op == "repete-nao") { var quer = op == "repete" ? Windows.Media.MediaPlaybackAutoRepeatMode.Track : Windows.Media.MediaPlaybackAutoRepeatMode.None; bool ok = await s.TryChangeAutoRepeatModeAsync(quer); for (int i = 0; ok && i < 12; i++) { if (s.GetPlaybackInfo().AutoRepeatMode == quer) return op == "repete" ? "Vai ficar repetindo essa." : "Parei de repetir."; await Task.Delay(100); } return "Não consegui: " + q + " não deixou mudar a repetição."; }
        if (op.StartsWith("aleatorio")) { bool quer = op == "aleatorio", ok = await s.TryChangeShuffleActiveAsync(quer); for (int i = 0; ok && i < 12; i++) { if (s.GetPlaybackInfo().IsShuffleActive == quer) return quer ? "Ordem aleatória ligada." : "Ordem normal."; await Task.Delay(100); } return "Não consegui: " + q + " não deixou mudar a ordem."; }
        string faixa = "", dito = nome == "refrao" ? "refrão" : nome; if (op == "marca" || op == "marcado") try { var mp = await s.TryGetMediaPropertiesAsync(); faixa = mp.Title + "|" + mp.Artist; } catch (Exception) { }
        if (op == "marca") { var M = Cerebro.Dados.Marcas ?? (Cerebro.Dados.Marcas = new Dictionary<string, int>()); if (faixa == "") return "Não consegui ver o que está tocando."; if (M.Count > 300) M.Remove(M.Keys.First()); M[faixa + "|" + nome] = (int)p.TotalSeconds; Cerebro.Salva(); return "Marquei " + (nome == "ponto" ? "esse ponto" : "“" + dito + "”") + ": " + Hora(p) + "."; }
        if (op == "marcado") { int onde; if (Cerebro.Dados.Marcas == null || !Cerebro.Dados.Marcas.TryGetValue(faixa + "|" + nome, out onde) || n > 0) { if (nome == "refrao" || nome == "solo") return await NoTrecho(s, op, n, nome); return nome == "ponto" ? "Você ainda não marcou um ponto nessa. Diga “marca esse ponto”, ou o minuto." : "Não sei em que minuto fica o " + dito + " dessa. Diga o minuto ou, quando chegar nele, “marca essa parte como " + dito + "”."; } op = "em"; n = onde; }
        TimeSpan para = op == "comeco" ? TimeSpan.Zero : op == "em" ? TimeSpan.FromSeconds(n) : op == "metade" ? TimeSpan.FromSeconds(fim.TotalSeconds / 2) : op == "fim" ? fim - TimeSpan.FromSeconds(20) : p + TimeSpan.FromSeconds(op == "volta" ? -n : n); if (para < TimeSpan.Zero) para = TimeSpan.Zero;
        if (fim > TimeSpan.Zero && op == "em" && para >= fim) return "Essa só tem " + Hora(fim) + "."; if (fim > TimeSpan.Zero && para > fim) para = fim - TimeSpan.FromSeconds(1); if ((op == "metade" || op == "fim") && fim <= TimeSpan.Zero) return "O programa não me diz o tamanho dela.";
        bool foi = false; if (info.Controls.IsPlaybackPositionEnabled) try { if (await s.TryChangePlaybackPositionAsync(para.Ticks)) for (int i = 0; i < 20 && !foi; i++) { await Task.Delay(100); TimeSpan f2; foi = Math.Abs((Agora(s, out f2) - para).TotalSeconds) < 3.5; } } catch (Exception) { }
        if (!foi && op == "comeco" && Spotify(s)) { if (p.TotalSeconds > 4) await s.TrySkipPreviousAsync(); for (int i = 0; i < 20 && !foi; i++) { await Task.Delay(100); TimeSpan f2; foi = Agora(s, out f2).TotalSeconds < 4; } } // no Spotify, “anterior” no meio da música volta ao começo dela
        if (!foi) return Navegador(s) ? null : "Não consegui: " + q + " não deixou mudar o ponto da música."; if (!toca && op == "comeco") await s.TryPlayAsync();
        return op == "comeco" ? "Do começo." : op == "volta" ? para == TimeSpan.Zero ? "Voltei para o começo." : "Voltei " + n + " segundos, para " + Hora(para) + "." : op == "avanca" ? "Avancei " + n + " segundos, para " + Hora(para) + "." : "Fui para " + Hora(para) + ".";
    }
}
