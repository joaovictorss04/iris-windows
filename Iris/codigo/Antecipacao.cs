// Existe só durante uma escuta. Uma hipótese pode resolver o destino na memória
// e localizar o Chrome. Não abre processos, não navega e não autoriza ações.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public sealed class Antecipacao
{
    static readonly Regex Abrir = new Regex(@"^(?:(?:voce pode|pode|consegue|da pra|quero|agora|por favor|me) )*(?:abre|abra|abrir|abriu|abri|entra|entre|vai|acessa|inicia)(?: ai)?(?: no| na| pro| pra| em| o| a| meu| minha| os| as)* (.+)$");
    static readonly Regex Curta = new Regex(@"^(abre|abra|abrir|abriu|abrio|abri|entra|vai|inicia|acessa|mostra|me mostra|pesquisa|procura|toca|coloca|me lembra|quando eu disser|quando eu falar)( (a|o|no|na|os|as|meu|minha|um|uma|pra|de|da|do|que|por|em|ai))*$");
    static readonly Regex SemFim = new Regex(@"\b(quer dizer|na verdade|e depois|e tambem|e no|para o|pra mim o|daqui a|comeca um|em|de|do|da|e)$");
    static readonly Lazy<string[]> nomes = new Lazy<string[]>(Nomes);
    static string[] Nomes()
    {
        var l = new HashSet<string>();
        foreach (var h in Habilidades.Todas.Where(x => x.faz == "site" || x.faz == "app" || x.faz == "pasta"))
            foreach (string frase in h.diz)
            {
                var m = Abrir.Match(Cerebro.Limpa(frase));
                if (m.Success) l.Add(m.Groups[1].Value);
            }
        return l.Concat(Cerebro.Dados.Projetos.Keys.Select(Cerebro.Limpa)).Distinct().OrderBy(x => x.Length).ToArray();
    }
    public static IEnumerable<string> Conhecidos { get { return nomes.Value; } }
    // Só troca grafias conhecidas no lugar do nome. Nunca mexe em ditado ou busca.
    public static string Destino(string f)
    {
        var m = Abrir.Match(f);
        if (!m.Success) return null;
        string n = m.Groups[1].Value;
        n = Regex.Replace(n, @"^(you tube|iu tube|iutube|iutubi|you tubi|yu tube|youtubi|youtub)(?= (music|studio)$|$)", "youtube");
        switch (n)
        {
            case "iu": case "yu": case "iou": return "you";
            case "iu tu": case "you tu": return "youtu";
            case "uatsap": case "uatzap": case "whats app": case "whatsap": case "whats": return "whatsapp";
            case "spot fy": case "spotifai": case "spot ify": return "spotify";
            case "chat gpt": case "chat g p t": case "chat g bt": return "chatgpt";
            case "git hub": return "github";
            case "vscode": case "vs cod": case "vs code": case "ve esse code": return "vs code";
            case "g mail": return "gmail";
            default: return n;
        }
    }
    static string Completa(string pedaco)
    {
        if (pedaco == null) return null;
        if (pedaco.Length < 3) return nomes.Value.Contains(pedaco) ? pedaco : null;
        string melhor = null;
        foreach (var n in nomes.Value)
        {
            if (!n.StartsWith(pedaco, StringComparison.Ordinal)) continue;
            if (n == pedaco) return n;
            if (melhor == null) melhor = n;
            // "You" antecipa YouTube, mesmo com Music e Studio. Dois
            // destinos independentes ("Google D...") continuam em aberto.
            else if (!n.StartsWith(melhor + " ", StringComparison.Ordinal)) return null;
        }
        return melhor;
    }
    public static bool Incompleta(string texto)
    {
        string f = Atalhos.Chave(texto);
        if (f == "" || Curta.IsMatch(f) || SemFim.IsMatch(f)) return true;
        string n = Destino(f);
        return n != null && n.Length >= 2 && !nomes.Value.Contains(n) &&
            nomes.Value.Any(x => x.StartsWith(n, StringComparison.Ordinal)) && Cerebro.AchaApp(n) == null;
    }
    public static Acao Ajusta(string frase)
    {
        string f = Atalhos.Chave(frase);
        if (Regex.IsMatch(f, @"^nao(?: (?:quero que (?:voce )?|precisa |e pra )?(?:abr[ae]|abrir|aument[ae]|abaix[ae]|coloca|coloque|bota|deix[ae]|muda|comec[ae]|inici[ae]|ativ[ae]|toca|fecha|clica|liga|manda|envia|apaga|pesquisa|procura|diminui)\b.*)?$") ||
            Regex.IsMatch(f, @"^(?:coloca|deixa|aumenta|abaixa|comeca|inicia|volume|brilho|foco)\b.* (?:nao|cancela|esquece|deixa pra la|deixa quieto)$"))
            return new Acao { Tipo = "fala", Alvo = "Tudo bem, deixei como estava." };
        if (Regex.IsMatch(f, @"^(?:abre|abra|abri|abriu|abrio|abrir|entra|vai|acessa)(?: a| o| as| os| no| na)?$"))
            return new Acao { Tipo = "fala", Alvo = "Qual site ou programa você quer abrir?", EsperaNome = true };
        if (Regex.IsMatch(f, @"^(?:nao (?:vai|entra|quero abrir|precisa abrir)\b|(?:abre|abra|abrir|entra|vai|acessa)\b.*\b(?:cancela|esquece|deixa (?:quieto|pra la)|espera|pera|nao (?:quero|precisa|abre|abra)\b.*|nao)$)"))
            return new Acao { Tipo = "fala", Alvo = "Tudo bem, não abri." };
        var busca = Regex.Match(f, @"^(?:abr[ae]|abrir|entra|vai|acessa)(?: o| no)? (youtube|google) e (?:depois )?(?:pesquisa|procura|busca)(?: por| sobre)? (.+)$");
        if (busca.Success) return new Acao { Tipo = busca.Groups[1].Value == "youtube" ? "youtube-busca" : "pesquisar", Alvo = busca.Groups[2].Value };
        var troca = Regex.Match(f, @"^(?:abr[ae]|abri[u]?|entra|vai|acessa)\b.*\b(?:quer dizer|melhor|na verdade|nao|corrigindo) (?<novo>(?:abr[ae] |entra |vai |acessa )?.+)$");
        if (troca.Success)
        {
            string novo = troca.Groups["novo"].Value;
            f = Abrir.IsMatch(novo) ? novo : "abre " + novo;
        }
        string n = Destino(f);
        if (n == null) return null;
        string completo = Completa(n);
        if (n != completo && nomes.Value.Any(x => x.StartsWith(n, StringComparison.Ordinal)) && Cerebro.AchaApp(n) == null)
        {
            bool certo; Acao som = global::Nomes.Abre(n, out certo); if (som != null && certo) return som; // "blende" já é o Blender
            return new Acao { Tipo = "fala", Alvo = "Pode repetir o nome completo?", EsperaNome = true };
        }
        if (troca.Success || !f.EndsWith(" " + n, StringComparison.Ordinal))
        {
            var a = Cerebro.Basico("abre " + n);
            return Abertura(a) ? a : new Acao { Tipo = "fala", Alvo = "Qual você quer abrir?" };
        }
        return null;
    }
    static bool Abertura(Acao a)
    {
        return a != null && a.Pergunta == null && (a.Tipo == "app" || a.Tipo == "site" || a.Tipo == "site-sem-app" || a.Tipo == "pasta" || a.Tipo == "projeto");
    }
    public static Acao NomeCompleto(string texto)
    {
        string n = Destino("abre " + texto);
        if (n == null || Completa(n) != n) return null;
        var a = Cerebro.Compreende("abre " + n);
        return Abertura(a) ? a : null;
    }
    string esperado;
    int versao;
    Acao pronta;
    public string Sugestao { get; private set; }
    public void Observa(string texto)
    {
        string f = Atalhos.Chave(texto), n = Destino(f), completo = Completa(n);
        bool ensinado = Atalhos.Pedido(f) != null;
        string candidato = ensinado || completo == null || completo == n ? f : f.Substring(0, Abrir.Match(f).Groups[1].Index) + completo;
        if (!ensinado && completo == null) { esperado = Sugestao = null; pronta = null; return; }
        if (esperado != candidato || versao != Atalhos.Versao)
        {
            versao = Atalhos.Versao; esperado = candidato;
            var a = Cerebro.Compreende(candidato);
            pronta = Abertura(a) ? a : null;
            if (pronta != null && pronta.Tipo.StartsWith("site")) { var caminho = Cerebro.Chrome; }
        }
        Sugestao = pronta != null && !ensinado && n != completo ? completo : null;
    }
    public Acao Confirma(string final)
    {
        return pronta != null && versao == Atalhos.Versao && esperado == Atalhos.Chave(final) ? pronta : null;
    }
    // Quanto silêncio basta para saber que ele terminou (23/12/2026). Pedido completo, claro e fácil de desfazer: responde logo. Frase em aberto ou hesitante: dá tempo de continuar.
    // Delicado, ditado, nome de música e busca: espera o normal, porque a frase pode crescer. Se ele voltar a falar, a escuta recomeça de qualquer jeito.
    static readonly Regex Fechado = new Regex(@"^(?:volume|volume-passo|mudo|brilho|tocar|pausar|proxima|anterior|musica-pos|hora|data|tempo|foco|janelas|janela-app|mouse|nav|video|teclas|minimiza-tudo|pular-anuncio|resumo|lembretes|tarefa-status|repetir)$");
    public static double EsperaNova(string texto, bool confiavel)
    {
        if (!confiavel) return 1.35; if (Fio.EmAberto(texto)) return 1.9; if (Incompleta(texto)) return 1.6;
        bool largou; string f = Fio.Arruma(texto, out largou); if (largou) return .7; double hesita = Cerebro.Limpa(f) != Cerebro.Limpa(texto) ? .25 : 0; string k = Atalhos.Chave(f);
        if (Atalhos.Pedido(k) != null || Regex.IsMatch(k, @"^(?:quando |aprend|corrig)")) return .9; if (Regex.IsMatch(k, @"^(?:sim|pode|nao|isso|claro|pode sim|esquece|para|pare|chega|deixa quieto)$")) return .6;
        Acao a; try { a = Cerebro.Compreende(f); } catch (Exception) { return .85; } if (a.Pergunta != null || a is Varios) return .95;
        if (a.Tipo == "app" || a.Tipo == "site" || a.Tipo == "site-sem-app" || a.Tipo == "projeto" || a.Tipo == "pasta" || a.Tipo == "fechar") { string n = Destino(k); bool cresce = n != null && nomes.Value.Any(x => x.StartsWith(n + " ", StringComparison.Ordinal)); return (cresce ? .7 : .5) + hesita; }
        if (Fechado.IsMatch(a.Tipo)) return .4 + hesita; return .85 + hesita;
    }
    // Não abrevia a espera de confirmações, tarefas, ditados ou perguntas livres.
    public static double Espera(string texto, bool confiavel)
    {
        if (Environment.GetEnvironmentVariable("IRIS_ESPERA_ANTIGA") != "1") return EsperaNova(texto, confiavel);
        if (!confiavel || Incompleta(texto)) return 1.35;
        string f = Atalhos.Chave(texto);
        if (Atalhos.Pedido(f) != null || Regex.IsMatch(f, @"^(?:quando |aprend|corrig|esquece|sim$|pode$|nao$)")) return .9;
        string n = Destino(f);
        if (n != null && Completa(n) == n) return .58;
        if (Regex.IsMatch(f, @"^(?:que horas sao|que dia e hoje|como (?:ta|esta) o tempo|vai chover hoje|(?:mostra |me mostra )?(?:as )?janelas abertas|(?:comeca |inicia )?(?:um )?foco (?:de )?\d+ minutos?|(?:coloca |deixa )?(?:o )?(?:volume|brilho) (?:em |no )?\d+(?: por cento)?)$")) return .52;
        return .85;
    }
}
