// As janelas abertas, em tela cheia, com imagem ao vivo (a mesma técnica do Alt+Tab). Clique numa para ir até ela.
// As imagens são desenhadas pelo próprio Windows: o programa não copia nem guarda nada do que aparece nelas.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

public class Aberta { public IntPtr H; public string Titulo; public string Programa; public bool Minimizada; public ImageSource Icone; }

// Desenho do João: a pintura ao fundo, um painel escuro quase do tamanho da tela, ele à esquerda e as janelas grandes em grade.
public class Telas : Window
{
    const double Margem = 48, Quadro = 108, Vao = 56, Maximo = 30;
    readonly Canvas mesa = new Canvas(); readonly Image fundo = new Image { Stretch = Stretch.UniformToFill }; readonly Border painel = new Border { CornerRadius = new CornerRadius(34), Background = new SolidColorBrush(Color.FromArgb(0x96, 0x24, 0x20, 0x1B)), BorderThickness = new Thickness(1), BorderBrush = new SolidColorBrush(Color.FromArgb(0x30, 0xF8, 0xED, 0xD6)) };
    readonly Border corpo = new Border { Background = Brushes.Black, CornerRadius = new CornerRadius(30), Cursor = Cursors.Hand }; readonly Nuvem nuvem = new Nuvem { Raio = 30 }; readonly Relogio horas = new Relogio(Creme), minutos = new Relogio(Creme); readonly Grid dentro = new Grid { Opacity = 0 }; readonly TextBlock semana = new TextBlock { FontSize = 14, Foreground = Fraco, HorizontalAlignment = HorizontalAlignment.Center }, data = new TextBlock { FontSize = 17, FontWeight = FontWeights.SemiBold, HorizontalAlignment = HorizontalAlignment.Center };
    readonly TextBlock legenda = new TextBlock { FontSize = 17, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center, TextTrimming = TextTrimming.CharacterEllipsis, MaxWidth = 900 }; readonly StackPanel faixa = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center }; readonly Button nao = Pilula("Agora não", false), sim = Pilula("Fechar", true); Action<bool> resposta; readonly double alto; public Action Chama, Pronta;
    readonly StackPanel olhos = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, RenderTransformOrigin = new Point(.5, .5) }; readonly TranslateTransform olhar = new TranslateTransform(); readonly ScaleTransform tamanho = new ScaleTransform(.3, .3), pisca = new ScaleTransform(1, 1);
    readonly Canvas grade = new Canvas(); readonly TextBlock sobra = new TextBlock { FontSize = 14, Foreground = Fraco }; readonly List<IntPtr> miniaturas = new List<IntPtr>(); readonly Dictionary<IntPtr, Border> molduras = new Dictionary<IntPtr, Border>(); readonly DispatcherTimer vigia = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(40) };
    List<Aberta> lista; IntPtr h, veio; bool naFrente, saindo, pronta, teclado; int conta; double opaca, puxa = -1, puxaDe; bool puxou;

    // 22/12/2026: a mesma tela, com vídeos recomendados no lugar das janelas ("me recomenda 10 vídeos").
    readonly List<Video> videos; readonly Action<Video> abre;
    public bool SoFoto; // nas provas: desenha fora da tela, sem tomar o foco
    public bool DeVideos { get { return videos != null; } }
    public Telas(List<Video> v, Action<Video> a) : this(new List<Aberta>(), v, a) { }
    public Telas(List<Aberta> l) : this(l, null, null) { }
    Telas(List<Aberta> l, List<Video> v, Action<Video> a)
    {
        videos = v; abre = a; lista = l; Title = v != null ? "Vídeos para você" : "Janelas abertas"; WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = new SolidColorBrush(Color.FromRgb(0x1A, 0x15, 0x10)); ShowInTaskbar = false; Topmost = true; ResizeMode = ResizeMode.NoResize; Left = Top = 0; Width = SystemParameters.PrimaryScreenWidth; Height = SystemParameters.PrimaryScreenHeight; Opacity = 0; FontFamily = new FontFamily("Hanken Grotesk, Segoe UI Variable Text, Segoe UI"); Foreground = new SolidColorBrush(Color.FromRgb(0xF8, 0xED, 0xD6));
        string f = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "pintura.jpg"); if (System.IO.File.Exists(f)) try { var b = new BitmapImage(); b.BeginInit(); b.CacheOption = BitmapCacheOption.OnLoad; b.UriSource = new Uri(f); b.EndInit(); b.Freeze(); fundo.Source = b; } catch (Exception) { }
        foreach (int x in new[] { 0, 14 }) olhos.Children.Add(new Rectangle { Width = 20, Height = 60, RadiusX = 10, RadiusY = 10, Fill = Brushes.White, Margin = new Thickness(x, 0, 0, 0) }); olhos.RenderTransform = new TransformGroup { Children = { pisca, tamanho, olhar } }; alto = Height - 2 * 26 - 2 * 72; var dia = new StackPanel { VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, 24), IsHitTestVisible = false }; dia.Children.Add(semana); dia.Children.Add(data);
        dentro.Children.Add(horas); dentro.Children.Add(minutos); dentro.Children.Add(dia); var tudo = new Grid { ClipToBounds = true }; tudo.Children.Add(nuvem); tudo.Children.Add(dentro); tudo.Children.Add(olhos); corpo.Child = tudo; Estica(Cerebro.Dados == null || Cerebro.Dados.AlturaDaHora < 60 ? 150 : Cerebro.Dados.AlturaDaHora); Marca_hora();
        corpo.MouseLeftButtonDown += (s, e) => { e.Handled = true; puxou = false; if (horas.IsMouseOver || minutos.IsMouseOver) { puxaDe = e.GetPosition(this).Y; puxa = horas.Alto; } corpo.CaptureMouse(); };
        corpo.MouseMove += (s, e) => { bool no = horas.IsMouseOver || minutos.IsMouseOver; if (puxa < 0) { corpo.Cursor = no ? Cursors.SizeNS : Cursors.Hand; return; } double y = e.GetPosition(this).Y, d = y - puxaDe; if (Math.Abs(d) > 4) puxou = true; if (puxou) Estica(puxa + d / 2); };
        corpo.MouseLeftButtonUp += (s, e) => { e.Handled = true; corpo.ReleaseMouseCapture(); bool p = puxou; puxa = -1; puxou = false; if (p) { if (Cerebro.Dados != null) { Cerebro.Dados.AlturaDaHora = Math.Round(horas.Alto); Cerebro.Salva(); } } else if (Chama != null) Chama(); };
        faixa.Children.Add(legenda); faixa.Children.Add(nao); faixa.Children.Add(sim); nao.Visibility = sim.Visibility = Visibility.Collapsed; nao.Click += delegate { Responde(false); }; sim.Click += delegate { Responde(true); };
        painel.Width = Width - 2 * Margem; painel.Height = Height - 2 * 26; Canvas.SetLeft(painel, Margem); Canvas.SetTop(painel, 26); mesa.Children.Add(painel); mesa.Children.Add(grade); mesa.Children.Add(sobra); mesa.Children.Add(corpo); var pe = new Grid { Width = Width - Margem - 62 - (Margem + 18 + Quadro + 62), Height = 40 }; pe.Children.Add(faixa); Canvas.SetLeft(pe, Margem + 18 + Quadro + 62); Canvas.SetTop(pe, Height - 26 - 54); mesa.Children.Add(pe); var g = new Grid { Background = Brushes.Transparent }; g.Children.Add(fundo); g.Children.Add(mesa); Content = g;
        Monta(); g.MouseLeftButtonUp += delegate { Sai("clique fora"); }; // clicar fora das janelas fecha
        SourceInitialized += delegate { h = new WindowInteropHelper(this).Handle; SetWindowLong(h, -20, GetWindowLong(h, -20) | 0x80); };
        PreviewKeyDown += (s, e) => { if (e.Key == Key.Escape) { e.Handled = true; if (resposta != null) Responde(false); else Sai("Esc"); } else teclado = true; }; Closed += delegate { vigia.Stop(); Limpa(); nuvem.Liga(false); };
        Loaded += delegate { nasceu = DateTime.Now; veio = GetForegroundWindow(); Chega(); if (!SoFoto) { Activate(); Toma(); } vigia.Tick += delegate { Vigia(); }; vigia.Start(); };
    }
    // A hora e os minutos juntos, acima dos olhos. Arrastar os números estica os dois.
    void Estica(double a) { const double topo = 28, entre = 16; double meio = alto / 2, cabe = meio - 30 - 40 - topo; a = Math.Max(60, Math.Min((cabe - entre) / 2, a)); horas.Alto = minutos.Alto = a; horas.VerticalAlignment = minutos.VerticalAlignment = VerticalAlignment.Top; horas.Margin = new Thickness(0, topo, 0, 0); minutos.Margin = new Thickness(0, topo + a + entre, 0, 0); }
    void Marca_hora() { DateTime d = DateTime.Now; var pt = new System.Globalization.CultureInfo("pt-BR"); horas.Texto = d.ToString("HH"); minutos.Texto = d.ToString("mm"); semana.Text = d.ToString("ddd", pt).TrimEnd('.'); data.Text = d.Day + " " + d.ToString("MMM", pt).TrimEnd('.'); AutomationProperties.SetName(corpo, "Íris, " + d.ToString("HH:mm")); }
    static readonly Brush Creme = new SolidColorBrush(Color.FromRgb(0xF8, 0xED, 0xD6));
    static Button Pilula(string t, bool clara)
    {
        var m = new ControlTemplate(typeof(Button)); var b = new FrameworkElementFactory(typeof(Border)); b.SetValue(Border.CornerRadiusProperty, new CornerRadius(19)); b.SetValue(Border.BackgroundProperty, new TemplateBindingExtension(BackgroundProperty)); b.SetValue(Border.PaddingProperty, new Thickness(20, 0, 20, 0)); var c = new FrameworkElementFactory(typeof(ContentPresenter)); c.SetValue(VerticalAlignmentProperty, VerticalAlignment.Center); b.AppendChild(c); m.VisualTree = b;
        return new Button { Content = t, Height = 38, FontSize = 15, FontWeight = FontWeights.SemiBold, Margin = new Thickness(clara ? 8 : 18, 0, 0, 0), Cursor = Cursors.Hand, Template = m, Background = clara ? Creme : new SolidColorBrush(Color.FromRgb(0x2C, 0x27, 0x20)), Foreground = clara ? new SolidColorBrush(Color.FromRgb(0x17, 0x10, 0x0A)) : Creme };
    }
    // Enquanto ela ouve: a nuvem dentro da barra e o que você está dizendo embaixo das janelas.
    public void Ouve(Func<double> nivel) { nuvem.Nivel = nivel; nuvem.Liga(nivel != null); if (nivel == null && resposta == null) legenda.Text = ""; }
    public void Diz(string t) { if (resposta == null) legenda.Text = t ?? ""; }
    public bool Perguntando { get { return resposta != null; } }
    public void Pergunta(string t, Action<bool> r) { resposta = r; legenda.Text = t; nao.Visibility = sim.Visibility = Visibility.Visible; nao.Focus(); }
    public void Responde(bool s) { var r = resposta; resposta = null; legenda.Text = ""; nao.Visibility = sim.Visibility = Visibility.Collapsed; if (r != null) r(s); }
    public void Vai(Aberta a) { VaiPara(a.H); }

    // Pedida por voz, o Windows pode negar a frente: a janela aparece por cima, mas o programa de antes continua sendo o da frente. Isso não é "ele foi para outra janela" (23/12: a tela abria e fechava em um segundo).
    DateTime nasceu; int tentou, fora; public string Porque = "";
    void Toma() { tentou++; if (GetForegroundWindow() == h || SetForegroundWindow(h) && GetForegroundWindow() == h) return; keybd_event(0x12, 0, 0, UIntPtr.Zero); keybd_event(0x12, 0, 2, UIntPtr.Zero); SetForegroundWindow(h); }
    // O que fazer com quem está na frente: "" = nada, "toma" = pedir a frente, "sai" = ele foi mesmo para outro programa.
    public static string Frente(bool eu, bool minha, bool nenhuma, bool jaEstive, bool igualAntes, double idade, int fora) { if (eu || nenhuma) return ""; if (minha) return "toma"; if (idade < 1.6) return "toma"; if (!jaEstive) return igualAntes ? "" : fora >= 6 ? "sai" : ""; return fora >= 6 ? "sai" : ""; }
    void OlhaFrente()
    {
        if (SoFoto || saindo) return; IntPtr f = GetForegroundWindow(); uint d = 0; if (f == h) { naFrente = true; fora = 0; return; } fora++; if (f != IntPtr.Zero) GetWindowThreadProcessId(f, out d);
        string q = Frente(false, d == (uint)System.Diagnostics.Process.GetCurrentProcess().Id, f == IntPtr.Zero, naFrente, f == veio, (DateTime.Now - nasceu).TotalSeconds, fora); if (q == "sai") Sai("foi para outra janela"); else if (q == "toma" && tentou < 6 && fora % 6 == 0) Toma();
    }
    public void Sai(string porque = "pedido") { if (saindo) return; saindo = true; Porque = porque; Voz.Anota("janelas: fechei (" + porque + ")"); Dispatcher.BeginInvoke(new Action(Close)); }

    // Sai do meio da borda de cima, vai para a esquerda e cresce.
    void Chega()
    {
        Anima(this, OpacityProperty, 0, 1, .2); Anima(corpo, Canvas.LeftProperty, Width / 2 - 80, Margem + 18, .42); Anima(corpo, Canvas.TopProperty, -10, (Height - alto) / 2, .42); Anima(corpo, WidthProperty, 160, Quadro, .42); Anima(corpo, HeightProperty, 52, alto, .42); dentro.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromSeconds(.3)) { BeginTime = TimeSpan.FromSeconds(.34) });
        tamanho.BeginAnimation(ScaleTransform.ScaleXProperty, Curva(.3, 1, .42)); var fim = Curva(.3, 1, .42); fim.Completed += delegate { if (saindo) return; pronta = true; PoeMiniaturas(); if (grade.Children.Count > 0) ((UIElement)grade.Children[0]).Focus(); if (Pronta != null) Pronta(); }; tamanho.BeginAnimation(ScaleTransform.ScaleYProperty, fim); Anima(grade, OpacityProperty, 0, 1, .42);
    }
    static DoubleAnimation Curva(double de, double ate, double s) { return new DoubleAnimation(de, ate, TimeSpan.FromSeconds(s)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut } }; }
    static void Anima(UIElement e, DependencyProperty p, double de, double ate, double s) { e.BeginAnimation(p, Curva(de, ate, s)); }

    // Escolhe quantas colunas deixam as janelas o maior possível, e centraliza a grade no espaço ao lado dele.
    void Monta()
    {
        if (videos != null) { MontaVideos(); return; }
        int n = (int)Math.Min(lista.Count, Maximo), col = 1; double x0 = Margem + 18 + Quadro + 62, y0 = 26 + 56, lw = Width - Margem - 62 - x0, la = Height - 26 - 70 - y0, melhor = 0, vao = n > 9 ? 30 : Vao; const double razao = 16 / 9.0;
        for (int c = 1; c <= n; c++) { int li = (n + c - 1) / c; double w = Math.Min((lw - (c - 1) * vao) / c, (la - (li - 1) * vao) / li * razao); if (w > melhor + .5) { melhor = w; col = c; } }
        double cw = Math.Floor(Math.Min(melhor, 1120)), ch = Math.Round(cw / razao); int lin = (n + col - 1) / col; double topo = y0 + (la - lin * ch - (lin - 1) * vao) / 2; grade.Children.Clear(); molduras.Clear(); int i = 0;
        foreach (Aberta a in lista.Take(n))
        {
            Aberta j = a; int li = i / col, nesta = Math.Min(col, n - li * col); double esq = x0 + (lw - nesta * cw - (nesta - 1) * vao) / 2 + (i % col) * (cw + vao);
            var m = new Border { Width = cw, Height = ch, Background = a.Minimizada ? Escuro : Brushes.Transparent, CornerRadius = new CornerRadius(a.Minimizada ? 10 : 0) }; molduras[a.H] = m;
            if (a.Minimizada) { var s = new StackPanel { VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(18, 0, 18, 0) }; if (a.Icone != null) s.Children.Add(new Image { Source = a.Icone, Width = 40, Height = 40 }); s.Children.Add(new TextBlock { Text = a.Titulo, FontSize = 15, FontWeight = FontWeights.SemiBold, Foreground = Foreground, TextTrimming = TextTrimming.CharacterEllipsis, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 12, 0, 0) }); s.Children.Add(new TextBlock { Text = "minimizada", FontSize = 13, Foreground = Fraco, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 3, 0, 0) }); m.Child = s; }
            var volta = new Border { BorderThickness = new Thickness(3), Padding = new Thickness(3), CornerRadius = new CornerRadius(a.Minimizada ? 15 : 7), BorderBrush = Brushes.Transparent, Child = m };
            var nome = new TextBlock { Text = a.Titulo, FontSize = 14, FontWeight = FontWeights.SemiBold, Foreground = Foreground, MaxWidth = cw, TextTrimming = TextTrimming.CharacterEllipsis, HorizontalAlignment = HorizontalAlignment.Center, Visibility = Visibility.Hidden, Height = 20 }; var pilha = new StackPanel(); pilha.Children.Add(volta); if (!a.Minimizada) pilha.Children.Add(nome);
            var b = new Button { Content = pilha, Width = cw + 12, Cursor = Cursors.Hand, Template = Nua(), FocusVisualStyle = null }; AutomationProperties.SetName(b, a.Titulo); b.Click += delegate { VaiPara(j.H); };
            Action<bool> marca = on => { volta.BorderBrush = on ? Marca : Brushes.Transparent; nome.Visibility = on ? Visibility.Visible : Visibility.Hidden; }; b.MouseEnter += delegate { marca(true); }; b.MouseLeave += delegate { marca(teclado && b.IsKeyboardFocused); }; b.GotKeyboardFocus += delegate { marca(teclado || b.IsMouseOver); }; b.LostKeyboardFocus += delegate { marca(b.IsMouseOver); };
            Canvas.SetLeft(b, Math.Round(esq) - 6); Canvas.SetTop(b, Math.Round(topo + li * (ch + vao)) - 6); grade.Children.Add(b); i++;
        }
        sobra.Text = lista.Count > n ? "Mostrando " + n + " de " + lista.Count + " janelas" : ""; Canvas.SetLeft(sobra, x0); Canvas.SetTop(sobra, Height - 64);
    }
    // Capas grandes, numeradas, com título e canal embaixo: dá para clicar ou dizer "abre o terceiro".
    void MontaVideos()
    {
        int n = Math.Min(videos.Count, Youtube.Maximo), col = 1; if (n == 0) return; const double razao = 16 / 9.0, texto = 70; double x0 = Margem + 18 + Quadro + 62, y0 = 26 + 40, lw = Width - Margem - 62 - x0, la = Height - 26 - 74 - y0, melhor = 0, vao = 34, entre = 14;
        for (int c = 1; c <= n; c++) { int li = (n + c - 1) / c; double w = Math.Min((lw - (c - 1) * vao) / c, ((la - (li - 1) * entre) / li - texto) * razao); if (w > melhor + .5) { melhor = w; col = c; } }
        double cw = Math.Floor(Math.Min(melhor, 620)), ch = Math.Round(cw / razao); int lin = (n + col - 1) / col; double topo = y0 + (la - lin * (ch + texto) - (lin - 1) * entre) / 2; grade.Children.Clear(); molduras.Clear();
        for (int i = 0; i < n; i++)
        {
            Video v = videos[i]; int li = i / col, nesta = Math.Min(col, n - li * col); double esq = x0 + (lw - nesta * cw - (nesta - 1) * vao) / 2 + (i % col) * (cw + vao); Brush q = Escuro;
            if (v.Foto != null) try { var f = new BitmapImage(); f.BeginInit(); f.CacheOption = BitmapCacheOption.OnLoad; f.StreamSource = new System.IO.MemoryStream(v.Foto); f.EndInit(); f.Freeze(); q = new ImageBrush(f) { Stretch = Stretch.UniformToFill }; } catch (Exception) { }
            var capa = new Grid { Width = cw, Height = ch }; capa.Children.Add(new Border { CornerRadius = new CornerRadius(12), Background = q });
            capa.Children.Add(new Border { Child = new TextBlock { Text = (i + 1).ToString(), FontSize = 16, FontWeight = FontWeights.Bold, Foreground = new SolidColorBrush(Color.FromRgb(0x17, 0x10, 0x0A)), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center }, Background = Creme, CornerRadius = new CornerRadius(15), Height = 30, MinWidth = 30, Padding = new Thickness(7, 0, 7, 0), Margin = new Thickness(9), HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Top });
            if (!string.IsNullOrEmpty(v.Duracao)) capa.Children.Add(new Border { Child = new TextBlock { Text = v.Duracao, FontSize = 13, Foreground = Brushes.White }, Background = new SolidColorBrush(Color.FromArgb(0xD0, 0, 0, 0)), CornerRadius = new CornerRadius(6), Padding = new Thickness(6, 1, 6, 2), Margin = new Thickness(9), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom });
            var volta = new Border { BorderThickness = new Thickness(3), Padding = new Thickness(3), CornerRadius = new CornerRadius(18), BorderBrush = Brushes.Transparent, Child = capa }; var pilha = new StackPanel(); pilha.Children.Add(volta);
            pilha.Children.Add(new TextBlock { Text = v.Titulo, FontSize = 14.5, LineHeight = 18, LineStackingStrategy = LineStackingStrategy.BlockLineHeight, FontWeight = FontWeights.SemiBold, Foreground = Foreground, TextWrapping = TextWrapping.Wrap, TextTrimming = TextTrimming.CharacterEllipsis, MaxHeight = 36, Width = cw, Margin = new Thickness(0, 1, 0, 0) });
            pilha.Children.Add(new TextBlock { Text = Youtube.Frase != "" && v.Motivo != "" ? v.Motivo + " · " + v.Canal : v.Canal, FontSize = 13, Foreground = Fraco, TextTrimming = TextTrimming.CharacterEllipsis, Width = cw });
            var b = new Button { Content = pilha, Width = cw + 12, Cursor = Cursors.Hand, Template = Nua(), FocusVisualStyle = null, ToolTip = string.IsNullOrEmpty(v.Motivo) ? null : v.Motivo }; AutomationProperties.SetName(b, (i + 1) + ", " + v.Titulo); b.Click += delegate { Sai(); if (abre != null) abre(v); };
            Action<bool> marca = on => { volta.BorderBrush = on ? Marca : Brushes.Transparent; }; b.MouseEnter += delegate { marca(true); }; b.MouseLeave += delegate { marca(teclado && b.IsKeyboardFocused); }; b.GotKeyboardFocus += delegate { marca(teclado || b.IsMouseOver); }; b.LostKeyboardFocus += delegate { marca(b.IsMouseOver); };
            Canvas.SetLeft(b, Math.Round(esq) - 6); Canvas.SetTop(b, Math.Round(topo + li * (ch + texto + entre)) - 6); grade.Children.Add(b);
        }
    }
    // "o terceiro", "abre o vídeo 5", "o do Felipe Neto": qual deles. null = não falou de nenhum.
    static readonly string[] Ordem = { "primeiro", "segundo", "terceiro", "quarto", "quinto", "sexto", "setimo", "oitavo", "nono", "decimo", "decimo primeiro", "decimo segundo" }, Cardinal = { "um", "dois", "tres", "quatro", "cinco", "seis", "sete", "oito", "nove", "dez", "onze", "doze" };
    static string Regex2(string f) { return System.Text.RegularExpressions.Regex.Replace(f, @" (?:por favor|agora|entao|pra mim|para mim)$", ""); }
    public static Video Qual(List<Video> l, string frase)
    {
        string f = Regex2(Cerebro.Limpa(frase)); if (l == null || l.Count == 0 || System.Text.RegularExpressions.Regex.IsMatch(f, @"\b(?:nao|recomend\w*|outros|mais|procura|pesquisa)\b")) return null;
        var m = System.Text.RegularExpressions.Regex.Match(f, @"^(?:(?:iris|entao|agora|pode|pode ser|vou|eu|quero|quero ver|abr[ae]|abrir|toc[ae]|tocar|coloc[ae]|coloque|bot[ae]|poe|da play|da o play|assistir|assist[ae]|ver|vejo|clic[ae]|clique|escolh[ae]|escolher|escolho|vai|vamos|prefiro|fico com|selecion[ae]|reproduz|reproduza)(?: em| com| de)? )*(?:n?[oa] |em |n?esse |o do )?(?:(?:video|numero|opcao) )*(?<n>" + string.Join("|", Ordem.Reverse()) + "|ultimo|" + string.Join("|", Cardinal) + @"|\d{1,2})(?: (?:video|ai|por favor|da lista|pra mim))*$");
        if (System.Text.RegularExpressions.Regex.IsMatch(f, @"^(?:(?:iris|entao|agora|pode|voce|vai|por favor|me) )*(?:(?:escolh[ae]|abr[ae]|coloc[ae]|coloque|bot[ae]|poe|toc[ae]|decid[ae]) )(?:um|um deles|qualquer um|qualquer|o melhor|o que voce (?:quiser|achar melhor|preferir)|um (?:ai|dai|desses|deles))(?: (?:pra|para) mim| voce(?: mesma)?| ai| video| deles)*$|^(?:iris )?(?:(?:pode )?escolher? voce(?: mesma)?|voce (?:que )?escolhe|voce decide|qualquer um|tanto faz|me surpreend[ae]|surpreend[ae])$")) return l[0]; // “escolhe um”: o que ela pôs em primeiro
        if (m.Success) { string w = m.Groups["n"].Value; int n = Array.IndexOf(Ordem, w); if (n < 0) n = Array.IndexOf(Cardinal, w); if (w == "ultimo") n = l.Count - 1; if (n < 0) { int.TryParse(w, out n); n--; } return n >= 0 && n < l.Count ? l[n] : null; }
        m = System.Text.RegularExpressions.Regex.Match(f, @"^(?:(?:iris|entao|agora|pode|pode ser|vou|eu|quero|quero ver|abr[ae]|abrir|toc[ae]|tocar|coloc[ae]|coloque|bot[ae]|poe|da play|da o play|assistir|assist[ae]|ver|vejo|clic[ae]|clique|escolh[ae]|escolher|escolho|vai|vamos|prefiro|fico com|selecion[ae]|reproduz|reproduza)(?: em| com| de)? )*(?:n?[oa]|n?esse|aquele)(?: video)?(?: (?:d[aoe]s?|que fala d[aoe]|sobre|com))? (?<x>.{3,})$"); if (!m.Success) return null; string x = m.Groups["x"].Value;
        var o = l.Select(v => new { V = v, N = Math.Max(Capa.Nota1(x, v.Titulo), Capa.Inteiro(x, v.Canal)) }).OrderByDescending(z => z.N).ToList(); return o[0].N >= .8 && (o.Count < 2 || o[0].N - o[1].N >= .04) ? o[0].V : null;
    }
    static readonly Brush Fraco = new SolidColorBrush(Color.FromRgb(0xDC, 0xCC, 0xA8)), Marca = new SolidColorBrush(Color.FromRgb(0xE0, 0x7A, 0x4E)), Escuro = new SolidColorBrush(Color.FromArgb(0xD8, 0x14, 0x11, 0x0D));
    static ControlTemplate Nua() { var t = new ControlTemplate(typeof(Button)); var b = new FrameworkElementFactory(typeof(Border)); b.SetValue(Border.BackgroundProperty, Brushes.Transparent); b.AppendChild(new FrameworkElementFactory(typeof(ContentPresenter))); t.VisualTree = b; return t; }

    void PoeMiniaturas()
    {
        Limpa(); UpdateLayout(); var m = PresentationSource.FromVisual(this).CompositionTarget.TransformToDevice;
        foreach (Aberta a in lista)
        {
            Border b; if (a.Minimizada || !molduras.TryGetValue(a.H, out b)) continue; IntPtr t; if (DwmRegisterThumbnail(h, a.H, out t) != 0) continue; miniaturas.Add(t); TAM s; DwmQueryThumbnailSourceSize(t, out s); if (s.X < 1 || s.Y < 1) continue;
            Point p = m.Transform(b.TransformToAncestor(this).Transform(new Point())); double w = b.ActualWidth * m.M11, al = b.ActualHeight * m.M22, k = Math.Min(w / s.X, al / s.Y), dw = s.X * k, dh = s.Y * k; int x = (int)Math.Round(p.X + (w - dw) / 2), y = (int)Math.Round(p.Y + (al - dh) / 2);
            var q = new PROPS { F = 1 | 4 | 8, D = new RET { L = x, T = y, R = x + (int)dw, B = y + (int)dh }, O = (byte)opaca, V = true }; DwmUpdateThumbnailProperties(t, ref q);
        }
    }
    void Limpa() { foreach (IntPtr t in miniaturas) DwmUnregisterThumbnail(t); miniaturas.Clear(); }
    void VaiPara(IntPtr w) { if (IsIconic(w)) ShowWindow(w, 9); SetForegroundWindow(w); Sai(); }

    void Vigia()
    {
        if (pronta && opaca < 255) { opaca = Math.Min(255, opaca + 45); foreach (IntPtr t in miniaturas) { var q = new PROPS { F = 4, O = (byte)opaca }; DwmUpdateThumbnailProperties(t, ref q); } }
        PONTO p; if (GetCursorPos(out p)) { double tx = Math.Max(-1, Math.Min(1, (p.X - 120) / 900.0)) * 11, ty = Math.Max(-1, Math.Min(1, (p.Y - Height / 2) / 480.0)) * 13; olhar.X += (tx - olhar.X) * .28; olhar.Y += (ty - olhar.Y) * .28; }
        conta++; if (conta % 12 == 0) Marca_hora(); if (conta % 105 == 60) pisca.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(1, .08, TimeSpan.FromSeconds(.08)) { AutoReverse = true });
        OlhaFrente(); if (conta % 25 != 0 || !pronta || saindo) return;
        if (videos != null) return; var nova = Lista(); if (nova.Count == 0) { Sai("não sobrou janela"); return; } if (nova.Select(a => a.H + "" + a.Minimizada).OrderBy(a => a).SequenceEqual(lista.Select(a => a.H + "" + a.Minimizada).OrderBy(a => a))) return;
        lista = nova; Limpa(); Monta(); PoeMiniaturas();
    }

    // ---------- achar uma janela pelo que você diz ----------
    const string Enche = "a|o|as|os|um|uma|da|de|do|das|dos|na|no|nas|nos|com|que|e|eh|esta|ta|tem|estao|tao|aberto|aberta|abertos|abertas|aqui|ai|ali|la|pra|para|mim|por|favor|essa|esse|aquela|aquele|janela|janelas|tela|telas|aba|abas|pagina|site|programa|aplicativo|app|onde|rodando|agora|iris|oi|ei|voce|pode|eu|quero|queria|me|isso";
    static readonly System.Text.RegularExpressions.Regex Verbo = new System.Text.RegularExpressions.Regex(@"\b(fecha|feche|fechar|encerra|encerre|encerrar)\b");
    // Null: não é um pedido de fechar. Vazio: pediu para fechar, sem dizer o quê.
    public static string AlvoDeFechar(string frase) { string f = Cerebro.Limpa(frase); var m = Verbo.Match(f); return !m.Success || System.Text.RegularExpressions.Regex.IsMatch(f, @"\b(nao|anota|anote|lembra|lembre|pesquisa|procura)\b") ? null : Essencia(f.Substring(m.Index + m.Length)); }
    public static string Essencia(string f) { var fora = new HashSet<string>(Enche.Split('|')); return string.Join(" ", Cerebro.Limpa(f).Split(' ').Where(x => x != "" && !fora.Contains(x))); }
    public static List<Aberta> Acha(List<Aberta> l, string alvo)
    {
        var p = (alvo ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); if (p.Length == 0) return new List<Aberta>(); string junto = string.Concat(p);
        Func<string, bool> bate = t => { string k = Cerebro.Limpa(t); var q = k.Split(' '); return p.All(x => q.Any(y => y == x || x.Length >= 4 && y.StartsWith(x) || x.Length >= 5 && Perto(x, y))) || junto.Length >= 4 && k.Replace(" ", "").Contains(junto); };
        var r = l.Where(a => bate(a.Titulo)).ToList(); return r.Count > 0 ? r : l.Where(a => bate(a.Programa) || bate(a.Titulo + " " + a.Programa)).ToList();
    }
    // Uma letra de diferença ainda vale: o ouvido pode errar um nome.
    static bool Perto(string a, string b) { if (Math.Abs(a.Length - b.Length) > 1) return false; int i = 0; while (i < a.Length && i < b.Length && a[i] == b[i]) i++; string x = a.Substring(i), y = b.Substring(i); return x == y || x.Length > 0 && y.Length > 0 && x.Substring(1) == y.Substring(1) || x.Length > 0 && x.Substring(1) == y || y.Length > 0 && y.Substring(1) == x; }
    public static string Curto(Aberta a) { string t = System.Text.RegularExpressions.Regex.Replace(a.Titulo, @"\s[-–—]\s(Google Chrome|Mozilla Firefox|Microsoft.{0,2} ?Edge|Brave|Opera)$", ""); return t.Length > 34 ? t.Substring(0, 33).TrimEnd() + "…" : t; }
    public static string PerguntaDeFechar(Aberta a) { return "Fechar “" + Curto(a) + "”" + (System.Text.RegularExpressions.Regex.IsMatch(a.Programa, "Chrome|Edge|Firefox|Brave|Opera") ? " e as outras abas dessa janela?" : "?"); }
    // Pede para a janela fechar, do jeito educado: se tiver algo sem salvar, o próprio programa pergunta.
    public static string Fecha(IntPtr w, string titulo) { var t = new StringBuilder(300); GetWindowText(w, t, 300); if (t.ToString() != titulo) return "Essa janela mudou. Não fechei nada."; PostMessage(w, 0x10, IntPtr.Zero, IntPtr.Zero); return "Pedi para fechar."; }
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);

    // As mesmas janelas do Alt+Tab, na mesma ordem: da mais recente para a mais antiga.
    public static List<Aberta> Lista()
    {
        var l = new List<Aberta>(); uint eu = (uint)Process.GetCurrentProcess().Id, so; uint.TryParse(Environment.GetEnvironmentVariable("IRIS_SO_PROCESSO"), out so); // "so" só é usado nos testes
        EnumWindows((w, z) =>
        {
            if (!IsWindowVisible(w)) return true; uint pid; GetWindowThreadProcessId(w, out pid); if (pid == eu || so != 0 && pid != so) return true;
            int ex = GetWindowLong(w, -20); bool app = (ex & 0x40000) != 0; if ((ex & 0x80) != 0 || !app && ((ex & 0x08000000) != 0 || GetWindow(w, 4) != IntPtr.Zero)) return true;
            int escondida; if (DwmGetWindowAttribute(w, 14, out escondida, 4) == 0 && escondida != 0) return true; var t = new StringBuilder(300); GetWindowText(w, t, 300); if (t.Length == 0) return true; var c = new StringBuilder(64); GetClassName(w, c, 64); if (c.ToString() == "Progman") return true;
            string nome = ""; try { using (Process p = Process.GetProcessById((int)pid)) { nome = p.ProcessName; if (nome == "ApplicationFrameHost") nome = "Aplicativo do Windows"; else try { string d = p.MainModule.FileVersionInfo.FileDescription; if (!string.IsNullOrEmpty(d)) nome = d; } catch (Exception) { } } } catch (Exception) { }
            l.Add(new Aberta { H = w, Titulo = t.ToString(), Programa = nome, Minimizada = IsIconic(w), Icone = Icone(w) }); return true;
        }, IntPtr.Zero);
        return l;
    }
    public static ImageSource Icone(IntPtr w)
    {
        IntPtr i = IntPtr.Zero; foreach (int q in new[] { 1, 2, 0 }) { if (SendMessageTimeout(w, 0x7F, (IntPtr)q, IntPtr.Zero, 2, 80, out i) != IntPtr.Zero && i != IntPtr.Zero) break; i = IntPtr.Zero; } if (i == IntPtr.Zero) i = GetClassLongPtr(w, -14); if (i == IntPtr.Zero) i = GetClassLongPtr(w, -34); if (i == IntPtr.Zero) return null;
        try { var b = Imaging.CreateBitmapSourceFromHIcon(i, Int32Rect.Empty, BitmapSizeOptions.FromEmptyOptions()); b.Freeze(); return b; } catch (Exception) { return null; }
    }

    struct PONTO { public int X, Y; } struct TAM { public int X, Y; } struct RET { public int L, T, R, B; }
    [StructLayout(LayoutKind.Sequential)] struct PROPS { public int F; public RET D, S; public byte O; [MarshalAs(UnmanagedType.Bool)] public bool V; [MarshalAs(UnmanagedType.Bool)] public bool C; }
    delegate bool Cada(IntPtr h, IntPtr l);
    [DllImport("dwmapi.dll")] static extern int DwmRegisterThumbnail(IntPtr d, IntPtr s, out IntPtr t);
    [DllImport("dwmapi.dll")] static extern int DwmUnregisterThumbnail(IntPtr t);
    [DllImport("dwmapi.dll")] static extern int DwmQueryThumbnailSourceSize(IntPtr t, out TAM s);
    [DllImport("dwmapi.dll")] static extern int DwmUpdateThumbnailProperties(IntPtr t, ref PROPS p);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out int v, int n);
    [DllImport("user32.dll")] static extern bool EnumWindows(Cada c, IntPtr l);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int n);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h); [DllImport("user32.dll")] static extern void keybd_event(byte t, byte s, uint f, UIntPtr e);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h, uint q);
    [DllImport("user32.dll")] static extern bool GetCursorPos(out PONTO p);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
    [DllImport("user32.dll", EntryPoint = "GetClassLongPtrW")] static extern IntPtr GetClassLongPtr(IntPtr h, int i);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll", EntryPoint = "SendMessageTimeoutW")] static extern IntPtr SendMessageTimeout(IntPtr h, uint m, IntPtr w, IntPtr l, uint f, uint t, out IntPtr r);
}
