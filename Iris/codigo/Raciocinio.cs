// Pedido difícil pede calma (21/12/2026): reconhecer que é difícil, pensar antes, dividir em partes e conferir no fim.
// O fácil continua instantâneo: isto só entra quando a frase mostra que precisa.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public static class Raciocinio
{
    static readonly Regex Pediu = new Regex(@"\b(?:pens[ae] (?:bem|com calma|direito|antes)|com (?:calma|cuidado|atencao)|capricha|caprichado|passo a passo|analis[ae]|analisar|compar[ae]|comparar|planej[ae]|planejar|estrategia|raciocina|raciocinio|detalhad[oa]|vantagens|desvantagens|pros e contras|vale (?:mais )?a pena|qual (?:e )?(?:o |a )?melhor (?:opcao|jeito|forma|caminho|escolha)|mont[ae] (?:um|uma|o|a|meu|minha) (?:plano|cronograma|roteiro|rotina|dieta|treino|orcamento)|(?:um|o) (?:plano|cronograma) (?:de|para|pra))\b");
    static readonly Regex Verbos = new Regex(@"\b(?:abr[ae]|entra|cri[ae]|faz|faca|coloca|bota|escreve|procura|pesquisa|preenche|configura|organiza|calcula|manda|baixa|salva|muda|separa|junta|soma|copia|renomeia|monta|desenha|escolhe|confere|adiciona|tira|ordena|resume)\b");
    static readonly Regex Pergunta = new Regex(@"^(?:(?:iris|entao|agora|e|me (?:diz|fala|explica)|eu quero saber) )*(?:quanto|quantos|quantas|quanta|qual|quais|quem|como|por que|porque|quando|onde|o que|se )\b");
    static readonly Regex NoFim = new Regex(@"[,.;]\s*(?:e\s+|então\s+|entao\s+)?(?:quanto|quantos|quantas|quanta|qual|quais|quem|quando|que dia|que horas|em que|por que)\b", RegexOptions.IgnoreCase);
    static int Numeros(string frase) { return Conta(new Regex(@"\b\d+(?:[.,]\d+)?\b|\b(?:metade|dobro|triplo|terco|um quarto|por cento)\b"), Cerebro.Limpa(Ouvido.Algarismos(frase))); }
    // Problema para resolver: dados e uma pergunta. Não é comando, mesmo que tenha "que horas" ou "quanto é" no meio.
    public static bool Problema(string frase) { string f = Cerebro.Limpa(frase); return Environment.GetEnvironmentVariable("IRIS_SEM_CALMA") != "1" && f.Split(' ').Length >= 11 && (Pergunta.IsMatch(f) || NoFim.IsMatch(frase ?? "")) && (Numeros(frase) >= 2 || NoFim.IsMatch(frase ?? "") && Numeros(frase) >= 1 || NoFim.IsMatch(frase ?? "") && Regex.IsMatch(f, @"\b(?:mais|menos|maior|menor|antes|depois|cada|todos)\b")); }
    static int Conta(Regex r, string f) { return r.Matches(f).Count; }

    public static bool Dificil(string frase)
    {
        if (Environment.GetEnvironmentVariable("IRIS_SEM_CALMA") == "1") return false; // só para medir a diferença
        string f = Cerebro.Limpa(frase); int n = f.Split(' ').Length; if (n < 4) return false;
        bool paraEla = Ia.EhOrdem(f) || Pergunta.IsMatch(f) || (frase ?? "").TrimEnd().EndsWith("?"); // conversa de fundo comprida não é pedido difícil
        if (Problema(frase)) return true; if (Pediu.IsMatch(f)) return paraEla || n <= 30;
        if (!paraEla) return false;
        int numeros = Numeros(frase);
        if (n >= 11 && numeros >= 2) return true;                       // problema com contas
        if (Conta(Verbos, f) >= 3 && n >= 10) return true;              // várias coisas encadeadas
        if (n >= 14 && Regex.IsMatch(f, @"\bse\b.*\b(?:entao|quanto|quantos|quantas|qual|quem|quando)\b|\b(?:mas|porem|sem que|desde que|a menos que|so que)\b")) return true; // tem condição no meio
        return n >= 24;
    }

    // ---------- pensar antes ----------
    const string Calma = "Você ajuda a assistente Íris a pensar antes de responder ou agir. Leia o pedido com atenção e pense passo a passo, em português: 1) o que a pessoa quer de verdade, com todos os detalhes e condições; 2) os dados que ela deu; 3) o raciocínio, uma conta ou dedução por linha, sem pular nenhuma; 4) confira o resultado por outro caminho e procure pegadinhas; 5) a conclusão. Não invente dados: se faltar algo essencial, diga o que falta. Não diga que fez nada no computador. Seja compacto.";
    public static string Pensa(string frase, string historico)
    {
        string r = Ia.Texto(Calma, (historico == "" ? "" : "Conversa até aqui:\n" + historico + "\n\n") + "Pedido: " + frase, 700); return string.IsNullOrEmpty(r) ? null : r;
    }
    // Relê a resposta com olhos de quem confere. Devolve a mesma ou uma corrigida.
    public static string Revisa(string frase, string pensado, string resposta)
    {
        string r = Ia.Texto("Você confere respostas antes de elas chegarem à pessoa. Compare a resposta com o pedido e com o raciocínio: ela atende tudo o que foi pedido? As contas e a lógica batem? Se estiver certa, responda só: OK. Se tiver erro ou faltar algo, escreva só a resposta corrigida e completa, em português simples, sem comentar a correção, sem listas com símbolos e sem emojis.", "Pedido: " + frase + "\n\nRaciocínio:\n" + pensado + "\n\nResposta:\n" + resposta, 600);
        if (string.IsNullOrEmpty(r) || Regex.IsMatch(r.Trim(), @"^\W*ok\b", RegexOptions.IgnoreCase) || r.Trim().Length < 2) return resposta; return r.Trim();
    }
}
