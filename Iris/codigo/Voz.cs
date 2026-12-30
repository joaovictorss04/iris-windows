// Voz (20/12/2026): medir o ouvido (sem guardar o que foi dito) e separar a fala dele de fala de fundo ou para outro assistente.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

public static class Voz
{
    static readonly CultureInfo inv = CultureInfo.InvariantCulture;
    // ---------- tempos de verdade, no uso: %USERPROFILE%\Iris\tempos-voz.txt (só números) ----------
    static readonly object trava = new object();
    public static void Anota(string linha)
    {
        try { lock (trava) File.AppendAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "tempos-voz.txt"), DateTime.Now.ToString("dd/MM HH:mm:ss.fff") + " " + linha + Environment.NewLine, Encoding.UTF8); } catch (Exception) { }
    }

    // ---------- era comigo? ----------
    // Fala para outro assistente (Skydive, ChatGPT, Claude Code...) ou fala de fundo.
    static readonly Regex Outro = new Regex(@"^(ei |oi |ok |hey |e ai |fala |ola )?(skydive|sky dive|skai daiv|chat ?gpt|chat ?g ?p ?t|gpt|claude|clode|claudio|claudia|alexa|siri|gemini|copilot|cortana|google)\b|\b(skydive|sky dive|chat ?gpt)\b");
    // Um pedido em que o ChatGPT/Skydive é a COISA ("fecha o ChatGPT", "toda vez que eu falar bora estudar, abre o ChatGPT") e não com quem ele fala ("toca uma música, Skydive").
    static readonly Regex PedidoOuLicao = new Regex(@"^(?:(?:por favor|voce pode|pode|agora|e|entao) )*(?:fech[ae]r?|minimiz[ae]r?|maximiz[ae]r?|restaur[ae]|colo(?:ca|que|car)|bot[ae]|poe|deix[ae]|mostr[ae]|me mostra|tr(?:az|aga)|volt[ae]|troc[ae]|mud[ae]|divid[ae]|sai|tira|clica|baixa|instala|sempre (?:que|quando)|toda vez (?:que|quando)|se eu (?:disser|falar)|(?:eu )?(?:quero|queria|preciso|vou|posso|deixa eu)(?: que)?(?: voce)? (?:te ensinar|aprenda|abr[ae]|abrir|fech[ae]|coloque|deixe|mostre))\b");
    static readonly Regex ComoCoisa = new Regex(@"\b(?:o|no|do|pro|ao)(?: programa| app| aplicativo| site)? (?:skydive|sky dive|chat ?gpt)\b");
    public static bool OutroAssistente(string texto)
    {
        string f = Cerebro.Limpa(texto);
        // “ChatGPT, abre…” e “abre o ChatGPT” têm destinatários diferentes.
        if (Cerebro.ChamaPeloNome(f) || Regex.IsMatch(f, @"^(?:(?:por favor|voce pode|pode|agora) )*(abre|abra|abrir|entra|vai|inicia|acessa|quando eu|aprend[ae]|corrige|pesquisa|procura|busca|escreve|digita)\b")) return false;
        if (PedidoOuLicao.IsMatch(f) && ComoCoisa.IsMatch(f)) return false;
        return Outro.IsMatch(f);
    }
    // Dois volumes de referência: com música tocando ele fala mais alto, e isso não pode fazer a voz normal dele parecer "de fundo" depois que a música para.
    static readonly double[] refs = new double[2]; static readonly int[] vezes = new int[2]; static int Com { get { var m = Ouvido.Ultima; return m != null && m.ComSom ? 1 : 0; } }
    static double picoRef { get { return refs[Com]; } set { refs[Com] = value; } } static int picoN { get { return vezes[Com]; } set { vezes[Com] = value; } }
    // null: é com ela. Senão, o motivo de ignorar.
    public static string NaoEraComigo(string texto, double pico, bool entendeu)
    {
        string l = Cerebro.Limpa(texto ?? ""); if (l == "") return "vazia";
        if (OutroAssistente(l)) return "para outro assistente";
        if (!entendeu) return "pouco clara";
        if (Cerebro.ChamaPeloNome(l)) { Volume(pico); return null; } // disse o nome dela: é com ela, mesmo falando baixo
        if (pico > 0 && picoN >= 2 && pico < picoRef * .35) return "fala de fundo (muito mais baixa que a sua)";
        if (pico > 0) { picoRef = picoN == 0 ? pico : picoRef * .7 + pico * .3; picoN++; } // aprende o volume da voz dele
        return null;
    }
    // Ele acabou de chamar pelo nome: o volume de agora é o que vale. 22/12, 20h30: ele chamou falando baixo (0.010) e as falas seguintes (0.007) foram descartadas, porque a conta ainda era a de quando ele falava alto (0.03).
    public static void Volume(double pico) { if (pico > 0) { picoRef = picoN == 0 ? pico : pico < picoRef ? picoRef * .1 + pico * .9 : picoRef * .7 + pico * .3; picoN++; } }

    // ---------- prova com falas gravadas: "f1:2.16,f2:5.40" = arquivo e o segundo em que a fala termina ----------
    public static string Mede(string pasta, string lista)
    {
        string ctl = Environment.GetEnvironmentVariable("IRIS_OUVIDO_TESTE"); if (string.IsNullOrEmpty(ctl)) return "Defina IRIS_OUVIDO_TESTE com um arquivo de controle.";
        var sb = new StringBuilder(); sb.AppendLine("caso\tfrio\tpronto_ms\tfim_da_fala_ms\tolhadas\tmaior_olha_ms\tsom_olhado_s\ttranscricao_ms\tentender_ms\tfala->acao_ms\ttexto\ttipo\tpico\tera_comigo\tpreparada\trevisoes\talvo\tnum\tna_parcial");
        bool primeiro = true;
        foreach (string item in lista.Split(','))
        {
            var p = item.Split(':'); string wav = Path.Combine(pasta, p[0] + ".wav"); double fim = double.Parse(p[1], inv);
            if (primeiro) Motor.Encerra(); // a primeira vez com o ouvido desligado: é o que acontece depois de 10 minutos parada
            File.WriteAllText(ctl, "wav:" + wav, Encoding.UTF8);
            var o = Ouvido.Escuta().Result; var m = Ouvido.Ultima; var w = Stopwatch.StartNew();
            Acao a = (o.Plano == null ? null : o.Plano.Confirma(o.Texto)) ?? Cerebro.Compreende(o.Texto ?? "");
            long ent = w.ElapsedMilliseconds;
            long fimMs = m.FimMs - (long)(fim * 1000);
            // A transcrição agora pode ocorrer dentro da espera. Não somá-la duas vezes.
            long total = m.TotalMs - (long)(fim * 1000) + ent;
            sb.AppendLine(p[0] + "\t" + (primeiro ? "sim" : "não") + "\t" + m.ProntoMs + "\t" + fimMs + "\t" + m.Olhadas + "\t" + m.MaiorOlhaMs + "\t" + (m.SomOlhado / 32000.0).ToString("0.0", inv) + "\t" + m.TranscricaoMs + "\t" + ent + "\t" + total + "\t" + (o.Erro ?? (o.Silencio ? "(silêncio)" : o.Texto)) + "\t" + a.Tipo + "\t" + m.Pico.ToString("0.000", inv) + "\t" + (NaoEraComigo(o.Texto, m.Pico, o.Entendeu) ?? "sim") + "\t" + m.Preparada + "\t" + m.Revisoes + "\t" + a.Alvo + "\t" + a.Num + "\t" + m.Antecipada + "\t" + m.Rapida);
            primeiro = false;
        }
        return sb.ToString();
    }
}
