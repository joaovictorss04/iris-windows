// Entende pelo sentido: junta as ideias da frase (o quê + como está), em vez de exigir palavras exatas.
// Só chega a ações inofensivas. Fechar, bloquear, suspender e afins nunca saem daqui.
using System;
using System.Linq;
using System.Text.RegularExpressions;

public static class Sentido
{
    static bool T(string f, string r) { return Regex.IsMatch(f, @"\b(" + r + @")\b"); }
    static Acao A(string tipo, string alvo = "", int num = 0, string pergunta = null) { return new Acao { Tipo = tipo, Alvo = alvo, Num = num, Pergunta = pergunta }; }

    public static Acao Procura(string frase)
    {
        if (Jeito.Palavras(frase) > 12) return null; // fala comprida é conversa: não se adivinha pedido por uma palavra solta ("meu dia a dia", "chuva" no meio da frase)
        string f = " " + Cerebro.Limpa(frase) + " ";
        if (T(f, "(desliga|desligue|tira|tire|corta|corte) o som")) return A("mudo");
        if (T(f, @"apag\w*|delet\w*|format\w*|desinstal\w*|exclu\w*|remov\w*|instal\w*|envi\w*|mand\w*|compr\w*|pag\w+|fech\w*|encerr\w*|deslig\w*|reinici\w*|suspend\w*|bloque\w*|mat[ae]r?")) return null; // pedido que muda algo não se adivinha
        if (T(f, @"pesquis\w*|procur\w*|busc\w*|anot\w*|escrev\w*|lembr\w*|abre|abra|abrir")) return null;
        if (T(f, @"nao (quero|precis\w+|mostr\w+|toc\w+|para|pare|abr\w+)|deixa pra la|esquece")) return null;
        if (!frase.Contains("?") && Regex.IsMatch(f, @"^ (?:eu )?(?:vi|assisti|ouvi|escutei|comprei|achei|fui|tava vendo|estava vendo) (?:um|uma|uns|umas|o|a|esse|essa|aquele|aquela|que) ")) return A("desconhecido", frase); // contando o que fez
        if (!frase.Contains("?") && Regex.IsMatch(f, @"^ (?:o|a|os|as|ess[ae]s?|est[ae]s?|aquel[ae]s?|meus?|minhas?) (?:\w+ ){1,5}?(?:e|ta|tao|esta|estao|foi|foram|era|ficou|sao|parece|tava) \w") && !T(f, @"mostr\w*|quais|qual|cade|onde|list\w*|quero|recomend\w*|ver|dizer|fala|saber")) return A("desconhecido", frase); // "o vídeo é muito bom", "a janela da sala tá aberta": ele está contando, não pedindo
        bool musica = T(f, @"musicas?|som|faixa|cancao|spotify|tocando"), video = T(f, @"videos?|youtube|assistir|assisto|ver algo|ver alguma coisa"), pede = T(f, @"mostr\w*|ver|vejo|veja|quais|qual|que|cade|onde|list\w*|quant[ao]s|tudo|dizer|diz|fala|saber");

        bool coisa = T(f, @"janelas?|telas?|programas?|aplicativos?|apps?|aplicacoes|coisas?|abas?|softwares?|processos?"), estado = T(f, @"abert[ao]s?|ativ[ao]s?|rodando|funcionando|ligad[ao]s?|executando|em uso|usando|mexendo|abri|deixei|em execucao");
        if (!video && !musica && (coisa && estado || estado && pede && T(f, @"o que|que que|tudo|computador|pc|windows") || T(f, "janelas|telas|programas|aplicativos|apps") && T(f, @"mostr\w*|list[ae]r?|ver|cade|onde"))) return A("janelas");

        if (T(f, @"chov\w*|chuva|guarda-chuva|guarda chuva|temperatura|clima|previsao|frio|calor|nublado|graus|casaco") || T(f, "tempo") && T(f, @"hoje|amanha|la fora|como|fazendo|cidade")) return A("tempo");
        if (T(f, @"horas|horario")) return A("hora");
        if (video && T(f, @"recomend\w*|indic\w*|suger\w*|sugest\w*|escolh\w*|assistir|assisto|nov[ao]s?|separ\w*|quero|algum|alguma|um|uns|mostr\w*|bom|bons|legal|legais")) { var r = Cerebro.Entende("recomenda " + Quantos(f) + " videos"); return r.Tipo == "videos" ? r : null; }

        if (T(f, @"(muito|ta|esta|som) (muito )?alto|mais baixo|baixinho|abaix\w*|diminu\w*|barulho|barulhento")) return musica || T(f, @"volume|alto|baixinho|barulh\w*") && !T(f, "arvore|floresta|por que|se um|se uma") ? A("volume-passo", "", -15) : null;
        if (T(f, @"(muito|ta|esta|som) (muito )?baixo|mais alto|aument\w*|(nao|mal) (to|estou|consigo) (ouvindo|escutando|ouvir|escutar)")) return A("volume-passo", "", 15);
        if (musica || T(f, "essa"))
        {
            if (T(f, @"pul\w*|proxima|outra|troc\w*|mud\w*|passa|nao gostei|enjoei|avanc\w*")) return musica || T(f, "enjoei|nao gostei|pul\\w*") && !T(f, "tarefa|tarefas|lembrete|etapa|passo|linha|pagina|pergunta|reuniao|refeicao|almoco|treino|exercicio|academia") ? A("proxima") : null;
            if (T(f, @"anterior|volt\w*|repet\w*")) return A("anterior");
            if (T(f, @"par[ae]|parar|paus\w*|silenci\w*|segur\w*")) return A("pausar");
            if (T(f, @"continu\w*|solt\w*|coloc\w*|toc[ae]r?|toque|play|bota|poe")) return A("tocar");
        }
        Match m;
        if (T(f, @"foco|focar|concentr\w*|estudar|trabalhar focad[ao]")) { m = Regex.Match(f, @"\b(\d{1,3})\b"); int n = m.Success ? int.Parse(m.Value) : T(f, "meia hora") ? 30 : T(f, "uma hora") ? 60 : Cerebro.Dados.MinutosDeFoco; return A("foco", "", Math.Max(1, Math.Min(240, n))); }
        if (T(f, @"bebi|tomei|bebendo|acabei de (tomar|beber)") && T(f, @"agua|copos?|garrafa|ml|mililitros")) { m = Regex.Match(f, @"\b(\d{2,4})\b"); return A("agua", "", m.Success ? Math.Min(2000, int.Parse(m.Value)) : T(f, "garrafa") ? 500 : T(f, "dois copos") ? 400 : 200); }
        if (T(f, @"resumo|resum\w*|agenda|tarefas?|compromissos?|meu dia") || T(f, @"o que (que )?(eu )?(tenho|tem|preciso)") && T(f, @"hoje|fazer|dia")) return A("resumo");
        if (T(f, @"descans\w*|pintura|quadro|standby")) return A("descanso");
        return null;
    }
    static string Quantos(string f) { return Youtube.Quantos(f).ToString(); }
}
