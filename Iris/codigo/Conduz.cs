// Conduz (23/12/2026): mandar na tarefa enquanto ela acontece, falando do jeito que sair: parar na hora, pausar, corrigir, perguntar como está, continuar depois.
// Também aqui: o cartão que mostra a tarefa e o microfone, e a fala (a voz do próprio Windows, sem internet).
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Speech.Synthesis;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

public static class Conducao
{
    const string Fim = @"(?: (?:a|essa|esta|com a|com essa|nessa|na) tarefa| (?:com )?(?:tudo|isso)| agora(?: mesmo)?| ja| ai| por favor| iris| de (?:fazer|mexer)(?: isso| nisso)?| o que (?:voce )?(?:ta|esta|tava|estava) fazendo| com isso ai| disso(?: ai)?| nisso| um pouco| um pouquinho| so)*";
    static readonly Regex Para = new Regex(@"^(?:(?:pode|e|entao|ta|ok|nao|iris) )*(?:para|pare|parar|parou|cancela|cancelar|cancele|chega|aborta|abortar|esquece|esqueca|stop|desiste|desista|interrompe|interrompa|larga|deixa pra la|deixa quieto|encerra|encerre)" + Fim + "$");
    static readonly Regex Pausa = new Regex(@"^(?:(?:e|entao|ta|ok|nao|iris|opa) )*(?:pausa|pause|pausar|espera|espere|esperar|pera|perai|pera ai|espera ai|aguarda|aguarde|segura|segura ai|calma|calma ai|um minuto|um momento|um segundo|so um (?:minuto|momento|segundo|instante|minutinho|segundinho)|(?:espera |pera )?deixa eu (?:ver|pensar|conferir|olhar)|nao mexe|nao faz nada)" + Fim + "$");
    static readonly Regex Segue = new Regex(@"^(?:(?:pronto|ok|ta|beleza|agora|ja|entao|e|iris|feito) )*(?:continua|continue|continuar|segue|siga|seguir|pode (?:ir|seguir|continuar|voltar)|vai|volta|retoma|retome|retomar|manda ver|segue em frente|bora|vamos|vamo|pode|ja pode|agora pode|prossiga)" + @"(?: (?:a|essa|com a|pra|para a|na) tarefa| ai| agora| por favor| iris| de onde (?:voce )?(?:parou|estava|tava)| o que (?:voce )?(?:tava|estava) fazendo| em frente| entao)*$");
    static readonly Regex Retoma = new Regex(@"^(?:(?:agora|entao|e|iris|ta|ok|pode|beleza) )*(?:continua|continue|continuar|retoma|retome|retomar|volta|volte|termina|termine|terminar|segue|prossegue|acaba) (?:(?:a|com a|essa|pra|para a|naquela|aquela|na|com aquela) tarefa|de onde (?:voce )?(?:parou|estava|tava)|o que (?:voce )?(?:tava|estava|ia|comecou|parou de)(?: a)?(?: fazer| fazendo)?|aquilo(?: que (?:voce )?(?:tava|estava) fazendo)?)(?: que (?:voce )?(?:parou|comecou|tava fazendo|estava fazendo))?(?: por favor| agora| ai)?$");
    static readonly Regex Como = new Regex(@"^(?:(?:e|iris|entao|ei) )*(?:o que (?:e que )?(?:voce )?(?:ta|esta) fazendo(?: agora)?|qual (?:e )?o plano|(?:em )?que (?:passo|parte|pe) (?:voce )?(?:ta|esta|estamos)|(?:em )?que pe (?:ta|esta)|falta(?:m)? muito(?: ainda)?|(?:o que|quanto|quantos passos) (?:ainda )?falta(?:m)?(?: fazer)?|ja (?:terminou|acabou|fez|foi|ta pronto|esta pronto)|terminou|acabou|como (?:ta|esta|vai|anda)(?: (?:indo|a tarefa|isso|ai))*|ta (?:dando certo|indo bem|acabando|terminando)|deu certo|conseguiu)$");
    // O começo da fala já basta para segurar as mãos: parar um instante à toa não custa nada, continuar errado custa.
    static readonly Regex Segura = new Regex(@"^(?:(?:iris|ei|oi|opa|ah|ai|e) )*(?:para|pare|parar|parou|pera|perai|espera|espere|calma|cancela|chega|stop|segura|pausa|pause|nao|na verdade|errad[oa]|ta errado|esquece|deixa|desiste|volta)\b");
    public static bool Hesita(string parcial) { return Segura.IsMatch(Regex.Replace(Cerebro.Limpa((parcial ?? "").Split('·')[0]), @"\s+", " ").Trim()); }

    // para | pausa | continua | situacao | retoma | corrige | "" (não é sobre a tarefa). resto: a correção que veio junto ("continua, mas com o nome Ana").
    public static string Qual(string frase, bool ativa, bool pausada, bool daParaRetomar, bool parouAgora, out string resto)
    {
        resto = ""; string f = Cerebro.Limpa(frase ?? ""), l = Regex.Replace(f, @"^(?:(?:ei|oi) )?iris ", ""), u; while ((u = Regex.Replace(l, @"^(\w+(?: ai)?) \1\b", "$1")) != l) l = u; // "para, para, para!"
        var m = Regex.Match(l, @"^(?<c>.+?) (?:mas|so que|porem|e|com|usando|trocando|mudando) (?<r>.+)$"); if (!ativa && !daParaRetomar || l == "") return "";
        if (Retoma.IsMatch(l)) return ativa && !pausada ? "situacao" : ativa ? "continua" : "retoma";
        if (m.Success && (Retoma.IsMatch(m.Groups["c"].Value) || (pausada || parouAgora) && Regex.IsMatch(l, @"\b(?:mas|so que|porem|com|usando|trocando|mudando)\b") && Segue.IsMatch(m.Groups["c"].Value))) { resto = Pedaco(frase, m.Groups["r"].Value, Regex.Match(l, @"^.+? (mas|so que|porem|e|com|usando|trocando|mudando) ").Groups[1].Value); return ativa ? "continua" : "retoma"; }
        if (!ativa) return parouAgora && Segue.IsMatch(l) && !Regex.IsMatch(l, "^(?:vai|volta|bora|vamos|vamo|pode)$") ? "retoma" : "";
        if (Como.IsMatch(l)) return "situacao"; if (Para.IsMatch(l)) return "para"; if (Pausa.IsMatch(l)) return "pausa"; if (Segue.IsMatch(l)) return pausada ? "continua" : "situacao";
        return "";
    }
    static string Pedaco(string frase, string r, string liga) { string t = Cerebro.Original(frase, r); return Regex.IsMatch(liga, "com|usando|trocando|mudando") ? liga + " " + t : t; }
    // Enquanto trabalha: isto é uma correção da tarefa, ou uma pergunta/pedido à parte?
    static readonly Regex Outra = new Regex(@"^(?:(?:e|iris|ei|me) )*(?:que horas|que dia|quanto (?:e|custa|vale|da|sao)|quem (?:e|foi|ganhou|descobriu|escreveu|inventou)|o que (?:e|significa|sao|quer dizer)|qual (?:e )?(?:a|o) (?:capital|significado|diferenca|previsao|melhor)|onde fica|por que|como se (?:diz|fala|escreve)|vai chover|como (?:ta|esta) o tempo|conta uma|bom dia|boa tarde|boa noite)\b"), DaTarefa = new Regex(@"\b(?:isso|esse|essa|este|esta|ai|aqui|tarefa|botao|campo|tela|pagina|nome|voce (?:clicou|abriu|escreveu|digitou|escolheu|fez|colocou))\b");
    public static bool PerguntaAParte(string frase) { string l = Cerebro.Limpa(frase ?? ""); return Outra.IsMatch(l) && !DaTarefa.IsMatch(l); }
}

// A voz da Íris: a voz em português do próprio Windows. "" = só nas tarefas pedidas por voz (perguntas, permissões e o fim); "sempre"; "nunca".
public static class Boca
{
    static SpeechSynthesizer s; static readonly object t = new object(); static string ultima = ""; static DateTime acabou = DateTime.MinValue; static volatile bool falando; static int vez; public static readonly List<string> Ditos = new List<string>();
    static readonly bool semSom = Environment.GetEnvironmentVariable("IRIS_SEM_SOM") == "1"; public static string Prova = Environment.GetEnvironmentVariable("IRIS_FALA_WAV");
    public static bool Falando { get { return falando; } }
    static SpeechSynthesizer Voz()
    {
        if (s != null) return s; s = new SpeechSynthesizer(); var v = s.GetInstalledVoices().Where(x => x.Enabled && x.VoiceInfo.Culture.Name.StartsWith("pt")).OrderByDescending(x => x.VoiceInfo.Culture.Name == "pt-BR").FirstOrDefault(); if (v == null) { s = null; return null; }
        s.SelectVoice(v.VoiceInfo.Name); s.Rate = 2; s.Volume = 80; if (!string.IsNullOrEmpty(Prova)) s.SetOutputToWaveFile(Prova); else s.SetOutputToDefaultAudioDevice(); s.SpeakCompleted += delegate { falando = false; acabou = DateTime.Now; }; return s;
    }
    public static string ParaFalar(string x)
    {
        x = Regex.Replace(x ?? "", @"https?://\S+|\*\*|[_#`]|\([^)]{25,}\)", " "); x = Regex.Replace(x, @"[\u201C\u201D""]", ""); x = Regex.Replace(x, @"\s*(?:→|·|\|)\s*", ", "); x = Regex.Replace(x, @"\s+", " ").Trim();
        if (x.Length > 260) { int c = x.LastIndexOfAny(new[] { '.', '!', '?' }, 259); x = c > 60 ? x.Substring(0, c + 1) : x.Substring(0, 240).TrimEnd() + "."; } return x;
    }
    public static void Diz(string texto)
    {
        texto = ParaFalar(texto); if (texto == "") return; lock (Ditos) { Ditos.Add(texto); while (Ditos.Count > 50) Ditos.RemoveAt(0); } ultima = Cerebro.Limpa(texto); acabou = DateTime.Now; if (semSom) return; int meu = ++vez; falando = true;
        Task.Run(() => { lock (t) try { if (meu != vez) return; var v = Voz(); if (v == null) { falando = false; return; } v.SpeakAsyncCancelAll(); falando = true; v.SpeakAsync(texto); } catch (Exception) { falando = false; s = null; } });
    }
    public static void Cala() { vez++; if (!falando) return; falando = false; acabou = DateTime.Now; var v = s; if (v != null) Task.Run(() => { try { v.SpeakAsyncCancelAll(); } catch (Exception) { } }); }
    // O microfone pegou a própria voz dela saindo pela caixa de som?
    public static bool Eco(string ouvido) { return Eco(ouvido, ultima, falando ? 0 : (DateTime.Now - acabou).TotalSeconds); }
    public static bool Eco(string ouvido, string dita, double faz)
    {
        if (dita == "" || faz > 4) return false; var p = Cerebro.Limpa((ouvido ?? "").Split('·')[0]).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); if (p.Length < 3) return false; // "sim", "para" e "continua" sempre são dele
        if (Conducao.Hesita(ouvido) && !dita.StartsWith(p[0])) return false; var d = new HashSet<string>(dita.Split(' ')); return p.Count(d.Contains) >= p.Length * .75;
    }
    public static bool Quando(bool tarefa, bool porVoz) { string m = ""; try { m = Cerebro.Dados.Fala ?? ""; } catch (Exception) { } return m == "sempre" ? porVoz : m != "nunca" && tarefa && porVoz; }
    static readonly Regex Liga = new Regex(@"^(?:(?:iris|pode|agora|quero que voce|por favor) )*(?:responde|responda|me responde|fala|fale|falar|conversa|responder)(?: comigo| pra mim)? (?:falando|em voz alta|com voz|por voz|com a voz|comigo em voz alta)$|^(?:liga|ativa|ligar|ativar) (?:a |sua |a sua )?(?:voz|fala)$"), Desliga = new Regex(@"^(?:(?:iris|pode|agora|por favor) )*(?:fica muda|nao fala mais|nao precisa falar|responde (?:so )?(?:escrito|por texto|escrevendo|na tela|sem falar)|desliga (?:a |sua |a sua )?(?:voz|fala)|desativa (?:a |sua |a sua )?(?:voz|fala)|so escreve)$"), Auto = new Regex(@"^(?:fala|responde falando|usa a voz) so (?:nas|durante as) tarefas$");
    public static Acao Entende(string frase) { string l = Cerebro.Limpa(frase ?? ""); return Liga.IsMatch(l) ? new Acao { Tipo = "voz-dela", Alvo = "sempre" } : Desliga.IsMatch(l) ? new Acao { Tipo = "voz-dela", Alvo = "nunca" } : Auto.IsMatch(l) ? new Acao { Tipo = "voz-dela", Alvo = "" } : null; }
}

// O cartão da tarefa: objetivo, etapas, o que está fazendo agora, o microfone e os botões. Não rouba o foco e não aparece nas fotos que a Íris tira.
public class CartaoTarefa : Window
{
    static CartaoTarefa um; readonly TextBlock titulo, estado, agora, mic; readonly StackPanel passos; readonly Button pausa, para, micB; readonly DispatcherTimer t; DateTime fecha = DateTime.MaxValue; string antes = ""; IntPtr h; bool posto;
    public static Func<string> Microfone = () => ""; public static Action<string> Comando = delegate { }; public static bool Aberto { get { return um != null; } } public static CartaoTarefa Atual { get { return um; } }
    static readonly Brush Fundo = new SolidColorBrush(Color.FromArgb(244, 24, 25, 34)), Claro = new SolidColorBrush(Color.FromRgb(240, 240, 246)), Apagado = new SolidColorBrush(Color.FromRgb(158, 160, 176)), Verde = new SolidColorBrush(Color.FromRgb(86, 211, 140)), Rosa = new SolidColorBrush(Color.FromRgb(255, 110, 170)), Ambar = new SolidColorBrush(Color.FromRgb(255, 196, 84));
    public static void Abre() { if (um == null) { um = new CartaoTarefa(); um.Show(); } um.fecha = DateTime.MaxValue; um.Atualiza(); }
    public static void Fecha() { if (um != null) um.Close(); }
    CartaoTarefa()
    {
        WindowStyle = WindowStyle.None; AllowsTransparency = true; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false; Topmost = true; ShowActivated = false; Background = Brushes.Transparent; SizeToContent = SizeToContent.Height; Width = 320; Title = "Íris — tarefa"; FontFamily = new FontFamily("Segoe UI");
        var p = new StackPanel { Margin = new Thickness(16, 13, 16, 13) }; Func<double, Brush, TextBlock> tx = (s, b) => new TextBlock { FontSize = s, Foreground = b, TextWrapping = TextWrapping.Wrap };
        estado = tx(12, Rosa); estado.FontWeight = FontWeights.SemiBold; titulo = tx(14.5, Claro); titulo.FontWeight = FontWeights.SemiBold; titulo.Margin = new Thickness(0, 2, 0, 6); titulo.MaxHeight = 42; titulo.TextTrimming = TextTrimming.CharacterEllipsis; passos = new StackPanel(); agora = tx(12.5, Claro); agora.Margin = new Thickness(0, 7, 0, 0); agora.MaxHeight = 52; agora.TextTrimming = TextTrimming.CharacterEllipsis; mic = tx(12, Apagado); mic.Margin = new Thickness(0, 9, 0, 0);
        var b1 = new WrapPanel { Margin = new Thickness(-3, 9, 0, 0) }; pausa = Bt("Pausar", () => Comando(Agente.Estado == Agente.Fase.Pausado ? "continua" : "pausa")); para = Bt("Parar", () => Comando("para")); micB = Bt("Pausar microfone", () => Comando("microfone")); b1.Children.Add(pausa); b1.Children.Add(para); b1.Children.Add(micB);
        foreach (UIElement e in new UIElement[] { estado, titulo, passos, agora, mic, b1 }) p.Children.Add(e); Content = new Border { Child = p, Background = Fundo, CornerRadius = new CornerRadius(14), BorderBrush = new SolidColorBrush(Color.FromArgb(60, 255, 255, 255)), BorderThickness = new Thickness(1) };
        SourceInitialized += delegate { h = new WindowInteropHelper(this).Handle; SetWindowLong(h, -20, GetWindowLong(h, -20) | 0x80 | 0x08000000); Percepcao.Camada(h); }; t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) }; t.Tick += delegate { Atualiza(); }; t.Start(); Closed += delegate { t.Stop(); um = null; }; SizeChanged += delegate { Poe(); };
    }
    static Button Bt(string x, Action a)
    {
        var f = new FrameworkElementFactory(typeof(Border)); f.SetValue(Border.CornerRadiusProperty, new CornerRadius(8)); f.SetBinding(Border.BackgroundProperty, new System.Windows.Data.Binding("Background") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent }); f.SetValue(Border.PaddingProperty, new Thickness(10, 5, 10, 6)); var c = new FrameworkElementFactory(typeof(ContentPresenter)); f.AppendChild(c);
        var b = new Button { Content = x, Focusable = false, Margin = new Thickness(3), FontSize = 12.5, Foreground = Claro, Background = new SolidColorBrush(Color.FromArgb(38, 255, 255, 255)), Cursor = System.Windows.Input.Cursors.Hand, Template = new ControlTemplate(typeof(Button)) { VisualTree = f } }; b.MouseEnter += delegate { b.Background = new SolidColorBrush(Color.FromArgb(70, 255, 255, 255)); }; b.MouseLeave += delegate { b.Background = new SolidColorBrush(Color.FromArgb(38, 255, 255, 255)); }; b.Click += delegate { a(); }; return b;
    }
    void Atualiza()
    {
        var e = Agente.Estado; bool ativa = Agente.Ativo; if (!ativa && fecha == DateTime.MaxValue) fecha = DateTime.Now.AddSeconds(e == Agente.Fase.Cancelado ? 4 : 7); if (ativa) fecha = DateTime.MaxValue; if (DateTime.Now > fecha) { Close(); return; }
        string m = Microfone(), chave = e + Agente.Objetivo + Agente.PassoDoPlano + Agente.Passos + string.Join("|", Agente.Plano) + Agente.Ultima + Agente.Motivo + m; if (chave == antes) return; antes = chave;
        estado.Text = e == Agente.Fase.Rodando ? "Trabalhando" + (Agente.Passos > 0 ? " · passo " + Agente.Passos : "") : e == Agente.Fase.Pausado ? Agente.Motivo == "pergunta" ? "Preciso de você" : Agente.Motivo == "entrega" ? "Sua vez" : Agente.Motivo == "ouviu" ? "Te ouvindo…" : "Pausada" : e == Agente.Fase.Esperando ? "Esperando seu sim" : e == Agente.Fase.Concluido ? "Pronto" : e == Agente.Fase.Cancelado ? "Parei" : "Não consegui";
        estado.Foreground = e == Agente.Fase.Rodando ? Rosa : e == Agente.Fase.Concluido ? Verde : Ambar; titulo.Text = Agente.Objetivo; passos.Children.Clear(); int n = 0; foreach (string x in Agente.Plano.Take(6)) { n++; bool feito = e == Agente.Fase.Concluido || n < Agente.PassoDoPlano, este = !feito && n == Agente.PassoDoPlano; passos.Children.Add(new TextBlock { Text = (feito ? "✓  " : este ? "➤  " : "○  ") + x, FontSize = 12.5, Margin = new Thickness(0, 1, 0, 1), Foreground = feito ? Verde : este ? Claro : Apagado, FontWeight = este ? FontWeights.SemiBold : FontWeights.Normal, TextTrimming = TextTrimming.CharacterEllipsis }); }
        agora.Text = Agente.Ultima; agora.Visibility = Agente.Ultima == "" || !ativa ? Visibility.Collapsed : Visibility.Visible; mic.Text = m; mic.Visibility = m == "" ? Visibility.Collapsed : Visibility.Visible; pausa.Content = e == Agente.Fase.Pausado ? "Continuar" : "Pausar"; pausa.Visibility = para.Visibility = ativa ? Visibility.Visible : Visibility.Collapsed; micB.Content = m.Contains("pausado") ? "Ligar microfone" : "Pausar microfone"; micB.Visibility = m == "" ? Visibility.Collapsed : Visibility.Visible; if (!posto) Poe();
    }
    void Poe() // no canto com menos coisa importante, no monitor da janela em que ela trabalha
    {
        if (h == IntPtr.Zero || ActualHeight < 10) return; posto = true; var r = Visao.Ret(Visao.Frente()); var v = Visao.DoPonto(r.X + r.Width / 2, r.Y + r.Height / 2); double k = Math.Max(48, v.Dpi) / 96.0; var c = Percepcao.Canto(new System.Drawing.Size((int)(ActualWidth * k), (int)(ActualHeight * k)), v.Trab, Agente.Importa()); using (new Visao.Fisico()) SetWindowPos(h, (IntPtr)(-1), c.X, c.Y, 0, 0, 0x11);
    }
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr z, int x, int y, int w, int a, uint f);
}

public partial class Iris
{
    bool tarefaPorVoz, micPausado;
    void Falar(string t, bool tarefa) { if (Boca.Quando(tarefa, tarefa ? tarefaPorVoz : porVoz)) Boca.Diz(t); }
    string DizMicrofone() { return micPausado ? "Microfone pausado" : escutando ? "● Microfone ouvindo" : Chamado.Ligado ? "Microfone: só espera o nome “Íris”" : "Microfone desligado"; }
    void AbreCartao()
    {
        CartaoTarefa.Microfone = DizMicrofone; CartaoTarefa.Comando = c => { if (c == "microfone") { MicrofoneLiga(micPausado); return; } if (c == "para") Agente.Para(); else if (c == "pausa") Agente.Pausa("pediu"); else { Agente.Continua(); pensando = Agente.Ativo; } }; CartaoTarefa.Abre();
    }
    void MicrofoneLiga(bool sim) { micPausado = !sim; if (sim) { if (Agente.Ativo) Sessao(); else Chamado.Retoma(); } else { EncerraSessao("microfone pausado no cartão"); Ouvido.Para(); Chamado.Pausa(); } }
    // Um pedido sobre a tarefa que está andando (ou que parou). true = já resolveu.
    bool Conduz(string frase)
    {
        string resto, q = Conducao.Qual(frase, Agente.Ativo, Agente.Estado == Agente.Fase.Pausado, Agente.DaParaRetomar, Agente.ParouAgora, out resto); if (q == "") return false;
        switch (q)
        {
            case "para": Boca.Cala(); Agente.Para(); return true;
            case "pausa": { Boca.Cala(); string r = Agente.Pausa("pediu"); if (r != "" && Agente.Estado == Agente.Fase.Pausado) { Agente.Motivo = "pediu"; r = "Pausada. Diga “continua” quando quiser."; } if (r != "") Muda("aviso", r); return true; }
            case "continua": { if (resto != "") { Agente.Corrige(resto); Muda("aviso", "Continuando, com a mudança: " + resto); } else { string r = Agente.Continua(); Muda("aviso", r != "" ? r : "Continuando."); } pensando = Agente.Ativo; return true; }
            case "retoma": { LigaAgente(); string r = Agente.Retoma(resto == "" ? null : resto); if (r == "") { tarefaPorVoz = porVoz; AbreCartao(); } Muda("aviso", r != "" ? r : "Retomando de onde parei" + (resto != "" ? ", com a mudança: " + resto : ".")); pensando = Agente.Ativo; return true; }
            default: { string s = Agente.Situacao(); Muda("aviso", s); if (Agente.Estado == Agente.Fase.Pausado && Agente.Motivo == "ouviu") Agente.Continua(); Falar(s, true); return true; }
        }
    }
    // Ela perguntou “posso?” e a resposta não foi um sim nem um não seco: “não, muda o nome pra Ana”, “sim, mas em outra pasta”, “espera”, ou já outro pedido.
    // Na dúvida, nunca vale como sim: o que é delicado só acontece com um sim limpo.
    static readonly Regex NaoE = new Regex(@"^(?:(?:iris|ei|ah|opa|pera|espera|calma) )*(?:nao|melhor nao|nao nao|sim|pode|ta|isso|ok|claro)\b(?: (?:pode|quero|precisa|e isso|e esse|era isso))? ?(?:mas |so que |e |melhor |na verdade |prefiro )?(?<r>.*)$");
    bool RespostaLivre(string texto)
    {
        string l = Cerebro.Limpa(texto), resto; if (Agente.Ativo) { string q = Conducao.Qual(texto, true, true, false, false, out resto); if (q == "para") { Responde(false); Agente.Para(); return true; } if (q == "pausa") return true; /* a pergunta fica esperando */ if (q == "situacao") { string s = Agente.Situacao(); Falar(s, true); return true; } }
        var m = NaoE.Match(l); string r = m.Success ? m.Groups["r"].Value.Trim() : ""; if (r.Split(' ').Length < 2 && !(r != "" && Agente.Ativo)) r = "";
        if (r != "") { string t = Cerebro.Original(texto, r); Responde(false); if (Agente.Ativo) { Agente.Corrige("Não fiz o que perguntei. A pessoa respondeu: " + texto); Muda("aviso", "Anotei: " + t); pensando = true; } else { porVoz = true; quieta = false; Pede(t, null); } return true; }
        if (Agente.Ativo && Regex.IsMatch(l, @"^(?:na verdade|errado|ta errado|muda|troca|coloca|em vez|ao inves|melhor|antes)\b")) { Responde(false); Agente.Corrige(texto); Muda("aviso", "Anotei: " + texto); pensando = true; return true; }
        if (m.Success || !PedidoClaro(texto)) return false; Responde(false); porVoz = true; quieta = false; Pede(texto, null); return true;
    }
    // O texto que vai saindo enquanto ele fala: se pareceu “para”, “espera”, “não”, as mãos param já; o fim da frase decide o resto.
    void OuviuParte(string t)
    {
        if (string.IsNullOrWhiteSpace(t)) return; if (Boca.Falando) { if (Boca.Eco(t)) return; Boca.Cala(); }
        if (Agente.Estado == Agente.Fase.Rodando && Conducao.Hesita(t)) { Voz.Anota("agente: segurou ao ouvir o começo da fala"); Agente.Pausa("ouviu"); }
    }
    void SoltaSeSegurou() { if (Agente.Estado == Agente.Fase.Pausado && Agente.Motivo == "ouviu") Agente.Continua(); }
}

// Juntar a fala, dar o contexto e pesquisar (23/12/2026).
public partial class Iris
{
    string pedacoFala; DateTime pedacoEm; string falaAntes; DateTime falaAntesEm; bool antesDelicado;
    // A frase como ele quis dizer: junta com o pedaço de antes, aplica as correções e tira a hesitação. Null: ainda falta o resto da frase.
    string JuntaFala(string frase)
    {
        Ia.Andamento = OQueRola; string f = frase ?? ""; double s; bool livre = !editorRotina.Ativo && !Atalhos.EmAula && rotina == null && Modo != "pedido" && !Agente.Ativo; if (!livre) { pedacoFala = null; return f; }
        if (pedacoFala != null) { s = (DateTime.Now - pedacoEm).TotalSeconds; string j = Fio.Junta(pedacoFala, f, s); pedacoFala = null; if (j != null) { Voz.Anota("fio: juntei duas falas"); f = j; } }
        else if (falaAntes != null && !antesDelicado) { string j = Fio.Junta(falaAntes, f, (DateTime.Now - falaAntesEm).TotalSeconds); if (j != null && !Fio.EmAberto(falaAntes) && Cerebro.Sabe(j) && !(ultimaAcao != null && Assunto.Segue(frase, ultimaAcao) != null)) { Voz.Anota("fio: correção do pedido anterior"); f = j; } }
        bool largou; string limpa = Fio.Arruma(f, out largou); if (largou) { falaAntes = null; return "deixa quieto"; } if (limpa != f) Voz.Anota("fio: arrumei a fala");
        if (porVoz && Fio.EmAberto(limpa) && (Fio.FaltaPalavra(limpa) || !Cerebro.Sabe(limpa)) && Fio.TemPedido(limpa)) { pedacoFala = limpa; pedacoEm = DateTime.Now; quieta = false; Muda("aviso", "Pode continuar: “" + limpa.TrimEnd('.', ',', '…', ' ') + "…”"); return null; }
        falaAntes = limpa; falaAntesEm = DateTime.Now; antesDelicado = false; return limpa;
    }
    // O que a IA precisa saber da tarefa e do que acabou de acontecer.
    string OQueRola()
    {
        string t = ""; if (Agente.Ativo) t += " Tarefa em andamento na tela: “" + Agente.Objetivo + "” (" + Agente.Situacao() + ")."; else if (Agente.DaParaRetomar) t += " Tarefa parada no meio, que dá para retomar: “" + Agente.Objetivo + "”.";
        if (ultimaAcao != null && (DateTime.Now - ultimaVez).TotalMinutes < 5 && !Lugar.Reservado(ultimaAcao) && !ultimaAcao.Tipo.StartsWith("email")) t += " Última coisa que você fez, há " + (int)(DateTime.Now - ultimaVez).TotalSeconds + " s: " + ultimaAcao.Tipo + (string.IsNullOrEmpty(ultimaAcao.Alvo) ? "" : " “" + (ultimaAcao.Alvo.Length > 80 ? ultimaAcao.Alvo.Substring(0, 80) + "…" : ultimaAcao.Alvo) + "”") + ".";
        return t;
    }
    async Task<string> Investiga(Acao a)
    {
        int meu = vez; pensando = true; Muda("aviso", "Pesquisando…");
        try
        {
            string conv = Ia.Ultimas(6); if (!await Task.Run(() => Ia.Ligada())) return "Não consegui: minha inteligência não ligou, e sem ela eu não consigo comparar o que acho.";
            var r = await Task.Run(() => Pesquisador.Responde(a.Alvo, conv, x => Dispatcher.BeginInvoke(new Action(() => { if (meu == vez) { aviso.Text = x; Desenha(); } })), () => meu != vez)); if (meu != vez) return "";
            Voz.Anota("pesquisa: buscas=" + r.Buscas.Count + " paginas=" + r.Lidas + " ms=" + r.Ms); if (r.Falta != "") return r.Falta; if (r.Fontes.Count == 0) return "Não consegui pesquisar agora: a internet ou o buscador não respondeu."; linksAgora = r.Fontes.Take(6).ToList();
            return r.Texto == "" ? "Achei estas páginas, mas não consegui resumir. Clica numa para abrir." : r.Texto;
        }
        finally { if (meu == vez) pensando = false; }
    }
}
