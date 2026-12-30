// O que a Íris entende e o que ela sabe fazer. Lista fixa: fora daqui, ela não mexe em nada.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;

public class Acao { public Lembrete Lembrete; public string Tipo; public string Alvo = ""; public int Num; public string Pergunta; public bool EsperaNome; }
public class App { public string Nome; public string Norm; public string Id; }
public class Tarefa { public string Texto { get; set; } public bool Feita { get; set; } }
public class Config { public string IaUrl { get; set; } public string IaModelo { get; set; } public string IaServidor { get; set; } public string IaArquivo { get; set; } public string Python { get; set; } public double AlturaDaHora { get; set; } public List<string> Doca { get; set; } public bool BarraDoWindows { get; set; } public bool ComBarrinha { get; set; } public bool EscondiABarra { get; set; } public List<Lembrete> Lembretes { get; set; } public Dictionary<string, string> Projetos { get; set; } public List<Tarefa> Tarefas { get; set; } public int MinutosDeFoco { get; set; }
    public string Cidade { get; set; } public double Lat { get; set; } public double Lon { get; set; }
    public bool PodeVerYoutube { get; set; } public bool SeAdianta { get; set; } public bool NaoAprender { get; set; } public bool SemAnimacoes { get; set; } public string Fala { get; set; } public bool SemFantasias { get; set; } public bool SemFone { get; set; } public bool CidadeManual { get; set; } public bool NaoChamarPeloNome { get; set; } public bool NaoPularSozinha { get; set; } public bool NaoGalaxiaSozinha { get; set; } public bool EmailSemAviso { get; set; } public List<string> CanaisBloqueados { get; set; } public List<string> CanaisFavoritos { get; set; } public bool SemConversaContinua { get; set; } public bool SemMemoria { get; set; } public bool SemResumoPorEmail { get; set; } public bool SemTraducaoSozinha { get; set; } public string NomeDele { get; set; } public string Aniversario { get; set; } public List<Gasto> Gastos { get; set; } public Dictionary<string, int> Marcas { get; set; } public Dictionary<string, string> Lugares { get; set; } public Dictionary<string, List<string>> Listas { get; set; } public List<string> HorasDoResumo { get; set; } public string UltimoResumo { get; set; } public string AguaDia { get; set; } public int AguaMl { get; set; } public int AguaMeta { get; set; } public List<string> Prateleira { get; set; } }

public static class Cerebro
{
    public static List<App> Apps = new List<App>();
    public static Config Dados;
    public static readonly ManualResetEvent AppsProntos = new ManualResetEvent(false);
    static string arquivo; static readonly object trava = new object();
    public static int Agua { get { return Dados.AguaDia == DateTime.Now.ToString("yyyy-MM-dd") ? Dados.AguaMl : 0; } }
    public static void Bebe(int ml) { int t = Math.Max(0, Agua + ml); Dados.AguaDia = DateTime.Now.ToString("yyyy-MM-dd"); Dados.AguaMl = t; Salva(); }

    public static string Limpa(string s)
    {
        var sb = new StringBuilder();
        foreach (char c in (s ?? "").ToLowerInvariant().Normalize(NormalizationForm.FormD))
            if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark) sb.Append(char.IsLetterOrDigit(c) || c == '.' || c == '-' || c == '+' ? c : ' ');
        return Regex.Replace(sb.ToString(), @"\s+", " ").Trim().Trim('.', '-', ' ');
    }

    public static void Carrega(string pasta)
    {
        // O conjunto fixo usa mais de 200 expressões. O limite padrão de 15
        // recompilava quase todas a cada pedido e a cada hipótese.
        Regex.CacheSize = Math.Max(Regex.CacheSize, 512);
        Atalhos.Carrega(pasta);
        arquivo = Path.Combine(pasta, "iris-config.json");
        try { if (File.Exists(arquivo)) Dados = new JavaScriptSerializer().Deserialize<Config>(File.ReadAllText(arquivo, Encoding.UTF8)); }
        catch (Exception) { File.Copy(arquivo, arquivo + ".com-erro", true); } // não perde o que você escreveu
        if (Dados == null) Dados = new Config();
        if (Dados.Projetos == null) Dados.Projetos = new Dictionary<string, string>();
        if (Dados.Tarefas == null) Dados.Tarefas = new List<Tarefa>();
        if (Dados.MinutosDeFoco <= 0) Dados.MinutosDeFoco = 25; if (Dados.AguaMeta <= 0) Dados.AguaMeta = 2000; if (Dados.Prateleira == null) Dados.Prateleira = new List<string>();
        var t = new Thread(LeApps); t.SetApartmentState(ApartmentState.STA); t.IsBackground = true; t.Start();
    }

    public static void Salva()
    {
        lock (trava) {
        string j = new JavaScriptSerializer().Serialize(Dados).Replace("\",\"", "\",\r\n  \"");
        File.WriteAllText(arquivo + ".novo", j, new UTF8Encoding(false));
        if (File.Exists(arquivo)) File.Replace(arquivo + ".novo", arquivo, null); else File.Move(arquivo + ".novo", arquivo); }
    }

    static void LeApps()
    {
        var l = new List<App>();
        try
        {
            dynamic shell = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application"));
            foreach (dynamic i in shell.NameSpace("shell:AppsFolder").Items())
            {
                string n = i.Name, id = i.Path, k = Limpa(n);
                if (Regex.IsMatch(k, @"\b(uninstall|desinstalar|release notes|installation notes|documentation|manual|readme|website|support center)\b") || id.StartsWith("http")) continue;
                l.Add(new App { Nome = n, Norm = k, Id = id });
            }
        }
        catch (Exception) { }
        Apps = l; AppsProntos.Set();
    }

    static readonly Dictionary<string, string> Apelidos = new Dictionary<string, string> {
        { "vs code", "visual studio code" }, { "vscode", "visual studio code" }, { "zap", "whatsapp" }, { "navegador", "google chrome" }, { "chrome", "google chrome" },
        { "power bi", "power bi desktop" }, { "chat gpt", "chatgpt" }, { "claud", "claude" }, { "cloud", "claude" }, { "bloco de nota", "bloco de notas" } };

    public static App AchaApp(string alvo)
    {
        string a = Apelidos.ContainsKey(alvo) ? Apelidos[alvo] : alvo; if (a.Length < 2) return null;
        return Apps.FirstOrDefault(x => x.Norm == a)
            ?? Apps.Where(x => x.Norm.StartsWith(a + " ") || Regex.IsMatch(x.Norm, "^" + Regex.Escape(a) + @"[ \d]")).OrderBy(x => x.Norm.Length).FirstOrDefault()
            ?? Apps.Where(x => a.Length >= 4 && (" " + x.Norm + " ").Contains(" " + a + " ")).OrderBy(x => x.Norm.Length).FirstOrDefault();
    }

    public static string AchaProjeto(string alvo)
    {
        string a = Regex.Replace(alvo, @"^(projeto|pasta)( do| da| de)? ", "");
        foreach (var p in Dados.Projetos) if (Limpa(p.Key) == a) return p.Key;
        return null;
    }

    static string NomeBonito(string x) { App a = AchaApp(x); return a != null ? a.Nome : x; }
    // O trecho da frase original (com acento e maiúscula) que dá o mesmo que "limpo" depois de limpar.
    public static string Original(string frase, string limpo)
    {
        if (limpo == "") return ""; string[] p = frase.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        for (int i = 0; i < p.Length; i++) for (int j = p.Length; j > i; j--) { string t = string.Join(" ", p.Skip(i).Take(j - i)).Trim().TrimEnd('.', '!', '?', ','); if (Limpa(t) == limpo) return t; }
        return limpo;
    }
    static Acao A(string tipo, string alvo = "", int num = 0, string pergunta = null) { return new Acao { Tipo = tipo, Alvo = alvo, Num = num, Pergunta = pergunta }; }

    // Fala que não é pedido para ela: a pessoa respondendo alguém que chegou, mandando-a deixar pra lá, ou falando muito (ditando um áudio, conversando).
    // Só vale para o que ela já não entendeu como pedido; os pedidos conhecidos continuam valendo.
    static readonly Regex NaoComigo = new Regex(@"^((ja|to|estou|tô) (vou|indo)|ja vai|ja estou indo|pode entrar|entra|entra ai|oi|oi mae|oi pai|o que foi|que foi|que|hein|hã|ha|fala|pode falar|espera|espera ai|espera um pouco|pera|perai|peraí|calma|calma ai|um minuto|so um minuto|um segundo|so um segundo|ja ja|daqui a pouco|ta bom|tá bom|beleza|valeu|obrigado|obrigada|tchau|nada|nada nao|nao e com voce|nao e contigo|nao e pra voce|nao e para voce|nao falei com voce|nao estou falando com voce|to falando com (ele|ela|outra pessoa)|esquece|esquece isso|deixa|deixa pra la|deixa para la|cancela|ignora|nao era nada|foi sem querer|chamei sem querer)( (mae|pai|mano|amor|vo|filho|filha|irmao|irma|ja vou))?$");
    public static bool ChamaPeloNome(string frase) { return Regex.IsMatch(Limpa(frase), @"^((o|oi|ei|e ai|ola|fala|olha|bom dia|boa tarde|boa noite) )?iris\b"); }
    // Antes de executar até comandos conhecidos, descarte vocativos e relatos.
    public static bool ParaOutraPessoa(string frase)
    {
        if (ChamaPeloNome(frase)) return false;
        string f = Limpa(frase);
        if (Regex.IsMatch(f, @"^((e ai|oi|ei|o|ola|fala|olha) )?(mae|pai|mano|mana|cara|amor|vo|vovo|filho|filha|irmao|irma|tio|tia|galera|gente|pessoal|moco|moca|claude|claudia|chatgpt|alexa|siri)\b")) return true;
        if (Regex.IsMatch(f, @"\b(mae|pai|mano|amor|galera|pessoal)$") && !Regex.IsMatch(f, @"\b(minha|meu|sua|seu|da|do|pra|para|a|o) \w+$|^(digita|escreve|pesquisa|procura|toca)\b")) return true;
        if (Regex.IsMatch(f, @"^(?:abre|fecha|tranca|bate|encosta) (?:a |o |essa |esse |as |os )?(?:porta|portao|geladeira|torneira|cortina|boca|gaveta|guarda roupa|janela (?:d[oa] |de )(?:quarto|sala|cozinha|banheiro|carro|casa))\b|^(?:tira|leva|joga)(?: fora)? o lixo\b|^para de (?:graca|bobeira|palhacada|gritar|chorar)$|^(?:lava|seca) a louca\b|^(?:apaga|acende|liga|desliga) (?:a |essa )?(?:luz(?! noturna)|lampada|televisao|tv|fogao|ventilador|ar condicionado)\b")) return true; // coisa da casa: é com alguém ali
        return Regex.IsMatch(f, @"^((ai|entao|ontem) )?((eu|ele|ela|voce|a gente|eles|elas|o \w+|a \w+) (me |te )?(disse|falei|falou|pediu|mandou|perguntou|contou|disseram|falaram|pediram)|eu (te |ja )?(disse|pedi|contei)|to falando com|nao (era|e) (com|pra) voce|voce (vai vir|ja chegou|viu o jogo)|((hoje|amanha|depois) )?(eu )?(passo ai|te ligo|vou ai|ja desco))\b");
    }

    // Comentário sobre ela ou sobre onde ela está, não um pedido: "eu quero que ela fique pronta", "agora você está no YouTube".
    public static bool Comentario(string frase)
    {
        string f = Limpa(frase); if ((frase ?? "").TrimEnd().EndsWith("?")) return false;
        if (Regex.IsMatch(f, @"^(?:(?:e|mas|entao|tipo|ai|olha|assim) )*(?:eu )?(?:so )?(?:quero|queria|gostaria|preciso|precisava|espero|desejo)(?: muito| mesmo)?(?: de)? que (?:ela|a iris) (?:ja |sempre |tambem |so |nao )*(?:seja|fosse|fique|ficasse|esteja|estivesse|entend\w+|consig\w+|consegui\w+|aprend\w+|obede\w+|respond\w+|funcion\w+|saiba|soubesse|tenha|tivesse|fale|falasse|melhor\w+)\b") && !Regex.IsMatch(f, @"\b(?:tela|janela|cheia|direita|esquerda|cima|baixo|maior|menor|minimizad\w|maximizad\w|abert\w|fechad\w|lado|frente|fundo|canto|meio)\b")) return true;
        return Regex.IsMatch(f, @"^(?:(?:isso|ah|e|mas|so que|entao|olha|nao|sim|pronto) )*(?:agora )?(?:voce|ela|a gente) (?:ja )?(?:esta|ta|estava|tava) (?:agora )?(?:n[oa]|dentro d[oa]) (?!meio |frente |caminho )(?:\S+)(?: \S+)?$");
    }
    public static bool NaoEComigo(string frase, bool sessao = false)
    {
        string f = Limpa(frase); if (f == "") return true;
        if (Jeito.Repetida(frase)) return true; // "O que a gente fez? O que a gente fez?": eco do Whisper ou som de fundo, mesmo com o nome (Jeito.cs)
        if (Regex.IsMatch(f, @"^(?!(?:nao|sim|para|pare|chega|iris|ok|obrigad[oa]|vai|volta|pausa|proxima|socorro|ajuda|ha|k+)\b)(\w+)(?: \1){2,}$")) return true; // “pai, pai, pai, pai”: é a letra da música, não um pedido
        if (ChamaPeloNome(frase)) return false;
        if (f.Split(' ').Length <= 12 && Regex.IsMatch(f, @"^(?:(?:e|ai|oh|olha) )*(?:bota|coloca|poe|tira|pega|traz|leva|mexe|desliga|abaixa|joga|guarda|esquenta|corta|passa)\b.*\b(?:sal|acucar|feijao|arroz|carne|macarrao|panela|frigideira|fogo|forno|geladeira|prato|copo|garfo|colher|talher(?:es)?|roupa|cama|toalha|lixo|cachorro|gato|bebe|comida|cafe|leite|varal|quintal|garagem|mochila)\b") && !Regex.IsMatch(f, @"\b(?:lista|tarefa|anota|lembr\w+|musica|video|pesquis\w+|receita|youtube|google|spotify|site|foto|imagem|pasta|arquivo|planilha|slide|texto|tela)\b")) return true; // coisa da cozinha e da casa: é com alguém ali
        if (Raciocinio.Problema(frase)) return false; // pergunta com dados: é para ela pensar
        if (NaoComigo.IsMatch(f) || Comentario(frase)) return true;
        var rep = f.Split(' '); if (rep.Length >= 2 && rep.Length <= 6 && rep.Distinct().Count() == 1) return true; // "vá, vá, vá!", "não não não": torcida ou susto, não é pedido
        if (Regex.IsMatch(f, @"^((e ai|oi|ei|o|ola|fala|olha) )?(mae|pai|mano|mana|cara|amor|vo|vovo|filho|filha|irmao|irma|tio|tia|galera|gente|pessoal|moco|moca|claude|claudia|chatgpt|alexa|siri|google)\b")) return true; // chamando outra pessoa (ou outro assistente)
        if (!sessao) return f.Split(' ').Length > 35;
        // O pedido vem depois de um rodeio ("eu tava pensando, bota uma coisa calma") ou é uma queixa do que ele está vendo e ouvindo ("tá doendo meu olho essa tela").
        if (f.Split(' ').Length <= 30 && Regex.IsMatch(f, @"\b(?:abre|fecha|toca|coloca|bota|poe|pausa|aumenta|abaixa|diminui|pesquisa|procura|mostra|cria|monta|me (?:ajuda|mostra|lembra|avisa|recomenda|indica|explica)) (?:o|a|os|as|um|uma|uns|umas|ess[ea]|aquel[ea]|isso|algo|alguma|pra mim)\b") && !Regex.IsMatch(f, @"\b(?:ele|ela|eles|elas|voces|mae|pai|fulano) (?:abre|fecha|toca|coloca|bota|poe|pausa|cria|monta|mostra)\b|\b(?:quando|se|que) (?:ele|ela|a gente|eu) \w+ (?:abre|fecha|toca|coloca|bota)\b")) return false;
        if (f.Split(' ').Length <= 16 && Regex.IsMatch(f, @"\b(?:tela|monitor|brilho|volume|som|audio|musica|video|computador|pc|internet|janela|letra|fonte|mouse|teclado|microfone)\b") && Regex.IsMatch(f, @"\b(?:ta|esta|estao|tao|ficou|fica) (?:\w+ )?(?:doendo|muito|alt[oa]|baix[oa]|clar[oa]|escur[oa]|pequen[oa]|grande|lent[oa]|travad[oa]|travando|ruim|estranh[oa]|errad[oa]|forte|frac[oa]|cortad[oa]|sumi\w+|mud[oa]|horrivel|dificil)\b|\b(?:nao (?:to|estou|consigo) (?:conseguindo |vendo|ouvindo|enxergando|achando|ver|ouvir|ler|enxergar))|doendo (?:meu|o|a|minha)\b|\bmuito (?:clar[oa]|alt[oa]|escur[oa]|baix[oa]|pequen[oa])\b")) return false;
        // Pedidos indiretos e perguntas sem pontuação também chegam pelo Whisper.
        if (Regex.IsMatch(f, @"^((por favor|entao|agora|ei|olha|eu|voce|sera que voce) )*(me|pode|poderia|consegue|conseguiria|quero|preciso|gostaria|da pra|tem como|ajuda|explica|ensina|diz|fala|conta|mostra|busca|pesquisa|procura|abre|fecha|toca|cria|faz|monta|gera|analisa|confere|verifica|corrige|revisa|le|resume|traduz|calcula|compara|recomenda|sugere|acha|lista|encontra|escreve|manda|coloca|olha|ve|descreve|resolve|organiza|lembra|continua|repete|sabe|entra|vai (?:n[oa]|em|pr[oa])|bota|poe|deixa|some|tira|aumenta|diminui|abaixa|arruma|clica|aperta|salva|muda|troca|pula|pausa|para|desliga|liga|apaga|limpa|baixa|instala|manda|envia|responde|preenche|desenha|escolhe|seleciona|copia|cola|volta|avanca|sobe|desce|roda|executa|inicia|comeca|termina|marca|agenda|anota|guarda|ajusta|ativa|desativa|minimiza|maximiza|joga|traz|digita|recarrega|atualiza|move|renomeia|divide|silencia|bloqueia|desfaz|refaz|encerra|grava|esconde|corta|n[oa] \w+ (?:cria|abre|clica|procura|pesquisa|coloca|muda|escreve|toca|manda)|(?:to|estou|ta|esta) (?:com |muit[oa] )?(?:muit[oa] )?(?:luz|alto|baixo|escuro|claro|som|barulho))\b")) return false;
        if (f.Split(' ').Length > 35) return true;
        if (Regex.IsMatch(f, @"^(ele|ela|eles|elas|a gente|nos|eu (vou|fui|tava|estava|to|cheguei|vi)|amanha eu|depois eu|ai eu|voce (vem|vai sair|ta vindo|trouxe|chegou|comeu))\b")) return true;
        if (frase.TrimEnd().EndsWith("?") || Regex.IsMatch(f, @"^(como|qual|quais|quanto|quanta|quantos|quantas|quem|quando|onde|aonde|por que|porque|que|o que|pra que|para que|sera que|e |isso|esse|essa|este|esta|meu|minha|ta dando|deu erro|vai chover|\d+)\b")) return false;
        // Não descarte uma instrução só porque o verbo é novo.
        if (Regex.IsMatch(f, @"^(vou|fui|to indo|ja cheguei|ja comi|daqui a pouco|hoje eu|ontem eu|na hora que|a hora que|la em casa|o almoco|a janta|ta na mesa|a gente|tava falando)\b")) return true;
        if (Regex.IsMatch(f, @"^[a-z]+(a|e|ar|er|ir) (o|a|os|as|um|uma|esse|essa|este|esta|isso|meu|minha|pra mim|para mim)\b")) return false;
        return f.Split(' ').Length > 3;
    }

    // Primeiro a lista fixa; se ela não conhece a frase, tira os rodeios e tenta de novo; por fim, vai pelo sentido.
    // "clica na conversa do Rodrigo", "abre a conversa do Rodrigo": antes de tudo, para não virar abrir programa nem clicar no navegador
    static Acao Zap(string frase)
    {
        Match m; string f = Regex.Replace(Limpa(frase), @"^((iris|oi|ei|ok|olha|entao|por favor|pode|voce pode|agora|e)\s+)+", "").Replace(" por favor", "").Trim();
        if ((m = Regex.Match(f, @"^(clica|clique|clicar|abre|abra|abrir|entra|entre|entrar|vai|va|seleciona|selecione)( ai)?( na| no| a| o| pra| para a| para o| em)? (conversa|chat|contato)( no whatsapp| do whatsapp| no zap)? (d[oae]|com( o| a)?) (?<p>.+?)( no whatsapp| no zap| no whats| do whatsapp)?$")).Success
            || (m = Regex.Match(f, @"^(abre|abra|abrir|entra|entre)( o| no)? (whatsapp|zap|whats) d[oae] (?<p>.+)$")).Success
            || (m = Regex.Match(f, @"^(quero )?(falar|conversar|fala) com( o| a)? (?<p>.+?) no (whatsapp|zap|whats)$")).Success
            || (m = Regex.Match(f, @"^(quero )?(falar|conversar) (no whatsapp|no zap|no whats|pelo whatsapp|pelo zap) com( o| a)? (?<p>.+)$")).Success)
            return A("whatsapp-conversa", Original(frase, m.Groups["p"].Value));
        return null;
    }
    // O ouvido às vezes escreve o verbo errado ("abriu o YouTube", "abrimos meu WhatsApp"): conserta antes de entender.
    static string Arruma(string frase)
    {
        frase = Regex.Replace(frase ?? "", @"^((?:ei |oi )?[ií]ris)\.\s+", "$1, ", RegexOptions.IgnoreCase);
        return Regex.Replace(frase ?? "", @"^(\s*(?:(?:ei|oi|ok|ô)[\s,]+)?(?:[ií]ris[\s,.]+)?)(abriu|[áa]brio|abrimos|abri|abriram|abriste|abrir)\b", "$1abre", RegexOptions.IgnoreCase);
    }
    // E-mail conectado (20/12/2026): conectar, ler, resumir, procurar, responder, organizar e avisos. Sem conectar, "abre meu e-mail" segue abrindo o Gmail.
    static Acao Email(string frase, string f)
    {
        const string EM = @"(e-mail|email|e mail|e-mails|emails|e mails|gmail)"; Match m; bool liga = Correio.Conectado;
        if (Regex.IsMatch(f, @"^(quero )?(conecta|conectar|conecte|liga|ligar|configura|configurar|configure|cadastra|cadastrar|coloca|adiciona|vincula|vincular)( a iris| voce)?( o| a| no| ao| com o)?( meu| minha)?( conta d[eo])? " + EM + @"( (na|a|com a|ao|no) iris| em voce| com voce| nela)?$")) return A("email-conectar");
        if (Regex.IsMatch(f, @"^(desconecta|desconectar|desconecte|desliga|tira|remove|esquece|esqueca)( o| a)?( meu| minha)?( conta d[eo])? " + EM + "$")) return A("email-desconectar");
        if (Regex.IsMatch(f, @"^(para|pare|parar|nao precisa|nao)( de)? (me )?avis\w*( quando chegar| de| dos| sobre| se chegar)( um| algum| o| os)?( novos?)? " + EM + "( novos?| importantes?)?$")) return A("email-avisos", "off");
        if (Regex.IsMatch(f, @"^(me )?(avisa|avise|avisar|pode avisar)( me)? (quando chegar|quando tiver|se chegar|quando receber)( um| algum)?( novo)? " + EM + "( novos?| importantes?)?$")) return A("email-avisos", "on");
        if (Regex.IsMatch(f, @"^(eu )?(tenho|tem|chegou|chegaram|recebi|veio)( algum| alguma| um| uns| novo| nova| novos)* " + EM + @"( novos?| novas?| hoje| ai| pra mim| nao lidos?)*$") || Regex.IsMatch(f, @"^(quantos|quantas) " + EM + @"( novos| nao lidos)?( eu)? (tenho|tem|chegaram)( novos| nao lidos| hoje)?$") ||
            Regex.IsMatch(f, @"^o que (tem|chegou)( de novo)? no( meu)? " + EM + "$") || liga && Regex.IsMatch(f, @"^(checa|cheque|verifica|verifique|ve|olha|confere|confira|da uma olhada n)( o| os| nos| no)?( meu| meus)? " + EM + "( novos)?$")) return A("email-novos");
        if (Regex.IsMatch(f, @"^(me )?(resume|resumir|resuma|faz um resumo d|faca um resumo d|me da um resumo d|o que tem de importante n)(o|os|e)?( meu| meus)? " + EM + @"( de hoje| novos| nao lidos| do dia)?$")) return A("email-resumo");
        string[] ord = { "primeiro", "segundo", "terceiro", "quarto", "quinto", "sexto", "setimo", "oitavo", "nono", "decimo" };
        if ((m = Regex.Match(f, @"^(le|leia|ler|me le|me fala|me conta|o que diz|abre|abra)( pra mim)?( o| a| esse| este)?( (?<o>ultimo|primeiro|segundo|terceiro|quarto|quinto|sexto|setimo|oitavo|nono|decimo|\d+))? (" + EM + @"|mensagem)( (do|da|de) (?<q>.+))?$")).Success || liga && (m = Regex.Match(f, @"^(le|leia|me le)( pra mim)?( o| a)? (?<o>ultimo|primeiro|segundo|terceiro|quarto|quinto|sexto|setimo|oitavo|nono|decimo)$")).Success)
        {
            string o = m.Groups["o"].Value, q = m.Groups["q"].Value; bool abre = f.StartsWith("abr"); bool esse = Regex.IsMatch(f, @"^\w+( pra mim)? (esse|este) ");
            if (!(abre && o == "" && q == ""))
            {
                int i = Array.IndexOf(ord, o); string alvo = q != "" ? Original(frase, q) : i >= 0 ? (i + 1).ToString() : o == "ultimo" ? "ultimo" : o != "" ? o : esse ? "esse" : "";
                return A("email-ler", alvo);
            }
        }
        if ((m = Regex.Match(f, @"^(procura|procure|busca|busque|acha|ache|pesquisa|pesquise|encontra|encontre)( um| o| os| uns| algum| aquele)?( meu| meus)? " + EM + @" (sobre|com|de|do|da|que fala de|que fala sobre|com o assunto|falando de) (?<t>.+)$")).Success) return A("email-procura", Original(frase, m.Groups["t"].Value));
        if ((m = Regex.Match(f, @"^(responde|responda|responder)( esse| este| o| a)?( (" + EM + @"|mensagem))?( (do|da|de|pro|pra|para|ao) (?<q>.+?)| (?<q>[a-z]+))??( (?<v>dizendo|falando|que|explicando|perguntando|avisando|com) (?<t>.+))?$")).Success && (liga || Regex.IsMatch(f, EM)))
            return A("email-responder", (m.Groups["q"].Success ? Original(frase, m.Groups["q"].Value) : "") + "|" + (m.Groups["t"].Success ? (m.Groups["v"].Value == "que" || m.Groups["v"].Value == "com" ? "" : m.Groups["v"].Value + " ") + Original(frase, m.Groups["t"].Value) : ""));
        if ((m = Regex.Match(f, @"^(marca|marque|marcar|deixa|deixe|coloca)( esse| este| o| os| todos os| todos| tudo| a| as)?( (" + EM + @"|mensagens?))?( como)? (?<n>nao )?(lidos?|lidas?)$")).Success && (liga || Regex.IsMatch(f, EM)))
            return A("email-lido", m.Groups["n"].Success ? "nao" : Regex.IsMatch(f, @"\b(todos|tudo|os|as|e-mails|emails)\b") ? "todos" : "esse");
        if (Regex.IsMatch(f, @"^(arquiva|arquive|arquivar)( esse| este| o)? (" + EM + "|mensagem)$") || liga && Regex.IsMatch(f, @"^(arquiva|arquive)( esse| este)?$")) return A("email-arquivar");
        if (Regex.IsMatch(f, @"^(apaga|apague|apagar|exclui|exclua|excluir|deleta|delete|joga fora|joga no lixo|manda pra lixeira|manda para a lixeira)( esse| este| o)? " + EM + "$")) return A("email-apagar");
        return null;
    }
    // Pedidos do jeito que se fala numa conversa, que as regras de comando pegavam errado ("quero ver YouTube" pedia o histórico).
    static Acao Conversa(string frase)
    {
        string f = Regex.Replace(Limpa(frase), @"^((iris|oi|ei|ok|olha|entao|por favor|pode|voce pode|voce consegue|consegue|da pra|agora|e|ai|me faz um favor)\s+)+", "");
        f = Regex.Replace(f, @"(\s+(pra mim|para mim|por favor|ai|agora|rapidinho|ai pra mim))+$", "").Trim(); Match m;
        if (Regex.IsMatch(f, @"^(quero ver|quero assistir|queria ver|vamos ver|vamos assistir|bora ver|me mostra|mostra|bota|coloca|poe|liga|abre|abra|entra no|vai no|vai pro)( um| uma| o| a)?( (video|videos|videozinho) no)? youtube$")) return A("site", "youtube.com");
        { var e = Email(frase, f); if (e != null) return e; }
        if (Regex.IsMatch(f, @"^(abre|abra|entra no|vai no|ve|ver|checa|olha|quero ver)( o| os)?( meu| meus)? (e-mail|email|e mail|gmail|e-mails|emails)$")) return A("site", "mail.google.com");
        if (Regex.IsMatch(f, @"^(?:(?:abre|abra|mostra|mostre|liga|ativa|coloca|bota|poe|quero(?: ver)?|vai (?:pra|para)|entra n[ao]) )(?:me )?(?:a |as |o |na )?(?:sua |tua |tela d[ae] |modo )*(?:galaxia|galaxias|estrelas|ceu estrelado|universo|espaco sideral)(?: da iris)?$")) return A("galaxia");
        if (Regex.IsMatch(f, @"^((entra|entre|vai|liga|ativa|abre|abra|bota|coloca|muda|mude|quero)( no| o| pro| para o| pra)? )?(modo )?(galaxia|relaxar|relax|zen|calmo|tranquilo|relaxamento)$") || Regex.IsMatch(f, @"^modo (galaxia|relax|relaxar|zen|calmo|tranquilo)\b")) return A("galaxia");
        if (Regex.IsMatch(f, @"^((nao|para de) (entra|entrar|abre|abrir|abrir o|ligar|liga)( no| o)? modo galaxia sozinha?|nao (quero|precisa)( o)? modo galaxia sozinha?)$")) return A("galaxia-auto-off");
        if (Regex.IsMatch(f, @"^(pode )?(entra|entrar|abre|abrir|ligar|liga)( no| o)? modo galaxia sozinha?( quando eu (sair|ficar parado))?$")) return A("galaxia-auto-on");
        // 20/12/2026 (Skydive): sessão de voz, tarefas de vários passos, ver a tela, lousa e controles de vídeo
        if (Regex.IsMatch(f, @"^(vamos conversar|bora conversar|conversa comigo|modo conversa|sessao de voz|abre a sessao de voz|fica me ouvindo|continua me ouvindo)$")) return A("sessao-on");
        if ((m = Regex.Match(f, @"^(?:(?:faz|faca|faze) (?:isso )?(?:pra|para|por) mim|usa o computador (?:pra|para)|usa o pc (?:pra|para)|tarefa|na tela|no computador)[:, ]+(?<o>.{4,})$")).Success) return A("agente", Original(frase, m.Groups["o"].Value)); // "tarefa" é a anotação; "agente" é fazer na tela
        if (Regex.IsMatch(f, @"^(o que (voce )?(ta|esta) fazendo|qual (e )?o plano( da tarefa)?|como (ta|esta) a tarefa)$")) return A("tarefa-status");
        if ((m = Regex.Match(f, @"^(?:o que (?:tem|aparece|ta aparecendo|esta aparecendo) na (?:minha )?tela|o que (?:voce )?(?:ta|esta) vendo(?: na tela)?|descreve (?:a|minha) tela|le a (?:minha )?tela|olha (?:a|minha) tela|ve (?:a|minha) tela)(?<p>.*)$")).Success) return A("tela-ver", m.Groups["p"].Value.Trim() == "" ? "" : Original(frase, m.Groups["p"].Value.Trim()));
        if ((m = Regex.Match(f, @"^(?:me )?mostra onde (?:fica|esta|ta) (?:o |a |os |as )?(?<x>.+)$")).Success) return A("tela-mostra", Original(frase, m.Groups["x"].Value));
        if ((m = Regex.Match(f, @"^(?:arrasta|arraste|arrastar|move|mova|leva) (?:o |a )?(?<a>.+?) (?:para|pra|ate|em cima d[oa]|no|na) (?:o |a )?(?<b>.+)$")).Success && !Regex.IsMatch(f, @"\b(janela|tela|monitor|esquerda|direita)\b")) return A("tela-arrastar", Original(frase, m.Groups["a"].Value) + "|" + Original(frase, m.Groups["b"].Value));
        if ((m = Regex.Match(f, @"^(?:digita|digite|preenche|preencha) (?<t>.+?) (?:no|na) (?:campo|caixa)(?: de| do| da)? (?<c>.+)$")).Success) return A("tela-digitar", Original(frase, m.Groups["t"].Value) + "|" + Original(frase, m.Groups["c"].Value));
        if (Regex.IsMatch(f, @"^((abre|abrir|liga|ativa|entra no|entrar no|modo) )?(a )?(lousa|modo (de )?desenho|modo caneta)$|^(quero|vou) (desenhar|anotar|rabiscar) na tela$|^(desenha|desenhar|anota|anotar|rabisca|rabiscar) na tela$")) return A("lousa", "abre");
        if ((m = Regex.Match(f, @"^(?:escreve|escrever|poe|coloca) (?:na tela|na lousa)[: ]+(?<t>.+)$")).Success) return A("lousa", "escreve na tela " + Original(frase, m.Groups["t"].Value));
        if (Regex.IsMatch(f, @"^(fecha|fechar) (a )?lousa$|^(limpa|apaga) (os )?(desenhos|rabiscos|as anotacoes da tela)$|^limpa a lousa$")) return A("lousa", f.StartsWith("fecha") ? "fecha a lousa" : "limpa a tela");
        if ((m = Regex.Match(f, @"^(?:avanca|avance|adianta|adiante|pula|pule|passa) (?:o video )?(?<n>\d+) segundos?(?: do video| no video)?$")).Success) return A("video", "avanca", int.Parse(m.Groups["n"].Value));
        if ((m = Regex.Match(f, @"^(?:volta|volte|retrocede|recua|voltar) (?:o video )?(?<n>\d+) segundos?(?: do video| no video)?$")).Success) return A("video", "volta", int.Parse(m.Groups["n"].Value));
        if (Regex.IsMatch(f, @"^(acelera|acelerar|deixa mais rapido|aumenta a velocidade)( (o|do|esse) video)?$|^(o )?video mais rapido$")) return A("video", "mais-rapido");
        if (Regex.IsMatch(f, @"^(deixa mais (devagar|lento)|diminui a velocidade|desacelera)( (o|do|esse) video)?$|^(o )?video mais (devagar|lento)$")) return A("video", "mais-devagar");
        if ((m = Regex.Match(f, @"^(?:coloca|poe|bota|deixa)?(?: a| o)? ?(?:velocidade|video)(?: do video)?(?: em| no| na| para)? (?<v>normal|\d+(?:[.,]\d+)?|um e meio|1 e meio|dois|duas vezes)(?: x| vezes)?$")).Success)
        { string v = m.Groups["v"].Value; double x = v == "normal" ? 1 : v.Contains("meio") ? 1.5 : v.StartsWith("dois") || v.StartsWith("duas") ? 2 : double.Parse(v.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture); if (x > 0 && x <= 2) return A("video", "velocidade", (int)Math.Round(x * 100)); }
        if (Regex.IsMatch(f, @"^(liga|ligar|ativa|ativar|coloca|colocar|bota|mostra) (as |a )?legendas?( do video| no video)?$")) return A("video", "legenda-liga");
        if (Regex.IsMatch(f, @"^(desliga|desligar|desativa|tira|tirar) (as |a )?legendas?( do video| no video)?$")) return A("video", "legenda-desliga");
        if (Regex.IsMatch(f, @"^(curte|curtir|curta|da (um )?like|dar like|deixa (um )?like|da gostei|gostei)( (no|nesse|desse|o|esse) video)?$|^curte esse video$")) return A("video", "curtir");
        if (Regex.IsMatch(f, @"^((me )?inscreve|inscrever|se inscreve|me inscrever)( no| nesse)?( canal)?$")) return A("video", "inscrever");
        // 20/12/2026: dividir a tela entre dois programas
        if (Regex.IsMatch(f, @"^(divide|divida|dividir|separa|separe)\b|lado a lado|\bdividid[oa]s?\b|um do lado do outro|\btela d[oa] .+ e (a )?(tela d[oa]|d[oa]) ") && (m = Regex.Match(f, @"^((divide|divida|dividir|separa|separe|abre|abra|abrir|coloca|coloque|bota|poe|deixa|deixe|mostra|mostre)( a)?( minha)? (tela|janela)?( entre| com| em)? ?|(abre|abra|abrir|coloca|coloque|bota|poe|deixa|deixe|mostra|mostre) )(a tela d[oa] |a janela d[oa] |o |a )?(?<a>.+?) e (a tela d[oa] |a janela d[oa] |a d[oa] |o |a )?(?<b>.+?)( lado a lado| na tela dividida| dividid[oa]s?| um do lado do outro| em duas| na mesma tela| juntos)?$")).Success)
            return A("dividir", Original(frase, m.Groups["a"].Value) + "|" + Original(frase, m.Groups["b"].Value));
        // 20/12/2026: abrir o painel e as abas dele pela voz
        if (Regex.IsMatch(f, @"^(abre|abra|abrir|mostra|mostre|mostrar|ve|ver|quero ver)( o| a| meu| minha| seu| teu)? painel( da iris| dela)?$")) return A("painel", "");
        if (Regex.IsMatch(f, @"^(fecha|feche|fechar|esconde|esconda|tira|recolhe)( o| esse| seu| teu)? painel$")) return A("painel-fecha");
        if ((m = Regex.Match(f, @"^(abre|abra|abrir|mostra|mostre|mostrar|clica|clique|vai|va|ve|ver|quero ver|entra)( em| no| na| pro| pra| para o| para a)?( o| a| os| as| meu| minha)?( aba| guia| parte)?( de| do| da| dos| das)? (?<g>desempenho|clima|musica|musicas|videos|meu dia|aprendi)( no painel| do painel| da iris)?$")).Success || (m = Regex.Match(f, @"^(abre|abra|abrir|mostra|mostre|vai|entra)( em| no| na| pra)?( a| o| os)? (?:aba|guia|parte) (d[aeo]s? )?(?<g>lembretes|gostos|meus gostos|aprendi|pc|computador)$")).Success || (m = Regex.Match(f, @"^(abre|abra|abrir)( os)?( meus)? (?<g>lembretes|gostos)( no painel)?$")).Success)
        { string g = m.Groups["g"].Value; return A("painel", g == "desempenho" || g == "pc" || g == "computador" ? "Desempenho" : g == "lembretes" ? "Lembretes" : g.EndsWith("gostos") || g == "aprendi" ? "Aprendi" : g == "clima" ? "Clima" : g.StartsWith("musica") ? "Música" : g == "videos" ? "Vídeos" : "Meu dia"); }
        // 20/12/2026: pesquisa de verdade (traz links e um resumo), cursos e modelagem no Blender
        if ((m = Regex.Match(f, @"^(eu )?((quero|queria) que voce )?((abre|abra|abrir) o blender e )?(faz|faca|fazer|modela|modele|modelar|cria|crie|criar|monta|monte|montar|desenha|desenhe|desenhar)( pra mim| para mim)?( no blender)?( uma| um)?( modelagem| modelo| desenho)?( 3d)?( de| do| da)?( um| uma| o| a)? (?<t>.+?)( em 3d| 3d)?( no blender)?$")).Success && Regex.IsMatch(f, @"\b(blender|3d|modelagem|modela|modele|modelar)\b")) return A("blender", Original(frase, m.Groups["t"].Value));
        if ((m = Regex.Match(f, @"^(procura|procure|pesquisa|pesquise|busca|busque|acha|ache|encontra|encontre|me mostra|mostra|me traz|traz|quero)( pra mim| para mim| me)?( uns| umas| alguns| algumas| os| bons| boas)? cursos?( bons| gratuitos| gratis| online)?( sobre| de| da| do| em| para)( um| uma)? (?<t>.+)$")).Success) return A("cursos", Original(frase, m.Groups["t"].Value));
        if ((m = Regex.Match(f, @"^((faz|faca|fazer)( uma| umas)? (busca|buscas|pesquisa|pesquisas)|(pesquisa|pesquise|busca|busque|procura|procure|estuda|estude)|(me )?(traz|traga|manda|mande|da|de|acha|ache)( uns| umas| alguns| algumas)? (links|materiais|material|artigos|fontes|referencias|conteudos?))( pra mim| para mim)?( ai)?( na internet)? (sobre|a respeito de|de|do|da|dos|das) (?<t>.+)$")).Success && !Regex.IsMatch(f, @"\b(no|na) (youtube|spotify|google)\b")) return A("estudar", Original(frase, m.Groups["t"].Value));
        if ((m = Regex.Match(f, @"^(quero|queria|preciso) (estudar|aprender)( mais)?( sobre)? (?<t>.+)$")).Success) return A("estudar", Original(frase, m.Groups["t"].Value));
        if (Regex.IsMatch(f, @"^(liga|ligar|solta|despausa)( a| o)? (musica|som|spotify)$")) return A("tocar");
        if (Regex.IsMatch(f, @"^((quero|queria|vamos|bora)( ouvir| escutar| botar| colocar| por)|coloca|bota|poe)( uma| alguma| um)? (musica|musiquinha|som|coisa pra ouvir)$") || Regex.IsMatch(f, @"^toca( uma| alguma) (musica|musiquinha)$")) return A("spotify-top");
        if ((m = Regex.Match(f, @"^(manda|mande|envia|envie)( um| uma)? (?<t>oi|ola|beijo|abraco|bom dia|boa tarde|boa noite|tchau|salve) (pro|pra|para)( o| a)? (?<p>.+)$")).Success) return A("mensagem", Original(frase, m.Groups["p"].Value) + "|" + Original(frase, m.Groups["t"].Value));
        if (Regex.IsMatch(f, @"^(quero|queria|vou|preciso|bora)( escrever| fazer| criar)( um| uma)? (documento|redacao|trabalho|carta)\b")) return A("app", "Word");
        if (Regex.IsMatch(f, @"^(pula|pular|pule)( o| esse| a| essa)? (museu|anuncia|anuncio|nuncio|propaganda)$")) return A("pular-anuncio");
        if (Regex.IsMatch(f, @"^(pula|pular|pule|passa)( o| esse| este| essa| isso)?( (video|comercial|propaganda))?$")) return A("pular-anuncio");
        if (Regex.IsMatch(f, @"^((para|pare|parar) de|nao) (pular|pula)( mais)?( os| o)? (anuncios?|propagandas?)( sozinha| automatico| automaticamente| sozinho)?$")) return A("pular-auto-off");
        if (Regex.IsMatch(f, @"^(pode |volta a |volte a )?(pular|pula)( os| o)? (anuncios?|propagandas?) (sozinha|automatico|automaticamente|sozinho)$")) return A("pular-auto-on");
        return null;
    }
    public static Acao Compreende(string frase)
    {
        return Atalhos.Entende(frase) ?? Pedido(frase);
    }
    // Depois dos atalhos dele: tira os rodeios, vê se são vários pedidos numa frase, e só então entende um por um.
    // As regras já sabem o que fazer com esta frase, sem precisar da IA?
    public static bool Sabe(string frase) { return !Regex.IsMatch(Pedido(frase).Tipo, "^(desconhecido|nao-achei|precisa-claude|nada|fala)$"); }
    static readonly string[] Pos = { "primeir", "segund", "terceir", "quart", "quint", "ultim" };
    public static Acao Pedido(string frase)
    {
        frase = Acerta.Frase(frase); Acao r = Acerta.Entende(frase) ?? Equipe.Entendido(frase) ?? Aprende.Entende(frase) ?? Mapa.Entende(frase); if (r == null && !Lugar.NoYoutube() && !Achados.TemFila) r = Escolha.Entende(frase); if (r == null) r = Pedido2(frase); if (r.Tipo == "desconhecido" || r.Tipo == "nao-achei") r = Outras.Entende(frase) ?? Acerta.Resto(frase) ?? r; else if (r.Tipo == "investiga") r = Outras.Entende(frase) ?? r; r = Garimpo.Entende(frase, r) ?? Garimpo.Pergunta(frase, r) ?? r; if (r.Tipo == "tempo" && string.IsNullOrEmpty(r.Alvo)) r.Alvo = Tempo.Parte(frase); return Acerta.Alvo(r, frase);
    }
    static Acao Pedido2(string frase)
    {
        Acao op = Opcao.Entende(frase); if (op != null) return op; // “seleciona a opção A” (Opcao.cs)
        { string v = Regex.Replace(Limpa(frase ?? ""), "^(?:iris |nao |ah |e |entao |olha )+", "");
          var item = Regex.Match(v, @"^(?:(?:e|eh|eu quero|quero|queria|pega|pode ser|escolho|prefiro)(?: (?:ouvir|ver|abrir|assistir))? )?(?:a |o |na |no )?(?<p>primeir|segund|terceir|quart|quint|ultim)(?<g>[oa]) (?<i>musica|faixa|video|resultado|link|item|opcao|conversa|aba)$"); if (item.Success) return Pedido("clica n" + item.Groups["g"].Value + " " + item.Groups["p"].Value + item.Groups["g"].Value + " " + item.Groups["i"].Value); // "é a primeira música"
          var vaiPro = Regex.Match(v, @"^(?:boto|bota|bote|coloca|muda|passa|troca|joga|vamos|vou)(?: ai| la)? (?:pro|pra o|para o|no|pra|para) (?<x>[a-z][\w ]{2,20})$"); if (vaiPro.Success && !Regex.IsMatch(vaiPro.Groups["x"].Value, @"^(?:lado|canto|meio|fundo|outro|frente|mudo|maximo|minimo|video|navegador|modo|segund|primeir|proxim|comeco|inicio|fim|topo)") && AchaApp(vaiPro.Groups["x"].Value) != null && Limpa(AchaApp(vaiPro.Groups["x"].Value).Nome) == vaiPro.Groups["x"].Value) return Pedido("vai pro " + vaiPro.Groups["x"].Value); // "bota no Spotify"
          if (Regex.IsMatch(v, @"^(?:(?:grava|grave|guarda) (?:ess[ea]|est[ea]|o|a|meu|minha) (?:arquivo|documento|trabalho|projeto|texto|planilha|apresentacao|desenho)(?: (?:que|aqui|em que|agora) .{0,40}| aqui| agora)?|(?:salva|salve) (?:ess[ea]|est[ea]|o|a|meu|minha) (?:arquivo|documento|trabalho|projeto|texto|planilha|apresentacao|desenho) (?:que|em que) .{1,40})$") && !Regex.IsMatch(v, @"\b(?:como|em pdf|na pasta|no drive|com o nome)\b")) return Compreende("salva o arquivo"); // cada programa tem o seu jeito de salvar: no Word em português é ctrl+b
          var desc = Regex.Match(v, @"^(?:abre|abra|abrir|inicia) (?:pra mim )?aquel[ea] (?:\w+ )(?:la |ali )?(?<d>(?:de|do|da|que|pra|para) .{3,40})$"); if (desc.Success && !Regex.IsMatch(frase ?? "", @",\s*(?:o|a)\s+\S+\W*$")) { string d = desc.Groups["d"].Value; foreach (var par in new[] { "planilha|tabela=excel", "slide|apresentac=powerpoint", "documento|texto longo|carta|redacao=word", "3d|modelar|modelagem=blender", "conversar|mensagem|recado=whatsapp", "conta|calcular|calculo=calculadora", "codigo|programar=visual studio code", "ouvir musica|de musica=spotify", "jogar com amigos|falar com amigos|chamada de voz=discord", "de jogos|dos jogos=steam", "interface|design|de telas=figma" }) { var pq = par.Split('='); if (Regex.IsMatch(d, @"\b(?:" + pq[0] + ")") && AchaApp(pq[1]) != null) return Pedido("abre o " + pq[1]); } }
          if (Regex.IsMatch(v, @"^(?:abre|abra|abrir|bota|coloca|quero|procura|inicia) (?:pra mim )?(?:aquel[ea]|ess[ea]|o|a|um|uma) (?:negocio|negocinho|coisa|treco|troco|bagulho|trem|parada|programinha|joguinho|programa|aplicativo|app|site) (?:la |ali )?(?:de|do|da|que|pra|para|em que|onde|dos|das) .{3,}") && !Regex.IsMatch(frase ?? "", @",\s*(?:o|a|no|na)\s+\S+(?:\s\S+)?\W*$", RegexOptions.IgnoreCase)) return A("desconhecido", frase); // descreveu em vez de dizer o nome: a IA descobre qual é
          if (Regex.IsMatch(v, @"^(?:clica|clique|aperta|aperte|entra|toca|seleciona) (?:ali|aqui|la|nisso|nesse|nessa|naquele|naquela|nesse ai|ai) (?:pra|para|de|do|da|que|onde|em cima|embaixo)\b")) return A("desconhecido", frase); } // apontou sem dizer o nome: a IA olha a tela
        bool largou; string crua = frase; frase = Vida.Ouvido(Fio.Horas(Fio.Arruma(frase ?? "", out largou))); if (largou) return Tradutor.Lugar(crua) ?? A("fala", "Tudo bem, deixei como estava."); Acao fam = Rato.Entende(frase) ?? Boca.Entende(frase) ?? Anotar.Entende(frase) ?? Tradutor.Lugar(frase) ?? Lugar.Juntos(frase) ?? Gostos.Mudanca(frase) ?? (Lugar.NoYoutube() ? Assistindo.Entende(frase) ?? Lugar.Entende(frase) ?? Familias.Entende(frase) : Lugar.Entende(frase) ?? Assistindo.Entende(frase) ?? Familias.Entende(frase)); if (fam != null) return fam; // primeiro, em que programa ele está
        var junto = Regex.Match(frase ?? "", @"^\W*(?:(?:oi|olá|ola|ei|opa)\W+)?(?:[ií]ris\W+)?(?:bom dia|boa tarde|boa noite|(?:eu )?(?:já )?vou (?:dormir|deitar|me deitar))(?:\W+[ií]ris)?\W+(?:(?:e|então|entao)\W+)?(?<r>\w.{3,})$", RegexOptions.IgnoreCase); if (junto.Success && Papo.Cumprimento(frase) == null) { Acao depois = Pedido(junto.Groups["r"].Value); if (!Regex.IsMatch(depois.Tipo, "^(desconhecido|nao-achei|precisa-claude|nada)$")) return depois; } // "boa noite, abre o Spotify": atende o pedido
        Acao oi = Papo.Cumprimento(frase) ?? Tradutor.Entende(frase) ?? Vida.Entende(frase) ?? Tocador.Entende(frase) ?? Clima.Entende(frase) ?? Geral.Entende(frase) ?? Carteiro.Entende(frase) ?? Pesquisador.Entende(frase); if (oi == null && Youtube.PedeUm(Limpa(frase))) oi = A("video-escolhe", "", 0, Dados.PodeVerYoutube ? null : "Posso ver seu histórico do YouTube no Chrome, para escolher pelo seu gosto?"); if (oi == null && Youtube.PedeLista(Limpa(frase))) oi = A("videos", "", Youtube.Quantos(Limpa(frase)), Dados.PodeVerYoutube ? null : "Posso ver seu histórico do YouTube no Chrome?"); if (oi != null) return oi; string papo = Papo.Tipo(frase); if (papo == "grave") return A("fala", Papo.Ajuda); if (papo == "sentir" || papo == "fundo" || papo == "leve") return A("desconhecido", frase); // conversa: quem responde é a cabeça, não uma palavra solta da lista ("barulho" na pergunta da floresta abaixava o volume)
        string f = Comando.Direto(Jeito.Prepara(frase)); if (Limpa(f) == "" || Regex.IsMatch(Limpa(frase), @"^nao( nao)+$")) return Basico(frase);
        Acao r = Escrita.Entende(f) ?? Desenho.Entende(f) ?? Comando.EmSequencia(f) ?? Antecipacao.Ajusta(f) ?? Basico(f);
        if (r.Tipo == "desconhecido" && papo == "" && Limpa(f).Split(' ').Length <= 2) { Acao so = Basico("abre o " + f); if (so.Tipo == "site" || so.Tipo == "site-sem-app" || so.Tipo == "app" && AchaApp(f) != null) r = so; } // disse só o nome: “Figma!”
        if (r is Varios && Regex.IsMatch(Limpa(f), @"\b(?:soma|some|preenche|renomeia|desenha|formata)\b")) r = Comando.NoPrograma(f) ?? r; // trabalho dentro do programa é do agente
        return Raciocinio.Problema(frase) && Regex.IsMatch(r.Tipo, "^(hora|data|dias|conta|varios|spotify|tempo|foco|volume|site|app|lembretes)$") ? A("desconhecido", frase) : r; // "…começando às 9, que horas termina a última?" é problema para pensar, não a hora de agora
    }
    internal static Acao Basico(string frase)
    {
        frase = Arruma(Jeito.Prepara(frase)); Acao jt = Jeito.Pedido(frase); if (jt != null) return jt; string lf = Limpa(frase); var gc = Regex.Match(lf, @"^(?:sera que )?(?:eu )?(?:vou |vai )?(?:precis[oa]r?|levo|levar|pego|pegar) (?:de |levar |do )*(?:o |um )?guarda.chuva\b(.*)$"); if (gc.Success) return Basico("vai chover " + (gc.Groups[1].Value.Trim() == "" ? "hoje" : gc.Groups[1].Value.Trim())); if (Regex.IsMatch(lf, @"\b(?:som|volume)\b.*\bpela metade$")) try { return A("volume", "", (int)Math.Round(Som.Volume * 50)); } catch (Exception) { }
        var som = Regex.Match(lf, @"^(?:(?<b>abaixa|abaixe|diminui|diminua)|(?<b>desce|desca)(?= o)|(?<c>sobe|suba)(?= o))(?: o (?:volume|som)(?: d[aeo] \w+)?)?(?: (?:so|mais|um|pouco|pouquinho|bem|muito|ai))*$"); if (som.Success) return A("volume-passo", "", (som.Groups["b"].Success ? -1 : 1) * (Regex.IsMatch(lf, @"\b(bem|muito)\b") ? 25 : 10));
        jt = Desenho.Entende(frase) ?? Rolagem.Entende(lf) ?? Comando.Janela(lf) ?? Comando.Teclas(lf) ?? Comando.PastaNova(frase, lf); if (jt != null) return jt; // o jeito dele falar (Jeito.cs) e criar planilha/documento (Criar.cs)
        Acao cv = Conversa(frase); if (cv != null) return cv;
        Acao ck = Opcao.Entende(frase) ?? Clica.Entende(frase); if (ck != null) return ck;
        string pedidoTela = Limpa(frase);
        if (Regex.IsMatch(pedidoTela, @"^(?:iris )?(?:abre|abra|mostra|entra|vai)(?: na| a| pra)? biblioteca (?:da|do|na|no) steam$"))
            return A("steam-biblioteca", "Biblioteca");
        var controle = Regex.Match(pedidoTela, @"^(?:iris )?(?:abre|abra|entra|vai|aperta)(?: na| no| a| o)? (?:aba|menu|botao|opcao) (?:de |do |da )?(.+?)(?: na tela)?$");
        if (controle.Success) return A("tela-clicar", controle.Groups[1].Value);
        var vai = Regex.Match(Limpa(frase), @"^(vai|va|entra|entre|ir)( ai)? (no|na|pro|pra|para o|para a) (?<r>(primeiro|segundo|terceiro|quarto|quinto|sexto|setimo|oitavo|nono|decimo|ultimo|penultimo|\d+).*)$"); // "vai no terceiro vídeo"
        if (vai.Success) { ck = Clica.Entende("clica no " + vai.Groups["r"].Value); if (ck != null) return ck; } Acao zp = Zap(frase); if (zp != null) return zp;
        // 20/12/2026: clicar em qualquer controle da janela da frente pelo nome ("clica em salvar", "clica duas vezes na pasta fotos", "botão direito no arquivo")
        var tc = Regex.Match(Limpa(frase), @"^(?:(?:iris|por favor|pode) )*(?<v>clica|clique|clicar|seleciona|selecione)(?<d> duas vezes| com o botao direito)? (?:em cima d[oa] |no |na |nos |nas |em |sobre |o |a )?(?:botao |link |opcao |aba |menu |icone |item )?(?:de |do |da )?(?<x>.{2,})$");
        if (tc.Success && !Regex.IsMatch(tc.Groups["x"].Value, @"^(primeir|segund|terceir|quart|quint|sext|setim|oitav|non|decim|ultim|penultim|\d)")) return A("tela-clicar", Original(frase, tc.Groups["x"].Value), tc.Groups["d"].Value.Contains("duas") ? 2 : tc.Groups["d"].Value.Contains("direito") ? -1 : 1);
        var dm = Regex.Match(Limpa(frase), @"\b(coloca|coloque|poe|bota|adiciona|fixa|prende|tira|tire|remove)\b (o |a )?(.+?) (na|no|em|da|do) (minha )?(barrinha|doca|barra de tarefas|barra de apps|barra)\b");
        if (dm.Success) return A(Regex.IsMatch(dm.Groups[1].Value, "^(tir|remove)") ? "doca-menos" : "doca-mais", dm.Groups[3].Value);
        dm = Regex.Match(Limpa(frase), @"^(?:iris |por favor |pode |quero |eu quero )*(?:desinstala|desinstale|desinstalar|remove|remova|remover) (?:o |a )?(?:programa |aplicativo |app |jogo )?(.+?)( do (?:meu )?(?:computador|pc))?$"); if (dm.Success && !Regex.IsMatch(dm.Groups[1].Value, @"^(os |as |meus? )?(lembrete|alarme|aviso|compromisso|prazo)|^(um|algum|uns) ")) return A("desinstalar", dm.Groups[1].Value, 0, "?");
        Acao al = Agenda.Entende(frase); if (al != null) return al; Acao h = Tem(Habilidades.Igual(frase)); if (h != null) return h;
        Acao a = Entende(frase); if (a.Tipo == "spotify" && Regex.IsMatch(a.Alvo, "^outra( musica| faixa)?( ai)?$")) return A("proxima"); if (a.Tipo == "fechar") { bool cf; Acao fc = Nomes.Abre(a.Alvo, out cf); if (fc != null && cf && !Telas.Lista().Any(w => Limpa(w.Programa) == a.Alvo)) a.Alvo = Limpa(Nomes.Bonito(fc, a.Alvo)); return a; }
        Acao pelosom = null; bool certo = true; if (a.Tipo == "nao-achei") { pelosom = Nomes.Abre(a.Alvo, out certo); if (pelosom != null && certo) return pelosom; } // nome mal ouvido
        if (a.Tipo != "desconhecido" && a.Tipo != "nao-achei") return a;
        string c = Regex.Replace(Limpa(frase), @"^((iris|oi|ei|olha|entao|e ai|o|por favor|voce pode|voce consegue|sera que|da pra|da para|pode|eu quero que voce|eu queria que voce|quero que voce|eu quero|eu queria|quero|queria|me)\s+)+", ""); c = Regex.Replace(c, @"\s+(valeu|obrigad[oa]|por favor|ai)$", "");
        if (c != "" && c != Limpa(frase)) { Acao b = Entende(c); if (b.Tipo != "desconhecido" && b.Tipo != "nao-achei" && b.Tipo != "nada") return b; }
        Acao fim = Tem(Habilidades.Parecida(frase)) ?? Sentido.Procura(frase) ?? a;
        if (fim.Tipo == "nao-achei" || fim.Tipo == "desconhecido" || fim.Tipo == "precisa-claude") { Acao dentro = Comando.NoPrograma(frase); if (dentro != null) return dentro; }
        if (fim.Tipo == "nao-achei" && pelosom != null) { string nb = Nomes.Bonito(pelosom, a.Alvo); pelosom.Pergunta = "Você quis dizer " + nb + "?"; return pelosom; }
        return fim.Tipo == "nao-achei" ? SemApp(fim) : fim; // sem o programa instalado, abre o site dele
    }
    public static Acao SemApp(Acao a) { if (a == null || a.Tipo != "nao-achei") return a; string w = NaWeb(a.Alvo); return w == null ? a : A("site-sem-app", w + "|" + Nome(a.Alvo));
    }

    // Programas que têm versão no navegador. Primeiro os sites da lista de habilidades ("abre o X no navegador"), depois estes.
    static readonly Dictionary<string, string> Web = new Dictionary<string, string> {
        { "photoshop", "photoshop.adobe.com" }, { "lightroom", "lightroom.adobe.com" }, { "adobe express", "new.express.adobe.com" }, { "acrobat", "acrobat.adobe.com" },
        { "word", "office.com/launch/word" }, { "excel", "office.com/launch/excel" }, { "powerpoint", "office.com/launch/powerpoint" }, { "power point", "office.com/launch/powerpoint" }, { "office", "office.com" }, { "onenote", "onenote.com" },
        { "vs code", "vscode.dev" }, { "vscode", "vscode.dev" }, { "visual studio code", "vscode.dev" }, { "github desktop", "github.com" }, { "git hub", "github.com" },
        { "telegram", "web.telegram.org" }, { "whatsapp", "web.whatsapp.com" }, { "zap", "web.whatsapp.com" }, { "discord", "discord.com/app" }, { "skype", "web.skype.com" },
        { "chatgpt", "chatgpt.com" }, { "chat gpt", "chatgpt.com" }, { "claude", "claude.ai" }, { "gemini", "gemini.google.com" }, { "copilot", "copilot.microsoft.com" },
        { "capcut", "capcut.com/editor" }, { "photopea", "photopea.com" }, { "miro", "miro.com/app" }, { "postman", "web.postman.co" }, { "draw io", "app.diagrams.net" }, { "drawio", "app.diagrams.net" },
        { "amazon prime", "primevideo.com" }, { "prime video", "primevideo.com" }, { "disney", "disneyplus.com" }, { "deezer", "deezer.com" }, { "tidal", "listen.tidal.com" }, { "apple music", "music.apple.com" },
        { "steam", "store.steampowered.com" }, { "epic games", "store.epicgames.com" }, { "xbox", "xbox.com/play" }, { "roblox", "roblox.com" }, { "minecraft", "minecraft.net" } };
    public static IEnumerable<string> NomesDaWeb { get { return Web.Keys; } }
    public static string NaWeb(string x)
    {
        string k = Limpa(Regex.Replace(x ?? "", @"\b(app|aplicativo|programa|do|da|no|na)\b", " "));
        if (k == "") return null;
        foreach (var h in Habilidades.Todas) if (h.faz == "site" && h.id.EndsWith(" no navegador") && Limpa(h.id.Substring(5, h.id.Length - 5 - 13)) == k) return h.alvo;
        string w; return Web.TryGetValue(k, out w) ? w : null;
    }
    public static string Nome(string x) { var c = System.Globalization.CultureInfo.GetCultureInfo("pt-BR").TextInfo; return c.ToTitleCase(x ?? ""); }
    static Acao Tem(Acao h) { if (h == null || h.Tipo != "app") return h; App p = AchaApp(Limpa(h.Alvo)); if (p == null) return null; h.Alvo = p.Nome; return h; }
    public static List<string> NomesParaFalar()
    {
        return Dados.Projetos.Keys.Concat(Apelidos.Keys).Concat(new[] { "downloads", "documentos", "imagens", "arquivos", "YouTube", "YouTube Music", "YouTube Studio", "WhatsApp", "Spotify", "Chat GPT", "Google Drive", "GitHub", "Gmail" }).Concat(Apps.Select(x => x.Nome)).Select(x => Regex.Replace(x, @"[^\p{L}\p{N}\.\+ -]", " ").Trim()).Where(x => x.Length > 1 && x.Length < 42 && Regex.IsMatch(x, @"\p{L}")).Distinct(StringComparer.OrdinalIgnoreCase).Take(400).ToList();
    }

    public static Acao Entende(string frase)
    {
        string f = Limpa(frase);
        f = Regex.Replace(f, @"^(ei |oi |ok |o )?([ií]ris|claude)\b ?", ""); f = Regex.Replace(f, @"\b(por favor|pra mim|para mim|ai pra mim|agora)\b", ""); f = Regex.Replace(f, @"\s+", " ").Trim();
        Match m;
        if (f == "") return A("nada");
        Acao gosto = Gostos.Entende(f, frase); if (gosto != null) return gosto; // o que ele gosta e não gosta: Gostos.cs
        if (Regex.IsMatch(f, @"\b(minhas (musicas )?mais (ouvidas|escutadas|tocadas|repetidas)|(musicas|as) que eu mais (ouco|escuto|repito|ouvi|escutei|repeti|toco|curto|gosto))\b")) return A("spotify-top");
        if (Regex.IsMatch(f, @"^((pula|pule|pular|passa|passe|tira|tire|skipa|skip)( ai)?( o| a| os| as| esse| essa| esses| essas| este| esta)? (anuncios?|propagandas?|comerciais|comercial|ads?)( do youtube| do video| ai)?|(skip|pular)( ad)?)$")) return A("pular-anuncio");
        if (Regex.IsMatch(f, @"^(desliga|desativa|tira) (a )?conversa continua$|^(para|pare|parar) de (continuar|ficar) (me )?(ouvindo|escutando)( depois( de responder)?)?$|^nao (precisa )?(continuar|ficar) (me )?(ouvindo|escutando)( depois( de responder)?)?$")) return A("seguir-off");
        if (Regex.IsMatch(f, @"^(liga|ativa|volta) (a )?conversa continua$|^(pode )?(continuar|ficar) (me )?(ouvindo|escutando) depois( de responder)?$")) return A("seguir-on");
        if (Regex.IsMatch(f, @"^((voce )?(pode )?(para|pare|parar) de (me )?(ouvir|escutar)( o tempo todo| meu nome)?|nao (precisa|quero que voce) (me )?(ouvir|escutar)( o tempo todo)?|desliga o chamado( pelo nome)?|nao atende (mais )?pelo nome)$")) return A("nome-off");
        if (Regex.IsMatch(f, @"^((pode|volta a|voltar a) (me )?(ouvir|escutar)( de novo)?( o tempo todo)?|liga o chamado( pelo nome)?|(atende|me atende) (quando eu )?(te )?(chamar )?pelo nome)$")) return A("nome-on");
        if (Regex.IsMatch(f, @"^(usa|use|usar|pega|pegue|volta a usar) (a )?(minha )?(localizacao|localizacao atual|cidade pela localizacao)$|^minha cidade (e |pela )?(a )?(minha )?localizacao$")) return A("cidade-auto");
        // memória de longo prazo: guardar, ver, esquecer, e o que a gente conversou. Vem antes do anotar porque "lembra que…" e "anota na memória…" começam igual.
        if (Regex.IsMatch(f, @"^(esquece|esqueca|apaga|apague|limpa|limpe|zera|zere|reseta)( toda| tudo)?( a)? (sua )?memoria( toda| inteira)?$|^(esquece|esqueca) tudo( (o )?que (eu )?(te )?(disse|falei|contei))?( sobre mim)?$|^apaga tudo (o )?que voce (sabe|lembra) (de|sobre) mim$")) return A("memoria-apaga", "", 0, "Apago tudo o que eu lembro de você e das nossas conversas? Não dá para desfazer.");
        if ((m = Regex.Match(f, @"^(esquece|esqueca|apaga|apague|tira|remove)( isso| ai)? da (sua )?memoria( que)?:? (?<t>.+)$")).Success || (m = Regex.Match(f, @"^(esquece|esqueca|apaga|apague|tira|remove) (?<t>.+?) da (sua )?memoria$")).Success
            || (m = Regex.Match(f, @"^(esquece|esqueca|pode esquecer) (que|o que eu (te )?(disse|falei|contei) (sobre|de|que)|aquilo (sobre|de|que)|aquela (historia|coisa) (de|sobre|que)) (?<t>.+)$")).Success) return A("memoria-esquece", m.Groups["t"].Value);
        if (Regex.IsMatch(f, @"^(o que|que|quais coisas) (e que )?voce (lembra|guardou|tem guardado|memorizou|anotou)( (de|sobre) mim)?$|^(o que|que) (e que )?voce sabe (de|sobre) mim$|^(me )?(mostra|mostre|abre|lista|ve|ver)( a| o que tem na)? (sua )?memoria$|^(o que|que) tem na (sua )?memoria$|^sua memoria$")) return A("memoria-lista");
        if ((m = Regex.Match(f, @"^((voce )?lembra )?(sobre o que|do que|o que|que) (e que )?(a gente|nos|eu e voce) (conversou|conversamos|falou|falamos|estava falando|tava falando|estavamos falando)( (?<q>hoje|ontem|anteontem|essa semana|nessa semana|esta semana|na semana passada|semana passada))?$")).Success
            || (m = Regex.Match(f, @"^(o que|que) (e que )?eu (te )?(pedi|falei|disse|perguntei)( pra voce| para voce)? (?<q>hoje|ontem|anteontem|essa semana|nessa semana|esta semana|na semana passada|semana passada)$")).Success) return A("memoria-conversas", m.Groups["q"].Value);
        if (Regex.IsMatch(f, @"^(nao (precisa )?(guarda|guarde|guardar|grava|grave|gravar|salva|salve|salvar)|para de (guardar|gravar|salvar)|pare de (guardar|gravar|salvar))( mais)? (as )?(nossas )?conversas$")) return A("memoria-off");
        if (Regex.IsMatch(f, @"^(pode |volta a |voltar a )?(guardar|gravar|salvar|guarda|grava) (as )?(nossas )?conversas( de novo)?$")) return A("memoria-on");
        if (Regex.IsMatch(f, @"^(lembra|lembre|lembrar|nao esquece|nao esqueca|memoriza|memorize|grava|grave|guarda|guarde|salva|salve)( isso)?( na (sua )?memoria)? que (?<t>.+)$|^(guarda|guarde|grava|grave|anota|anote|salva|salve|coloca|bota|poe|registra)( isso| ai| ai isso)? na (sua )?memoria:?( que)? .+$")
            && !Regex.IsMatch(f, @"\b(tenho|preciso|precisamos|devo|temos|vou ter) (que|de)\b|\b(amanha|hoje|depois|daqui|segunda|terca|quarta|quinta|sexta|sabado|domingo|as \d|meio dia|meia noite)\b"))
        {
            string t = Regex.Replace(frase.Trim(), @"^.*?\b(que|mem[oó]ria)\b[\s,:]*", "", RegexOptions.IgnoreCase); t = Regex.Replace(t, @"^(que\b)[\s,:]*", "", RegexOptions.IgnoreCase).Trim().TrimEnd('.', '!', ' ');
            return t == "" ? A("nada") : A("memoria-guarda", char.ToUpper(t[0]) + t.Substring(1));
        }
        // "eu odeio pagode", "eu adoro lo-fi", "eu prefiro café sem açúcar": um gosto dito por ele vira memória (a IA pequena às vezes tocava o que ele disse que odeia)
        if (Regex.IsMatch(f, @"^eu (odeio|detesto|nao gosto( muito)? de|nao suporto|nao curto|amo|adoro|gosto (muito |demais )?de|curto muito|prefiro|sou fa de|sou alergico a) \S+")
            && !Regex.IsMatch(f, @"\b(canal|canais|video|videos|youtube|isso|disso|desse|dessa|deste|desta|esse|essa|este|esta|voce|te|toca|toque|tocar|abre|abra|abrir|coloca|bota|poe|pesquisa|procura|mostra|faz|faca|liga|quando|que voce|se voce)\b"))
        {
            string g = Regex.Replace(frase.Trim(), @"^\s*((ei|oi|ok|ô)[\s,]+)?(([ií]ris|claude)[\s,]+)?", "", RegexOptions.IgnoreCase).TrimEnd('.', '!', ' ');
            return A("memoria-guarda", char.ToUpper(g[0]) + g.Substring(1));
        }
        // ---------- aprendidas em 20/12/2026 (Mais.cs) ----------
        // navegador
        if (Regex.IsMatch(f, @"^((desce|desca|descer)( a pagina| a tela)?( mais| um pouco| mais um pouco| pra baixo| para baixo)*|(rola|role|rolar|scrolla)( a pagina| a tela)?( pra baixo| para baixo)?( mais| um pouco)*)$")) return A("nav", "desce", Regex.IsMatch(f, @"\bmais\b") ? 2 : 1);
        if (Regex.IsMatch(f, @"^((sobe|suba|subir)( a pagina| a tela)?( mais| um pouco| mais um pouco| pra cima| para cima)*|(rola|role|rolar|scrolla)( a pagina| a tela)?( pra cima| para cima)( mais| um pouco)*)$")) return A("nav", "sobe", Regex.IsMatch(f, @"\bmais\b") ? 2 : 1);
        if (Regex.IsMatch(f, @"^(vai|volta|sobe)( pro| para o| ao| la pro| la no) (topo|inicio|comeco)( da pagina)?$")) return A("nav", "topo");
        if (Regex.IsMatch(f, @"^(vai|desce)( pro| para o| ao| ate o| la pro| la no) (fim|final|rodape)( da pagina)?$|^vai (pra|para a) parte de baixo( da pagina)?$")) return A("nav", "fim"); if (Regex.IsMatch(f, @"^vai (pra|para a) parte de cima( da pagina)?$")) return A("nav", "topo");
        if (Regex.IsMatch(f, @"^((volta|voltar|volte)( a| pra| para a| uma| pra uma)? pagina( anterior)?|pagina anterior|(volta|voltar|volte) (no|do) navegador|(volta|voltar|volte) (pra|para) (a )?pagina anterior)$")) return A("nav", "voltar", 1);
        if (Regex.IsMatch(f, @"^((avanca|avancar|avance)( a| uma)? pagina|pagina seguinte|(avanca|avancar|avance) (no|do) navegador)$")) return A("nav", "avancar");
        if (Regex.IsMatch(f, @"^((recarrega|recarregue|recarregar|atualiza|atualize|atualizar)( a| essa| esta)? (pagina|aba|guia|site)|(recarrega|recarregue|da um f5|da f5|aperta f5|f5)( na pagina| ai)?)$")) return A("nav", "recarregar");
        if (Regex.IsMatch(f, @"^(abre|abra|abrir|cria|crie)( uma)? (nova aba|aba nova|nova guia|guia nova)( no navegador| no chrome)?$")) return A("nav", "nova-aba");
        if (Regex.IsMatch(f, @"^(fecha|feche|fechar)( essa| esta| a)? (aba|guia)( atual| do navegador| do chrome)?$")) return A("nav", "fecha-aba");
        if (Regex.IsMatch(f, @"^((vai|muda|passa|troca)( pra| para)( a)? )?(proxima|outra) (aba|guia)$")) return A("nav", "proxima-aba", 1);
        if (Regex.IsMatch(f, @"^((vai|volta|muda|passa|troca)( pra| para)( a)? )?(aba|guia) anterior$")) return A("nav", "aba-anterior", 1);
        if (Regex.IsMatch(f, @"^(reabre|reabra|reabrir|abre de novo|volta)( a)? (aba|guia)( que eu fechei| fechada| que fechou)$")) return A("nav", "reabre-aba");
        if (Regex.IsMatch(f, @"^((aumenta|aumente|da|mais)( o| um)? zoom( na pagina)?|zoom (mais|maior)|(aumenta|aumente) (a )?(letra|fonte)( da pagina)?)$")) return A("nav", "zoom-mais");
        if (Regex.IsMatch(f, @"^((diminui|diminua|tira|menos)( o)? zoom( da pagina)?|zoom (menos|menor)|(diminui|diminua) (a )?(letra|fonte)( da pagina)?)$")) return A("nav", "zoom-menos");
        if (Regex.IsMatch(f, @"^((poe|coloca|bota|deixa)( a pagina| o navegador)? (em|na) )?tela cheia( no navegador)?$")) return A("nav", "tela-cheia");
        // YouTube
        if ((m = Regex.Match(f, @"^(pesquisa|pesquise|procura|procure|busca|busque|acha|ache)( por)? (?<t>.+?) no youtube$")).Success || (m = Regex.Match(f, @"^(pesquisa|pesquise|procura|procure|busca|busque) no youtube( por)? (?<t>.+)$")).Success) return A("youtube-busca", Original(frase, m.Groups["t"].Value), 0);
        if ((m = Regex.Match(f, @"^(toca|toque|tocar|coloca|bota|poe|abre|abra|assistir|quero ver|quero assistir)( o| a| um| uma)?( video| clipe)?( d[oae])? (?<t>.+?) no youtube$")).Success) return A("youtube-busca", Original(frase, m.Groups["t"].Value), 1);
        // previsão: amanhã, um dia da semana, a semana toda
        if (Regex.IsMatch(f, @"^((qual (e )?)?(a )?previsao( do tempo)?( da| pra| para a| dessa| desta| na| pros proximos dias| dos proximos dias)( semana)?|como (vai ser|vai ficar|fica|esta|ta) o (tempo|clima) (essa|esta|nessa|na|da|nesta) semana|(o )?(tempo|clima) (da|na|essa|dessa|nesta) semana|vai chover (essa|esta|nessa|nesta|na) semana|previsao (pra|para|da) semana|previsao dos proximos (dias|7 dias|sete dias))$")) return A("previsao", "semana");
        if ((m = Regex.Match(f, @"\b(?<q>depois de amanha|amanha|domingo|segunda|terca|quarta|quinta|sexta|sabado)\b")).Success && Regex.IsMatch(f, @"\b(chover|chove|chuva|tempo|clima|previsao|frio|calor|quente|sol|temperatura|esfriar|esquentar)\b") && f.Split(' ').Length <= 12 && !Regex.IsMatch(f, @"\b(lembra|lembre|avisa|avise|anota|anote|marca|agenda)\b"))
            return A("previsao", m.Groups["q"].Value);
        // achar arquivos
        if ((m = Regex.Match(f, @"^(cade|onde (esta|ta|fica|foi parar|eu (salvei|baixei|coloquei|deixei|guardei))) (?<t>.+)$")).Success && !Regex.IsMatch(f, @"\b(voce|iris|mouse|cursor|janelas?|telas?|abas?|coisas|programas?|aplicativos?|apps?|abert[oa]s?|usando)\b")) return A("achar", m.Groups["t"].Value);
        if ((m = Regex.Match(f, @"^(acha|ache|achar|encontra|encontre|encontrar|procura|procure|busca|busque)( pra mim)?( o| a| os| as| meu| minha| meus| minhas| aquele| aquela| aqueles| aquelas| um| uma)+ (?<t>(arquivos?|pdfs?|planilhas?|documentos?|fotos?|imagens?|prints?|videos?|apresentacoes|apresentacao|slides?|musicas?|zip|instalador)\b.*)$")).Success) return A("achar", m.Groups["t"].Value);
        if ((m = Regex.Match(f, @"^(acha|ache|achar|encontra|encontre|encontrar) (?<t>.+)$")).Success && Regex.IsMatch(f, @"\b(arquivos?|pdfs?|planilhas?|documentos?|fotos?|imagens?|prints?|apresentacao|slides?|zip)\b")) return A("achar", m.Groups["t"].Value);
        // mensagem e e-mail (ficam escritos; ele envia)
        if ((m = Regex.Match(f, @"^(manda|mande|mandar|envia|envie|enviar|escreve|escreva|escrever)( uma| um)? (e-mail|email|e mail)( (pro|pra|para|pros|pras) (?<p>.+?))?( (sobre|com o assunto) (?<s>.+?))?( (dizendo|falando|que|com o texto|com|escrito|perguntando) (?<t>.+))?$")).Success)
            return A("email", Original(frase, m.Groups["p"].Value) + "|" + Original(frase, m.Groups["s"].Value) + "|" + Original(frase, Regex.Replace(m.Groups["t"].Value, "^que ", "")));
        if ((m = Regex.Match(f, @"^(manda|mande|mandar|envia|envie|enviar|escreve|escreva|escrever)( uma| um)? (mensagem|msg|mensagenzinha|zap|whats|whatsapp|recado)( no whatsapp| no zap| pelo whatsapp| pelo zap)?( (pro|pra|para|pros|pras) (?<p>.+?))?( (dizendo|falando|que|escrito|com o texto|perguntando) (?<t>.+))?$")).Success)
            return A("mensagem", Original(frase, m.Groups["p"].Value) + "|" + Original(frase, Regex.Replace(m.Groups["t"].Value, "^que ", "")));
        // ditar no campo aberto
        if (Regex.IsMatch(f, @"^(escreve|escreva|escrever|digita|digite|digitar)( ai| aqui| pra mim| isso)? \S"))
        {
            string t = Regex.Replace(frase.Trim(), @"^\s*((ei|oi|ok|ô)[\s,]+)?(([ií]ris)[\s,]+)?(escreve|escreva|escrever|digita|digite|digitar)\b[\s,]*((aí|ai|aqui|pra mim|isso)\b)?[\s,:]*", "", RegexOptions.IgnoreCase).Trim();
            if (t != "") return A("escrever", t);
        }
        // brilho do monitor
        if (Regex.IsMatch(f, @"\bbrilho\b") && !Regex.IsMatch(f, @"^(abre|abra|configura|ajusta)\b"))
        {
            m = Regex.Match(f, @"\b(?<n>\d{1,3})( ?%| por cento)?\b"); int n = m.Success ? int.Parse(m.Groups["n"].Value) : -1; if (Regex.IsMatch(f, @"\b(maximo|todo|tudo|cem)\b")) n = 100; else if (Regex.IsMatch(f, @"\bminimo\b")) n = 0; else if (Regex.IsMatch(f, @"\bmetade\b")) n = 50;
            if (Regex.IsMatch(f, @"^(qual|quanto|como)\b")) return A("brilho", "ver");
            if (Regex.IsMatch(f, @"\b(aumenta|aumente|sobe|suba|mais|clareia)\b") && !Regex.IsMatch(f, @"\b(pra|para|em|no) \d")) return A("brilho", "mais", Math.Max(0, n));
            if (Regex.IsMatch(f, @"\b(diminui|diminua|abaixa|abaixe|baixa|menos|escurece)\b") && !Regex.IsMatch(f, @"\b(pra|para|em|no) \d")) return A("brilho", "menos", Math.Max(0, n));
            if (n >= 0) return A("brilho", "por", Math.Min(100, n));
        }
        // Wi-Fi
        if (Regex.IsMatch(f, @"^(liga|ligue|ligar|ativa|ative|ativar|conecta)( o)? (wi-fi|wifi|wi fi)$")) return A("wifi-on");
        if (Regex.IsMatch(f, @"^(desliga|desligue|desligar|desativa|desative|desativar|desconecta)( o)? (wi-fi|wifi|wi fi)$")) return A("wifi-off", "", 0, "Desligar o Wi-Fi? Se a internet vier por ele, cai até você pedir para ligar.");
        // modo reunião: ela fica quieta (não atende pelo nome, não segue ouvindo, guarda os avisos para depois)
        if (Regex.IsMatch(f, @"^((liga|ativa|entra( no)?|coloca( no)?|poe( no)?) )?(o )?modo reuniao$|^(eu )?(entrei|to entrando|estou entrando|vou entrar|estou|to) (numa|em uma|em|na) (reuniao|call|chamada)( agora)?$")) return A("reuniao-on");
        if (Regex.IsMatch(f, @"^((desliga|desativa|sai do|tira do|termina o) )(o )?modo reuniao$|^(acabou|terminou|saí|sai|encerrou)( a)? (reuniao|call|chamada)$|^(a )?(reuniao|call|chamada) (acabou|terminou)$")) return A("reuniao-off");
        // anotar vem antes: o texto da tarefa pode conter qualquer palavra
        if (Regex.IsMatch(f, @"^(anota|anote|anotar|me lembra|me lembre|lembra|lembre|lembrar|nova tarefa|adiciona a tarefa|adiciona tarefa)\b"))
        {
            string t = Regex.Replace(frase.Trim(), @"^\s*((ei|oi|ok|ô)[\s,]+)?(([ií]ris|claude)[\s,]+)?(anota|anote|anotar|me lembra|me lembre|lembra|lembre|lembrar|nova tarefa|adiciona a tarefa|adiciona tarefa)\b[\s,:]*(aí|ai|de|que)?\b[\s,:]*", "", RegexOptions.IgnoreCase).TrimEnd('.', ' ');
            return t == "" ? A("nada") : A("tarefa", t);
        }
        if ((m = Regex.Match(frase.Trim(), @"^(?:[ií]ris[\s,]+)?(?:a )?(?:minha cidade é|minha cidade e|moro em|estou em)\s+(.+?)[.\s]*$", RegexOptions.IgnoreCase)).Success) return A("cidade", m.Groups[1].Value);
        if ((m = Regex.Match(f, @"\b(?<q>quente|calor\w*|abafad\w*|mormaco|torrando|fervendo|derretendo|solzao|sol (forte|de rachar)|frio\w*|gelad\w*|congelando|friaca|geada|chov\w+|chuv\w+|temporal|garoa\w*|tempestade|toro|ventando|vent\w*|seco|secura|ar seco|umidade)\b")).Success && f.Split(' ').Length >= 2 && f.Split(' ').Length <= 12
            && !Regex.IsMatch(f, @"\b(abre|abra|toca|toque|coloca|bota|poe|pesquisa|procura|busca|liga|desliga|mostra|fecha|anota|lembra|guarda|clica|manda|musica|musicas|som|sons|barulho|ruido|video|videos|filme|jogo|serie|livro|amanha|semana|depois|vai|vai chover|previsao|odeio|gosto|adoro|prefiro|ventilador|ar condicionado|geladeira|cerveja|computador|pc|notebook|celular|processador|placa|cpu|gpu|tela|bateria|carregador|agua|cafe|comida|cha|banho|chuveiro|refri|refrigerante|suco|leite|sopa|mao|maos|pe|pes|corpo|cabeca|testa|febre|garganta|quarto|casa|carro|motor)\b"))
        {
            string q = m.Groups["q"].Value; return A("tempo-papo", Regex.IsMatch(q, "^(quente|calor|abafad|mormaco|torrando|fervendo|derretendo|sol)") ? "quente" : Regex.IsMatch(q, "^(frio|gelad|congelando|friaca|geada)") ? "frio" : Regex.IsMatch(q, "^(chov|chuv|temporal|garoa|tempestade|toro)") ? "chuva" : Regex.IsMatch(q, "^vent") ? "vento" : "seco");
        }
        if (Regex.IsMatch(f, @"^(como (esta|ta) o (tempo|clima)|previsao do tempo|(qual|como) .*(temperatura|clima|previsao)|tempo hoje|vai chover|esta frio|esta quente)")) return A("tempo");
        if ((m = Regex.Match(f, @"^(bebi|tomei)( mais)?( um copo| uns| um)?( de)?( agua)?( (\d{2,4}))?( ?ml)?( de agua)?$")).Success) return A("agua", "", m.Groups[7].Success ? int.Parse(m.Groups[7].Value) : 200);
        if (Regex.IsMatch(f, @"^((abre|abra|abrir|entra no|liga|ativa|mostra) (o )?)?(modo )?(descanso|standby|espera)$")) return A("descanso");
        // o gosto dele nos vídeos recomendados
        if ((m = Regex.Match(f, @"^(eu )?(nao gostei|nao gosto|nao curto|nao curti|odeio|bloqueia|bloquear|bloqueie|esconde|esconder|tira|remove)( d[oa]| de| o)? (esse |este |desse |deste )?canal( d[oa]| de)?( (?<n>.+))?$")).Success
            || (m = Regex.Match(f, @"^(eu )?(nao quero|para de|pare de|nao precisa)( mais)?( ver| mostrar| me mostrar| recomendar| me recomendar)?( mais)? videos?( d[oa]| de)( canal( d[oa]| de)?)? (?<n>.+)$")).Success) return A("canal-nao", Original(frase, m.Groups["n"].Value));
        if ((m = Regex.Match(f, @"^(eu )?(gosto|gostei|curto|curti|adoro|amo)( muito)?( d[oa]| de| o)? (esse |este |desse |deste )?canal( d[oa]| de)?( (?<n>.+))?$")).Success
            || (m = Regex.Match(f, @"^(eu )?(quero|me mostra|mostra|recomenda|me recomenda)( mais)? videos?( d[oa]| de) canal( d[oa]| de)? (?<n>.+)$")).Success
            || (m = Regex.Match(f, @"^(eu )?quero mais videos( d[oa]) (?<n>.+)$")).Success
            || (m = Regex.Match(f, @"^(favorita|favoritar|salva|coloca|poe|bota)( o)? canal( d[oa]| de)? (?<n>.+?)( nos favoritos)?$")).Success) return A("canal-gosto", Original(frase, m.Groups["n"].Value));
        if ((m = Regex.Match(f, @"^(desbloqueia|desbloquear|desbloqueie|libera)( o)?( canal)?( d[oa]| de)? (?<n>.+)$")).Success || (m = Regex.Match(f, @"^(tira|remove)( o)?( canal)?( d[oa]| de)? (?<n>.+?) dos (meus )?(canais )?favoritos$")).Success) return A("canal-esquece", Original(frase, m.Groups["n"].Value));
        if (Regex.IsMatch(f, @"^(quais|qual)( sao)?( os)? (meus )?canais( favoritos| bloqueados| que eu (gosto|curto|bloqueei))?$")) return A("canal-lista");
        if ((!Regex.IsMatch(f, @"^(pesquis|procur|busc|anot)") || Youtube.PedeLista(f)) && f.Split(' ').Length <= 24 && (Regex.IsMatch(f, @"\b(recomend\w*|indica|indique|sugere|sugira|escolh\w+|mostra|mostre|separa|separe|me da|me de|lista|liste|listar|listasse|procur\w+|busc\w+|pesquis\w+|ach[ae])\b.*\bvideos?\b") || Regex.IsMatch(f, @"^(o )?que (eu )?(posso )?(assisto|assistir|ver no youtube)\b")))
        {
            // ele pediu "pelo menos 6, não somente 3": sem número, mostra 6; vai até 12
            return A("videos", "", Youtube.Quantos(f), Dados.PodeVerYoutube ? null : "Posso ver seu histórico do YouTube no Chrome?");
        }
        if (Regex.IsMatch(f, @"^((como (esta|ta|vai) )?(o )?meu dia|(me da |faz )?(o |um )?resumo( do (meu )?dia)?)$")) return A("resumo");
        if (Regex.IsMatch(f, @"^(me )?(mostra|mostre|mostrar|lista|liste|quero ver|ver|veja|quais|qual|que|o que)\b.*\b(aplicativos?|programas?|apps?|janelas?|telas?|coisas?)\b.*\b(ativ[oa]s?|abert[oa]s?|rodando|funcionando)\b( no momento| no (meu )?(computador|pc|windows))*$")
            || Regex.IsMatch(f, @"^((me )?(mostra|mostre|quero ver|ver) )?(tudo )?(o )?que (que )?(e que )?(esta|ta|estao|tao|tem) (rodando|abert[oa]s?|ativ[oa]s?|funcionando)( no momento| no (meu )?(computador|pc|windows))*$")
            || Regex.IsMatch(f, @"^((me )?(mostra|mostre|quero ver|ver) )?((as|os|todas as|todos os|minhas|meus) )*(janelas|telas|aplicativos|programas|apps)( (abert|ativ)[oa]s)?( no momento)?$")) return A("janelas");
        if (Regex.IsMatch(f, @"^(limpa|limpe|esvazia|esvazie) a prateleira$")) return A("prateleira-limpa");
        if (Regex.IsMatch(f, @"\b(foco|pomodoro|temporizador|timer)\b"))
        {
            if (Regex.IsMatch(f, @"^(para|pare|cancela|cancele|encerra|termina|tira)\b")) return A("foco-fim");
            if (Regex.IsMatch(f, @"\bmeia hora\b")) return A("foco", "", 30);
            var horas = Regex.Match(f, @"\b(uma|duas|\d{1,2}) horas?(?: (e meia)| e (\d{1,2})(?: minutos?)?)?$");
            if (horas.Success)
            {
                string h = horas.Groups[1].Value;
                int min = (h == "uma" ? 1 : h == "duas" ? 2 : int.Parse(h)) * 60;
                min += horas.Groups[2].Success ? 30 : horas.Groups[3].Success ? int.Parse(horas.Groups[3].Value) : 0;
                return A("foco", "", Math.Max(1, Math.Min(240, min)));
            }
            m = Regex.Match(f, @"\b(\d{1,3})\b"); int n = m.Success ? int.Parse(m.Value) : Dados.MinutosDeFoco; return A("foco", "", Math.Max(1, Math.Min(240, n)));
        }
        if (Regex.IsMatch(f, @"\b(volume|som|mudo|muta)\b") && !Regex.IsMatch(f, @"^(abre|abrir|abra|toca|toque|pesquisa)\b"))
        {
            if (Regex.IsMatch(f, @"^(?:(?:deixa|coloca|poe|bota|ajusta) )?(?:o )?(?:som|volume) (?:na |pela |em )?metade$")) return A("volume", "", 50);
            m = Regex.Match(f, @"\b(\d{1,3})\b");
            bool sobe = Regex.IsMatch(f, @"\b(aumenta|aumente|sobe|suba|mais alto)\b"), desce = Regex.IsMatch(f, @"\b(abaixa|abaixe|baixa|baixe|diminui|diminua|mais baixo)\b");
            bool passo = m.Success && (Regex.IsMatch(f, @"\bem \d") || Regex.IsMatch(frase, @"\d\s*(?:%|por\s+cento)|\b(?:mais|uns)\s+\d", RegexOptions.IgnoreCase) && !Regex.IsMatch(f, @"\b(?:pra|para|pro|ate|a) \d"));
            if ((sobe || desce) && (!m.Success || passo)) return A("volume-passo", "", (sobe ? 1 : -1) * (m.Success ? int.Parse(m.Value) : 10));
            if (m.Success) return A("volume", "", Math.Min(100, int.Parse(m.Value)));
            if (Regex.IsMatch(f, @"\b(mudo|muta|tira o som|sem som)\b")) return A("mudo");
        }
        if (Regex.IsMatch(f, @"^(monta|monte|montar|cria|crie|criar|faz|faca|gera|gere)\b.*\bplaylist\b")) return A("precisa-claude", "playlist");
        if (Regex.IsMatch(f, @"^(pausa|pause|pausar|para|pare)( a| o)?( musica| som| spotify)?$")) return A("pausar");
        if (Regex.IsMatch(f, @"^(proxima|pula|pule|passa|passe|avanca)\b( a| essa| esta)?( musica| faixa)?$")) return A("proxima");
        if (Regex.IsMatch(f, @"^((volta|volte)( a| uma| pra| para a)?( musica| faixa)( anterior)?|anterior|musica anterior)$")) return A("anterior");
        if (Regex.IsMatch(f, @"^(continua|continue|da play|play|toca|toque|tocar|solta|coloca|bota|poe)( a| uma| o)?( musica| som)?$")) return A("tocar");
        if ((m = Regex.Match(f, @"^(toca|toque|tocar|coloca|coloque|bota|bote|poe|escolhe|escolha|escolher)( ai)?( uma| um| a| o| as| os)? (.+)$")).Success)
        {
            string q = Regex.Replace(m.Groups[4].Value, @"\b(para|pra) eu\b", "para"); q = Regex.Replace(q, @" (no|do) spotify$", "");
            if (m.Groups[1].Value.StartsWith("escolh") && !Regex.IsMatch(q, @"\b(playlist|musica|album|som)\b")) return A("desconhecido", frase);
            if (Regex.IsMatch(q, @"\b(?:programas?|aplicativo|janela|tela|navegador|arquivo|pasta|aba|monitor|computador)\b")) return A("desconhecido", frase); // não é nome de música: a IA entende
            if (Regex.IsMatch(f, @"^(?:coloca|coloque|bota|bote|poe)\b") && Regex.IsMatch(q, @"^(?:mais|menos)\b|\b(?:nesse|nessa|neste|nesta|nisso|isso|aqui|ali)\b")) return A("desconhecido", frase);
            if (Regex.IsMatch(f, @"^(?:coloca|coloque|bota|bote|poe|ponha|passa|joga)\b") && Regex.IsMatch(q, @"\b(?:mesa|prato|pratos|copo|roupa|roupas|lixo|cama|chao|carro|geladeira|fogao|forno|armario|gaveta|bolsa|mochila|bolso|parede|cadeira|sofa|pia|panela|comida|jantar|almoco|cafe|casaco|sapato|cinto|chave|chaves|celular|varal|quintal|banheiro|cozinha|garagem)\b")) return A("desconhecido", frase); // "coloca o prato na mesa" não é música
            return A("spotify", q);
        }
        if (Regex.IsMatch(f, @"\bque horas\b|^horas$") && !Regex.IsMatch(f, @"\bque horas (?:voce|ele|ela|eu|eles|a gente|abre|fecha|passa|chega|vem|sai)\b")) return A("hora");
        if (Regex.IsMatch(f, @"^(tira|tire|faz|faca|captura|capture)?( um| uma| a)? ?(print|captura|tela|foto da tela)\b")) return A("print");
        if (Regex.IsMatch(f, @"^(bloqueia|bloqueie|bloquear|trava|trave)( o| a)?( computador| pc| tela)?$")) return A("bloquear");
        if (Regex.IsMatch(f, @"^(suspende|suspenda|suspender|coloca para dormir)( o)?( computador| pc)?$")) return A("suspender", "", 0, "Suspender o computador?");
        if ((m = Regex.Match(f, @"^(pesquisa|pesquise|pesquisar|procura|procure|busca|busque)( por| sobre| no google| na internet)* (.+)$")).Success) return A("pesquisar", m.Groups[3].Value);
        if ((m = Regex.Match(f, @"^(fecha|feche|fechar|encerra|encerre)( o| a| os| as)? (.+)$")).Success)
            return A("fechar", m.Groups[3].Value);
        if ((m = Regex.Match(f, @"^(abre|abra|abrir|inicia|inicie|entra no|entra na|vai para|mostra|mostre)( ai)?( o| a| os| as| meu| minha)* (.+)$")).Success)
        {
            string x = m.Groups[4].Value, p = AchaProjeto(x); if (p != null) return A("projeto", p);
            if (Regex.IsMatch(x, @"^(arquivos|explorador|explorador de arquivos|pastas)$")) return A("pasta", "");
            if (Regex.IsMatch(x, @"^(pasta )?(de |dos )?(downloads|documentos|imagens)$")) return A("pasta", Regex.Match(x, "downloads|documentos|imagens").Value);
            App a = AchaApp(x); if (a != null) return A("app", a.Nome);
            if (Regex.IsMatch(x, @"^[a-z0-9-]+(\.[a-z0-9-]+)+$")) return A("site", x);
            return A("nao-achei", x);
        }
        return A("desconhecido", frase);
    }

    static void Abre(string alvo, string args = null) { Process.Start(new ProcessStartInfo(alvo, args ?? "") { UseShellExecute = true }); }

    // Sites e pesquisas abrem sempre no Chrome (ele só usa o Chrome). Sem o Chrome, vai no navegador padrão.
    static string chrome;
    public static string Chrome
    {
        get
        {
            if (chrome != null) return chrome == "" ? null : chrome;
            var l = new List<string>(); foreach (var raiz in new[] { Environment.SpecialFolder.ProgramFiles, Environment.SpecialFolder.ProgramFilesX86, Environment.SpecialFolder.LocalApplicationData }) { string b = Environment.GetFolderPath(raiz); if (b != "") l.Add(Path.Combine(b, @"Google\Chrome\Application\chrome.exe")); }
            foreach (var chave in new[] { Microsoft.Win32.Registry.LocalMachine, Microsoft.Win32.Registry.CurrentUser }) try { using (var k = chave.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\chrome.exe")) if (k != null && k.GetValue("") is string) l.Add(((string)k.GetValue("")).Trim('"')); } catch (Exception) { }
            chrome = l.FirstOrDefault(File.Exists) ?? ""; return chrome == "" ? null : chrome;
        }
    }
    public static void Navega(string url) { string c = Chrome; if (c != null) Process.Start(new ProcessStartInfo(c, "\"" + url.Replace("\"", "%22") + "\"") { UseShellExecute = false }); else Abre(url); }

    // Faz a ação e devolve o que a Íris diz. Música e foco ficam na janela, que guarda esse estado.
    public static string Faz(Acao a)
    {
        switch (a.Tipo)
        {
            case "app": App p = Apps.First(x => x.Nome == a.Alvo); return Janelas.Abre(p);
            case "projeto":
                string d = Environment.ExpandEnvironmentVariables(Dados.Projetos[a.Alvo]); if (!Directory.Exists(d)) return "Não achei a pasta do " + a.Alvo + ".";
                string vs = new[] { Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\Microsoft VS Code\Code.exe"), Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Microsoft VS Code\Code.exe") }.FirstOrDefault(File.Exists);
                if (vs != null) Process.Start(new ProcessStartInfo(vs, "\"" + d + "\"") { UseShellExecute = false }); else Abre("explorer.exe", "\"" + d + "\"");
                return "Abrindo " + a.Alvo + ".";
            case "pasta":
                string u = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                string q = a.Alvo == "downloads" ? Path.Combine(u, "Downloads") : a.Alvo == "documentos" ? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) : a.Alvo == "imagens" ? Environment.GetFolderPath(Environment.SpecialFolder.MyPictures) : u;
                Abre("explorer.exe", "\"" + q + "\""); return "Aqui estão seus arquivos.";
            case "lembrete": return Agenda.Guarda(a);
            case "lembretes": return Agenda.Lista();
            case "lembrete-tira": return Agenda.Tira(a.Alvo);
            case "doca-mais": return Dados.ComBarrinha ? Doca.Poe(a.Alvo) : "A barrinha de apps está desligada.";
            case "doca-menos": return Dados.ComBarrinha ? Doca.Tira(a.Alvo) : "A barrinha de apps está desligada.";
            case "site-sem-app": { string[] sw = a.Alvo.Split('|'); Navega("https://" + sw[0]); return (sw.Length > 1 ? sw[1] : sw[0]) + " não está instalado, então abri o site no Chrome."; }
            case "site": Navega("https://" + a.Alvo); return "Abrindo " + a.Alvo + ".";
            case "nav": return Mais.Navegador(a.Alvo, a.Num);
            case "youtube-tela": return Capa.Faz(a.Alvo, a.Num);
            case "escrever-em": return Escrita.Faz(a.Alvo, a.Num == 1);
            case "figma-novo": case "figma-abre": case "desenhar": return Desenho.Faz(a);
            case "youtube-busca": return Mais.Youtube(a.Alvo, a.Num == 1);
            case "previsao": return Mais.Previsao(a.Alvo);
            case "achar": return Mais.Acha(a.Alvo);
            case "traducao": return Tradutor.Faz(a.Alvo);
            case "escrever": return Mais.Escreve(a.Alvo);
            case "galaxia-auto-off": Dados.NaoGalaxiaSozinha = true; Salva(); return "Combinado: só entro no modo galáxia quando você pedir.";
            case "galaxia-auto-on": Dados.NaoGalaxiaSozinha = false; Salva(); return "Combinado: depois de 10 minutos com o computador parado, entro no modo galáxia sozinha.";
            case "pular-auto-off": Dados.NaoPularSozinha = true; Salva(); return "Combinado: não pulo mais os anúncios sozinha. Se quiser, me pede “pula o anúncio”.";
            case "pular-auto-on": Dados.NaoPularSozinha = false; Salva(); return "Combinado: pulo os anúncios do YouTube sozinha assim que aparecer o “Pular”.";
            case "whatsapp-conversa": return Mais.Conversa(a.Alvo);
            case "mensagem": { string[] mp = (a.Alvo + "|").Split('|'); return Mais.Mensagem(mp[0], mp[1]); }
            case "email": { string[] ep = (a.Alvo + "||").Split('|'); return Mais.Email(ep[0], ep[1], ep[2]); }
            case "brilho": return Mais.Brilho(a.Alvo, a.Num);
            case "pesquisar": Navega("https://www.google.com/search?q=" + Uri.EscapeDataString(a.Alvo)); return "Pesquisando " + a.Alvo + ".";
            case "spotify": return Musica.TocaPedido(a.Alvo); case "spotify-item": return Musica.TocaDaTela(a.Alvo, a.Num); case "spotify-busca": return Musica.SoBusca(a.Alvo); // escolhe o resultado que combina com o pedido (Escolha.cs)
            case "spotify-top": return Musica.TocaMaisOuvidas();
            case "pasta-nova": return Comando.FazPasta(a.Alvo);
            case "janela-app": return Janelas.Faz(a);
            case "teclas": return Janelas.Teclas(a.Alvo);
            case "volume": if (!string.IsNullOrEmpty(a.Alvo)) return Tocador.Volume(a.Alvo, a.Num, false); Assunto.Mudou("som:", (int)Math.Round(Som.Volume * 100), a.Num); Som.Volume = a.Num / 100f; if (a.Num > 0 && Som.Mudo) Som.Mudo = false; return NoVolume(a.Num);
            case "volume-passo": if (!string.IsNullOrEmpty(a.Alvo)) return Tocador.Volume(a.Alvo, a.Num, true); int v0 = (int)Math.Round(Som.Volume * 100), v = Math.Max(0, Math.Min(100, v0 + Tocador.Passo(v0, a.Num))); Assunto.Mudou("som:", v0, v); Som.Volume = v / 100f; return NoVolume(v);
            case "mudo": if (!string.IsNullOrEmpty(a.Alvo)) return Tocador.Mudo(a.Alvo); Som.Mudo = a.Num == 1 ? true : a.Num == 2 ? false : !Som.Mudo; return Som.Mudo ? "Som desligado." : "Som ligado.";
            case "hora": return "São " + DateTime.Now.ToString("HH:mm") + ".";
            case "print": Abre("ms-screenclip:"); return "Escolha a área da tela.";
            case "bloquear": LockWorkStation(); return "Tela bloqueada.";
            case "suspender": SetSuspendState(false, false, false); return "Até já.";
            case "investiga": case "garimpo": case "base": case "programa": case "mundo": return "";
            case "programa-roda": return Programa.RodaUltimo();
            case "outra-ia": return Outras.Faz(a); case "cerebro": return Mapa.Mostra();
            case "adianta-on": case "adianta-off": case "aprendido-lista": case "aprendido-zera": return Aprende.Faz(a);
            case "tarefa": Dados.Tarefas.Insert(0, new Tarefa { Texto = a.Alvo }); Salva(); return "Anotado.";
            case "fechar":
                return Janelas.Fecha(a.Alvo);
            case "precisa-claude": return "Para montar playlists, ainda falta me ligar ao seu Spotify.";
            case "nao-achei": return "Não achei “" + a.Alvo + "” no computador.";
            case "cidade": return Tempo.Procura(a.Alvo);
            case "tempo": if (string.IsNullOrEmpty(Dados.Cidade)) return "Me diga sua cidade. Por exemplo: minha cidade é Recife."; Tempo.Atualiza(); return Tempo.Papo(a.Alvo);
            case "tempo-em": return Clima.Diz(a.Alvo); case "lugar-guarda": return Clima.Guarda(a.Alvo);
            case "hora-em": return Geral.HoraEm(a.Alvo, a.Num == 1); case "cambio": return Geral.Cambio(a.Alvo); case "distancia": return Geral.Distancia(a.Alvo); case "onde-fica": return Geral.OndeFica(a.Alvo); case "rota": return Geral.Mapa(a.Alvo, true); case "mapa": return Geral.Mapa(a.Alvo, false); case "lista": return Geral.FazLista(a.Alvo); case "pc": return Geral.FazPc(a.Alvo, a.Num); case "tarefa-lista": return Geral.Tarefas(); case "tarefa-feita": return Geral.Feita(a.Alvo); case "agenda-dia": return Agenda.NoDia(a.Alvo); case "lembrete-adia": return Agenda.Adia(a.Alvo);
            case "tempo-papo": if (string.IsNullOrEmpty(Dados.Cidade)) return "Me diga sua cidade. Por exemplo: minha cidade é Recife."; Tempo.Atualiza(); return Tempo.Papo(a.Alvo);
            case "resumo": return Resumo();
            case "agua": Bebe(a.Num); return "Hoje você já bebeu " + (Agua / 1000.0).ToString("0.0", new CultureInfo("pt-BR")) + " litro" + (Agua >= 2000 ? "s" : "") + ".";
            case "prateleira-limpa": Dados.Prateleira.Clear(); Salva(); return "Prateleira vazia. Os arquivos continuam onde estavam.";
            case "nada": return "";
            default: return "Isso eu ainda não sei fazer. Falta instalar a minha inteligência.";
        }
    }

    // Lê de volta o volume: só diz o número se ele mudou mesmo.
    static string NoVolume(int quer) { int tem = (int)Math.Round(Som.Volume * 100); return Math.Abs(tem - Math.Max(0, Math.Min(100, quer))) <= 2 ? "Volume em " + tem + "." : "Não consegui mudar o volume: continua em " + tem + "."; }
    static string Resumo()
    {
        var p = new List<string>(); if (!string.IsNullOrEmpty(Dados.Cidade)) { try { if ((DateTime.Now - Tempo.Quando).TotalMinutes > 15 || !Tempo.Tem) Tempo.Atualiza(); } catch (Exception) { } if (Tempo.Tem) p.Add(Tempo.Graus + "° e " + Tempo.Ceu.ToLower() + ", máxima de " + Tempo.Max + "°, chuva " + Tempo.Chuva + "%"); }
        string hj = Agenda.Hoje(); if (hj != null) p.Add(hj); var t = Dados.Tarefas.Where(x => !x.Feita).ToList(); p.Add(t.Count == 0 ? "nenhuma tarefa" : t.Count == 1 ? "1 tarefa: " + t[0].Texto : t.Count + " tarefas, a primeira é " + t[0].Texto);
        p.Add((Agua / 1000.0).ToString("0.0", new CultureInfo("pt-BR")) + " L de água"); string r = string.Join(". ", p.Select(x => char.ToUpper(x[0]) + x.Substring(1))) + "."; return r;
    }

    [DllImport("user32.dll")] static extern bool LockWorkStation();
    [DllImport("powrprof.dll")] static extern bool SetSuspendState(bool hibernar, bool forcar, bool semAcordar);
}

public static class Som
{
    [ComImport, Guid("BCDE0395-E52F-467C-8E3D-C4579291692E")] class Enumerador { }
    [Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IEnumerador { int f0(); [PreserveSig] int Padrao(int fluxo, int papel, out IAparelho a); }
    [Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAparelho { [PreserveSig] int Ativa(ref Guid id, int ctx, IntPtr p, [MarshalAs(UnmanagedType.IUnknown)] out object o); }
    [Guid("5CDF2C82-841E-4546-9722-0CF74078229A"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IVolume
    {
        int f0(); int f1(); int f2(); int f3();
        [PreserveSig] int SetVol(float v, ref Guid g); int f5(); [PreserveSig] int GetVol(out float v);
        int f7(); int f8(); int f9(); int f10();
        [PreserveSig] int SetMudo([MarshalAs(UnmanagedType.Bool)] bool m, ref Guid g); [PreserveSig] int GetMudo([MarshalAs(UnmanagedType.Bool)] out bool m);
    }
    [Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IMedidor { [PreserveSig] int Pico(out float p); }
    static IMedidor medidor; static DateTime medidoEm;
    // Só a altura do som do microfone (0 a 1), para a nuvenzinha. Fica em zero quando ninguém está ouvindo.
    public static double Microfone()
    {
        if (medidor == null || (DateTime.Now - medidoEm).TotalSeconds > 20) { IAparelho a; if (((IEnumerador)new Enumerador()).Padrao(1, 1, out a) != 0) return 0; Guid id = typeof(IMedidor).GUID; object o; if (a.Ativa(ref id, 23, IntPtr.Zero, out o) != 0) return 0; medidor = (IMedidor)o; medidoEm = DateTime.Now; }
        float p; return medidor.Pico(out p) == 0 ? p : 0;
    }
    static IMedidor saida; static DateTime saidaEm;
    // A altura do que o computador está tocando agora (0 a 1).
    public static double Saindo()
    {
        if (saida == null || (DateTime.Now - saidaEm).TotalSeconds > 20) { IAparelho a; if (((IEnumerador)new Enumerador()).Padrao(0, 1, out a) != 0) return 0; Guid id = typeof(IMedidor).GUID; object o; if (a.Ativa(ref id, 23, IntPtr.Zero, out o) != 0) return 0; saida = (IMedidor)o; saidaEm = DateTime.Now; }
        float p; return saida.Pico(out p) == 0 ? p : 0;
    }
    static IVolume V()
    {
        IAparelho a; Marshal.ThrowExceptionForHR(((IEnumerador)new Enumerador()).Padrao(0, 1, out a));
        Guid id = typeof(IVolume).GUID; object o; Marshal.ThrowExceptionForHR(a.Ativa(ref id, 23, IntPtr.Zero, out o)); return (IVolume)o;
    }
    // Microfone: nivel 0-100 põe, 1000+n soma, -1 deixa; mudo null deixa.
    public static string Mic(int nivel, bool? mudo)
    {
        IAparelho a; if (((IEnumerador)new Enumerador()).Padrao(1, 1, out a) != 0) return "Não achei um microfone."; Guid id = typeof(IVolume).GUID, g = Guid.Empty; object o; if (a.Ativa(ref id, 23, IntPtr.Zero, out o) != 0) return "Não consegui mexer no microfone."; var v = (IVolume)o;
        if (mudo != null) { v.SetMudo(mudo.Value, ref g); bool m; v.GetMudo(out m); return m != mudo.Value ? "O microfone não obedeceu." : m ? "Microfone desligado. Eu também não te ouço assim: para voltar, use o painel ou o teclado." : "Microfone ligado."; } float de; v.GetVol(out de); int para = Math.Max(0, Math.Min(100, nivel >= 900 ? (int)Math.Round(de * 100) + nivel - 1000 : nivel)); v.SetVol(para / 100f, ref g); v.GetVol(out de); return "Microfone em " + (int)Math.Round(de * 100) + "%.";
    }
    public static float Volume { get { float v; Marshal.ThrowExceptionForHR(V().GetVol(out v)); return v; } set { Guid g = Guid.Empty; Marshal.ThrowExceptionForHR(V().SetVol(value, ref g)); } }
    public static bool Mudo { get { bool m; Marshal.ThrowExceptionForHR(V().GetMudo(out m)); return m; } set { Guid g = Guid.Empty; Marshal.ThrowExceptionForHR(V().SetMudo(value, ref g)); } }
}

// Ponte para esperar as respostas do Windows (o compilador que vem nele não traz isso pronto).
public static class Ponte
{
    public static System.Runtime.CompilerServices.TaskAwaiter<T> GetAwaiter<T>(this Windows.Foundation.IAsyncOperation<T> o)
    {
        var t = new System.Threading.Tasks.TaskCompletionSource<T>();
        o.Completed = (x, e) => { if (e == Windows.Foundation.AsyncStatus.Completed) t.TrySetResult(x.GetResults()); else if (e == Windows.Foundation.AsyncStatus.Canceled) t.TrySetCanceled(); else t.TrySetException(x.ErrorCode ?? new Exception("falhou")); };
        return t.Task.GetAwaiter();
    }
}
// Tempo pelo Open-Meteo (gratuito, sem cadastro). Só consulta depois que você diz a cidade.
public static class Tempo
{
    public static int Graus, Max, Min, Chuva, Sensacao, Umidade, Vento, Rajada; public static double ChuvaAgora; public static string Ceu = ""; public static bool Tem, Sol, Chovendo; public static DateTime Quando;
    public static dynamic Baixa(string url)
    {
        System.Net.ServicePointManager.SecurityProtocol = (System.Net.SecurityProtocolType)3072;
        var q = (System.Net.HttpWebRequest)System.Net.WebRequest.Create(url); q.Timeout = 8000; q.UserAgent = "Iris/1.0";
        using (var r = q.GetResponse()) using (var s = new StreamReader(r.GetResponseStream(), Encoding.UTF8)) return new JavaScriptSerializer().DeserializeObject(s.ReadToEnd());
    }
    static string N(double v) { return v.ToString("0.####", CultureInfo.InvariantCulture); }
    public static string Procura(string cidade)
    {
        var r = (Dictionary<string, object>)Baixa("https://geocoding-api.open-meteo.com/v1/search?count=1&language=pt&name=" + Uri.EscapeDataString(cidade));
        object l; if (!r.TryGetValue("results", out l) || ((object[])l).Length == 0) return "Não achei a cidade “" + cidade + "”.";
        var p = (Dictionary<string, object>)((object[])l)[0]; Cerebro.Dados.Cidade = (string)p["name"]; Cerebro.Dados.CidadeManual = true; Cerebro.Dados.Lat = Convert.ToDouble(p["latitude"]); Cerebro.Dados.Lon = Convert.ToDouble(p["longitude"]); Cerebro.Salva();
        Atualiza(); return Cerebro.Dados.Cidade + ": " + Graus + "°, " + Ceu.ToLower() + ".";
    }
    public static string Nome(int k) { return k == 0 ? "Céu limpo" : k <= 2 ? "Poucas nuvens" : k == 3 ? "Nublado" : k <= 48 ? "Neblina" : k <= 57 ? "Garoa" : k <= 67 ? "Chuva" : k <= 77 ? "Neve" : k <= 82 ? "Pancadas de chuva" : k <= 86 ? "Neve" : "Tempestade"; }
    public static List<Dia> Semana() { return Semana(Cerebro.Dados.Lat, Cerebro.Dados.Lon); }
    public static List<Dia> Semana(double lat, double lon) // os próximos 7 dias, para a guia Clima
    {
        dynamic r = Baixa("https://api.open-meteo.com/v1/forecast?forecast_days=7&timezone=auto&daily=weather_code,temperature_2m_max,temperature_2m_min,precipitation_probability_max&latitude=" + N(lat) + "&longitude=" + N(lon));
        var d = r["daily"]; var l = new List<Dia>(); object[] dias = d["time"];
        for (int i = 0; i < dias.Length; i++) l.Add(new Dia { Data = DateTime.ParseExact((string)dias[i], "yyyy-MM-dd", CultureInfo.InvariantCulture), Codigo = d["weather_code"][i] == null ? 3 : Convert.ToInt32(d["weather_code"][i]), Max = (int)Math.Round(Convert.ToDouble(d["temperature_2m_max"][i])), Min = (int)Math.Round(Convert.ToDouble(d["temperature_2m_min"][i])), Chuva = d["precipitation_probability_max"][i] == null ? 0 : Convert.ToInt32(d["precipitation_probability_max"][i]) });
        return l;
    }
    public static void Atualiza()
    {
        if (string.IsNullOrEmpty(Cerebro.Dados.Cidade)) return;
        Quando = DateTime.Now; dynamic r = Baixa("https://api.open-meteo.com/v1/forecast?forecast_days=1&timezone=auto&current=temperature_2m,weather_code,apparent_temperature,relative_humidity_2m,wind_speed_10m,wind_gusts_10m,precipitation&daily=temperature_2m_max,temperature_2m_min,precipitation_probability_max&latitude=" + N(Cerebro.Dados.Lat) + "&longitude=" + N(Cerebro.Dados.Lon));
        Graus = (int)Math.Round(Convert.ToDouble(r["current"]["temperature_2m"])); int k = Convert.ToInt32(r["current"]["weather_code"]);
        Max = (int)Math.Round(Convert.ToDouble(r["daily"]["temperature_2m_max"][0])); Min = (int)Math.Round(Convert.ToDouble(r["daily"]["temperature_2m_min"][0])); Chuva = Convert.ToInt32(r["daily"]["precipitation_probability_max"][0]);
        Ceu = k == 0 ? "Céu limpo" : k <= 2 ? "Poucas nuvens" : k == 3 ? "Nublado" : k <= 48 ? "Neblina" : k <= 57 ? "Garoa" : k <= 67 ? "Chuva" : k <= 77 ? "Neve" : k <= 82 ? "Pancadas de chuva" : k <= 86 ? "Neve" : "Tempestade"; Sol = k <= 2; Tem = true;
        var c = r["current"]; Sensacao = (int)Math.Round(Convert.ToDouble(c["apparent_temperature"] ?? Graus)); Umidade = Convert.ToInt32(c["relative_humidity_2m"] ?? 0); Vento = (int)Math.Round(Convert.ToDouble(c["wind_speed_10m"] ?? 0)); Rajada = (int)Math.Round(Convert.ToDouble(c["wind_gusts_10m"] ?? 0));
        ChuvaAgora = Convert.ToDouble(c["precipitation"] ?? 0); Chovendo = ChuvaAgora > 0 || k >= 51 && k <= 67 || k >= 80;
    }
    static string Um(string s) { return s.Length == 0 ? s : char.ToUpper(s[0]) + s.Substring(1); }
    static string Ar() { return Umidade < 30 ? "a umidade está bem baixa, " + Umidade + "%. Bebe água" : Umidade <= 40 ? "a umidade está baixa, " + Umidade + "%" : Umidade >= 80 ? "e está abafado, umidade de " + Umidade + "%" : "umidade de " + Umidade + "%"; }
    // Ele comenta ("nossa, hoje tá quente, né?") e ela responde com os números de agora. Se o comentário não bate com o que marca, ela diz com jeito.
    // “Qual a máxima hoje?” é uma pergunta só: antes ela respondia o tempo de agora, sem dizer a máxima (29/12/2026).
    public static string Parte(string frase)
    {
        string f = Cerebro.Limpa(frase ?? ""); bool mx = Regex.IsMatch(f, @"\b(?:maxim[ao]s?|mais quente|maior temperatura|temperatura mais alta)\b"), mn = Regex.IsMatch(f, @"\b(?:minim[ao]s?|mais fri[ao]|menor temperatura|temperatura mais baixa)\b");
        return mx && mn ? "maxima e minima" : mx ? "maxima" : mn ? "minima" : Regex.IsMatch(f, @"\b(?:umidade|umido)\b") ? "umidade" : Regex.IsMatch(f, @"\bsensacao\b") ? "sensacao" : "";
    }
    public static string Papo(string assunto)
    {
        string onde = " em " + Cerebro.Dados.Cidade, s = Sensacao != Graus ? ", sensação de " + Sensacao + "°" : "";
        switch (assunto)
        {
            case "maxima": return "A máxima de hoje" + onde + " é de " + Max + "°. Agora faz " + Graus + "°.";
            case "minima": return "A mínima de hoje" + onde + " é de " + Min + "°. Agora faz " + Graus + "°.";
            case "maxima e minima": return "Hoje" + onde + " a máxima é de " + Max + "° e a mínima de " + Min + "°. Agora faz " + Graus + "°.";
            case "umidade": return "A umidade agora" + onde + " é de " + Umidade + "%." + (Umidade < 30 ? " Está bem baixa: bebe água." : "");
            case "sensacao": return "A sensação agora" + onde + " é de " + Sensacao + "°. O termômetro marca " + Graus + "°.";
            case "quente": return (Graus >= 28 || Sensacao >= 29 ? "Tá mesmo! " : Graus >= 24 ? "Tá quentinho: " : "Pra mim nem tanto: ") + Graus + "° agora" + onde + s + ". " + Um(Ar()) + "." + (Max > Graus ? " A máxima hoje é " + Max + "°." : "");
            case "frio": return (Graus <= 16 || Sensacao <= 15 ? "Tá mesmo! " : Graus <= 20 && Sensacao <= 22 ? "Tá fresquinho: " : "Pra mim nem tanto: ") + Graus + "° agora" + onde + s + "." + (Min < Graus ? " A mínima hoje é " + Min + "°." : "") + (Vento >= 20 ? " E o vento de " + Vento + " km/h deixa mais frio." : "");
            case "chuva": return (Chovendo ? "Tá chovendo sim" + onde + ": " + Ceu.ToLower() + (ChuvaAgora > 0 ? ", " + ChuvaAgora.ToString("0.#", new CultureInfo("pt-BR")) + " mm agora" : "") + "." : "Aqui não marca chuva agora" + onde + " (" + Ceu.ToLower() + ").") + " Chance de chuva hoje: " + Chuva + "%.";
            case "vento": return (Vento >= 30 || Rajada >= 45 ? "Tá ventando forte" : Vento >= 15 || Rajada >= 30 ? "Tá ventando bem" : "Pra mim o vento está fraco") + onde + ": " + Vento + " km/h" + (Rajada > Vento + 5 ? ", com rajadas de " + Rajada + " km/h" : "") + ".";
            case "seco": return (Umidade <= 40 ? "Tá seco mesmo: " : "Pra mim nem tanto: ") + "umidade de " + Umidade + "%" + onde + ", " + Graus + "°." + (Umidade < 30 ? " Bebe água e, se puder, deixa um pano molhado no quarto." : "");
            default: return Graus + "° em " + Cerebro.Dados.Cidade + s + ", " + Ceu.ToLower() + ". " + Um(Ar()) + ", vento de " + Vento + " km/h. Chance de chuva hoje: " + Chuva + "%.";
        }
    }
}
