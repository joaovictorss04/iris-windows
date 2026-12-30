// Achar ícones (22/12/2026). "Clica no microfone" falhava porque o botão se chama "Ditar", "Usar voz" ou "Mute", ou não tem nome nenhum.
// 1) pelo significado: cada desenho conhecido tem os nomes que os programas costumam dar a ele, em português e inglês;
// 2) pelos botões sem nome: a dica e o nome técnico deles (que antes eram jogados fora);
// 3) olhando: recorta os ícones da janela, numera e pergunta à visão da IA local qual é; depois confere de perto antes de clicar.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Linq;
using System.Text.RegularExpressions;

public static class Icones
{
    class Desenho1 { public string Nome, Ingles; public Regex Fala, Forte, Fraco; public bool Delicado; }
    static Desenho1 K(string nome, string ingles, string fala, string forte, string fraco = null, bool delicado = false) { return new Desenho1 { Nome = nome, Ingles = ingles, Fala = new Regex(@"^(?:" + fala + ")$"), Forte = new Regex(@"\b(?:" + forte + @")\b"), Fraco = fraco == null ? null : new Regex(@"\b(?:" + fraco + @")\b"), Delicado = delicado }; }
    static readonly Desenho1[] L =
    {
        K("microfone", "microphone", "microfone|mic|microfonezinho|falar|voz|ditar|ditado|gravar(?: audio| voz)?|audio", "microfone|microphone|mic|ditar|ditado|dictate|dictation|pesquis\\w+ por voz|voice search|search by voice|(?:usar|modo|modo de|entrada de|digitacao por|iniciar|ativar|conversa por|conversar por|falar por) voz|voice(?: mode| input| typing| chat)?|use voice|start voice|unmute|mute mic\\w*|gravar (?:audio|voz|mensagem de voz)|mensagem de voz|voice message|record(?: audio| voice)?|push to talk", "voz|falar|speak|talk"),
        K("lupa", "magnifying glass (search)", "lupa|lupinha|pesquisa|pesquisar|busca|buscar|procurar", "pesquisar|pesquisa|buscar|busca|procurar|search|find|lupa|localizar"),
        K("engrenagem", "gear (settings)", "engrenagem|engrenagenzinha|configuracao|configuracoes|ajustes|opcoes", "configuracoes|configuracao|configurar|definicoes|ajustes|preferencias|settings|preferences|options"),
        K("lixeira", "trash can", "lixeira|lixo|latinha(?: de lixo)?|cesto(?: de lixo)?", "excluir|apagar|lixeira|remover|delete|trash|remove|bin", null, true),
        K("coração", "heart", "coracao|coracaozinho|curtir|favoritar", "curtir|gostei|favorit\\w+|like|love|favorite|adicionar aos? (?:favoritos|musicas curtidas|biblioteca)|salvar na (?:sua )?biblioteca|coracao|heart"),
        K("joinha", "thumbs up", "joinha|positivo|polegar(?: para cima| pra cima)?|curtir|like|gostei", "gostei|curtir|like|boa resposta|good response|thumbs up"),
        K("joinha para baixo", "thumbs down", "(?:joinha|polegar) (?:para|pra) baixo|dislike|nao gostei|negativo", "nao gostei|dislike|resposta ruim|bad response|thumbs down"),
        K("sininho", "bell (notifications)", "sino|sininho|notificacao|notificacoes", "notificac\\w+|notifications?|alertas?|sino|bell"),
        K("câmera", "camera", "camera|camerazinha|filmadora|video", "camera|webcam|video|iniciar video|tirar foto|pesquis\\w+ por imagem|search by image|start video|stop video", null),
        K("casinha", "house (home)", "casa|casinha|inicio|home", "inicio|pagina inicial|home|tela inicial"),
        K("seta para voltar", "left arrow (back)", "seta (?:de |para |pra )?(?:voltar|tras|esquerda)|setinha (?:de |para |pra )?(?:voltar|tras|esquerda)|voltar", "voltar|anterior|back|previous|retornar"),
        K("seta para avançar", "right arrow (forward)", "seta (?:de |para |pra )?(?:avancar|frente|direita)|setinha (?:de |para |pra )?(?:avancar|frente|direita)|avancar|proximo", "avancar|proxim[oa]|seguinte|forward|next"),
        K("seta para cima", "up arrow", "set(?:a|inha) (?:para|pra) cima", "enviar|send|submit|para cima|subir|scroll up|up", null, true),
        K("seta para baixo", "down arrow", "set(?:a|inha) (?:para|pra) baixo", "para baixo|descer|rolar ate o fim|ir para o final|baixar|expandir|scroll to bottom|download|down|expand"),
        K("três pontinhos", "three dots (more options)", "(?:os )?(?:tres |3 )?(?:pontinhos|pontos)|mais opcoes|menu de opcoes|reticencias", "mais opcoes|mais acoes|mais|more|more options|more actions|menu de acoes|opcoes|options|menu"),
        K("menu de três risquinhos", "three horizontal lines (hamburger menu)", "(?:os |as )?(?:tres |3 )?(?:risquinhos|riscos|tracinhos|tracos|linhas|listras|barrinhas)|hamburguer|menu(?: hamburguer| lateral)?", "menu|guia|menu principal|barra lateral|sidebar|navegacao|navigation|hamburger|alternar barra lateral|main menu"),
        K("mais", "plus sign", "mais|sinal de mais|maisinho|cruzinha|adicionar|novo|nova", "adicionar|novo|nova|criar|mais|anexar|add|new|create|plus|nova guia|nova aba|new tab"),
        K("xis", "X (close)", "x|xis|xizinho|fechar", "fechar|close|dispensar|dismiss|cancelar|limpar|clear"),
        K("carrinho", "shopping cart", "carrinho(?: de compras)?|sacola|cesta", "carrinho|cart|sacola|bag|cesta|basket"),
        K("aviãozinho de enviar", "paper plane (send)", "aviao|aviaozinho|enviar|envio", "enviar|send|submit", null, true),
        K("clipe", "paperclip (attach)", "clipe|clips|clipes|anexo|anexar", "anexar|anexo\\w*|adicionar arquivos?|attach|attachment|add files?|upload"),
        K("olho", "eye", "olho|olhinho", "mostrar senha|exibir senha|ocultar senha|visualizar|mostrar|show password|show|hide|preview|view|visibilidade"),
        K("estrela", "star", "estrela|estrelinha|favorito", "favorit\\w+|estrela|star|marcar com estrela|adicionar aos favoritos|bookmark"),
        K("marcador", "bookmark ribbon", "marcador|fitinha|bandeirinha|salvar", "salvar|salvos|marcador|bookmark|save"),
        K("disquete", "floppy disk (save)", "disquete|salvar", "salvar|gravar|save"),
        K("impressora", "printer", "impressora|imprimir", "imprimir|impressora|print"),
        K("play", "play triangle", "play|triangulo(?: de play)?|reproduzir|tocar", "reproduzir|play|tocar|iniciar|retomar|resume|assistir"),
        K("pausa", "pause (two vertical bars)", "pausa|pause|pausar|dois risquinhos", "pausar|pausa|pause"),
        K("pular faixa", "skip next", "proxima (?:musica|faixa)|pular(?: musica| faixa)?", "proxima|avancar|next|skip"),
        K("aleatório", "shuffle (crossed arrows)", "aleatorio|setas cruzadas|embaralhar|shuffle", "aleatori\\w+|embaralhar|shuffle"),
        K("repetir", "repeat (loop arrows)", "repetir|repeticao|loop", "repetir|repeat|loop"),
        K("tela cheia", "fullscreen", "tela cheia|tela inteira|quadradinho de tela cheia|expandir|maximizar", "tela cheia|tela inteira|full ?screen|maximizar|expandir|maximize|expand"),
        K("alto-falante", "speaker (volume)", "alto.?falante|som|volume|caixinha de som|mudo", "volume|som|ativar som|desativar som|mudo|sem som|mute|unmute|speaker|audio|ler em voz alta|read aloud", null),
        K("legendas", "subtitles (CC)", "legenda|legendas|cc", "legendas?|captions?|subtitles?|cc"),
        K("bonequinho de perfil", "person (profile)", "perfil|bonequinho|avatar|minha foto|foto de perfil|minha conta|conta|pessoa(?:zinha)?", "perfil|conta|avatar|usuario|profile|account|user|minha conta|sua conta"),
        K("telefone", "phone (call)", "telefone|telefoninho|ligar|ligacao|chamada", "ligar|ligacao|chamada|chamada de voz|call|phone|telefone|voice call|iniciar chamada|encerrar chamada|end call|hang up", null, true),
        K("compartilhar", "share arrow", "compartilhar|compartilhamento|seta de compartilhar", "compartilhar|share|partilhar"),
        K("baixar", "download arrow", "baixar|download|seta de baixar", "baixar|download|transferir|fazer o? ?download|instalar"),
        K("lápis", "pencil (edit)", "lapis|lapizinho|editar|edicao|caneta", "editar|edit|escrever|compose|renomear|novo chat|nova conversa|pencil"),
        K("filtro", "funnel (filter)", "filtro|funil|filtrar", "filtr\\w+|filters?"),
        K("calendário", "calendar", "calendario|agenda", "calendario|agenda|calendar|data|date"),
        K("carinha", "smiley face (emoji)", "carinha|emoji|emojis|sorriso|rostinho", "emojis?|figurinhas?|stickers?|smiley|reagir|react"),
        K("corrente de link", "chain link", "link|corrente|correntinha", "link|copiar link|inserir link|copy link"),
        K("copiar", "two overlapping squares (copy)", "copiar|dois quadradinhos|folhinhas", "copiar|copy"),
        K("recarregar", "circular arrow (reload)", "recarregar|atualizar|seta redonda|setinha redonda|seta girando", "recarregar|atualizar|refresh|reload|tentar (?:de novo|novamente)|retry|regenerar"),
        K("cadeado", "padlock", "cadeado|cadeadinho", "cadeado|bloquear|desbloquear|lock|unlock|seguranca|informacoes do site|security|private"),
        K("globo", "globe (language)", "globo|globinho|idioma|mundo", "idioma|language|globo|traduzir|translate|web"),
        K("lua", "moon (dark mode)", "lua|luazinha|modo escuro|tema escuro", "modo escuro|tema|dark|theme|noturno"),
        K("grade de quadradinhos", "grid of dots (apps)", "nove (?:pontinhos|quadradinhos|bolinhas)|quadradinhos|grade|apps", "google apps|apps|aplicativos|grade|grid"),
    };
    static readonly Regex Enfeite = new Regex(@"^(?:(?:o|a|os|as|no|na|nos|nas|em|esse|essa|este|esta|nesse|nessa|aquele|aquela|naquele|naquela|um|uma|de|do|da|com|que tem|que parece|icone|iconezinho|simbolo|simbolozinho|desenho|desenhinho|botao|botaozinho|figura|imagem|logo) )+(?=\S)");
    static readonly Regex Motivo = new Regex(@"\s(?:(?:pra|para) (?:que )?(?:eu |mim |a gente |ele |ela |poder |conseguir )?(?=\w+(?:ar|er|ir|or)\b)|(?:pra|para) que |porque |pois |que eu quero |e (?:ai |depois )?(?:fala|escreve|digita|espera)\b).*$");
    // "no ícone do microfone pra eu falar com o Claude" → desenho "microfone"; o motivo fica à parte, porque pode dizer em que programa é.
    public static string Essencia(string alvo, out string motivo)
    {
        string f = " " + Cerebro.Limpa(alvo ?? "") + " "; var m = Motivo.Match(f); motivo = m.Success ? m.Value.Trim() : ""; if (m.Success) f = f.Substring(0, m.Index); f = f.Trim();
        var em = Regex.Match(f, @"^(?<x>.+?) (?:que (?:esta|ta|fica|tem) )?(?:ai |ali |la )?(?:n[oa]|d[oa]|em|dentro d[oa]) (?<p>tela|janela|pagina|canto(?: \w+)*|barra(?: \w+)*|lado(?: \w+)*|minha tela|claude|cloud|chat ?gpt|chatgpt|whatsapp|whats|zap|chrome|navegador|google|youtube|spotify|discord|figma|gmail|instagram|twitch|steam|telegram|netflix|teams|zoom|meet)$"); if (em.Success) { motivo = (motivo + " no " + em.Groups["p"].Value).Trim(); f = em.Groups["x"].Value; }
        f = Regex.Replace(f, @" (?:ai|ali|la|aqui|por favor|agora|de novo|pra mim|para mim)$", ""); string a; do { a = f; f = Enfeite.Replace(f, "").Trim(); } while (f != a); return f;
    }
    // O programa citado no motivo: "pra eu falar com o Claude", "no WhatsApp".
    public static string Programa(string motivo) { var m = Regex.Match(motivo, @"\b(claude|cloud|claudio|chat ?gpt|chatgpt|whatsapp|zap|whats|chrome|navegador|google|youtube|spotify|discord|figma|gmail|instagram|twitch|steam|telegram|netflix|teams|zoom|meet)\b"); return !m.Success ? "" : Regex.IsMatch(m.Value, "^(cloud|claudio)$") ? "claude" : m.Value == "zap" || m.Value == "whats" ? "whatsapp" : m.Value == "navegador" ? "chrome" : m.Value.Replace("chat gpt", "chatgpt"); }
    static Desenho1 Qual(string x) { return L.FirstOrDefault(d => d.Fala.IsMatch(x)); }
    public static bool Conhece(string x) { return Qual(x) != null; }
    public static bool Delicado(string x) { var d = Qual(x); return d != null && d.Delicado; }

    static bool Clicavel(Marca m) { return m.Ativo && m.Tipo != "texto" && m.Tipo != "documento" && m.Tipo != "campo de texto" && m.Tipo != "elemento" && m.Tipo != "barra de menu"; }
    // Um botão de ícone é pequeno e tem nome curto. "Mais opções para Íris: clicar, voz…" tem a palavra, mas não é o microfone.
    static double Nota(Desenho1 d, Marca m, string motivo)
    {
        if (!Clicavel(m)) return 0; string n = Cerebro.Limpa(m.Nome), t = Cerebro.Limpa(Regex.Replace(Regex.Replace(m.Dica ?? "", "([a-z])([A-Z])", "$1 $2"), @"[-_./:#]+", " ")); double s = 0; int p = n == "" ? 0 : n.Split(' ').Length;
        if (n != "") { var f = d.Forte.Match(n); if (f.Success) s = 60 + 40.0 * f.Length / n.Length; else if (d.Fraco != null && p <= 4 && d.Fraco.IsMatch(n)) s = 45; if (s > 0 && p > 6) s -= 25; if (s > 0 && p > 12) s = 0; }
        if (s == 0 && t != "" && t.Length < 160) { if (d.Forte.IsMatch(t)) s = n == "" ? 62 : 40; }
        if (s == 0) return 0; if (m.R.Width <= 72 && m.R.Height <= 72) s += 12; else if (m.R.Width > 320) s -= 20;
        if (d.Nome == "microfone" && Regex.IsMatch(motivo, @"\b(?:falar|conversar|falo)\b")) s += Regex.IsMatch(n, @"\b(?:modo|conversa|chat|mode|usar|use|start|iniciar) ") && Regex.IsMatch(n, "voz|voice") ? 10 : 0; return s;
    }
    // Pelo significado, sem IA. Devolve os melhores (mais de um se empatarem).
    public static List<Marca> PeloNome(Olhar o, string x, string motivo)
    {
        var d = Qual(x); if (d == null) return new List<Marca>(); var l = o.Marcas.Concat(o.Mudos).Select(m => new { m, n = Nota(d, m, motivo) }).Where(y => y.n >= 40).OrderByDescending(y => y.n).ToList(); if (l.Count == 0) return new List<Marca>();
        return l.Where(y => y.n >= l[0].n - 8).Select(y => y.m).GroupBy(m => m.R).Select(g => g.First()).OrderBy(m => m.Cy).ThenBy(m => m.Cx).Take(6).ToList();
    }

    // ---------- olhar ----------
    public static readonly List<string> Diario = new List<string>(); // só para as provas
    static string Pede(string img, string q, int max) { string r = Agente.OlhaImagem(img, q, max) ?? ""; Diario.Add(r.Replace("\n", " / ")); return r; }
    const int Colunas = 6, Casa = 150;
    static string Folha(List<Marca> l, Bitmap b, Rectangle j)
    {
        int lin = (l.Count + Colunas - 1) / Colunas; using (var q = new Bitmap(Colunas * Casa, lin * Casa, PixelFormat.Format24bppRgb))
        {
            using (var g = Graphics.FromImage(q)) using (var letra = new Font("Segoe UI", 15, FontStyle.Bold)) using (var risco = new Pen(Color.DimGray))
            {
                g.Clear(Color.Black); g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                for (int i = 0; i < l.Count; i++) { int x = i % Colunas * Casa, y = i / Colunas * Casa; var R = l[i].R; double z = Math.Min(5, Math.Min((Casa - 14.0) / R.Width, (Casa - 40.0) / R.Height)); int w = Math.Max(1, (int)(R.Width * z)), a = Math.Max(1, (int)(R.Height * z)); g.DrawRectangle(risco, x, y, Casa - 1, Casa - 1); g.DrawString((i + 1).ToString(), letra, Brushes.Yellow, x + 3, y + 1); g.DrawImage(b, new Rectangle(x + (Casa - w) / 2, y + 30 + (Casa - 36 - a) / 2, w, a), new Rectangle(R.X - j.X, R.Y - j.Y, R.Width, R.Height), GraphicsUnit.Pixel); }
            }
            double esc; return Visao.Jpeg(q, new Rectangle(0, 0, q.Width, q.Height), 1000, null, out esc, 88);
        }
    }
    static string Perto(Bitmap b, Rectangle j, Rectangle R)
    {
        int lado = Math.Max(48, Math.Max(R.Width, R.Height) + 14); var c = new Rectangle(R.X + R.Width / 2 - lado / 2 - j.X, R.Y + R.Height / 2 - lado / 2 - j.Y, lado, lado); using (var q = new Bitmap(320, 320, PixelFormat.Format24bppRgb)) { using (var g = Graphics.FromImage(q)) { g.InterpolationMode = InterpolationMode.HighQualityBicubic; g.DrawImage(b, new Rectangle(0, 0, 320, 320), c, GraphicsUnit.Pixel); } double esc; return Visao.Jpeg(q, new Rectangle(0, 0, 320, 320), 320, null, out esc, 90); }
    }
    static bool Lisa(Bitmap b, Rectangle j, Rectangle R) // nada desenhado ali
    {
        int min = 255, max = 0; for (int y = 1; y < 12; y++) for (int x = 1; x < 12; x++) { int px = R.X - j.X + R.Width * x / 12, py = R.Y - j.Y + R.Height * y / 12; if (px < 0 || py < 0 || px >= b.Width || py >= b.Height) continue; var c = b.GetPixel(px, py); int v = (c.R * 3 + c.G * 6 + c.B) / 10; min = Math.Min(min, v); max = Math.Max(max, v); } return max - min < 18;
    }
    // Pelos olhos da IA local. null = não achou com certeza. "parou" evita clicar atrasado se ele já pediu outra coisa.
    public static Marca PelaImagem(Olhar o, string x, Func<bool> parou)
    {
        var d = Qual(x); string ing = d == null ? "" : " (" + d.Ingles + ")", quer = d == null ? x : d.Nome; Rectangle j; using (var b = Leitor.Janela(o.Janela, out j))
        {
            var l = o.Mudos.Concat(o.Marcas.Where(m => Clicavel(m) || m.Tipo == "imagem")).Where(m => m.R.Width >= 10 && m.R.Height >= 10 && m.R.Width <= 130 && m.R.Height <= 110 && j.Contains(m.Cx, m.Cy)).OrderBy(m => m.R.Width * m.R.Height).ToList(); var fica = new List<Marca>();
            foreach (var m in l) if (!fica.Any(k => k.R.Contains(m.Cx, m.Cy) && m.R.Contains(k.Cx, k.Cy)) && !Lisa(b, j, m.R)) fica.Add(m); fica = fica.OrderBy(m => m.R.Y / 14).ThenBy(m => m.R.X).Take(72).ToList();
            for (int de = 0; de < fica.Count && !parou(); de += 24)
            {
                var p = fica.Skip(de).Take(24).ToList(); string r = Pede(Folha(p, b, j), "A imagem é uma folha com " + p.Count + " ícones de programa, cada um com seu número amarelo em cima. Qual número mostra o ícone de " + quer + ing + "? Responda só o número, ou 0 se nenhum for.", 6);
                var mm = Regex.Match(r, @"\d+"); int n = mm.Success ? int.Parse(mm.Value) : 0; if (n >= 1 && n <= p.Count && !parou() && Confere(b, j, p[n - 1].R, quer + ing)) return p[n - 1];
            }
            if (parou()) return null; // o programa não descreve os botões: pergunta onde está na janela inteira
            double esc; string t = Pede(Visao.Jpeg(b, j, 1280, null, out esc, 85), "Localize nesta tela o ícone de " + quer + ing + ". Responda só com JSON: {\"bbox_2d\": [x1, y1, x2, y2]}, em coordenadas de 0 a 1000. Se não existir, responda {}.", 50);
            var v = Regex.Match(t, @"\[\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*\]"); if (!v.Success || parou()) return null; Func<int, int, int> X = (i, tam) => (int)Math.Round(Math.Min(1000, int.Parse(v.Groups[i].Value)) / 1000.0 * tam); var R = Rectangle.FromLTRB(j.X + X(1, j.Width), j.Y + X(2, j.Height), j.X + X(3, j.Width), j.Y + X(4, j.Height)); if (R.Width < 6 || R.Height < 6 || R.Width > j.Width / 3 || R.Height > j.Height / 3) return null;
            return Confere(b, j, R, quer + ing) ? new Marca { Nome = quer, Tipo = "botão", R = R } : null;
        }
    }
    static bool Confere(Bitmap b, Rectangle j, Rectangle R, string quer) { return Regex.IsMatch(Cerebro.Limpa(Pede(Perto(b, j, R), "O desenho no centro desta imagem é um ícone de " + quer + "? Responda só sim ou não.", 4)), "^sim"); }
    // Como chamar cada opção quando há dúvida: "Ditar", "Modo de voz".
    public static string Opcoes(List<Marca> l) { var n = l.Select(m => m.Nome != "" ? m.Nome : m.Dica).Select(s => (s ?? "").Trim()).Select(s => s.Length > 32 ? s.Substring(0, 31).TrimEnd() + "…" : s).ToList(); return n.Any(s => s == "") || n.Distinct().Count() != n.Count || n.Count > 4 ? "" : ": “" + string.Join("”, “", n.Take(n.Count - 1)) + "” e “" + n.Last() + "”"; }
}
