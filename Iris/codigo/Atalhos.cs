// As lições ficam separadas das habilidades de fábrica. Só uma resposta afirmativa
// à pergunta de ensino grava a mudança. A lição em si nunca executa o pedido.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

public static partial class Atalhos
{
    class Licao : Acao { public string[] Passos; }
    static readonly object trava = new object();
    static Dictionary<string, string[]> regras = new Dictionary<string, string[]>();
    static string arquivo;
    static bool falha;
    public static int Versao { get; private set; }
    static readonly Regex Inicio = new Regex(@"^(?:(?:ei|oi|ok|ola|iris|por favor) )+");
    static readonly Regex Ensino = new Regex(@"^(?:(?:nao|corrigindo|na verdade) )?(?:(?:aprend[ae]|guarda|anota|lembra|vou te ensinar)(?: que| o seguinte| isso| uma coisa| um atalho)? )?(?:sempre quando|sempre que|toda vez que|toda vez quando|quando|se) (?:eu )?(?:disser|digo|falar|falo|pedir pra|pedir|dizer|disse)\b *");
    static readonly Regex Muda = new Regex(@"^(?:corrig[ae]|altera|troca|muda|atualiza|cria|ensina|aprend[ae]) (?:o |um )?(?:atalho|comando|regra) (.+?) (?:para|pra|por|significa|quer dizer) (.+)$");
    static readonly Regex Significa = new Regex(@"^(?:aprend[ae]|guarda|anota|lembra)(?: que)? (.+?) (?:significa|quer dizer|e o mesmo que) (.+)$");
    static readonly Regex Remove = new Regex(@"^(?:esquece|esqueca|remove|apaga|exclui|desfaz) (?:o |a )?(?:atalho|comando|regra)(?: de)? (.+)$");
    static readonly Regex Divide = new Regex(@"^(.+?) (?:(?:eu )?quero que (?:voce )?|voce (?:deve |vai |tem que |pode )?(?=(?:e )?" + Verbo + @"\b)|e pra (?:voce )?|significa |quer dizer |faca |(?!(?:foco|volume|brilho) (?!de |em |\d))(?=" + Verbo + @"\b))(.+)$");
    static readonly Regex Reservado = new Regex(@"^(?:sim|nao|pode|ok|beleza|claro|isso|ta bom|confirma|cancela|para|pare|pausa|esquece|deixa|encerra|chega|tchau|obrigad[oa]|valeu|silencio|de novo|repete|quando|aprend[ae]|corrige|atalhos|desliga|reinicia|suspende|fecha|apaga|exclui|remove|esvazia|envia|manda|desinstala|bloqueia|ignora|iris|o segundo|o primeiro)\b");
    static readonly HashSet<string> Permitidas = new HashSet<string>(
        "tela-midia|janela-app|app|site|site-sem-app|projeto|pasta|foco|foco-fim|volume|volume-passo|brilho|pausar|tocar|spotify|spotify-top|tempo|previsao|hora|data|resumo|lembretes|janelas|painel|reuniao-on|reuniao-off|pesquisar|youtube-busca|estudar|cursos|descanso|galaxia|computador|disco|rede|internet|lembrete".Split('|'));

    public static string Chave(string frase)
    {
        return Regex.Replace(Inicio.Replace(Cerebro.Limpa(frase).Replace(". ", " "), ""), @" (por favor|pra mim|para mim)$", "");
    }
    public static void Carrega(string pasta)
    {
        lock (trava)
        {
            arquivo = Path.Combine(pasta, "atalhos.json");
            regras = new Dictionary<string, string[]>(); falha = false; Versao++;
            if (!File.Exists(arquivo)) return;
            try
            {
                // Atalhos antigos continuam sendo strings. Só sequências usam uma lista.
                var dados = new JavaScriptSerializer().Deserialize<Dictionary<string, object>>(File.ReadAllText(arquivo, Encoding.UTF8));
                var lidas = new Dictionary<string, string[]>();
                foreach (var x in dados)
                {
                    var lista = x.Value as System.Collections.IList;
                    var passos = lista == null ? new[] { x.Value as string } : lista.Cast<string>().ToArray();
                    if (!Valida(x.Key) || passos.Length < 1 || passos.Length > MaxPassos ||
                        passos.Any(p => string.IsNullOrWhiteSpace(p) || p.Length > 180)) throw new InvalidDataException();
                    lidas.Add(x.Key, passos);
                }
                regras = lidas;
            }
            catch (Exception) { falha = true; } // não sobrescrever um arquivo ilegível
        }
    }
    public static string[] Frases() { lock (trava) return regras.Keys.ToArray(); }
    static string[] Passos(string chave) { lock (trava) { string[] p; return regras.TryGetValue(chave, out p) ? p : null; } }
    public static string Pedido(string chave) { var p = Passos(chave); return p == null ? null : string.Join(" → ", p); }
    static bool Valida(string chave)
    {
        return chave.Length >= 3 && chave.Length <= 72 && chave == Chave(chave) &&
            !Reservado.IsMatch(chave) && !Cerebro.ParaOutraPessoa(chave) && !Voz.OutroAssistente(chave) &&
            !Regex.IsMatch(chave, @"\b(senha|nao|cancela|esquece|atalho|apagar|desligar|enviar|deletar|fechar|excluir|desinstalar)\b");
    }
    const string JaSei = "Já aprendi essa frase.";
    static Acao Aviso(string s) { return new Acao { Tipo = "atalho-aviso", Alvo = s }; }
    static Acao Resolve(string pedido, Acao anterior = null)
    {
        // Uma só expansão e somente pelas regras locais. Sem IA, shell, recursão ou
        // ação sensível disfarçada de atalho. Recalcula datas de lembretes a cada uso.
        if (string.IsNullOrWhiteSpace(pedido) || pedido.Length > 180 ||
            Regex.IsMatch(pedido, @"\b(nao|depois disso|em seguida|e depois|quer dizer|cancela|esquece|senha)\b")) return null;
        string p = Ouvido.Algarismos(pedido);
        var a = Iris.Seguimento(p, anterior) ?? Antecipacao.Ajusta(p) ?? Cerebro.Basico(p);
        if (a == null || a.Pergunta != null || !Permitidas.Contains(a.Tipo)) return null;
        if (a.Tipo == "tela-midia" && a.Alvo == "ativa") return null;
        if (a.Tipo == "site" && !Habilidades.Todas.Any(h => h.faz == "site" && h.alvo == a.Alvo)) return null;
        return a;
    }
    public static Acao Ensina(string nome, string pedido)
    {
        return Propoe(Chave(nome), Separa(pedido));
    }
    static Acao Propoe(string k, string[] passos)
    {
        if (falha) return Aviso("Não consegui ler os atalhos. Mantive o arquivo original.");
        if (Reservado.IsMatch(k)) return Aviso("“" + k + "” começa com uma palavra que eu já uso para outra coisa. Escolha outra frase, como “hora de estudar”.");
        if (!NomeValido(k)) return Aviso("Escolha uma frase mais específica, como “hora de estudar”.");
        Acao[] a;
        string erro = ValidaPassos(k, passos, out a);
        if (erro != null) return Aviso(erro);
        var anterior = Passos(k);
        if (anterior != null && anterior.SequenceEqual(passos)) return Aviso(JaSei);
        string pergunta = (anterior == null ? "Aprender" : "Atualizar") + " “" + k + "”";
        return new Licao { Tipo = "atalho-gravar", Alvo = k, Passos = passos,
            Pergunta = pergunta + (passos.Length == 1 ? " para “" + passos[0] + "”?" : " com estes passos?\n" + Enumera(passos)) };
    }
    // Só o pedido de verdade (Janela.Pede) anda a lição: as hipóteses do ouvido, enquanto ele ainda fala, passam por Entende e não podem gastar um passo.
    public static Acao Conversa(string frase) { if (Regex.IsMatch(Cerebro.Limpa(frase), @"^(?:iris )?(?:(?:deixa eu |(?:eu )?(?:quero|queria|vou) )?te (?:ensinar|mostrar) (?:um|uma)(?: nov[oa])? (?:negocio|comando|truque|frase|atalho|coisa)(?: nov[oa])?|aprende (?:um comando|um negocio|uma coisa)(?: nov[oa])?)$")) frase = "quero te ensinar uma coisa"; return Aula(Chave(frase), frase); }
    public static string Conta(Acao a) { var l = a as Licao; return l != null && l.Passos != null ? l.Alvo + " > " + string.Join(" + ", l.Passos) : a.Alvo.Replace("\n", " "); }
    // "Aprende que…", "quero te ensinar que…", "quero que você aprenda uma coisa: …": o que vem depois pode ser um atalho ("quando eu disser…") ou algo sobre ele ("meu irmão se chama Pedro").
    static readonly Regex Abertura = new Regex(@"^\W*(?:(?:[ií]ris|ei|oi)[\s,]+)*(?:aprend[ae]|(?:eu )?(?:quero|queria|preciso) que (?:voc[êe] )?aprenda|(?:(?:eu )?(?:quero|queria|vou|posso|preciso|deixa eu) )?te ensinar)(?:[\s,:.]+(?:que|uma coisa(?: nova)?|algo(?: novo)?|isso(?: a[íi])?|o seguinte)(?=[\s,:.]))*[\s,:.]+(?=\S)", RegexOptions.IgnoreCase);
    static Acao Contou(string resto)
    {
        string l = Chave(resto); if (l.Split(' ').Length < 3 || resto.TrimEnd().EndsWith("?") || Regex.IsMatch(l, @"\b(significa|quer dizer|e o mesmo que|atalho|comando|regra|rotina)\b|^(?:a|como|quando|se|sempre|toda vez)\b")) return null;
        if (!Regex.IsMatch(l, @"\b(eu|meu|minha|meus|minhas|a gente|nos|nosso|nossa|moro|gosto|prefiro|odeio|adoro|estudo|trabalho)\b")) return null; // só o que é sobre ele
        resto = resto.Trim().TrimEnd('.', '!', ' '); return new Acao { Tipo = "memoria-guarda", Alvo = char.ToUpper(resto[0]) + resto.Substring(1) };
    }
    // Ensinar conversando, uma coisa de cada vez: "quero te ensinar uma coisa" → "qual é a frase?" → "e o que eu faço?".
    static int aulaPasso; static string aulaFrase; static DateTime aulaAte;
    // No meio da lição a resposta é para ela aprender, e não para fazer agora: "abre o YouTube" não abre nada, e nada é tratado como conversa de fundo.
    public static bool EmAula { get { return aulaPasso > 0 && DateTime.Now <= aulaAte; } }
    public static string Espero { get { return aulaPasso == 1 ? "Diga a frase que você vai usar" : "Diga o que eu faço: “" + aulaFrase + "”"; } }
    static Acao Pergunta1(string t) { aulaAte = DateTime.Now.AddSeconds(90); return new Acao { Tipo = "fala", Alvo = t }; }
    static Acao Aula(string f, string frase)
    {
        if (aulaPasso > 0 && DateTime.Now > aulaAte) aulaPasso = 0;
        if (Regex.IsMatch(f, @"^(?:(?:(?:eu )?(?:quero|queria|vou|posso|deixa eu|preciso) )?te ensinar|(?:eu )?(?:quero|queria|preciso) que (?:voce )?aprenda)(?: (?:uma coisa|algo|um comando|um atalho|uma frase|algo novo|uma coisa nova|isso|alguma coisa))?$|^aprende(?: (?:uma coisa|isso|algo novo|uma coisa nova))$")) { aulaPasso = 1; return Pergunta1("Pode ensinar. Que frase você vai me dizer?"); }
        if (aulaPasso == 0) return null; if (Regex.IsMatch(f, @"^(?:cancela|cancelar|deixa(?: pra la| quieto)?|nada|esquece|para|pare|nao|depois)\b")) { aulaPasso = 0; return new Acao { Tipo = "fala", Alvo = "Tudo bem, deixa para depois." }; }
        if (aulaPasso == 1)
        {
            if (Ensino.IsMatch(f) && Divide.IsMatch(f.Substring(Ensino.Match(f).Length))) { aulaPasso = 0; return null; } // já disse tudo de uma vez
            string k = Regex.Replace(f, @"^(?:a frase e |e |quando eu (?:disser|falar) |eu vou (?:dizer|falar) |vou (?:dizer|falar) )", ""); if (!NomeValido(k)) return Pergunta1("Essa eu não posso usar. Escolhe uma frase mais sua, como “hora do filme”.");
            aulaFrase = k; aulaPasso = 2; return Pergunta1("Certo: “" + k + "”. E o que eu faço quando você disser isso?");
        }
        string pede = Regex.Replace(ComPausas(frase), @"^\W*(?:(?:eu )?quero que (?:voc[êe] )?|voc[êe] (?:deve |vai )?|[ée] pra |faz isso: )", "", RegexOptions.IgnoreCase); Acao a = Ensina(aulaFrase, pede);
        if (a.Tipo == "atalho-gravar") aulaPasso = 0; else if (a.Alvo == JaSei) { aulaPasso = 0; return new Acao { Tipo = "fala", Alvo = "Isso eu já sei: é só dizer “" + aulaFrase + "”." }; } else return Pergunta1(a.Alvo + " Me diga de outro jeito, ou diga “cancela”."); return a;
    }
    public static Acao Entende(string frase)
    {
        string f = Chave(frase);
        var ab = Abertura.Match(frase); if (ab.Success) { string rs = frase.Substring(ab.Length); if (Ensino.IsMatch(Chave(rs))) { frase = rs; f = Chave(rs); } else { var ct = Contou(rs); if (ct != null) return ct; } }
        var especial = ComandoRotina(f, frase);
        if (especial != null) return especial;
        if (Regex.IsMatch(f, @"^((quais sao|mostra|lista|me mostra|me diz) )?((os|meus|os meus) )?atalhos( de voz| que voce aprendeu)?$|^o que (eu )?te ensinei$|^o que (voce )?aprendeu( comigo)?$|^quais (comandos|atalhos) (eu )?te ensinei$"))
            return new Acao { Tipo = "atalho-lista" };
        var m = Remove.Match(f);
        if (m.Success)
        {
            string k = Chave(m.Groups[1].Value);
            return Pedido(k) == null ? Aviso("Não achei esse atalho.") :
                new Licao { Tipo = "atalho-remover", Alvo = k, Pergunta = "Esquecer o atalho “" + k + "”?" };
        }
        m = Muda.Match(f); if (!m.Success) m = Significa.Match(f);
        if (m.Success) return Ensina(m.Groups[1].Value, FimDoPedido(frase, m.Groups[2].Value));
        m = Ensino.Match(f);
        if (m.Success)
        {
            string resto = f.Substring(m.Length);
            var partes = Divide.Match(resto);
            // Com uma pausa marcada pelo reconhecedor, aceita também “quando eu
            // disser X, foco de vinte minutos”. Sem vírgula, usa o verbo do pedido.
            foreach (Match corte in Regex.Matches(frase, @"[,:;]"))
            {
                string bruto = frase.Substring(corte.Index + 1);
                string fim = Chave(bruto);
                if (fim.Length > 0 && resto.EndsWith(" " + fim, StringComparison.Ordinal) &&
                    (!partes.Success || resto.Length - fim.Length - 1 <= partes.Groups[1].Length))
                    return Ensina(resto.Substring(0, resto.Length - fim.Length - 1), Regex.Replace(ComPausas(bruto), @"^(?:(?:eu )?quero que (?:voce )?|voce (?:deve |vai |tem que |pode )?|e pra (?:voce )?|faca )", ""));
            }
            if (partes.Success) return Ensina(partes.Groups[1].Value, FimDoPedido(frase, partes.Groups[2].Value));
            return Aviso("Diga a frase e o pedido juntos. Por exemplo, “quando eu disser cinema, abre o YouTube”.");
        }
        if (Regex.IsMatch(f, @"^(?:(?:aprend[ae]|ensina|corrig[ae]|cria|muda|altera|troca|atualiza|apaga|esquece) (?:o |um |a )?(?:atalho|comando|regra)\b|aprend[ae]\b|vou te ensinar\b|quando eu (?:falar|disser|pedir)\b|como (te ensino|crio um atalho))"))
            return Aviso("Diga “quando eu disser cinema, abre o YouTube”. Para mudar, ensine a frase de novo.");
        return Usa(f);
    }
    public static string Faz(Acao a)
    {
        lock (trava)
        {
            if (a.Tipo == "atalho-aviso") return a.Alvo;
            if (falha) return "Não consegui ler os atalhos. Mantive o arquivo original.";
            if (a.Tipo == "atalho-lista") return regras.Count == 0 ? "Ainda não tenho atalhos. Diga “quando eu disser cinema, abre o YouTube”." :
                string.Join("\n", regras.Select(x => "“" + x.Key + "” → " + Pedido(x.Key)));
            var licao = a as Licao;
            if (licao == null) return "Não alterei os atalhos.";
            var novas = new Dictionary<string, string[]>(regras);
            bool rotina = (licao.Passos ?? Passos(a.Alvo) ?? new string[0]).Length > 1;
            if (licao.Passos == null) novas.Remove(a.Alvo); else novas[a.Alvo] = licao.Passos;
            try
            {
                var dados = novas.ToDictionary(x => x.Key, x => x.Value.Length == 1 ? (object)x.Value[0] : x.Value);
                File.WriteAllText(arquivo + ".novo", new JavaScriptSerializer().Serialize(dados), new UTF8Encoding(false));
                if (File.Exists(arquivo)) File.Replace(arquivo + ".novo", arquivo, null);
                else File.Move(arquivo + ".novo", arquivo);
                regras = novas; Versao++;
            }
            catch (Exception) { return "Não consegui salvar. Os atalhos anteriores continuam valendo."; }
            return (licao.Passos == null ? "Esqueci" : "Aprendi") + (rotina ? " a rotina “" : " o atalho “") + a.Alvo + "”.";
        }
    }
}
