// Chamar pelo nome, sem apertar nada (autorizado por ele em 19/12/2026): o reconhecedor de fala do próprio Windows fica atento só ao nome "Íris".
// Ele não entende nem guarda mais nada: a lista dele tem só os jeitos de chamar. Quando ouve, a janela abre o ouvido de sempre (o Whisper) para o pedido.
// Enquanto ela ouve um pedido, ele se cala, para o nome dito no meio da frase não chamar de novo. O Ctrl+Alt+G continua valendo.
// "Para de me ouvir" desliga; "pode me ouvir de novo" liga. Nada vai para o disco nem para fora do PC.
using System;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using Windows.Media.SpeechRecognition;

public static class Chamado
{
    static SpeechRecognizer r; static bool ligado, rodando, mexendo, pausado; static DateTime ultimo;
    public static Action Ouviu; // a janela decide o que fazer
    public static Action<string> Diz; // prova: anota tudo o que o Windows achou que ouviu, com a certeza
    static readonly string[] Jeitos = { "íris", "ei íris", "oi íris", "ô íris", "olá íris", "fala íris", "ei íris tudo bem" };
    public static long Quando; public static double Atraso;
    public static double Durou; public static bool ComFrase; // ComFrase: o Windows aceitou o nome no começo de frase maior // quanto durou a fala em que ele ouviu o nome (para o ouvido pegar o pedido dito junto)
    // O nome sozinho ou no começo de uma frase maior ("Íris, abre o YouTube"): o resto é "lixo" para ele, e o Whisper entende depois.
    static string Gramatica() { return "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<grammar version=\"1.0\" xml:lang=\"pt-BR\" root=\"nome\" xmlns=\"http://www.w3.org/2001/06/grammar\"><rule id=\"nome\" scope=\"public\"><one-of>" + string.Concat(Jeitos.Select(j => "<item>" + j + "</item>")) + "</one-of><item repeat=\"0-1\"><ruleref special=\"GARBAGE\"/></item></rule></grammar>"; }

    public static async Task<string> Liga()
    {
        ligado = true; Vigia();
        if (r == null)
        {
            if (!SpeechRecognizer.SupportedGrammarLanguages.Any(x => x.LanguageTag == "pt-BR")) { ligado = false; return "Falta o pacote de fala em português do Windows para eu ouvir meu nome."; }
            try
            {
                var n = new SpeechRecognizer(new Windows.Globalization.Language("pt-BR"));
                // 20/12/2026: com a gramática do "nome + lixo" o Windows parou de entregar qualquer resultado (de 03:34 em diante, nem "rejeitado"). Volta à lista simples, que acordava com a voz dele.
                // O pedido dito junto ("Íris, abre o YouTube") continua: os 8 s de som guardados vão para o Whisper.
                if (Environment.GetEnvironmentVariable("IRIS_NOME_GRAMATICA") == "1") try { string arq = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "iris-nome.grxml"); System.IO.File.WriteAllText(arq, Gramatica(), new System.Text.UTF8Encoding(true)); n.Constraints.Add(new SpeechRecognitionGrammarFileConstraint(await Windows.Storage.StorageFile.GetFileFromPathAsync(arq), "nome")); }
                catch (Exception) { n.Constraints.Clear(); n.Constraints.Add(new SpeechRecognitionListConstraint(Jeitos, "nome")); }
                else n.Constraints.Add(new SpeechRecognitionListConstraint(Jeitos, "nome"));
                var c = await n.CompileConstraintsAsync();
                ComFrase = c.Status == SpeechRecognitionResultStatus.Success; Anota("gramática do nome: " + c.Status);
                if (c.Status != SpeechRecognitionResultStatus.Success) { n.Constraints.Clear(); n.Constraints.Add(new SpeechRecognitionListConstraint(Jeitos, "nome")); c = await n.CompileConstraintsAsync(); } // sem o "lixo": só o nome sozinho
                if (c.Status != SpeechRecognitionResultStatus.Success) { n.Dispose(); ligado = false; return "O Windows não aceitou ouvir meu nome (" + c.Status + ")."; }
                n.ContinuousRecognitionSession.AutoStopSilenceTimeout = TimeSpan.FromHours(6);
                n.ContinuousRecognitionSession.ResultGenerated += (s, e) => { if (r == n) Escutou(e.Result); };
                n.ContinuousRecognitionSession.Completed += (s, e) => { if (r != n) return; rodando = false; if (pausado) return; Anota("o Windows parou a escuta (" + e.Status + "), religando"); Recomeca(); }; // parou sozinho (silêncio longo, microfone trocado): volta
                r = n;
            }
            catch (Exception e) { ligado = false; return "Não consegui ficar atenta ao meu nome: " + e.Message; }
        }
        await Acerta(); if (Environment.GetEnvironmentVariable("IRIS_PRE_ROLL") == "1") Ouvido.LigaAntes(); NomeComSom.Liga(); return null;
    }
    public static async void Desliga() { ligado = false; Ouvido.DesligaAntes(); await Acerta(); }
    public static bool Ligado { get { return ligado; } }
    public static bool Rodando { get { return rodando; } }
    public static bool Pausado { get { return pausado; } }
    // Com música ou vídeo tocando, quem reconhece o nome é o ouvido dela, no som já limpo (NomeComSom, em Microfone.cs).
    public static void PeloOuvido()
    {
        Anota("o nome veio com som tocando"); if (pausado || !ligado || (DateTime.Now - ultimo).TotalSeconds < 2) return; ultimo = DateTime.Now; Durou = 0; Quando = System.Diagnostics.Stopwatch.GetTimestamp(); Atraso = 0; var o = Ouviu; if (o != null) o();
    }

    // Enquanto ela ouve um pedido, fica quieto.
    public static async void Pausa() { pausado = true; await Acerta(); }
    // 20/12/2026: depois de pausar e voltar, o reconhecedor do Windows às vezes fica "ligado" mas surdo (não entrega nem "rejeitado").
    // Então, ao voltar, ela joga fora o reconhecedor velho e cria outro do zero.
    public static async void Retoma()
    {
        pausado = false; await Task.Delay(700); if (pausado || !ligado) return;
        if (!await Renova("recriando a escuta do nome")) await Acerta();
    }
    static async Task<bool> Renova(string porque)
    {
        var velho = r; if (velho == null) return false; mexendo = false; r = null; rodando = false; Anota(porque); try { await velho.ContinuousRecognitionSession.CancelAsync(); } catch (Exception) { } try { velho.Dispose(); } catch (Exception) { }
        string e = await Liga(); if (e != null) Anota("erro ao recriar: " + e); return true;
    }
    // Vigia (20/12/2026): o reconhecedor às vezes para de receber som sem avisar (nem "rejeitado"). Sem nada por 30 s, recria. Em silêncio isso não custa nada.
    static System.Threading.Timer vigia; static DateTime ultimoSom = DateTime.Now; static int renovando;
    static void Vigia()
    {
        if (vigia != null) return;
        vigia = new System.Threading.Timer(delegate { if (!ligado || pausado || (DateTime.Now - ultimoSom).TotalSeconds < 45) return; if (System.Threading.Interlocked.Exchange(ref renovando, 1) == 1) return; ultimoSom = DateTime.Now; Task.Run(async () => { try { await Renova("45 s sem receber som: recriando a escuta"); } finally { renovando = 0; } }); }, null, 5000, 5000);
    }

    static void Anota(string t) { var dz = Diz; if (dz != null) dz(DateTime.Now.ToString("HH:mm:ss") + " [" + t + "]"); }
    static void Escutou(SpeechRecognitionResult x)
    {
        ultimoSom = DateTime.Now;
        var dz = Diz; if (dz != null && x != null) dz(DateTime.Now.ToString("HH:mm:ss") + " \"" + x.Text + "\" " + x.Status + " " + x.Confidence + " " + x.RawConfidence.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture));
        if (x == null || x.Status != SpeechRecognitionResultStatus.Success || pausado || !ligado) return;
        // Com a voz dele (20/12/2026) o Windows deu "íris" com certeza baixa 0,29 e média 0,47–0,55; uma frase qualquer veio "Rejected". Antes só passava alta ou média ≥ 0,6, e ela não acordava.
        // Agora: alta, média, ou baixa a partir de 0,25. Se acordar à toa, a fala que vem depois passa pelo "não era comigo" e ela fica quieta.
        if (x.Confidence == SpeechRecognitionConfidence.Rejected || x.Confidence == SpeechRecognitionConfidence.Low && x.RawConfidence < .15) return; // 20/12/2026: 0,25 deixava passar "íris" Low 0,21 sem acordar
        if ((DateTime.Now - ultimo).TotalSeconds < 2) return; ultimo = DateTime.Now; Durou = x.PhraseDuration.TotalSeconds; NomeComSom.Acordou = false;
        Quando = System.Diagnostics.Stopwatch.GetTimestamp(); try { Atraso = (DateTimeOffset.Now - (x.PhraseStartTime + x.PhraseDuration)).TotalMilliseconds; } catch (Exception) { Atraso = -1; } // medida: quanto o Windows demorou para avisar depois de você terminar de falar o nome
        var o = Ouviu; if (o != null) o();
    }

    static async void Recomeca() { await Task.Delay(1500); await Acerta(); }

    // Deixa a escuta ligada ou desligada conforme o estado de agora.
    static async Task Acerta()
    {
        if (r == null || mexendo) return; mexendo = true;
        try
        {
            bool quer = ligado && !pausado;
            if (quer && !rodando) { await r.ContinuousRecognitionSession.StartAsync(); rodando = true; ultimoSom = DateTime.Now; Vigia(); Anota("escuta do nome ligada"); }
            else if (!quer && rodando) { rodando = false; await r.ContinuousRecognitionSession.CancelAsync(); Anota(pausado ? "pausada enquanto ouve um pedido" : "desligada"); }
        }
        catch (Exception e) { rodando = false; Anota("erro ao ligar a escuta: " + e.Message); } // microfone ocupado ou sem microfone: tenta de novo na próxima
        finally { mexendo = false; }
        if (r != null && (ligado && !pausado) != rodando) Recomeca(); // mudou enquanto mexia
    }
}

// Ponte para esperar as ações do Windows que não devolvem nada (StartAsync, CancelAsync).
public static class PonteAcao
{
    public static TaskAwaiter GetAwaiter(this Windows.Foundation.IAsyncAction o)
    {
        var t = new TaskCompletionSource<bool>();
        o.Completed = (x, e) => { if (e == Windows.Foundation.AsyncStatus.Completed) t.TrySetResult(true); else if (e == Windows.Foundation.AsyncStatus.Canceled) t.TrySetCanceled(); else t.TrySetException(x.ErrorCode ?? new Exception("falhou")); };
        return ((Task)t.Task).GetAwaiter();
    }
}
