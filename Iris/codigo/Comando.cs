// Comandos para QUALQUER programa (21/12/2026): controlar a janela ("abre o Claude em tela cheia", "joga o Chrome pra direita", "minimiza o Spotify"),
// apertar teclas ("salva isso", "aperta control s") e fazer vários pedidos numa frase só ("fecha o Spotify e abre o Claude").
// Aqui só entende; quem faz é Janelas.cs, e quem confere se aconteceu também.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public class Varios : Acao { public List<Acao> Lista = new List<Acao>(); public List<string> Textos = new List<string>(); public bool Juntos; } // Juntos: pedidos demorados, todos ao mesmo tempo (Equipe.cs)

public static class Comando
{
    const RegexOptions I = RegexOptions.IgnoreCase;
    static Acao A(string tipo, string alvo = "", int num = 0) { return new Acao { Tipo = tipo, Alvo = alvo, Num = num }; }

    // ---------- jeitos indiretos de pedir: "eu queria que você abrisse o Spotify", "tem como fechar o Chrome?", "dá pra você minimizar…" ----------
    // Só mexe quando a palavra seguinte é um verbo de comando conhecido; o resto da frase fica igual.
    static readonly Dictionary<string, string> Verbos = MontaVerbos();
    static Dictionary<string, string> MontaVerbos()
    {
        var d = new Dictionary<string, string>();
        foreach (string l in new[] { "abre=abrir abrisse abra abrir abri abriria", "fecha=fechar fechasse feche", "coloca=colocar colocasse coloque", "bota=botar botasse bote", "põe=por pusesse ponha", "toca=tocar tocasse toque ouvir escutar", "pausa=pausar pausasse pause",
            "para=parar parasse pare", "aumenta=aumentar aumentasse aumente", "abaixa=abaixar abaixasse abaixe baixar", "diminui=diminuir diminuisse diminua", "minimiza=minimizar minimizasse minimize", "maximiza=maximizar maximizasse maximize",
            "mostra=mostrar mostrasse mostre", "pesquisa=pesquisar pesquisasse pesquise", "procura=procurar procurasse procure", "liga=ligar ligasse ligue", "desliga=desligar desligasse desligue", "tira=tirar tirasse tire", "clica=clicar clicasse clique",
            "escreve=escrever escrevesse escreva", "digita=digitar digitasse digite", "pula=pular pulasse pule", "volta=voltar voltasse volte", "traz=trazer trouxesse traga", "joga=jogar jogasse jogue", "passa=passar passasse passe", "aperta=apertar apertasse aperte",
            "salva=salvar salvasse salve", "divide=dividir dividisse divida", "deixa=deixar deixasse deixe", "muda=mudar mudasse mude", "restaura=restaurar restaurasse restaure" })
        { var p = l.Split('='); foreach (string v in p[1].Split(' ')) d[v] = p[0]; d[Cerebro.Limpa(p[0])] = p[0]; }
        return d;
    }
    static readonly Regex Rodeio = new Regex(@"^\s*(?:(?:será|sera) que\s+)?(?:(?:eu\s+)?(?:quero|queria|gostaria|preciso|precisava|adoraria)(?:\s+de)?\s+que\s+(?:você|voce|vc|tu)|(?:você |voce |vc )?(?:pode|podia|poderia|consegue|conseguiria|sabe)(?:\s+(?:você|voce|vc))?|(?:tem|teria|tinha) (?:como|jeito de)(?:\s+(?:você|voce|vc))?|(?:dá|da|daria|dava) (?:pra|para)(?:\s+(?:você|voce|vc|tu))?|(?:eu\s+)?(?:quero|queria|preciso)|vamos|bora)\s+(?:me\s+)?(?<v>[\p{L}]+)(?=\b)", I);
    public static string Direto(string s)
    {
        // hesitações no meio: "abre o Claude, é, em tela cheia", "abre o, o Claude", "abre o... Spotify"
        s = Regex.Replace(s, @"[,.…]+\s*(?:é+|eh+|hum+|hm+|ahn*|hã|né|tipo|assim|como é que é|como é o nome)\s*[,.…]+\s*", " ", I);
        s = Regex.Replace(s, @"\b(o|a|os|as|no|na|do|da|em|pra|para|pro)\b(?:[\s,.…]+\1\b)+", "$1", I);
        s = Regex.Replace(s, @"\b(o|a|os|as|no|na|do|da|em|pra|pro|para)\s*(?:…|\.{2,}|,)\s+(?=\p{L})", "$1 ", I);
        s = Regex.Replace(s, @"\b(?:chat|xat|xate|chati)\s+(?:de|g|gê|ge|j|jota)\s*(?:p\s*t|pt|pê\s*tê|pe\s*te)\b", "ChatGPT", I); // "chat de pt"
        s = Regex.Replace(s, @"^\s*(?:hum+|hm+|ahn*|eh|é|tá|então|aí|e aí|agora|primeiro)[\s,.…]+(?=(?:abr|fech|coloc|bot|põe|toc|paus|minimiz|maximiz|aument|abaix|diminu|mostr|pesquis|clic|escrev|volt|traz|jog)\p{L}*\b)", "", I);
        var m = Rodeio.Match(s); string v;
        if (m.Success && Verbos.TryGetValue(Cerebro.Limpa(m.Groups["v"].Value), out v)) s = v + s.Substring(m.Index + m.Length).TrimEnd('?', ' ');
        else if ((m = Regex.Match(s, @"^\s*(?<v>abrisse|fechasse|colocasse|minimizasse|maximizasse|abri|abrindo)\b", I)).Success && Verbos.TryGetValue(Cerebro.Limpa(m.Groups["v"].Value), out v)) s = v + s.Substring(m.Index + m.Length);
        return s;
    }

    // ---------- a janela de um programa ----------
    const string V = @"(?:abre|abra|abrir|abri|abriu|inicia|inicie|coloca|coloque|colocar|bota|bote|poe|ponha|deixa|deixe|joga|jogue|manda|mande|move|mova|passa|passe|leva|leve|arrasta|arraste|muda|mude|traz|traga|puxa|puxe|mostra|mostre|entra|expande|expanda|estica|estique|quero|roda|troca)";
    const string Pre = @"(?:(?:o|a|os|as|meu|minha|esse|essa|programa|aplicativo|app|janela|tela|la|ai|no|na|do|da|de) )*";
    const string Cheia = @"(?:(?:em|na|no|de|pra|para|com|modo|a|e) )*(?:tela cheia|tela inteira|tela toda|full ?screen|telona|tela grande)";
    const string Frente = @"(?:(?:pra|para|na|a|la) )+(?:minha )?frente(?: de tudo| da tela)?|em (?:primeiro plano|destaque)|por cima(?: de tudo)?";
    const string Lado = @"(?:(?:pra|para|pro|na|no|a|do|de|o) )*(?:(?:lado|canto|metade|parte) )?(?:(?:da|de|do|a) )?(?<l>esquerd[oa]|direit[oa])(?: da tela| do monitor)?";
    const string Monitor = @"(?:(?:pra|para|pro|no|na|o|a) )+(?:outr[oa]|segund[oa]) (?:tela|monitor)";
    static readonly Regex Fim = new Regex("^(?:" + V + " )?" + Pre + "(?<x>.+?) (?:(?<cheia>" + Cheia + @")|(?<max>(?:em |na )?maximizad[oa])|(?<min>minimizad[oa])|(?<frente>" + Frente + ")|(?<mon>" + Monitor + ")|(?<lado>" + Lado + "))$");
    static readonly Regex Meio = new Regex("^" + V + " (?:(?<cheia>" + Cheia + @")|(?<max>(?:em |na )?maximizad[oa])|(?<frente>" + Frente + ")|(?<mon>" + Monitor + ")|(?<lado>" + Lado + ")) " + Pre + "(?<x>.+)$");
    static readonly Regex Verbal = new Regex(@"^(?:(?<max>maximiza|maximize|maximizar|amplia|expande)|(?<min>minimiza|minimize|minimizar|esconde|esconda)|(?<nor>restaura|restaure|restaurar|desmaximiza)) " + Pre + "(?<x>.+)$");
    static readonly Regex Some = new Regex(@"^(?:some|suma|sumir) com " + Pre + @"(?<x>.+?)(?: (?:da|na) (?:minha )?(?:frente|tela|vista))?$|^(?:tira|tire|tirar|arranca) " + Pre + @"(?<x>.+?) da (?:minha )?(?:frente|vista)(?: (?:mas|sem|e) .*)?$");
    // Pedido que continua DENTRO de um programa ou site ("abre o Paint e desenha um quadrado"): quem faz é o agente, que olha a tela, clica e digita.
    static readonly Regex Dentro = new Regex(@"^(?:abre|abra|entra|entre|vai|va|acessa|no|na|nas|nos)\b.{2,60}? (?:e |para |pra )?(?:depois |la |me )?(?:desenha|desenhe|cria|crie|configura|configure|preenche|preencha|deixa|deixe|muda|mude|troca|ativa|ative|desativa|desative|liga|desliga|adiciona|adicione|insere|seleciona|marca|desmarca|escolhe|baixa|baixe|exporta|se inscreve|faz|faca|monta|organiza|ve se|veja se|confere se|olha se|procura se)\b");
    public static Acao NoPrograma(string frase) { return frase.Length <= 300 && Dentro.IsMatch(Cerebro.Limpa(frase)) ? A("agente", frase.Trim()) : null; }
    static readonly Regex SaiCheia = new Regex(@"^(?:tira|tire|tirar|sai|saia|sair|volta) " + Pre + "(?<x>.+?) (?:da|de|do) (?:tela cheia|tela inteira|full ?screen|maximizado)$|^(?:sai|saia|sair|tira|tire) d[ae] (?:tela cheia|tela inteira) (?:d[oa]|n[oa]) (?<x>.+)$");
    static readonly Regex Vai = new Regex(@"^(?:volta|volte|voltar|vai|va|ir|muda|mude|troca|troque|pula|alterna|foca|foque|traz de volta) (?:pro|pra|para o|para a|para|no|na|ao|a|o) (?:meu |minha |janela d[oa] |tela d[oa] )?(?<x>.+)$");
    static readonly Regex Vago = new Regex(@"^(?:ele|ela|isso|isto|esse|essa|este|esta|aqui|tudo|todas?|todos|janela|tela|programa|aplicativo|janelas|telas|esquerda|direita|lado|som|volume|brilho|video|musica|aba|guia|pagina|barra|barrinha|doca|painel|mouse|cursor|a gente|voce|iris|foto|proxima|anterior|comeco|topo|fim|inicio|final|cima|baixo)\b");

    public static Acao Janela(string f)
    {
        if (Regex.IsMatch(f, @"\blado a lado\b|\bdividid|^divid|^(?:pesquisa|procura|busca|escreve|digita|anota|me lembra|lembra|toca|como|o que|qual|quando|porque|por que|nao|eu|quem)\b")) return null;
        f = Regex.Replace(f, @"^(?:(?:por favor|pode|ai|agora|entao|e|me) )+", ""); f = Regex.Replace(f, @"^(\S+) (?:(?:ai|pra mim|para mim|por favor|agora|rapidinho|logo) )+", "$1 "); f = Regex.Replace(f, @"(?: (?:ai|pra mim|para mim|por favor|agora|entao|rapidinho|valeu|obrigad[oa]|mim))+$", "");
        Match m; string acao; bool forte = false;
        if ((m = SaiCheia.Match(f)).Success) { acao = "normal"; forte = true; }
        else if ((m = Some.Match(f)).Success) { acao = "minimizar"; }
        else if ((m = Verbal.Match(f)).Success) { acao = m.Groups["max"].Success ? "maximizar" : m.Groups["min"].Success ? "minimizar" : "normal"; forte = !Regex.IsMatch(f, "^(escond|expand|amplia)"); }
        else if ((m = Fim.Match(f)).Success || (m = Meio.Match(f)).Success)
            acao = m.Groups["cheia"].Success ? "cheia" : m.Groups["max"].Success ? "maximizar" : m.Groups["min"].Success ? "minimizar" : m.Groups["frente"].Success ? "frente" : m.Groups["mon"].Success ? "monitor" : m.Groups["l"].Value.StartsWith("esq") ? "esquerda" : "direita";
        else if ((m = Vai.Match(f)).Success) acao = "frente"; else return null;
        string x = Regex.Replace(m.Groups["x"].Value, @"^(?:(?:o|a|os|as|meu|minha|janela|tela|programa|aplicativo) (?:(?:do|da|de) )?)+", ""); x = Regex.Replace(x, @"( (?:ai|la|aqui|e|que esta aberto|aberto))+$", "").Trim();
        if (x == "" || Vago.IsMatch(x) || x.Split(' ').Length > 5) return null;
        bool certo; Acao alvo = Nomes.Abre(x, out certo);
        if (alvo != null && alvo.Tipo == "site" && Vai.IsMatch(f) && acao == "frente" && !Regex.IsMatch(f, "^(volta|troca|muda|alterna|foca)")) return null; // "vai pro YouTube" já abre o site
        if (alvo != null) { Acao r = A("janela-app", Nomes.Bonito(alvo, x) + "|" + acao); if (!certo) r.Pergunta = "Você quis dizer " + Nomes.Bonito(alvo, x) + "?"; return r; }
        // nome que não está na lista, mas é o de uma janela aberta agora ("minimiza o relatório")
        List<Aberta> l = Telas.Acha(Telas.Lista(), Telas.Essencia(x)); if (l.Count > 0) return A("janela-app", x + "|" + acao);
        return forte ? A("janela-app", x + "|" + acao) : null;
    }
    public static Acao JanelaDaIa(string nome, string acao)
    {
        string a = Cerebro.Limpa(acao).Replace(' ', '-'); if (a == "tela-cheia") a = "cheia"; if (a == "restaurar" || a == "sair-tela-cheia" || a == "sai-tela-cheia") a = "normal"; if (a == "outro-monitor") a = "monitor"; if (a == "trazer-para-frente") a = "frente";
        if (!new[] { "cheia", "maximizar", "minimizar", "frente", "esquerda", "direita", "monitor", "normal", "fechar" }.Contains(a)) return null; bool certo; string n = (nome ?? "").Replace("|", " ").Trim();
        if (n == "" || Regex.IsMatch(Cerebro.Limpa(n), "^(ativa|atual|da frente|frente|esta|essa|janela)( janela| da frente| atual| ativa)?$")) return a == "fechar" ? A("fechar-atual") : A("janela-app", "ativa|" + a);
        Acao alvo = Nomes.Abre(n, out certo); if (alvo != null && certo) n = Nomes.Bonito(alvo, n); if (a == "fechar") return A("fechar", Cerebro.Limpa(n));
        string l = Cerebro.Limpa(n); if (l == "youtube" || l == "spotify") { if (a == "cheia") return A("tela-midia", l, 2); if (a == "normal") return A("tela-midia", l, -1); }
        return A("janela-app", n + "|" + a);
    }

    // ---------- teclas ----------
    static readonly Dictionary<string, string> Tecla = new Dictionary<string, string> { { "control", "ctrl" }, { "controle", "ctrl" }, { "ctrl", "ctrl" }, { "contro", "ctrl" }, { "shift", "shift" }, { "chifti", "shift" }, { "xift", "shift" }, { "alt", "alt" }, { "auti", "alt" }, { "win", "win" }, { "windows", "win" }, { "tab", "tab" }, { "tabi", "tab" }, { "tebi", "tab" },
        { "enter", "enter" }, { "entra", "enter" }, { "enter do teclado", "enter" }, { "esc", "esc" }, { "esqui", "esc" }, { "escape", "esc" }, { "espaco", "espaco" }, { "barra de espaco", "espaco" }, { "backspace", "backspace" }, { "delete", "delete" }, { "deletar", "delete" }, { "home", "home" }, { "end", "end" }, { "page up", "pageup" }, { "page down", "pagedown" },
        { "seta para cima", "cima" }, { "seta pra cima", "cima" }, { "seta para baixo", "baixo" }, { "seta pra baixo", "baixo" }, { "seta para a esquerda", "esquerda" }, { "seta pra esquerda", "esquerda" }, { "seta para a direita", "direita" }, { "seta pra direita", "direita" }, { "print screen", "printscreen" }, { "mais", "+" }, { "menos", "-" },
        { "ce", "c" }, { "ve", "v" }, { "ze", "z" }, { "esse", "s" }, { "te", "t" }, { "pe", "p" }, { "efe", "f" }, { "be", "b" }, { "xis", "x" }, { "a", "a" }, { "dabliu", "w" }, { "ene", "n" } };
    static string Combo(string t)
    {
        t = Regex.Replace(" " + t.Replace("+", " ").Replace("-", " ") + " ", @" (?:e|mais|junto com|com|a tecla|as teclas|tecla|o|botao)(?= )", " ").Trim(); t = Regex.Replace(t, @"\s+", " "); if (t == "") return null;
        var r = new List<string>(); var p = t.Split(' ').ToList();
        while (p.Count > 0)
        {
            bool achou = false;
            for (int n = Math.Min(4, p.Count); n > 0 && !achou; n--) { string k = string.Join(" ", p.Take(n)), v; if (Tecla.TryGetValue(k, out v)) { if (v.Length == 1 && r.Count == 0) return null; r.Add(v); p.RemoveRange(0, n); achou = true; } }
            if (achou) continue;
            var ef = Regex.Match(string.Join(" ", p.Take(2)), @"^f ?(1[0-2]|[1-9])\b"); if (ef.Success) { r.Add("f" + ef.Groups[1].Value); p.RemoveRange(0, p[0].Length > 1 ? 1 : 2); continue; }
            if (p[0].Length == 1 && char.IsLetterOrDigit(p[0][0]) && r.Count > 0) { r.Add(p[0]); p.RemoveAt(0); continue; }
            return null;
        }
        return r.Count == 0 || r.Count > 4 ? null : string.Join("+", r);
    }
    // "cria uma pasta chamada Projetos (na área de trabalho | em documentos)"
    public static Acao PastaNova(string frase, string f)
    {
        if (!Regex.IsMatch(f, @"^(?:cria|crie|criar|faz|faca|nova|adiciona)\b.{0,12}\bpasta\b")) return null;
        const string Onde = @"\b(?:na|nas|no|nos|em|dentro d[aeo]s?|la n[ao]s?)\s+(?:minhas?\s+|meus?\s+)?(?:pasta\s+(?:de\s+)?)?(área de trabalho|area de trabalho|desktop|downloads?|documentos|imagens|fotos|vídeos|videos|músicas|musicas)\b";
        var o = Regex.Match(frase, Onde, I); string s = o.Success ? frase.Remove(o.Index, o.Length) : frase;
        var m = Regex.Match(s, @"\bpasta\b(?:\s+nova)?\s*(?:(?:que se chama|chamada|com o nome(?:\s+de)?|de nome|com nome(?:\s+de)?|do|da|de|para|pra|:)\s+)?(?:o |a )?(.*)$", I); string nome = m.Success ? Regex.Replace(Regex.Replace(m.Groups[1].Value, @"[\\/:*?""<>|]", " "), @"\s+", " ").Trim(' ', '.', ',', '!', '?') : "";
        string l = o.Success ? Cerebro.Limpa(o.Groups[1].Value) : "area de trabalho"; return A("pasta-nova", (nome == "" ? "Nova pasta" : char.ToUpper(nome[0]) + nome.Substring(1)) + "|" + l);
    }
    public static string FazPasta(string alvo)
    {
        var p = alvo.Split('|'); string l = p.Length > 1 ? Cerebro.Limpa(p[1]) : ""; string casa = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile); string nome = Regex.Replace(p[0], @"[\\/:*?""<>|]", " ").Trim(' ', '.'); if (nome == "" || nome.Length > 100) return "Não consegui criar: qual é o nome da pasta?";
        string onde = l.StartsWith("download") ? System.IO.Path.Combine(casa, "Downloads") : l.StartsWith("documento") ? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) : l.StartsWith("imag") || l.StartsWith("foto") ? Environment.GetFolderPath(Environment.SpecialFolder.MyPictures) : l.StartsWith("video") ? Environment.GetFolderPath(Environment.SpecialFolder.MyVideos) : l.StartsWith("music") ? Environment.GetFolderPath(Environment.SpecialFolder.MyMusic) : Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
        string d = System.IO.Path.Combine(onde, nome), lugar = d.StartsWith(Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory)) ? "na área de trabalho" : "em " + System.IO.Path.GetFileName(onde); if (System.IO.Directory.Exists(d)) return "Já existe uma pasta “" + nome + "” " + lugar + ".";
        System.IO.Directory.CreateDirectory(d); return System.IO.Directory.Exists(d) ? "Criei a pasta “" + nome + "” " + lugar + "." : "Não consegui criar a pasta.";
    }
    public static Acao Teclas(string f)
    {
        if (Regex.IsMatch(f, @"^(?:maximiza|maximizar|minimiza|minimizar)(?: (?:ai|aqui|isso|agora))*$")) return A(f.StartsWith("max") ? "maximizar" : "minimizar");
        if (Regex.IsMatch(f, @"^(?:salva|salve|salvar)(?: isso| isto| tudo)?(?: (?:o |esse |este )?(?:arquivo|documento|projeto|trabalho|codigo))?(?: ai)?$")) return A("teclas", "ctrl+s");
        if (Regex.IsMatch(f, @"^(?:copia|copie|copiar)(?: (?:isso|isto|o texto|o que (?:ta|esta) selecionado|a selecao))?(?: ai)?$")) return A("teclas", "ctrl+c");
        if (Regex.IsMatch(f, @"^(?:cola|cole|colar)(?: (?:isso|isto|o texto|aqui|ai|o que eu copiei))*$")) return A("teclas", "ctrl+v");
        if (Regex.IsMatch(f, @"^(?:recorta|recorte|recortar)(?: (?:isso|isto|o texto))?$")) return A("teclas", "ctrl+x");
        if (Regex.IsMatch(f, @"^(?:seleciona|selecione|selecionar|marca) (?:tudo|todo o texto|o texto todo)$")) return A("teclas", "ctrl+a");
        if (Regex.IsMatch(f, @"^(?:desfaz|desfaca|desfazer)(?: (?:isso|isto|o que eu fiz|(?:a|o|essa|esse|esta|este|minha|meu)? ?(?:ultim[ao] )?(?:acao|besteira|erro|mudanca|alteracao|coisa|cagada)(?: que eu (?:fiz|acabei de fazer))?))?$")) return A("teclas", "ctrl+z");
        if (Regex.IsMatch(f, @"^(?:refaz|refaca|refazer)(?: (?:isso|isto))?$")) return A("teclas", "ctrl+y");
        if (Regex.IsMatch(f, @"^(?:troca|muda|alterna|vai)(?: (?:de|pra|para a|a))? (?:outra |ultima )?janela(?: anterior)?$")) return A("teclas", "alt+tab");
        var m = Regex.Match(f, @"^(?:aperta|aperte|apertar|pressiona|pressione|tecla|da um|da|bate|manda um|digita) (?:o |a |um |no |na )?(?:tecla |teclas |botao )?(?<t>.+?)(?: no teclado| do teclado)?$");
        if (m.Success) { string c = Combo(m.Groups["t"].Value); if (c != null) return A("teclas", c); }
        else if (Regex.IsMatch(f, @"^(?:control|controle|ctrl|alt|shift|enter|esc|f\d{1,2})\b")) { string c = Combo(f); if (c != null) return A("teclas", c); }
        // "aperta salvar", "aperta no botão enviar": não é tecla, é um botão da tela
        if ((m = Regex.Match(f, @"^(?:aperta|aperte|apertar|pressiona|pressione) (?:em |no |na |o |a )?(?:botao |opcao |link )?(?:de |do |da )?(?<x>.+)$")).Success && m.Groups["x"].Value.Split(' ').Length <= 5 && !Regex.IsMatch(m.Groups["x"].Value, @"\b(play|pause|pular|primeir|segund|terceir)"))
            return A("tela-clicar", m.Groups["x"].Value, 1);
        return null;
    }
    static readonly Regex Combinacao = new Regex(@"^(?:(?:ctrl|alt|shift|win)\+)*(?:[a-z0-9+\-,.]|f1[0-2]|f[1-9]|enter|esc|escape|tab|espaco|space|backspace|delete|del|home|end|pageup|pagedown|cima|baixo|esquerda|direita|up|down|left|right|printscreen)$");
    public static Acao TeclasDaIa(string c) { c = Cerebro.Limpa((c ?? "").Replace("espaço", "espaco").Replace("control", "ctrl")).Replace(" ", ""); return Combinacao.IsMatch(c) ? A("teclas", c) : null; }
    // Antes destas, ela pergunta: podem apagar, fechar ou enviar.
    public static bool Delicada(string c, string janela)
    {
        return Regex.IsMatch(c, @"(^|\+)(delete|del)$|^alt\+f4$|^win\+l$") || Regex.IsMatch(c, @"(^|\+)enter$") && Regex.IsMatch(janela ?? "", @"whatsapp|telegram|discord|slack|teams|outlook|gmail|e-?mail|messenger|instagram|signal|mensagens", I);
    }

    // ---------- vários pedidos numa frase ----------
    const string Imp = @"(?:abre|abra|fecha|feche|inicia|entra n[oa]|vai pr[oa]|coloca|coloque|bota|poe|põe|deixa|toca|toque|pausa|pause|para a|para o|para de|continua|pula|passa|volta|aumenta|aumente|abaixa|abaixe|diminui|diminua|minimiza|minimize|maximiza|maximize|restaura|mostra|mostre|me mostra|pesquisa|pesquise|procura|procure|busca|busque|liga|ligue|desliga|desligue|tira|tire|clica|clique|escreve|escreva|digita|digite|aperta|aperte|salva|salve|copia|cola|seleciona|traz|traga|joga|jogue|divide|me lembra|me avisa|anota|anote|me diz|me fala|le|lê|resume|começa|comeca|recarrega|atualiza|desce|sobe|manda|avança|avanca|bloqueia|esvazia|limpa|organiza|calcula|cria|faz)";
    static readonly Regex Corte = new Regex(@"\s*(?:[,;.]\s*)?(?:(?:(?<=[,;.]\s*)|\be\s+)(?:aí|daí|ai)\b[\s,]*|\b(?:e\s+)?(?:depois(?:\s+disso)?|em seguida|logo depois|então|por fim|também|tambem)\b[\s,]*(?:você\s+|voce\s+|me\s+)?|[,;.]\s+(?:e\s+)?|\s+e\s+)(?=\S)", I);
    static readonly Regex Livre = new Regex(@"^(escrever|tarefa|lembrete|lembretes|mensagem|email|email-.*|memoria-.*|desconhecido|nao-achei|nada|fala|estudar|cursos|blender|planilha|apresentacao|documento|atalho-.*|dividir|lousa|anota|conta|achar|varios|whatsapp-conversa|precisa-claude)$");
    public static bool TemOutroPasso(string resto) { return Regex.IsMatch(resto, @"(?: e | depois | entao )(?:depois |entao )?" + Imp + @"\b", I); }

    public static Acao EmSequencia(string frase)
    {
        var aqui = Lugar.Juntos(frase); if (aqui != null) return aqui; // vários pedidos no programa que está na frente
        if (Regex.IsMatch(Cerebro.Limpa(frase), @"\bate (?:voce )?(?:achar|encontrar|aparecer)\b")) return null; // "desce até achar X e clica nele" é um pedido só
        if (frase.Length > 260 || !Corte.IsMatch(frase) || Regex.IsMatch(Cerebro.Limpa(frase), @"\blado a lado\b|\bdividid|^(?:divid|quando |sempre que|se |deixa so mais |so mais |toca so mais |anota|me lembra|lembra|escreve|digita|manda|envia|cria|faz|aprende|guarda|nao |como |por que|porque |o que |qual |quem )")) return null;
        var partes = new List<string>(); int de = 0; foreach (Match c in Corte.Matches(frase)) { if (c.Index == 0) continue; partes.Add(frase.Substring(de, c.Index - de)); partes.Add(c.Value); de = c.Index + c.Length; } partes.Add(frase.Substring(de));
        if (partes.Count < 3) return null;
        var r = new Varios(); string atual = Limpo(partes[0]); Acao feita = Um(atual, null); 
        for (int i = 2; i < partes.Count; i += 2)
        {
            string p = Limpo(partes[i]), novo = null; Acao a = null;
            if (feita != null && Regex.IsMatch(p, "^(pesquis|procur|busc)", I)) { string junto = atual + " e " + p; Acao bus = Garimpo.Entende(junto, new Acao { Tipo = "pesquisar" }) ?? Antecipacao.Ajusta(Ouvido.Algarismos(junto)); if (bus != null && (bus.Tipo == "youtube-busca" || bus.Tipo == "pesquisar" || bus.Tipo == "garimpo")) { atual = junto; feita = bus; continue; } } // "abre o YouTube e pesquisa X" é uma busca só
            if (feita != null && p != "")
            {
                if (Regex.IsMatch(p, "^" + Imp + @"\b", I)) { novo = p; a = Um(novo, feita); }
                else { var h = Regex.Match(atual, @"^\s*(abre|abra|fecha|feche|minimiza|maximiza|coloca|bota|põe|poe|joga|traz|aumenta|abaixa|diminui)\b", I); if (h.Success && Cerebro.Limpa(p).Split(' ').Length <= 6 && Cerebro.Limpa(partes[i - 1]) != "nao") { novo = h.Value.Trim() + " " + p; a = Um(novo, feita); if (a != null && a.Tipo != "app" && a.Tipo != "site" && a.Tipo != "site-sem-app" && a.Tipo != "projeto" && a.Tipo != "pasta" && a.Tipo != "janela-app" && a.Tipo != "volume-passo" && a.Tipo != "brilho" && a.Tipo != "tela-midia" && a.Tipo != "fechar") a = null; if (a != null && a.Tipo == "fechar" && !Existe(a.Alvo)) a = null; } }
            }
            // o pedaço seguinte pode ser texto do anterior ("pesquisa bolo de cenoura e chocolate"): só separa quando os dois se sustentam sozinhos
            if (a != null) { r.Lista.Add(feita); r.Textos.Add(atual); atual = novo; feita = a; if (Regex.IsMatch(a.Tipo, "^(escrever|tarefa|lembrete|mensagem|email|memoria-guarda)$") && i + 2 < partes.Count) { string resto = string.Concat(partes.Skip(i + 1)); atual += resto; feita = Cerebro.Basico(atual); break; } }
            else { atual += partes[i - 1] + partes[i]; feita = Um(Limpo(atual), r.Lista.LastOrDefault()); }
        }
        if (r.Lista.Count == 0 || feita == null || r.Lista.Count > 7) return null;
        r.Lista.Add(feita); r.Textos.Add(atual); r.Tipo = "varios"; r.Alvo = r.Lista.Count + ": " + string.Join(" → ", r.Textos); return r;
    }
    static string Limpo(string s) { return (s ?? "").Trim(' ', ',', '.', ';', '!', '?'); }
    static bool Existe(string nome) { bool c; return Nomes.Abre(nome, out c) != null || Telas.Acha(Telas.Lista(), Telas.Essencia(nome)).Count > 0; }
    // Um pedaço que se sustenta sozinho como pedido; null se não é, ou se é texto livre (aí o "e" pode ser do texto).
    static Acao Um(string p, Acao antes)
    {
        if (p == "") return null; string t = Ouvido.Algarismos(p); Acao a = Tradutor.Lugar(t) ?? (antes == null ? null : Iris.Seguimento(t, antes)) ?? Antecipacao.Ajusta(t) ?? Cerebro.Basico(t);
        if (a == null || a is Varios) return null; if (antes == null && Livre.IsMatch(a.Tipo)) return null; if (Regex.IsMatch(a.Tipo, "^(desconhecido|nao-achei|nada|fala|precisa-claude|atalho-.*)$")) return null; return a;
    }

    // ---------- deu certo? ----------
    static readonly Regex Falha = new Regex(@"^(?:nao |ops|erro|algo deu errado|deu erro|cancelado|essa acao nao|essa janela mudou|a janela mudou|nada foi feito|a pessoa nao|parei no passo|falhou|deixe a steam|diga |faltou|me diga|isso (?:e um campo|eu ainda)|so achei|tem outra coisa)|\b(?:nao (?:achei|consegui|encontrei|abriu|fechou|existe|apareceu|respondeu|esta aberto|esta instalado|deu|tem nada tocando|tem janela|conheco|alterei|cliquei|reconheci|vi (?:mudar|a janela)))\b");
    // Numa sequência, o próximo pedido depende deste: “só vejo 3 na lista”, “esse já é o último slide” e “clique dentro da tabela” também param tudo, senão ela continua no lugar errado.
    static readonly Regex Trava = new Regex(@"^(?:so (?:vejo|tem|carregaram)\b|o documento so tem|clique |abra (?:um|a|o) |selecione |tentei|ja tem algo escrito|apertei enviar, mas|a minha ia nao|ess[ea] (?:ja e [oa]|ainda nao|\w+(?: \w+)? (?:nao|ainda nao) |\w+ e (?:longa|grande) demais)|[oa] [\w -]{2,40}? nao (?:abriu|trocou|apareceu|deixou|me deixou|ofereceu|respondeu|esta))");
    public static bool Travou(Acao a, string r) { if (r == null || a.Tipo != "vida" || Regex.IsMatch(a.Alvo ?? "", @"^(?:ctx\|(?:pergunta|resume|naolidas)|ytb\|(?:resumo|pergunta))")) return false; return Falhou(r) || Trava.IsMatch(Cerebro.Limpa(r)); }
    public static bool Falhou(string r) { return r != null && Falha.IsMatch(Cerebro.Limpa(r)); }
}
