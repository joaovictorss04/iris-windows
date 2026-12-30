// O ouvido: o Whisper que já está no PC (entende qualquer frase); sem ele, o reconhecedor do próprio Windows, só com os pedidos conhecidos.
// Os dois rodam aqui. Nada é gravado em disco nem enviado.
// O microfone só abre quando você chama, e fecha assim que você termina de falar.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using Windows.Media.SpeechRecognition;

public class Ouvida { public string Texto = ""; public bool Entendeu, Silencio; public string Erro; public Antecipacao Plano; }

public static class Ouvido
{
    static SpeechRecognizer r; static Task<string> preparo; static Windows.Foundation.IAsyncOperation<SpeechRecognitionResult> agora; public static Action<string> Parcial; public static int Frases;
    static readonly string teste = Environment.GetEnvironmentVariable("IRIS_OUVIDO_TESTE"); // nos testes, "ouve" deste arquivo e não abre o microfone
    public static Task<string> Prepara() { return preparo ?? (preparo = Monta()); }

    static async Task<string> Monta()
    {
        if (teste != null || Motor.TemOuvido) return null;
        try
        {
            await Task.Run(() => Cerebro.AppsProntos.WaitOne(20000)); string arq = Path.Combine(Path.GetTempPath(), "iris-fala.grxml"); File.WriteAllText(arq, Gramatica(), new UTF8Encoding(true));
            var l = new Windows.Globalization.Language("pt-BR"); if (!SpeechRecognizer.SupportedGrammarLanguages.Any(x => x.LanguageTag == "pt-BR")) return "Falta o pacote de fala em português do Windows.";
            r = new SpeechRecognizer(l); r.Constraints.Add(new SpeechRecognitionGrammarFileConstraint(await Windows.Storage.StorageFile.GetFileFromPathAsync(arq)));
            r.Timeouts.InitialSilenceTimeout = TimeSpan.FromSeconds(7); r.Timeouts.EndSilenceTimeout = TimeSpan.FromSeconds(.9); r.Timeouts.BabbleTimeout = TimeSpan.FromSeconds(12);
            r.HypothesisGenerated += (s, e) => { var plano = planoWindows; if (plano != null) Mostra(plano, e.Hypothesis.Text); };
            var c = await r.CompileConstraintsAsync(); return c.Status == SpeechRecognitionResultStatus.Success ? null : "O Windows não aceitou a lista de pedidos (" + c.Status + ").";
        }
        catch (Exception e) { preparo = null; return "O reconhecimento de fala não abriu: " + e.Message; }
    }

    // Enquanto ela espera o nome, guarda só os últimos 8 segundos de som, na memória (nunca no disco), para pegar o pedido dito junto: "Íris, abre o YouTube".
    static Captura antes;
    static Antecipacao planoWindows;
    static void Mostra(Antecipacao plano, string texto)
    {
        if (string.IsNullOrWhiteSpace(texto)) return;
        plano.Observa(texto);
        var p = Parcial;
        if (p != null) p(plano.Sugestao == null ? texto : texto + "  ·  " + plano.Sugestao + "?");
    }
    public static void LigaAntes() { if (teste != null || antes != null || !Motor.TemOuvido) return; var c = new Captura(null) { Limite = 8 }; if (c.Abre() == null) antes = c; }
    public static bool TemAntes { get { return antes != null || NomeComSom.Acordou; } } // com o som de antes do nome guardado, o "Íris" aparece no texto
    public static void DesligaAntes() { var c = antes; antes = null; if (c != null) c.Fecha(); }
    public static async Task<Ouvida> Escuta(double comAntes = 0)
    {
        if (teste != null) return await Simula(); if (Motor.TemOuvido) { var a = antes; var w = await Whisper(null, comAntes > 0 && NomeComSom.Acordou ? NomeComSom.Desde() : comAntes > 0 && a != null ? a.Ultimos(Math.Min(8, comAntes)) : null); if (w != null) return w; preparo = null; }
        string erro = await Prepara(); if (erro != null) return new Ouvida { Erro = erro };
        try
        {
            var plano = planoWindows = new Antecipacao();
            agora = r.RecognizeAsync(); var x = await agora; agora = null;
            if (x.Status == SpeechRecognitionResultStatus.MicrophoneUnavailable) return new Ouvida { Erro = "Não achei o microfone." };
            if (x.Status == SpeechRecognitionResultStatus.TimeoutExceeded || x.Status == SpeechRecognitionResultStatus.UserCanceled) return new Ouvida { Silencio = true };
            if (x.Status != SpeechRecognitionResultStatus.Success) return new Ouvida { Erro = "Não consegui ouvir (" + x.Status + ")." };
            return new Ouvida { Plano = plano, Texto = Algarismos(x.Text), Entendeu = x.Text != "" && x.Confidence != SpeechRecognitionConfidence.Rejected && x.Confidence != SpeechRecognitionConfidence.Low };
        }
        catch (TaskCanceledException) { return new Ouvida { Silencio = true }; }
        catch (UnauthorizedAccessException) { return new Ouvida { Erro = "Não tenho permissão para usar o microfone." }; }
        catch (Exception e) { return new Ouvida { Erro = "Não consegui ouvir: " + e.Message }; }
        finally { agora = null; planoWindows = null; }
    }
    public static void Para() { var c = som; if (c != null) { parou = true; c.Fecha(); } var a = agora; if (a != null) try { a.Cancel(); } catch (Exception) { } }

    // Grava na memória enquanto você fala; o Whisper avisa quando você terminou e devolve o texto. Null: não abriu, usa o ouvido do Windows.
    static Captura som; static bool parou;
    // Medidas da última escuta (20/12/2026): só tempos e tamanhos, nunca o que foi dito.
    public class Medida
    {
        public long ProntoMs, FimMs, TranscricaoMs, MaiorOlhaMs, TotalMs, SomOlhado, AntesMs;
        public int Olhadas, Revisoes;
        public double FalaFim, Ouviu, Pico;
        public bool Preparada, Antecipada, Rapida, ComSom; // ComSom: o computador tocava alguma coisa enquanto ele falava
        public System.Diagnostics.Stopwatch Relogio = System.Diagnostics.Stopwatch.StartNew();
        public string Resumo()
        {
            return "pronto_ms=" + ProntoMs + " fim_da_fala_ms=" + (long)(FimMs + AntesMs - FalaFim * 1000) +
                " transcricao_ms=" + TranscricaoMs + " ate_texto_ms=" + (long)(TotalMs + AntesMs - FalaFim * 1000) +
                " revisoes=" + Revisoes + " preparada=" + Preparada + " parcial=" + Antecipada + " rapida=" + Rapida + " pico=" + Pico.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture) + Microfone.Medida;
        }
    }
    public static Medida Ultima;
    static async Task<Ouvida> Whisper(string wav, byte[] pre = null)
    {
        var md = new Medida(); Ultima = md; var c = new Captura(wav, pre); string erro = c.Abre(); if (erro != null) return new Ouvida { Erro = erro }; parou = false; som = c;
        try
        {
            if (!await Task.Run(() => Motor.AcordaOuvido())) return null;
            md.ProntoMs = md.Relogio.ElapsedMilliseconds; md.AntesMs = pre == null ? 0 : pre.Length / 32;
            var plano = new Antecipacao();
            string nomes = string.Join(", ", new[] { "Íris", "YouTube", "WhatsApp", "Spotify", "Claude", "ChatGPT", "Google Chrome", "VS Code", "GitHub", "Figma", "Discord", "Instagram" }
                .Concat(Cerebro.Dados.Projetos.Keys.Take(10)).Concat(Atalhos.Frases().Reverse().Take(8)).Distinct());
            double inicio = c.Segundos, fimAbs = 0, ultParcial = 0, fimLido = 0, espera = .85, ultimaLeitura = 0;
            bool antiga = Environment.GetEnvironmentVariable("IRIS_VOZ_ANTIGA") == "1", houve = false, conferir = false;
            string ouvido1 = null; double ouvido1Fim = 0; // o que a escuta rápida já entendeu, e até onde ela ouviu
            Ouvida final = null; double comeco = Environment.GetEnvironmentVariable("IRIS_ESPERA_ANTIGA") == "1" ? .28 : .15; // entende já na primeira pausa curta; se ele voltar a falar, refaz
            while (true)
            {
                if (!conferir) await Task.Delay(houve ? 55 : 85);
                conferir = false;
                if (parou || som != c) return new Ouvida { Silencio = true };
                double dura = c.Segundos, desde = 0;
                if (dura < .35) continue;
                bool parcial = Motor.Rapido && final == null && houve && dura - fimAbs < .28 && dura - ultParcial >= (Tradutor.Ligada ? 1.5 : dura < 3 ? .46 : .8); // traduzindo um vídeo, o ouvido é o mesmo: divide
                // Na primeira leitura, inclui a fala captada enquanto o modelo carregava.
                // Depois de cada inferência, cobre também todo o som que chegou durante ela.
                byte[] b = parcial || md.Olhadas == 0 ? c.Bytes() : c.Cauda(Math.Max(3, dura - ultimaLeitura + .6), out desde);
                ultimaLeitura = dura = desde + b.Length / 32000.0;
                if (parcial) ultParcial = dura;
                long t0 = md.Relogio.ElapsedMilliseconds;
                var r = await Task.Run(() => Motor.Manda("olha", b, parcial, nomes));
                md.Olhadas++; md.SomOlhado += b.Length; md.MaiorOlhaMs = Math.Max(md.MaiorOlhaMs, md.Relogio.ElapsedMilliseconds - t0);
                if (parou || som != c) return new Ouvida { Silencio = true };
                if ((bool)r["fala"])
                {
                    houve = true; fimAbs = desde + Convert.ToDouble(r["fim"]);
                    if (final != null && fimAbs > fimLido + .09)
                    {
                        final = null; espera = .85; md.Revisoes++; plano = new Antecipacao();
                    }
                    object t;
                    if (parcial && r.TryGetValue("texto", out t) && r.ContainsKey("certeza") && Convert.ToDouble(r["certeza"]) > -.55) { ouvido1 = (string)t; ouvido1Fim = dura; }
                    if (r.TryGetValue("texto", out t) && !Eco((string)t, nomes)) Mostra(plano, ((string)t).TrimEnd('.'));
                }
                if (!houve)
                {
                    if (dura > 7 && dura - inicio > 3) return new Ouvida { Silencio = true };
                    continue;
                }
                double silencio = dura - fimAbs;
                // O texto definitivo usa o mesmo feixe de 5. Na GPU, antecipa o trabalho
                // durante o silêncio e confere de novo o áudio antes de entregar a ação.
                bool adianta = Motor.Rapido && !antiga && dura < 24;
                // A escuta rápida já tinha ouvido a frase inteira, com certeza, e é um pedido fechado e fácil de desfazer: não precisa transcrever de novo.
                if (final == null && adianta && comeco < .2 && silencio >= comeco && ouvido1 != null && ouvido1Fim >= fimAbs + .06)
                {
                    string x1 = Algarismos(ouvido1.Trim().TrimEnd('.', ' ')); double e1 = x1 == "" || Eco(x1, nomes) ? 9 : Antecipacao.EsperaNova(x1, true);
                    if (e1 <= .5) { fimLido = fimAbs; espera = e1; final = new Ouvida { Plano = plano, Texto = x1, Entendeu = true }; md.Pico = Pico(c.Bytes()); md.Rapida = true; md.Antecipada = plano.Confirma(x1) != null; if (silencio < espera) { conferir = false; continue; } }
                    ouvido1 = null;
                }
                if (final == null && (silencio >= (adianta ? comeco : .85) || dura >= 24))
                {
                    fimLido = fimAbs;
                    byte[] todo = c.Bytes();
                    int ate = Math.Max(32000, (int)((fimLido + .4) * 16000) * 2);
                    if (ate < todo.Length) Array.Resize(ref todo, ate);
                    md.Pico = Pico(todo);
                    long t1 = md.Relogio.ElapsedMilliseconds;
                    var q = await Task.Run(() => Motor.Manda("texto", todo, false, nomes));
                    md.TranscricaoMs += md.Relogio.ElapsedMilliseconds - t1;
                    if (parou || som != c) return new Ouvida { Silencio = true };
                    string x = ((string)q["texto"]).Trim().TrimEnd('.', ' ');
                    bool eco = Eco(x, nomes);
                    final = new Ouvida { Plano = plano, Silencio = eco, Texto = eco ? "" : Algarismos(x),
                        Entendeu = !eco && x != "" && Convert.ToDouble(q["certeza"]) > -1.1 };
                    if (adianta)
                    {
                        espera = Antecipacao.Espera(final.Texto, final.Entendeu);
                        md.Antecipada = final.Entendeu && plano.Confirma(final.Texto) != null;
                        if (final.Entendeu && !md.Antecipada) Mostra(plano, final.Texto);
                        conferir = true; continue;
                    }
                }
                if (final != null && (silencio >= espera || dura >= 24))
                {
                    md.FalaFim = fimAbs; md.Ouviu = dura; md.ComSom = Microfone.ComSom; md.FimMs = md.Relogio.ElapsedMilliseconds;
                    md.Preparada = final.Entendeu && plano.Confirma(final.Texto) != null;
                    c.Fecha(); md.TotalMs = md.Relogio.ElapsedMilliseconds;
                    return final;
                }
            }
        }
        catch (IOException) { return new Ouvida { Erro = "Meu ouvido falhou. Chama de novo?" }; }
        finally { c.Fecha(); if (som == c) som = null; }
    }

    // Volume da fala (percentil 98 da amplitude, 0 a 1): para separar a voz dele, perto do microfone, de fala de fundo.
    public static double Pico(byte[] b) { int n = b.Length / 2; if (n == 0) return 0; var v = new int[n]; for (int i = 0; i < n; i++) v[i] = Math.Abs((int)BitConverter.ToInt16(b, i * 2)); Array.Sort(v); return v[(int)(n * .98)] / 32768.0; }
    // 20/12/2026: com áudio ruim o Whisper às vezes só repete as palavras de dica ("Íris, abre o, pula o, pula o, pula,"). Isso não é pedido.
    public static bool Eco(string x, string dicas)
    {
        if (string.IsNullOrEmpty(x) || x.Count(ch => ch == ',') < 3) return false;
        var vale = new HashSet<string>(Cerebro.Limpa(dicas ?? "Íris, abre o, pula o anúncio, clica no, toca").Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries));
        return Cerebro.Limpa(x).Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries).All(w => vale.Contains(w));
    }
    static async Task<Ouvida> Simula()
    {
        string w = File.Exists(teste) ? File.ReadAllText(teste, Encoding.UTF8).Trim() : ""; if (w.StartsWith("wav:")) { File.Delete(teste); return await Whisper(w.Substring(4)) ?? new Ouvida { Erro = "O Whisper não abriu." }; }
        await Task.Delay(1500); string f = File.Exists(teste) ? File.ReadAllText(teste, Encoding.UTF8).Trim() : ""; if (f == "") return new Ouvida { Silencio = true }; if (f.StartsWith("wav:")) return await Simula(); File.Delete(teste); if (f == "???") return new Ouvida { Texto = "" };
        var plano = new Antecipacao();
        string ate = ""; foreach (string p in f.Split(' ')) { ate = (ate + " " + p).Trim(); Mostra(plano, ate); await Task.Delay(120); } await Task.Delay(300); return new Ouvida { Plano = plano, Texto = Algarismos(f), Entendeu = true };
    }
    public static double Nivel() { var c = som; return c != null ? c.Nivel : teste != null ? .12 + .12 * Math.Sin(Environment.TickCount / 130.0) : Som.Microfone(); }

    // ---------- números falados ----------
    static readonly string[] U = "zero,um,dois,três,quatro,cinco,seis,sete,oito,nove,dez,onze,doze,treze,quatorze,quinze,dezesseis,dezessete,dezoito,dezenove".Split(','), De = ",,vinte,trinta,quarenta,cinquenta,sessenta,setenta,oitenta,noventa".Split(',');
    static string Nome(int n) { return n == 100 ? "cem" : n < 20 ? U[n] : De[n / 10] + (n % 10 == 0 ? "" : " e " + U[n % 10]); }
    static readonly Dictionary<string, int> Numeros = MontaNumeros();
    static readonly Regex NumeroFalado = new Regex(@"\b(?:" + string.Join("|", Numeros.Keys.OrderByDescending(x => x.Length)).Replace("tres", "tr[eê]s") + @")\b", RegexOptions.IgnoreCase);
    static Dictionary<string, int> MontaNumeros()
    {
        var d = new Dictionary<string, int>();
        for (int i = 0; i <= 100; i++) d[Cerebro.Limpa(Nome(i))] = i;
        d["duzentos"] = 200; d["trezentos"] = 300; d["quatrocentos"] = 400; d["quinhentos"] = 500;
        return d;
    }
    public static string Algarismos(string t)
    {
        if (!Regex.IsMatch(t, @"\b(volume|som|brilho|foco|focar|minutos?|segundos?|horas|ml|mililitros|bebi|tomei)\b", RegexOptions.IgnoreCase)) return t;
        if (Regex.IsMatch(Atalhos.Chave(t), @"^(?:digita|escreve|pesquisa|procura|busca|manda|envia|quando eu|aprend[ae]|corrige o atalho)\b")) return t;
        // Mantém o artigo em “um foco”. Inclui “três” nas dezenas sem
        // remover acentos das outras palavras do lembrete.
        return NumeroFalado.Replace(t, m =>
        {
            int n = Numeros[Cerebro.Limpa(m.Value)];
            if (n == 1 && !Regex.IsMatch(t.Substring(m.Index + m.Length), @"^\s*(?:$|[.!?%]|por cento\b|minuto\b|segundo\b|hora\b)", RegexOptions.IgnoreCase)) return m.Value;
            return n.ToString();
        });
    }

    // ---------- jeitos de falar ----------
    // "a|b" são alternativas; "[a|b]" é opcional; "<regra>" chama outra regra.
    static string Gramatica()
    {
        var b = new StringBuilder("<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<grammar version=\"1.0\" xml:lang=\"pt-BR\" root=\"tudo\" tag-format=\"semantics/1.0\" xmlns=\"http://www.w3.org/2001/06/grammar\">\n"); var nomes = new List<string>();
        Action<string, string[]> regra = (n, v) => { b.Append("<rule id=\"" + n + "\"><one-of>"); foreach (string x in v) { b.Append("<item>" + Frase(x) + "</item>"); Frases++; } b.Append("</one-of></rule>\n"); if (n.StartsWith("ped")) nomes.Add("<" + n + ">"); };
        string mostra = "[você pode|dá pra|pode|eu quero|queria|quero que você] (mostra|me mostra|mostrar|me mostrar|mostre|me mostre|ver|deixa eu ver|me deixa ver|lista|liste|me diz|me fala) [pra mim|para mim|aí|aí pra mim]";
        string coisas = "(janelas|telas|programas|aplicativos|apps|coisas)", estado = "(abertas|abertos|ativas|ativos|rodando|funcionando|em uso)", liga = "[que] [eu] [estão|tão|tá|tem|tenho|deixei]", onde = "[agora|no momento|aí|no computador|no meu computador|aqui|no pc]";
        regra("pedjanelas", new[] { mostra + " [as|os|minhas|meus|as minhas|os meus|todas as|todos os|todas as minhas|quais|que] " + coisas + " " + liga + " " + estado + " " + onde, mostra.Replace("|me diz|me fala", "") + " [as|os|minhas|meus|as minhas|os meus|todas as|todos os] (janelas|telas|programas|aplicativos|apps) " + onde, "(quais|que|quais são|cadê|onde estão|quantas|quantos) [as|os|minhas|meus|as minhas|os meus] " + coisas + " " + liga + " " + estado + " " + onde, "[todas|todas as|minhas|as minhas] (janelas|telas|programas|aplicativos) " + estado, "[" + "mostra|me mostra|mostra pra mim|me diz|me fala|quero saber|quero ver" + "] [tudo] o que [é que] [eu] (tá|está|tem|tenho|deixei|estou) (aberto|rodando|ativo|funcionando|usando) " + onde, "o que que (tá|está) (aberto|rodando) " + onde });
        regra("pedtempo", new[] { "[me diz|me fala|quero saber] como (tá|está|vai estar) o (tempo|clima) [hoje|lá fora|agora]", "[me diz|me fala|quero saber] qual [é] (a temperatura|a previsão|a previsão do tempo|o clima) [de hoje|hoje|agora|lá fora]", "[será que] vai chover [hoje]", "[será que] (tá|está|vai fazer) (frio|calor|chovendo) [hoje|lá fora]", "(preciso|vou precisar) de (guarda-chuva|casaco) [hoje]", "previsão do tempo" });
        regra("pedvideo", new[] { "[me|você pode|pode|eu quero que você] (recomenda|recomendar|me recomenda|indica|me indica|sugere|me sugere|escolhe|escolha|separa|mostra|me mostra) [pra mim|para mim|aí] [uns|alguns|um|dois|três|quatro] (vídeo|vídeos) [novos|legais|bons|do youtube] [pra eu assistir|pra mim assistir|para eu assistir|pra ver|pra mim dar uma assistida|aí]", "(o que|que vídeo) [que] [eu] (posso assistir|tem pra assistir|assisto) [hoje|agora|no youtube]", "(quero|queria) (assistir|ver) (alguma coisa|algum vídeo|um vídeo|uns vídeos) [no youtube|legal]" });
        regra("peddia", new[] { "[me dá|me faz|faz|quero] [o|um] resumo [do dia|do meu dia|de hoje]", "como (tá|está|vai ser) [o] meu dia", "o que [que] eu (tenho|preciso fazer|tenho que fazer|tenho pra fazer) hoje", "[mostra|quais são|me fala] [as] minhas tarefas [de hoje]", "(bom dia|boa tarde|boa noite)" });
        regra("pedhora", new[] { "[me diz|me fala] que horas são [agora]" });
        regra("pedmusica", new[] { "(pausa|para|pare|pause) [a|essa|o] (música|som|spotify)", "(próxima|pula) [a|essa] [música]", "(troca|passa) [a|essa|de] música", "(coloca|bota|quero|toca) outra música", "[volta] [a|pra] música anterior", "(continua|solta|dá play|toca) [a|na|uma] música", "não gostei dessa música" });
        regra("pedvolume", new[] { "(aumenta|sobe|aumentar) [o] (volume|som) [um pouco|mais]", "(abaixa|diminui|baixa|abaixar) [o] (volume|som) [um pouco|mais]", "[coloca|bota|põe|deixa] [o] (volume|som) (em|no|pra) <numero>", "(tá|está) muito (alto|baixo)", "[o] som (tá|está) [muito] (alto|baixo)", "(tira|desliga) o som", "não (tô|estou) (ouvindo|escutando)" });
        regra("pedfoco", new[] { "[começa|inicia|ativa|liga|quero] [um|o] (foco|modo foco) [de] [<numero>] [minutos]", "(quero|preciso) (focar|me concentrar) [por] [<numero>] [minutos]", "(para|encerra|cancela|termina) o foco" });
        regra("pedagua", new[] { "(bebi|tomei) [mais] [um copo|um copo de|uma garrafa de] água", "(bebi|tomei) (duzentos|trezentos|quinhentos) [ml|mililitros] [de água]" });
        regra("peddescanso", new[] { "[entra no|ativa o|liga o|abre o] modo descanso", "(mostra|me mostra|quero ver) (a pintura|a minha pintura|o quadro)", "(vou|quero) descansar" });
        regra("pedclicar", new[] { "(clica|clique|abre|abra|aperta|seleciona|escolhe) [aí] (no|na|o|a) (primeiro|segundo|terceiro|quarto|quinto|sexto|sétimo|oitavo|nono|décimo|último|penúltimo|primeira|segunda|terceira|quarta|quinta|última) [vídeo|resultado|link] [do youtube|do google|da lista|da tela|aí]", "(toca|coloca|bota) [aí] (o|a) (primeiro|segundo|terceiro|quarto|quinto|sexto|último) vídeo [do youtube|da lista|aí]", "(clica|clique|abre|abra) (no|o) (vídeo|resultado) (um|dois|três|quatro|cinco|seis|sete|oito|nove|dez)", "(pula|pular|passa|tira) [o|a|esse|essa] (anúncio|propaganda|comercial) [do youtube|aí]" });
        regra("pedtela", new[] { "(tira|faz) (um print|uma captura de tela|uma foto da tela)", "(bloqueia|trava) [o|a] (computador|tela)" });
        regra("pedsim", new[] { "(sim|pode|pode sim|claro|isso|pode ser|tá bom|beleza|ok)", "(não|agora não|não pode|deixa|deixa pra lá|cancela|esquece)" });
        var apps = Cerebro.NomesParaFalar().Select(x => "\"" + x + "\"").ToArray(); if (apps.Length > 0) { regra("nome", apps); regra("pedabrir", new[] { "[você pode|pode|dá pra|eu quero] (abre|abra|abrir|me abre|inicia) [pra mim|aí] [o|a|os|as|meu|minha] <nome> [pra mim|aí]" }); regra("pedfechar", new[] { "(fecha|feche|fechar) [pra mim|aí] [o|a|os|as] <nome>" }); }
        regra("numero", Enumerable.Range(0, 101).Select(Nome).ToArray());
        b.Append("<rule id=\"tudo\" scope=\"public\">" + Frase("[oi|ei|olha|então|ó|por favor|e aí] (" + string.Join("|", nomes) + ") [por favor|valeu|obrigado]") + "</rule>\n</grammar>"); return b.ToString();
    }
    static string Frase(string s)
    {
        var o = new StringBuilder(); int i = 0;
        while (i < s.Length)
        {
            char c = s[i];
            if (c == '[' || c == '(') { int p = 1, j = i + 1; char a = c, z = c == '[' ? ']' : ')'; while (p > 0) { if (s[j] == a) p++; else if (s[j] == z) p--; j++; } o.Append("<item" + (c == '[' ? " repeat=\"0-1\"" : "") + "><one-of>" + string.Concat(Divide(s.Substring(i + 1, j - i - 2)).Select(x => "<item>" + Frase(x) + "</item>")) + "</one-of></item> "); i = j; }
            else if (c == '<') { int j = s.IndexOf('>', i); o.Append("<ruleref uri=\"#" + s.Substring(i + 1, j - i - 1) + "\"/> "); i = j + 1; }
            else if (c == '"') { int j = s.IndexOf('"', i + 1); o.Append(SecurityElement.Escape(s.Substring(i + 1, j - i - 1))); i = j + 1; }
            else { int j = i; while (j < s.Length && "[(<\"".IndexOf(s[j]) < 0) j++; o.Append(SecurityElement.Escape(s.Substring(i, j - i))); i = j; }
        }
        return o.ToString().Trim();
    }
    static IEnumerable<string> Divide(string s) { int p = 0, ini = 0; for (int i = 0; i <= s.Length; i++) { if (i == s.Length || s[i] == '|' && p == 0) { yield return s.Substring(ini, i - ini); ini = i + 1; } else if ("[(<".IndexOf(s[i]) >= 0) p++; else if ("])>".IndexOf(s[i]) >= 0) p--; } }
}
