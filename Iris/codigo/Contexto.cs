// Contexto da conversa (20/12/2026): frases curtas que só fazem sentido com o que acabou de acontecer.
//  - "deixa quieto", "esquece", "não precisa": cancela o que estiver pendente (pergunta, tarefa, resposta sendo pensada) ou só fecha, sem se explicar;
//  - "o segundo", "e o terceiro": continua a última lista (e-mails ou vídeos/resultados da página);
//  - "de novo", "repete": refaz o último pedido (nunca os que enviam, apagam ou desligam).
// Além disso, os pedidos resolvidos pelas regras entram no histórico da IA, para ela entender "e amanhã?" depois de "como está o tempo?".
using System;
using System.Linq;
using System.Text.RegularExpressions;

public partial class Iris
{
    Acao ultimaAcao; DateTime ultimaVez = DateTime.MinValue;
    string fraseCorrigivel;
    DateTime corrigivelAte;
    void AnotaParaCorrigir(string frase, Acao a)
    {
        fraseCorrigivel = !Delicado(a) && Regex.IsMatch(a.Tipo, @"^(desconhecido|nao-achei|fala|site|site-sem-app|app|pasta|projeto|foco|spotify|volume|brilho|tempo|painel)$") ?
            Atalhos.Chave(frase) : null;
        corrigivelAte = DateTime.Now.AddSeconds(45);
    }
    Acao Correcao(string frase)
    {
        var m = Regex.Match(Atalhos.Chave(frase), @"^(?:nao |nao foi isso |na verdade )?(?:eu quis dizer|eu queria dizer|quis dizer|corrige isso para|corrige isso pra) (.+)$");
        if (!m.Success || Agente.Ativo || Modo == "pedido") return null;
        if (fraseCorrigivel == null || DateTime.Now > corrigivelAte)
            return new Acao { Tipo = "atalho-aviso", Alvo = "Diga “quando eu disser” seguido da frase e do pedido certo." };
        string p = m.Groups[1].Value;
        if (Antecipacao.Destino(fraseCorrigivel) != null && !Regex.IsMatch(p, @"^(abr|entra|vai|inicia|acessa)")) p = "abre " + p;
        return Atalhos.Ensina(fraseCorrigivel, p);
    }
    // Só encadeia perguntas curtas se a última ação realmente definiu o assunto.
    public static Acao Seguimento(string frase, Acao anterior)
    {
        if (anterior == null) return null;
        string f = Regex.Replace(Atalhos.Chave(frase), @"^(?:e |agora |entao )+", "");
        if (anterior.EsperaNome) return anterior.Num != 0 ? TelaMidia.Escolhe(f, anterior.Num) : Antecipacao.NomeCompleto(f);
        var procura = Garimpo.Segue(frase, anterior.Tipo == "garimpo"); if (procura != null) return procura; // “só as remotas”, “abre a segunda” (Garimpo.cs)
        var mesmo = Assunto.Segue(frase, anterior); if (mesmo != null) return mesmo; // o assunto continua (Assunto.cs)
        var tela = TelaMidia.Pedido(Jeito.Sem(f), anterior);
        if (tela != null) return tela;
        if (anterior.Tipo == "tempo" || anterior.Tipo == "tempo-papo" || anterior.Tipo == "previsao")
        {
            var dia = Regex.Match(f, @"^(?:pra |para |na |no )?(amanha|depois de amanha|segunda|terca|quarta|quinta|sexta|sabado|domingo|semana)(?: feira|-feira)?$");
            if (dia.Success) return new Acao { Tipo = "previsao", Alvo = dia.Groups[1].Value };
            if (f == "hoje") return new Acao { Tipo = "tempo" };
            if (Regex.IsMatch(f, @"^(?:(?:qual )?(?:a |o )?)?(?:minima|maxima|chance de chuva|chuva|vai chover)$"))
                return anterior.Tipo == "previsao" ? new Acao { Tipo = "previsao", Alvo = anterior.Alvo } : new Acao { Tipo = "tempo", Alvo = Tempo.Parte(f) };
        }
        bool youtube = anterior.Tipo == "youtube-busca" || anterior.Tipo == "youtube-tela" ||
            anterior.Tipo == "tela-midia" && anterior.Alvo == "youtube" || anterior.Tipo == "site" && anterior.Alvo == "youtube.com";
        if (youtube && Regex.IsMatch(f, @"^(?:pesquisa|procura|busca)(?: por)? (?!.*\b(?:google|youtube|spotify|arquivos?|pdf|pasta)\b).+$"))
            return Cerebro.Basico(f + " no youtube");
        if (anterior.Tipo == "youtube-busca" || anterior.Tipo == "pesquisar")
        {
            if (f == "no youtube" || f == "no google")
                return new Acao { Tipo = f == "no youtube" ? "youtube-busca" : "pesquisar", Alvo = anterior.Alvo };
        }
        if (anterior.Tipo == "volume" || anterior.Tipo == "volume-passo" || anterior.Tipo == "brilho")
        {
            string n = Cerebro.Limpa(Ouvido.Algarismos("volume " + f)).Substring(6).Trim();
            var valor = Regex.Match(n, @"^(?:(?:coloca|deixa|poe|muda) )?(?:em |para |pra |no )?(\d{1,3})(?: por cento)?$");
            if (valor.Success && int.Parse(valor.Groups[1].Value) <= 100)
                return Cerebro.Basico((anterior.Tipo == "brilho" ? "brilho em " : "volume em ") + valor.Groups[1].Value);
        }
        return null;
    }
    static readonly Regex Cancela = new Regex(@"^(deixa|deixa quieto|deixa pra la|deixa para la|deixa assim|esquece|esquece isso|esquece entao|nao precisa|nao precisa mais|nao precisa nao|cancela|cancela isso|nao quero mais|tanto faz|deixa isso)$");
    static readonly string[] Ordem = { "primeiro", "segundo", "terceiro", "quarto", "quinto", "sexto", "setimo", "oitavo", "nono", "decimo" };
    static readonly Regex Repete = new Regex(@"^(de novo|faz de novo|faca de novo|repete|repita|outra vez|faz outra vez|mais uma vez|faz mais uma vez)$");
    static bool Delicado(Acao a) { return a == null || a.Pergunta != null || a.Tipo == "email" || a.Tipo.StartsWith("email-") && a.Tipo != "email-novos" && a.Tipo != "email-ler" && a.Tipo != "email-resumo" && a.Tipo != "email-procura" || Regex.IsMatch(a.Tipo, "desligar|reiniciar|sair|suspender|lixeira|limpeza|fechar|whatsapp|tarefa|agente|teclas|varios|escrever"); }

    // Chamado por Pede antes das regras. Devolve true se já resolveu; ou troca a ação em "a".
    bool Continua(string frase, out Acao a)
    {
        a = null; string f = Regex.Replace(Cerebro.Limpa(frase), @"^((ah|ai|entao|ta|bom|e|tudo bem|ok|beleza|iris|na verdade|pensando bem)\s+)+", "");
        f = Regex.Replace(f, @"(\s+(entao|ai|mesmo|iris|ta|tá))+$", "").Trim();
        if (Modo != "pedido" && (a = Capa.Escolha(f)) != null) return false; // "achei 3, qual?" → "o segundo"
        if (escolhaPedido != null && DateTime.Now < escolhaAte)
        {
            var pos = Regex.Match(f, @"^(?:(?:clica|abre|seleciona) )?(?:o |a |no |na |esse |essa )?(?:da |de |do )?(direita|esquerda|cima|baixo|primeir[oa]|segund[oa]|terceir[oa]|quart[oa]|quint[oa]|ultim[oa])(?: opcao| item)?$");
            if (pos.Success) { a = escolhaPedido; escolhaPosicao = Regex.Replace(pos.Groups[1].Value, "^(primeir|segund|terceir|quart|quint|ultim)a$", "$1o"); return false; }
            string dito = Regex.Replace(f, @"^(?:(?:clica|clique|abre|seleciona|quero|e|o|a|no|na|em|esse|essa|de|do|da) )+", ""); var nm = escolhaNomes.Where(x => { string n = Cerebro.Limpa(x); return dito.Length >= 3 && (n == dito || (" " + n + " ").Contains(" " + dito + " ") || Capa.Inteiro(dito, n) >= .85); }).ToList(); if (nm.Count == 1) { int vezes = escolhaPedido.Num; escolhaPedido = null; a = new Acao { Tipo = "tela-clicar", Alvo = nm[0], Num = vezes }; return false; } // disse o nome da opção
        }
        escolhaPedido = null;
        if (Cancela.IsMatch(f))
        {
            if (Modo == "pedido") { Responde(false); Voz.Anota("contexto: cancelei a pergunta"); return true; }
            if (Agente.Ativo) { Agente.Para(); return true; }
            if (pensando || conversando) { pensando = conversando = false; Muda("repouso"); Voz.Anota("contexto: cancelei o que estava fazendo"); return true; } // o vez++ do Pede já descarta a resposta que vinha
            if ((DateTime.Now - ultimaVez).TotalSeconds < 120) { if (Modo != "repouso") Muda("repouso"); Voz.Anota("contexto: deixei quieto"); return true; } // era sobre o que acabou de acontecer: fecha sem se explicar
            return false; // sem nada recente: segue como antes ("não era comigo")
        }
        if ((a = Garimpo.Segue(frase, ultimaAcao != null && ultimaAcao.Tipo == "garimpo")) != null) return false; // continua a mesma procura
        if ((DateTime.Now - ultimaVez).TotalSeconds > 300 || ultimaAcao == null) return false;
        if ((DateTime.Now - ultimaVez).TotalSeconds <= Assunto.Dura && !ultimaAcao.EsperaNome && (a = Assunto.Segue(frase, ultimaAcao)) != null) return false;
        if ((DateTime.Now - ultimaVez).TotalSeconds <= 45 && (a = Seguimento(frase, ultimaAcao)) != null) return false;
        if (ultimaAcao.Tipo == "videos" && !Regex.IsMatch(f, @"\b(?:whatsapp|spotify|conversa|pasta|programa|projeto|figma|aba|janela)\b")) { var qv = Telas.Qual(Youtube.Ultimos, frase); if (qv != null) { a = new Acao { Tipo = "video-abre", Num = Youtube.Ultimos.IndexOf(qv) + 1 }; return false; } } // “escolha um”, “escolha esse do Mundo Curioso”
        var m = Regex.Match(f, @"^(agora |e |entao )?((abre|abra|clica|clique|le|leia|me le|mostra|toca|ve|ver) )?(no |na |o |a )?(?<n>primeiro|segundo|terceiro|quarto|quinto|sexto|setimo|oitavo|nono|decimo|ultimo|\d{1,2})( (dai|ai|da lista|entao|tambem))?$");
        if (m.Success)
        {
            string w = m.Groups["n"].Value; int n = w == "ultimo" ? -1 : Array.IndexOf(Ordem, w) + 1; if (n == 0) int.TryParse(w, out n);
            string t = ultimaAcao.Tipo;
            if (t == "email-novos" || t == "email-resumo" || t == "email-procura" || t == "email-ler") { a = new Acao { Tipo = "email-ler", Alvo = n == -1 ? "ultimo" : n.ToString() }; return false; }
            if (t == "videos") { a = new Acao { Tipo = "video-abre", Num = n }; return false; } // “abre o segundo” depois dos vídeos recomendados
            if (t == "clicar" || t == "site" || t == "site-sem-app" || t == "pesquisar" || t == "youtube" || t == "youtube-tela" || t == "youtube-busca") { a = new Acao { Tipo = "clicar", Alvo = t == "clicar" ? ultimaAcao.Alvo : "", Num = n }; return false; }
            return false;
        }
        if (Repete.IsMatch(f) && !Delicado(ultimaAcao) && ultimaAcao.Lembrete == null && !ultimaAcao.Tipo.StartsWith("atalho-")) { a = new Acao { Tipo = ultimaAcao.Tipo, Alvo = ultimaAcao.Alvo, Num = ultimaAcao.Num }; return false; }
        return false;
    }
    // Chamado depois de cada pedido resolvido pelas regras.
    void Guarda(string frase, Acao a, string r)
    {
        ultimaVez = DateTime.Now; if (a == null || a.Tipo != "nada") ultimaAcao = a != null && a.Tipo != "desconhecido" ? a is Varios && ((Varios)a).Lista.Count > 0 ? ((Varios)a).Lista.Last() : a : null; // vários pedidos: o assunto é o último
        if (string.IsNullOrEmpty(frase) || conversando) return; Aprende.Costuma(frase, a, r, DateTime.Now); Mapa.Passa(frase, a, porVoz, false);
        bool email = a != null && (a.Tipo == "email" || a.Tipo.StartsWith("email-")); // o conteúdo do e-mail não vai para o histórico
        Ia.Registra(frase, Lugar.Reservado(a) ? "(li a janela que estava aberta e respondi)" : email ? "(cuidei do e-mail: " + a.Tipo.Replace("email-", "") + ")" : string.IsNullOrEmpty(r) ? "Feito." : r);
    }
}
