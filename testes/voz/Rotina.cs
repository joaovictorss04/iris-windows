// Prova em cópia descartável. A janela é construída sem Show(), sem registrar
// teclas, iniciar serviços, abrir sites ou usar o microfone. Só executa lições e foco.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;

class Rotina
{
    static int n;
    static readonly string pasta = AppDomain.CurrentDomain.BaseDirectory;
    static void Confere(bool ok, string caso)
    {
        if (!ok) throw new Exception("Falhou: " + caso);
        n++;
    }
    static Acao Le(string f) { return Cerebro.Compreende(Ouvido.Algarismos(f)); }
    static void Tipo(string f, string tipo, string alvo = null, int num = -999)
    {
        Acao a = Le(f);
        Confere(a.Tipo == tipo && (alvo == null || alvo == a.Alvo) && (num == -999 || num == a.Num),
            f + " -> " + a.Tipo + " " + a.Alvo + " " + a.Num);
    }
    static void Segue(string depois, string primeiro, string tipo, string alvo = null, int num = -999)
    {
        Acao a = Iris.Seguimento(depois, Le(primeiro));
        Confere(tipo == null ? a == null : a != null && a.Tipo == tipo && (alvo == null || a.Alvo == alvo) &&
            (num == -999 || a.Num == num), primeiro + " / " + depois);
    }
    static object Campo(Iris g, string nome) { return typeof(Iris).GetField(nome, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(g); }
    static void Responde(Iris g, string fala)
    {
        var sim = typeof(Iris).GetMethod("RespostaPendente", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(g, new object[] { fala });
        Confere(g.Modo == "pedido" && sim != null, "pergunta e resposta " + fala);
        typeof(Iris).GetMethod("Responde", BindingFlags.NonPublic | BindingFlags.Instance).Invoke(g, new[] { sim });
    }
    static string Escuta(string d, string nome)
    {
        var wav = Path.Combine(d, nome + ".wav");
        if (!File.Exists(wav)) throw new FileNotFoundException(wav);
        File.WriteAllText(Environment.GetEnvironmentVariable("IRIS_OUVIDO_TESTE"), "wav:" + wav);
        var o = Task.Run(() => Ouvido.Escuta()).Result;
        Console.WriteLine(nome + " -> " + o.Texto);
        Confere(o.Erro == null && !o.Silencio && o.Entendeu, "Whisper " + nome + " " + o.Erro);
        return o.Texto;
    }
    static List<Acao> Simula(string frase, out string resultado, int falha = 0)
    {
        var l = new List<Acao>();
        resultado = Atalhos.ExecutaRotina(Le(frase), a =>
        {
            l.Add(a);
            return Task.FromResult(l.Count == falha ? "Não achei a janela." : "OK");
        }, x => {}, CancellationToken.None).GetAwaiter().GetResult();
        return l;
    }
    static void Sequencias(Iris g, string[] args)
    {
        string r;
        Tipo("Spotify tela cheia", "tela-midia", "spotify", 1);
        Tipo("Abre o Spotify e coloca ele em tela cheia", "tela-midia", "spotify", 2);
        Tipo("tela cheia no YouTube", "tela-midia", "youtube", 1);
        Tipo("tira o YouTube da tela cheia", "tela-midia", "youtube", -1);
        Tipo("abre o Spotify, então ela cheia", "tela-midia", "spotify", 2);
        Tipo("sai da tela cheia do Spotify", "tela-midia", "spotify", -1);
        Tipo("abrir o YouTube em tela cheia", "tela-midia", "youtube", 2);
        Tipo("Íris, bota o You Tube em tela cheia", "tela-midia", "youtube", 1);
        Tipo("não coloca o Spotify em tela cheia", "fala");
        Tipo("YouTube e Spotify em tela cheia", "fala");
        Tipo("Cheia.", "fala");
        Segue("o Spotify", "Cheia", "tela-midia", "spotify", 1);
        Segue("cheia", "abre o YouTube", "tela-midia", "youtube", 1);
        Segue("tela cheia", "abre o YouTube", "tela-midia", "youtube", 1);
        Segue("coloca em tela cheia", "abre o Spotify", "tela-midia", "spotify", 1);
        Segue("tira o Spotify da tela cheia", "abre o YouTube", "tela-midia", "spotify", -1);
        Segue("tela cheia no YouTube", "abre o Spotify", "tela-midia", "youtube", 1);
        Confere(TelaMidia.Botao("Entrar na tela cheia") == 1 && TelaMidia.Botao("Sair da tela cheia") == -1, "controle do Spotify");
        Confere(TelaMidia.Botao("Tela inteira (f)") == 1 && TelaMidia.Botao("Sair da tela inteira (f)") == -1, "player");
        Confere(TelaMidia.Botao("Playlist tela cheia") == 0, "só o botão");
        Confere(TelaMidia.YouTube("(2) YouTube - Google Chrome") && TelaMidia.YouTube("Aula - YouTube - Perfil - Google Chrome"), "aba do YouTube");
        Confere(!TelaMidia.YouTube("YouTube - Pesquisa Google - Google Chrome") && !TelaMidia.YouTube("YouTube Music - Google Chrome") &&
            !TelaMidia.YouTube("Spotify - Google Chrome") && !TelaMidia.YouTube("YouTube tutorial - Microsoft Edge"), "outras abas");
        var pedido = "Quando eu disser modo foco, abre o YouTube, pesquisa por matemática e depois começa um foco de vinte e cinco minutos";
        Tipo(pedido, "atalho-gravar", "modo foco");
        g.Pede(pedido); Responde(g, "não");
        Confere(Atalhos.Pedido("modo foco") == null, "recusou a sequência");
        g.Pede(pedido); Responde(g, "pode salvar");
        Atalhos.Carrega(pasta);
        Tipo("modo foco", "atalho-rotina");
        var acoes = Simula("modo foco", out r);
        Confere(acoes.Count == 3 && acoes[0].Alvo == "youtube.com" && acoes[1].Tipo == "youtube-busca" &&
            acoes[1].Alvo == "matematica" && acoes[2].Tipo == "foco" && acoes[2].Num == 25, "ordem e contexto");
        Confere(Simula("modo foco", out r, 2).Count == 2 && r.Contains("passo 2"), "para no erro");
        Tipo("cinema", "site", "mail.google.com");
        Confere(Atalhos.Faz(Le("quais comandos eu te ensinei")).Contains("modo foco"), "lista completa");
        Confere(Atalhos.Faz(Le("mostra minhas rotinas")).Contains("modo foco"), "lista de rotinas");
        Confere(Atalhos.Faz(Le("mostra a rotina modo foco")).Contains("3. comeca"), "revisar");
        Atalhos.Faz(Le("Quando eu disser bom dia, abre o Spotify e o WhatsApp"));
        acoes = Simula("bom dia", out r);
        Confere(acoes.Count == 2 && acoes[0].Alvo.ToLowerInvariant().Contains("spotify") && acoes[1].Alvo.ToLowerInvariant().Contains("whatsapp"), "dois apps");
        Tipo("quando eu disser começo do dia, abra o Spotify, o WhatsApp e o YouTube", "atalho-gravar", "comeco do dia");
        Tipo("quando eu disser rotina da manhã, abra o Gmail, depois abra a calculadora e me lembre em dez minutos de beber água", "atalho-gravar", "rotina da manha");
        Tipo("cria uma rotina chamada meu dia, abrir o Gmail, colocar o volume em 30 e iniciar um foco de 25 minutos", "atalho-gravar", "meu dia");
        Tipo("quando eu disser meu teste, espera vinte segundos e depois espera cinco segundos", "atalho-aviso");
        Tipo("quando eu disser meu teste, abre o Gmail e depois", "atalho-aviso");
        Tipo("quando eu disser meu teste, começa um foco de 15 minutos e depois coloca em tela cheia", "atalho-aviso");
        Atalhos.Faz(Le("quando eu disser assistir aula, abre o YouTube e depois coloca o vídeo em tela cheia"));
        acoes = Simula("assistir aula", out r);
        Confere(acoes.Count == 2 && acoes[1].Tipo == "tela-midia" && acoes[1].Alvo == "youtube", "tela do YouTube");
        Atalhos.Faz(Le("quando eu disser hora da música abre o Spotify e depois coloca em tela cheia"));
        acoes = Simula("hora da música", out r);
        Confere(acoes.Count == 2 && acoes[1].Tipo == "tela-midia" && acoes[1].Alvo == "spotify", "tela do Spotify");
        foreach (var x in new[] { "desliga o PC", "manda uma mensagem para o João", "clica em pagar", "digita o texto",
            "me diz a senha", "apaga tudo", "esvazia a lixeira", "espera 70 segundos", "executa a rotina modo foco", "inventa o nada" })
            Tipo("quando eu disser meu teste, abre o YouTube e depois " + x, "atalho-aviso");
        Tipo("quando eu disser novo dia, " + string.Join(" e depois ", Enumerable.Repeat("abre o Gmail", 9)), "atalho-aviso");
        g.Pede("termina o foco");
        g.Pede("quero te ensinar uma sequência de ações");
        g.Pede("meu intervalo");
        g.Pede("começa um foco de cinco minutos");
        g.Pede("termina o foco");
        g.Pede("apaga tudo");
        g.Pede("revisa");
        Confere(!(bool)Campo(g, "foco") && Atalhos.Pedido("meu intervalo") == null, "ditado sem efeitos");
        g.Pede("desfaz o último passo");
        g.Pede("começa um foco de dez minutos");
        g.Pede("troca o segundo passo por foco de vinte minutos");
        g.Pede("salvar rotina");
        Confere(((Acao)Campo(g, "esperando")).Pergunta.Contains("2. foco de 20 minutos"), "revisou antes de salvar");
        Responde(g, "pode sim");
        Confere(!(bool)Campo(g, "foco"), "confirmar não executa");
        Atalhos.Carrega(pasta);
        g.Pede("meu intervalo");
        Confere((bool)Campo(g, "foco") && ((TimeSpan)Campo(g, "focoTotal")).TotalMinutes == 20, "execução na janela após recarregar");
        g.Pede("edita a rotina meu intervalo");
        g.Pede("não, eu quis dizer foco de meia hora"); g.Pede("salva a rotina"); Responde(g, "não");
        Confere(Atalhos.Pedido("meu intervalo").Contains("20 minutos"), "edição recusada");
        g.Pede("edita a rotina meu intervalo");
        g.Pede("troca o passo dois para foco de meia hora"); g.Pede("pronto"); Responde(g, "pode");
        g.Pede("executa a rotina meu intervalo");
        Confere(((TimeSpan)Campo(g, "focoTotal")).TotalMinutes == 30, "edição aceita");
        g.Pede("grava uma rotina chamada meu treino"); g.Pede("termina o foco"); g.Pede("cancela a rotina");
        Confere(Atalhos.Pedido("meu treino") == null && (bool)Campo(g, "foco"), "cancela o ensino");
        g.Pede("quando eu disser pequeno teste, termina o foco e espera dez segundos e começa um foco de vinte minutos");
        Responde(g, "pode"); g.Pede("pequeno teste");
        Confere(!(bool)Campo(g, "foco") && Campo(g, "rotina") != null, "pausa real");
        g.Pede("para a rotina");
        var frame = new DispatcherFrame();
        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() => frame.Continue = false));
        Dispatcher.PushFrame(frame);
        Confere(!(bool)Campo(g, "foco") && Campo(g, "rotina") == null, "a interrupção impede os próximos passos");
        g.Pede("esquece a rotina meu intervalo"); Responde(g, "pode esquecer"); Atalhos.Carrega(pasta);
        Confere(Atalhos.Pedido("meu intervalo") == null && Atalhos.Pedido("modo foco") != null, "apaga só a rotina pedida");
        if (args.Length > 0)
        {
            g.Pede(Escuta(args[0], "grava")); g.Pede(Escuta(args[0], "foco"));
            g.Pede(Escuta(args[0], "segundo")); g.Pede(Escuta(args[0], "salva"));
            Responde(g, "pode sim"); Atalhos.Carrega(pasta);
            g.Pede(Escuta(args[0], "chama"));
            Confere((bool)Campo(g, "foco") && ((TimeSpan)Campo(g, "focoTotal")).TotalMinutes == 30, "ditado por WAV");
            foreach (var x in new[] { "spotify", "youtube" }) Tipo(Escuta(args[0], x), "tela-midia", x);
        }
        File.WriteAllText(Path.Combine(pasta, "atalhos.json"), "{\"falso\":[\"abre o youtube\",\"desliga o pc\"]}");
        Atalhos.Carrega(pasta);
        Confere(Simula("falso", out r).Count == 0 && r.Contains("passo 2"), "pré-validação antes da primeira ação");
    }
    static void Teste(string[] args)
    {
        if (!File.Exists(Path.Combine(pasta, "teste-isolado")) || File.Exists(Path.Combine(pasta, "atalhos.json")))
            throw new Exception("Use uma pasta vazia de teste.");
        foreach (string x in new[] { "LOCAL", "CHAMADO", "BARRA", "PULAR", "MEMORIA", "CADERNO", "DESPERTAR" })
            Environment.SetEnvironmentVariable("IRIS_SEM_" + x, "1");
        Environment.SetEnvironmentVariable("IRIS_OUVIDO_TESTE", Path.Combine(pasta, "entrada.txt"));
        if (args.Length == 0) Environment.SetEnvironmentVariable("IRIS_SEM_IA", "1");
        Cerebro.Carrega(pasta); Cerebro.AppsProntos.WaitOne(15000);
        var p = new Antecipacao();
        p.Observa("Íris, abra o You");
        Confere(p.Sugestao == "youtube" && p.Confirma("abra o You") == null, "prefixo sem execução");
        Confere(p.Confirma("abra o YouTube").Alvo == "youtube.com", "destino antecipado");
        p.Observa("Abra, IU!");
        Confere(p.Sugestao == "youtube" && p.Confirma("abra iu") == null && p.Confirma("abra youtube").Alvo == "youtube.com", "prefixo ouvido como IU");
        foreach (string f in new[] { "abra o YouTube Music", "abra o YouTube, não", "não abra o YouTube", "abre o Gmail", "cancela", "apaga tudo" })
            Confere(p.Confirma(f) == null, f);
        p.Observa("abra o YouTube Music");
        Confere(p.Confirma("abra o YouTube Music").Alvo == "music.youtube.com" && p.Confirma("abra o YouTube") == null, "mudança");
        p.Observa("abre o Google D"); Confere(p.Sugestao == null, "prefixo ambíguo");
        p.Observa("desliga o computador"); Confere(p.Confirma("desliga o computador") == null, "sem comando sério antecipado");
        Confere(Antecipacao.Espera("Abriu!", true) > 1 && Antecipacao.Espera("abre o You", true) > 1, "pausa incompleta");
        Confere(Antecipacao.Espera("abre o YouTube", true) < .7 && Antecipacao.Espera("abre o YouTube", false) > 1, "confiança");
        Tipo("abre o YouTube, quer dizer, abre o Gmail", "site", "mail.google.com");
        Tipo("abre o YouTube e pesquisa por desenho", "youtube-busca", "desenho");
        Tipo("íris. abra o you tube", "site", "youtube.com");
        Tipo("entra no YouTube Studio", "site", "studio.youtube.com");
        Tipo("abre o g1", "site", "g1.globo.com");
        Tipo("coloca o brilho em trinta e três", "brilho", "por", 33);
        Tipo("volume em zero", "volume", "", 0);
        Tipo("volume na metade", "volume", "", 50);
        Tipo("inicia o foco de uma hora e meia", "foco", "", 90);
        Tipo("escreve o volume em vinte e dois", "escrever", "o volume em vinte e dois");
        foreach (var f in new[] { "abra o You", "abre o Google D", "não abra o YouTube", "abre o YouTube não quero mais",
            "abre o YouTube, deixa pra lá", "não aumenta o volume", "não quero que coloque o volume em vinte", "não" }) Tipo(f, "fala");
        foreach (var f in new[] { "desliga o pc", "fecha todas as janelas", "esvazia a lixeira" })
            Confere(Le(f).Pergunta != null, "confirmação mantida " + f);
        Confere(Voz.NaoEraComigo("abre o ChatGPT", .2, true) == null, "abrir ChatGPT");
        Confere(Voz.NaoEraComigo("ChatGPT, abra o YouTube", .2, true) != null, "outro assistente");
        Confere(Voz.NaoEraComigo("Íris, abre o Chrome", .2, false) != null, "incerteza");
        Segue("e amanhã?", "como está o tempo", "previsao", "amanha");
        Segue("e a mínima?", "tempo amanhã", "previsao", "amanha");
        Segue("e amanhã?", "abre o Gmail", null);
        Segue("YouTube Music", "abra o You", "site", "music.youtube.com");
        Segue("não", "abra o iu", null);
        Segue("apaga tudo", "abra o You", null);
        Segue("agora trinta e cinco", "volume em 40", "volume", "", 35);
        Segue("agora em vinte", "brilho em 60", "brilho", "por", 20);
        Segue("pesquisa por desenho", "abre o YouTube", "youtube-busca", "desenho");
        Segue("pesquisa no Google desenho", "abre o YouTube", null);
        Segue("e no Google?", "pesquisa desenho no youtube", "pesquisar", "desenho");
        foreach (string f in new[] { "quando eu disser sim, abre o Gmail", "quando eu disser teste, desliga o PC",
            "quando eu disser teste, esvazia a lixeira", "quando eu disser teste, manda uma mensagem pra mãe",
            "quando eu disser teste, abre o youtube e depois apaga tudo", "quando eu disser teste, abre exemplo.xyz",
            "quando eu disser teste, apaga a memória", "quando eu disser teste", "quando eu disser teste executa qualquer coisa" })
            Tipo(f, "atalho-aviso");
        string ensina = "Íris, quando eu disser hora de estudar, começa um foco de vinte minutos";
        string sim = "pode", nao = "não", usa = "hora de estudar", esquece = "esquece o atalho hora de estudar";
        string correcao = "não, eu quis dizer foco de meia hora", corrige = "corrige o atalho hora de estudar para foco de 45 minutos";
        if (args.Length > 0)
        {
            ensina = Escuta(args[0], "aprender");
            sim = Escuta(args[0], "aceita");
            nao = Escuta(args[0], "nega");
            correcao = Escuta(args[0], "corrige");
            corrige = Escuta(args[0], "atualizar");
        }
        // Exercita a janela real e os mesmos eventos de confirmação, sem exibi-la.
        var g = new Iris { Parado = true };
        Tipo(ensina, "atalho-gravar", "hora de estudar"); g.Pede(ensina);
        Confere(!(bool)Campo(g, "foco") && Atalhos.Frases().Length == 0, "ensino não executa");
        Responde(g, nao);
        Confere(Atalhos.Frases().Length == 0, "negou o ensino");
        g.Pede(ensina); Responde(g, sim);
        Confere(!(bool)Campo(g, "foco") && Atalhos.Frases().Length == 1, "aprendeu sem disparar");
        Atalhos.Carrega(pasta);
        if (args.Length > 0) usa = Escuta(args[0], "apelido");
        Tipo(usa, "foco", "", 20); g.Pede(usa);
        Confere((bool)Campo(g, "foco") && ((TimeSpan)Campo(g, "focoTotal")).TotalMinutes == 20, "executou o atalho após recarregar");
        Confere(Atalhos.Chave(correcao).Contains("quis dizer foco de meia hora"), "correção falada");
        g.Pede(correcao); Responde(g, sim);
        Tipo("Íris, hora de estudar!", "foco", "", 30);
        Tipo(corrige, "atalho-gravar"); g.Pede(corrige); Responde(g, nao); Tipo(usa, "foco", "", 30);
        g.Pede(corrige); Responde(g, sim); Tipo(usa, "foco", "", 45);
        Confere(Atalhos.Faz(Le("meus atalhos")).Contains("45"), "lista");
        if (args.Length > 0) esquece = Escuta(args[0], "esqueca");
        Tipo(esquece, "atalho-remover"); g.Pede(esquece); Responde(g, sim); Atalhos.Carrega(pasta);
        Confere(Atalhos.Frases().Length == 0, "removeu o atalho");
        Tipo(usa, "foco", "", 25);
        var a = Le("aprende que cinema significa abre o YouTube"); Confere(a.Tipo == "atalho-gravar", "aprende que");
        Atalhos.Faz(a); Tipo("cinema", "site", "youtube.com"); p.Observa("cinema");
        Atalhos.Faz(Le("quando eu falar cinema abre o Gmail"));
        Confere(p.Confirma("cinema") == null, "plano vencido"); Tipo("cinema", "site", "mail.google.com");
        Tipo("quando eu disser filme, cinema", "atalho-aviso");
        var agr = new DateTime(2026, 12, 21, 8, 0, 0); Agenda.Agora = () => agr;
        Atalhos.Faz(Le("quando eu disser hidratação, me lembra em dez minutos de beber água"));
        agr = agr.AddHours(4);
        Confere(Le("hidratação").Lembrete.Avisa.EndsWith("12:10:00"), "lembrete relativo");
        Sequencias(g, args);
        string arq = Path.Combine(pasta, "atalhos.json");
        File.WriteAllText(arq, "{"); Atalhos.Carrega(pasta);
        Tipo("quando eu disser cinema, abre o Gmail", "atalho-aviso");
        Confere(File.ReadAllText(arq) == "{", "arquivo ilegível preservado");
    }
    [STAThread] static int Main(string[] args)
    {
        try { Teste(args); Console.WriteLine("OK - " + n + " verificações"); return 0; }
        catch (Exception e) { Console.Error.WriteLine(e); return 1; }
        finally { Motor.Encerra(); }
    }
}
