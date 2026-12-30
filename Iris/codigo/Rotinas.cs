// A gravação recebe só transcrições finais. O rascunho pertence à janela e
// nunca vai ao disco. A sequência confirmada usa o mesmo arquivo dos atalhos.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

public static partial class Atalhos
{
    const int MaxPassos = 8;
    const string Verbo = @"(?:abr[ae]|abrir|entra|acessa|mostra|me mostra|comec(?:[ae]|ar)|inici(?:[ae]|ar)|ativa|liga|coloca|colocar|coloque|ajust(?:[ae]|ar)|poe|bota|deix[ae]|aument[ae]|abaix[ae]|diminui|toca|toque|pausa|pesquis(?:[ae]|ar)|procura|busca|me lembr(?:[ae]|ar)|me diz|me fala|esper(?:[ae]|ar)|aguard[ae]|foco|volume|brilho|que horas|como esta|qual|termina|encerra|tira|sai|faz|fecha|desliga|apaga|reinicia|suspende|esvazia|manda|envia|digita|escreve|executa|clica|remove|exclui|compra|instala|desinstala)";
    static readonly Regex Separador = new Regex(@" (?:e )?(?:depois disso|depois(?! de amanha)|em seguida|na sequencia|por fim|entao)\b *| e (?:tambem )?(?=" + Verbo + @"\b)");
    static readonly Regex Abre = new Regex(@"^(?:abr[ae]|abrir|entra|acessa) ");
    static readonly Regex InicioRotina = new Regex(@"^(?:(?:eu )?(?:quero |vou )?(?:te )?(?:ensinar|criar|gravar|montar|ensina|aprend[ae]|cria|crie|grava|monta|comec[ae] a gravar) )(?:uma |a |nova |uma nova |a minha )?(?:rotina|sequencia(?: de (?:acoes|comandos))?)(?: (?:chamada|com o nome|de nome|que se chama))?(?: (.+))?$");
    static readonly Regex CancelaRotina = new Regex(@"^(?:cancela|cancelar|cancele|para|pare|interrompe|aborta)(?: a| essa| o)? (?:rotina|sequencia|gravacao|ensino)$");
    static readonly HashSet<string> EmSerie = new HashSet<string>(
        "tela-midia|janela-app|app|site|site-sem-app|projeto|pasta|foco|foco-fim|volume|volume-passo|brilho|pausar|tocar|spotify|spotify-top|tempo|previsao|hora|data|resumo|lembretes|pesquisar|youtube-busca|computador|disco|rede|internet|lembrete".Split('|'));

    static bool NomeValido(string k)
    {
        return Valida(k) && !Regex.IsMatch(k, @"^(?:rotinas?|passo|pronto|salva|salvar|termina|encerre|fim)$|^(?:mostra a rotina|edita a rotina|executa a rotina|grava uma rotina|cria uma rotina|repete|interrompe)\b");
    }
    static string Enumera(IEnumerable<string> passos)
    {
        return string.Join("\n", passos.Select((p, i) => (i + 1) + ". " + p));
    }
    // Recupera as pausas do reconhecimento que Chave removeu para comparar nomes.
    static string FimDoPedido(string frase, string fim)
    {
        if (Regex.IsMatch(frase, @"[,;]|\.\s"))
            foreach (Match m in Regex.Matches(frase, @"\b\w+"))
                if (Cerebro.Limpa(m.Value) == fim.Split(' ')[0] && Chave(frase.Substring(m.Index)) == fim)
                    return frase.Substring(m.Index);
        return fim;
    }
    static string ComPausas(string texto)
    {
        string resultado = "";
        foreach (string parte in Regex.Split(texto, @"[,;]|\.(?=\s)"))
        {
            string p = Chave(parte);
            if (p == "") continue;
            bool separa = resultado.Length > 0 && !Regex.IsMatch(resultado, @"\b(e|depois|em seguida|por fim|entao|primeiro)$") &&
                (Regex.IsMatch(p, "^" + Verbo + @"\b") || Abre.IsMatch(resultado) && !Antecipacao.Incompleta(resultado) && Regex.IsMatch(p, @"^(o|a) "));
            resultado += (resultado == "" ? "" : separa ? " e " : " ") + p;
        }
        return resultado.Trim();
    }
    static string[] Separa(string pedido)
    {
        var passos = new List<string>();
        string texto = Regex.Replace(ComPausas(pedido), @"^primeiro ", "");
        texto = Regex.Replace(texto, @"\bentao ela cheia\b", "em tela cheia");
        foreach (string trecho in Separador.Split(texto))
        {
            // “abre o Spotify e o WhatsApp” herda o verbo. Não dividir buscas,
            // lembretes ou números compostos no meio de “vinte e cinco”.
            string[] itens = Abre.IsMatch(trecho) ? Regex.Split(trecho, @" e ") : new[] { trecho };
            for (int i = 0; i < itens.Length; ++i)
            {
                string p = (i > 0 ? "abre " : "") + itens[i];
                p = Regex.Replace(p, @"^inici(?:e|ar) ", "inicia ");
                p = Regex.Replace(p, @"^comec(?:e|ar) ", "comeca ");
                p = Regex.Replace(p, @"^colo(?:car|que) ", "coloca ");
                p = Regex.Replace(p, @"^me lembr(?:e|ar) ", "me lembra ");
                p = Regex.Replace(p, @"^pesquis(?:ar|e) ", "pesquisa ");
                p = Regex.Replace(p, @"^ajust(?:ar|e) ", "ajusta ");
                p = Regex.Replace(p, @"^esper(?:ar|e) ", "espera ");
                passos.Add(Chave(Ouvido.Algarismos(p)));
            }
        }
        return passos.ToArray();
    }
    static Acao Passo(string p, Acao anterior, bool serie)
    {
        if (string.IsNullOrEmpty(p) || p.Length > 180 || p != Chave(p) ||
            Regex.IsMatch(p, @"(?:^| )(?:e|depois|em seguida|entao|e tambem)$")) return null;
        if (serie)
        {
            var espera = Regex.Match(p, @"^(?:esper[ae]|aguard[ae]) (?:por )?(\d{1,2}) segundos?$");
            if (espera.Success)
            {
                int s = int.Parse(espera.Groups[1].Value);
                return s > 0 && s <= 60 ? new Acao { Tipo = "rotina-espera", Num = s } : null;
            }
            if (Regex.IsMatch(p, @"^(?:esper|aguard|quando |aprend|grava |executa |roda |repete )|(?:^| )(?:apaga|fecha|remove|envia|manda|desliga|desligar|reinicia|esvazia|exclui|desinstala|suspende|clica|digita|compra|paga|senha|cancela)\b")) return null;
        }
        var a = Resolve(p, anterior);
        return a == null || serie && !EmSerie.Contains(a.Tipo) ? null : a;
    }
    static string ValidaPassos(string nome, string[] passos, out Acao[] plano, bool rascunho = false)
    {
        plano = null;
        if (passos.Length == 0) return "Diga o primeiro passo.";
        if (passos.Length > MaxPassos) return "Uma rotina aceita até " + MaxPassos + " passos.";
        plano = new Acao[passos.Length];
        Acao anterior = null;
        for (int i = 0; i < passos.Length; ++i)
        {
            string p = passos[i];
            Acao a = p == nome ? null : Passo(p, anterior, rascunho || passos.Length > 1);
            if (a == null) return "Não reconheci o passo " + (i + 1) + " como uma ação permitida. Tente outro pedido.";
            plano[i] = a;
            if (a.Tipo != "rotina-espera") anterior = a;
        }
        return anterior == null && !rascunho ? "A sequência precisa de uma ação além da espera." : null;
    }
    static Acao Usa(string k)
    {
        var passos = Passos(k);
        if (passos == null) return null;
        if (passos.Length == 1) return Resolve(passos[0]) ?? Aviso("Esse atalho não está mais disponível. Pode me ensinar de novo?");
        return new Licao { Tipo = "atalho-rotina", Alvo = k, Passos = passos };
    }
    static Acao ComandoRotina(string f, string frase)
    {
        if (CancelaRotina.IsMatch(f)) return Aviso("Não há uma rotina em andamento.");
        if (Regex.IsMatch(f, @"^(?:(?:mostra|lista|me mostra|quais sao|quais) )?(?:(?:as|minhas|as minhas) )?rotinas(?: que (?:voce aprendeu|eu te ensinei))?$"))
        {
            var nomes = Frases().Where(k => Passos(k).Length > 1).ToArray();
            return Aviso(nomes.Length == 0 ? "Ainda não aprendi rotinas. Diga “grava uma rotina”." :
                "Rotinas\n" + string.Join("\n", nomes.Select(k => "“" + k + "” → " + Pedido(k))));
        }
        var m = Regex.Match(f, @"^(mostra|me mostra|revisa|edita|altera|corrige|executa|roda|inicia|esquece|apaga|remove|exclui) (?:a |minha |a minha )?(?:rotina|sequencia)(?: chamada)? (.+)$");
        if (m.Success)
        {
            string k = Chave(m.Groups[2].Value), v = m.Groups[1].Value;
            var p = Passos(k);
            if (p == null) return Aviso("Não achei a rotina “" + k + "”.");
            if (v == "executa" || v == "roda" || v == "inicia") return Usa(k);
            if (v == "edita" || v == "altera" || v == "corrige") return new Licao { Tipo = "atalho-ditar", Alvo = k, Passos = p };
            if (v == "esquece" || v == "apaga" || v == "remove" || v == "exclui")
                return new Licao { Tipo = "atalho-remover", Alvo = k, Pergunta = "Esquecer “" + k + "” e todos os seus passos?" };
            return Aviso("“" + k + "”\n" + Enumera(p));
        }
        m = InicioRotina.Match(f);
        if (!m.Success) return null;
        string nome = Ensino.Replace(m.Groups[1].Value, "");
        var partes = Divide.Match(nome);
        if (partes.Success && partes.Groups[2].Value.Contains(" ")) return Ensina(partes.Groups[1].Value, FimDoPedido(frase, partes.Groups[2].Value));
        if (nome != "" && !NomeValido(nome)) return Aviso("Diga “grava uma rotina chamada hora de estudar”.");
        return new Licao { Tipo = "atalho-ditar", Alvo = nome };
    }

    public sealed class Editor
    {
        readonly List<string> passos = new List<string>();
        string nome;
        public bool Ativo { get { return nome != null; } }
        public void Descarta() { nome = null; passos.Clear(); }
        public Acao Comeca(Acao a)
        {
            Descarta();
            nome = a.Alvo;
            var dados = ((Licao)a).Passos;
            if (dados != null) { passos.AddRange(dados); return Revisao(); }
            return Aviso(nome == "" ? "Que frase vai chamar a rotina?" : "Diga o primeiro passo. No fim, diga “salvar rotina”.");
        }
        Acao Revisao()
        {
            return Aviso("“" + nome + "”\n" + Enumera(passos) + "\nDiga outro passo, “salvar rotina” ou “cancelar”.");
        }
        public Acao Recebe(string frase)
        {
            string f = Chave(frase);
            if (CancelaRotina.IsMatch(f) || Regex.IsMatch(f, @"^(?:nao|cancela|cancelar|para|pare|descarta|esquece|deixa (?:quieto|pra la)|nao quero mais)$"))
            {
                Descarta();
                return Aviso("Descartei o rascunho.");
            }
            if (nome == "")
            {
                string k = Regex.Replace(Ensino.Replace(f, ""), @"^(?:o nome e|a frase e|chamada|vai ser) ", "");
                if (!NomeValido(k)) return Aviso("Escolha outra frase, como “hora de estudar”.");
                nome = k;
                return Aviso("Diga o primeiro passo. No fim, diga “salvar rotina”.");
            }
            if (Regex.IsMatch(f, @"^(?:(?:pode )?(?:salvar|salva|gravar|finaliza|finalizar|termina|terminar)(?: a)?(?: rotina| sequencia| gravacao)?|fim da rotina|terminei|pronto)$"))
            {
                if (passos.Count < 2) return Aviso("Diga mais um passo ou “cancelar”.");
                var a = Propoe(nome, passos.ToArray());
                if (a.Pergunta != null || a.Alvo == "Já aprendi essa frase.") Descarta();
                return a;
            }
            if (Regex.IsMatch(f, @"^(?:revisa|revisar|repete|mostra|le)(?: a rotina| os passos| a sequencia)?$")) return Revisao();
            if (Regex.IsMatch(f, @"^(?:volta|desfaz|(?:tira|remove|apaga|desfaz) (?:o )?ultimo passo)$"))
            {
                if (passos.Count == 0) return Aviso("Ainda não há passos.");
                passos.RemoveAt(passos.Count - 1);
                return Revisao();
            }
            int indice = -1;
            var troca = Regex.Match(f, @"^(?:troca|corrige|muda|altera) (?:o )?(?:(\w+) passo|passo (\w+)) (?:para|pra|por) (.+)$");
            if (troca.Success)
            {
                string n = troca.Groups[1].Value + troca.Groups[2].Value;
                int i;
                if (!int.TryParse(n, out i)) i = Array.IndexOf("primeiro segundo terceiro quarto quinto sexto setimo oitavo".Split(' '), n) + 1;
                if (i == 0) i = Array.IndexOf("um dois tres quatro cinco seis sete oito".Split(' '), n) + 1;
                if (i < 1 || i > passos.Count) return Aviso("Esse passo ainda não existe.");
                indice = i - 1; f = troca.Groups[3].Value;
            }
            else if (Regex.IsMatch(f, @"^(?:nao )?(?:eu )?quis dizer "))
            {
                f = Regex.Replace(f, @"^(?:nao )?(?:eu )?quis dizer ", "");
                indice = passos.Count - 1;
            }
            f = Regex.Replace(f, @"^(?:e )?(?:primeiro passo|segundo passo|terceiro passo|proximo passo|depois|agora|em seguida|por fim|adiciona o passo) ", "");
            var novos = Separa(FimDoPedido(frase, f));
            var previa = new List<string>(passos);
            if (indice >= 0) previa.RemoveAt(indice);
            previa.InsertRange(indice < 0 ? previa.Count : indice, novos);
            Acao[] plano;
            string erro = ValidaPassos(nome, previa.ToArray(), out plano, true);
            if (erro != null) return Aviso(erro);
            passos.Clear(); passos.AddRange(previa);
            if (indice >= 0 || novos.Length > 1) return Revisao();
            return Aviso("Passo " + passos.Count + " — " + novos[0] + ". " + (passos.Count < 2 ? "Diga o próximo." : "Outro passo ou “salvar rotina”."));
        }
    }

    // Uma única execução por vez. Confere TODOS os passos antes do primeiro
    // efeito e nunca devolve um passo desconhecido à IA ou à caixa de comandos.
    public static async Task<string> ExecutaRotina(Acao a, Func<Acao, Task<string>> faz, Action<string> mostra, CancellationToken parar)
    {
        var licao = a as Licao;
        if (licao == null || licao.Tipo != "atalho-rotina" || Passos(a.Alvo) != licao.Passos) return "A rotina mudou. Peça de novo.";
        Acao[] plano;
        string erro = ValidaPassos(a.Alvo, licao.Passos, out plano);
        if (erro != null) return erro;
        var respostas = new List<string>();
        for (int i = 0; i < plano.Length; i++)
        {
            parar.ThrowIfCancellationRequested();
            Acao passo = plano[i];
            string texto = licao.Passos[i];
            mostra("Passo " + (i + 1) + " de " + plano.Length + " — " + texto);
            if (passo.Tipo == "rotina-espera")
            {
                await Task.Delay(passo.Num * 1000, parar);
                continue;
            }
            // O prazo de um lembrete conta do momento deste passo.
            if (passo.Tipo == "lembrete")
            {
                passo = Resolve(texto);
                if (passo == null || passo.Tipo != "lembrete") return "Parei no passo " + (i + 1) + ". Confira o horário do lembrete.";
            }
            string r;
            try { r = await faz(passo); }
            catch (OperationCanceledException) { throw; }
            catch (Exception e) { return "Parei no passo " + (i + 1) + ". " + e.Message; }
            parar.ThrowIfCancellationRequested();
            if (string.IsNullOrEmpty(r) || passo.Tipo != "foco-fim" && (Comando.Falhou(r) || Regex.IsMatch(r, @"^(Não |Isso eu ainda|Me diga sua cidade|O Spotify não)|Não consegui dar o play")))
                return "Parei no passo " + (i + 1) + ". " + r;
            if (Regex.IsMatch(passo.Tipo, @"^(?:tempo|previsao|hora|data|resumo|lembretes?|computador|disco|rede|internet)$")) respostas.Add(r);
        }
        return "Concluí “" + a.Alvo + "”." + (respostas.Count == 0 ? "" : "\n" + string.Join("\n", respostas));
    }
}
