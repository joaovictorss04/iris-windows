// Lousa (20/12/2026): desenhar e anotar por cima da tela, sem mexer nos programas (é uma janela transparente por cima de tudo).
// Caneta, marcador, texto, cores, espessuras, borracha, selecionar e mover, desfazer e limpar — no monitor certo.
// Fora do modo desenho ela deixa o mouse passar (os cliques vão para o programa de baixo).
// As marcas da Íris (o "olha aqui" das tarefas) ficam presas à janela: andam junto quando a janela anda e somem quando ela fecha, minimiza ou vence o prazo.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Ink;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

public partial class Lousa : Window
{
    static readonly Dictionary<int, Lousa> abertas = new Dictionary<int, Lousa>();
    public static readonly Dictionary<string, Color> Cores = new Dictionary<string, Color> {
        { "vermelho", Color.FromRgb(235, 50, 60) }, { "vermelha", Color.FromRgb(235, 50, 60) }, { "azul", Color.FromRgb(40, 120, 255) }, { "verde", Color.FromRgb(40, 190, 90) }, { "amarelo", Color.FromRgb(255, 215, 0) }, { "amarela", Color.FromRgb(255, 215, 0) },
        { "preto", Colors.Black }, { "preta", Colors.Black }, { "branco", Colors.White }, { "branca", Colors.White }, { "laranja", Color.FromRgb(255, 140, 0) }, { "roxo", Color.FromRgb(150, 70, 230) }, { "roxa", Color.FromRgb(150, 70, 230) }, { "rosa", Color.FromRgb(255, 80, 170) } };

    readonly Visor tela; readonly double escala; readonly InkCanvas tinta; readonly Canvas marcas; readonly Border barra; readonly TextBlock estado;
    public bool Desenhando { get; private set; }
    public string Ferramenta = "caneta"; Color cor = Color.FromRgb(235, 50, 60); double grossura = 4; IntPtr h;
    class MarcaIris { public IntPtr Janela; public System.Drawing.Rectangle Base; public FrameworkElement[] Itens; public double X, Y; public DateTime Fim; }
    readonly List<MarcaIris> daIris = new List<MarcaIris>(); readonly DispatcherTimer vigia;

    Lousa(Visor v)
    {
        tela = v; escala = Math.Max(48, v.Dpi) / 96.0; /* a escala é a do monitor onde ela está, não a do principal */ WindowStyle = WindowStyle.None; AllowsTransparency = true; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false; Topmost = true; ShowActivated = false; Title = "Íris — lousa";
        Left = v.R.X / escala; Top = v.R.Y / escala; Width = v.R.Width / escala; Height = v.R.Height / escala; Background = Brushes.Transparent;
        var g = new Grid();
        tinta = new InkCanvas { Background = Brushes.Transparent, EditingMode = InkCanvasEditingMode.None, UseCustomCursor = false }; g.Children.Add(tinta);
        marcas = new Canvas { IsHitTestVisible = false }; g.Children.Add(marcas);
        estado = new TextBlock { Foreground = Brushes.White, Margin = new Thickness(10, 0, 6, 0), VerticalAlignment = VerticalAlignment.Center, FontSize = 12 };
        var p = new StackPanel { Orientation = Orientation.Horizontal };
        p.Children.Add(Bt("Caneta", () => Usa("caneta"))); p.Children.Add(Bt("Marcador", () => Usa("marcador"))); p.Children.Add(Bt("Texto", () => Usa("texto"))); p.Children.Add(Bt("Borracha", () => Usa("borracha"))); p.Children.Add(Bt("Selecionar", () => Usa("selecionar")));
        foreach (var c in new[] { "vermelho", "azul", "verde", "amarelo", "preto", "branco" }) { string cc = c; var b = Bt("", () => Cor(cc)); b.Width = 22; b.Background = new SolidColorBrush(Cores[c]); b.ToolTip = c; p.Children.Add(b); }
        p.Children.Add(Bt("–", () => Grossura(-1))); p.Children.Add(Bt("+", () => Grossura(+1))); p.Children.Add(Bt("Desfazer", Desfaz)); p.Children.Add(Bt("Limpar", () => Limpa(false))); p.Children.Add(Bt("Sair", () => Modo(false))); p.Children.Add(estado);
        barra = new Border { Child = p, Background = new SolidColorBrush(Color.FromArgb(225, 24, 24, 30)), CornerRadius = new CornerRadius(10), Padding = new Thickness(6), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Top, Margin = new Thickness(0, 54, 0, 0), Visibility = Visibility.Collapsed };
        g.Children.Add(barra); Content = g;
        tinta.PreviewMouseLeftButtonDown += (s, e) => { if (Ferramenta == "texto") { var pt = e.GetPosition(tinta); PoeTexto(pt.X, pt.Y, null); e.Handled = true; } else if (Ferramenta == "borracha") { var o = e.OriginalSource as DependencyObject; while (o != null && !tinta.Children.Contains(o as UIElement)) o = VisualTreeHelper.GetParent(o); if (o != null) { tinta.Children.Remove((UIElement)o); Limpas(); e.Handled = true; } } };
        KeyDown += (s, e) => { if (e.Key == Key.Escape && !(Keyboard.FocusedElement is TextBox)) Modo(false); if (e.Key == Key.Z && Keyboard.Modifiers == ModifierKeys.Control) Desfaz(); };
        SourceInitialized += delegate { h = new WindowInteropHelper(this).Handle; Passa(true); using (new Visao.Fisico()) SetWindowPos(h, IntPtr.Zero, tela.R.X, tela.R.Y, tela.R.Width, tela.R.Height, 0x14); Percepcao.Camada(h); };
        vigia = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) }; vigia.Tick += delegate { Vigia(); Acompanha(); }; vigia.Start();
        Closed += delegate { vigia.Stop(); abertas.Remove(tela.N); };
        Usa("caneta");
    }
    static Button Bt(string t, Action a) { var b = new Button { Content = t, Margin = new Thickness(2, 0, 2, 0), Padding = new Thickness(8, 3, 8, 3), MinWidth = 22, Height = 26, Focusable = false }; b.Click += delegate { a(); }; return b; }

    // ---------- abrir e escolher ----------
    public static Lousa Da(Visor v) { Lousa l; if (v == null) v = Visao.Monitores().First(); if (!abertas.TryGetValue(v.N, out l)) { l = new Lousa(v); abertas[v.N] = l; l.Show(); } return l; }
    public static Lousa DoMouse() { var p = System.Windows.Forms.Cursor.Position; Visor v; using (new Visao.Fisico()) { POINT q; GetCursorPos(out q); v = Visao.DoPonto(q.X, q.Y); } return Da(v); }
    public static bool AlgumaDesenhando { get { return abertas.Values.Any(x => x.Desenhando); } }
    public static void FechaTodas() { foreach (var l in abertas.Values.ToList()) l.Close(); }

    public void Modo(bool desenhar)
    {
        Desenhando = desenhar; barra.Visibility = desenhar ? Visibility.Visible : Visibility.Collapsed; Passa(!desenhar);
        Background = desenhar ? new SolidColorBrush(Color.FromArgb(1, 0, 0, 0)) : Brushes.Transparent; // alfa 1: invisível, mas pega o mouse
        tinta.EditingMode = desenhar ? Edicao() : InkCanvasEditingMode.None; if (desenhar) { Activate(); Focus(); }
        if (!desenhar) { tinta.Select(new StrokeCollection()); if (Vazia) Hide(); } else if (!IsVisible) Show();
        Mostra();
    }
    bool Vazia { get { return tinta.Strokes.Count == 0 && tinta.Children.Count == 0 && daIris.Count == 0; } }
    InkCanvasEditingMode Edicao() { return Ferramenta == "borracha" ? InkCanvasEditingMode.EraseByStroke : Ferramenta == "selecionar" ? InkCanvasEditingMode.Select : Ferramenta == "texto" ? InkCanvasEditingMode.None : InkCanvasEditingMode.Ink; }
    public void Usa(string f) { Ferramenta = f; if (f == "marcador" && grossura < 10) grossura = 16; if (f == "caneta" && grossura > 12) grossura = 4; if (f == "marcador" && cor == Color.FromRgb(235, 50, 60)) cor = Cores["amarelo"]; Atualiza(); if (Desenhando) tinta.EditingMode = Edicao(); Mostra(); }
    public void Cor(string nome) { Color c; if (Cores.TryGetValue(nome, out c)) cor = c; Atualiza(); var sel = tinta.GetSelectedStrokes(); foreach (var s in sel) s.DrawingAttributes.Color = Ferramenta == "marcador" ? Color.FromArgb(150, cor.R, cor.G, cor.B) : cor; Mostra(); }
    public void Grossura(int passo) { grossura = Math.Max(1, Math.Min(48, passo > 0 ? grossura * 1.6 : grossura / 1.6)); Atualiza(); Mostra(); }
    public void GrossuraFixa(double v) { grossura = v; Atualiza(); Mostra(); }
    void Atualiza()
    {
        var a = new DrawingAttributes { Color = cor, Width = grossura, Height = grossura, FitToCurve = true, IgnorePressure = true };
        if (Ferramenta == "marcador") { a.IsHighlighter = true; a.StylusTip = StylusTip.Rectangle; a.Height = grossura; a.Width = Math.Max(3, grossura / 3); a.Color = Color.FromArgb(150, cor.R, cor.G, cor.B); }
        tinta.DefaultDrawingAttributes = a;
    }
    void Mostra() { estado.Text = Ferramenta + " · " + Cores.FirstOrDefault(x => x.Value == cor).Key + " · " + Math.Round(grossura) + " px"; }
    public void Desfaz() { if (tinta.Children.Count > 0 && (tinta.Strokes.Count == 0 || ultimoFoiTexto)) { tinta.Children.RemoveAt(tinta.Children.Count - 1); ultimoFoiTexto = false; return; } if (tinta.Strokes.Count > 0) tinta.Strokes.RemoveAt(tinta.Strokes.Count - 1); }
    bool ultimoFoiTexto;
    public void Limpa(bool tambemIris) { tinta.Strokes.Clear(); tinta.Children.Clear(); if (tambemIris) { marcas.Children.Clear(); daIris.Clear(); } if (!Desenhando && Vazia) Hide(); }
    public int Tracos { get { return tinta.Strokes.Count + tinta.Children.Count; } }

    // Texto: no ponto clicado (modo texto) ou onde está o mouse (pedido falado).
    public void PoeTexto(double x, double y, string texto)
    {
        var t = new TextBox { Text = texto ?? "", Foreground = new SolidColorBrush(cor), Background = new SolidColorBrush(Color.FromArgb(texto == null ? (byte)60 : (byte)0, 0, 0, 0)), BorderThickness = new Thickness(texto == null ? 1 : 0), FontSize = 14 + grossura * 2, FontWeight = FontWeights.SemiBold, MinWidth = 40, AcceptsReturn = true };
        InkCanvas.SetLeft(t, x); InkCanvas.SetTop(t, y); tinta.Children.Add(t); ultimoFoiTexto = true;
        if (texto == null) { Activate(); t.Focus(); t.LostFocus += delegate { if (t.Text.Trim() == "") tinta.Children.Remove(t); else { t.Background = Brushes.Transparent; t.BorderThickness = new Thickness(0); } }; }
        else if (!IsVisible) Show();
    }
    public void TextoNoMouse(string texto) { POINT q; using (new Visao.Fisico()) GetCursorPos(out q); PoeTexto(Math.Max(0, (q.X - tela.R.X) / escala), Math.Max(0, (q.Y - tela.R.Y) / escala), texto); }

    // ---------- o "olha aqui" da Íris ----------
    public static void Destaca(IntPtr janela, System.Drawing.Rectangle r, string texto, string corNome, double segundos)
    {
        var v = Visao.DoPonto(r.X + r.Width / 2, r.Y + r.Height / 2); var l = Da(v); l.Marca(janela, r, texto, corNome, segundos);
    }
    void Marca(IntPtr janela, System.Drawing.Rectangle r, string texto, string corNome, double segundos)
    {
        Color c; if (!Cores.TryGetValue(corNome ?? "", out c)) c = Color.FromRgb(255, 40, 120);
        double x = (r.X - tela.R.X) / escala, y = (r.Y - tela.R.Y) / escala;
        var caixa = new Rectangle { Width = Math.Max(8, r.Width / escala + 8), Height = Math.Max(8, r.Height / escala + 8), Stroke = new SolidColorBrush(c), StrokeThickness = 3, RadiusX = 6, RadiusY = 6, Fill = new SolidColorBrush(Color.FromArgb(28, c.R, c.G, c.B)) };
        var itens = new List<FrameworkElement> { caixa };
        if (!string.IsNullOrEmpty(texto)) itens.Add(new Border { Background = new SolidColorBrush(c), CornerRadius = new CornerRadius(6), Padding = new Thickness(6, 2, 6, 2), Child = new TextBlock { Text = texto, Foreground = Brushes.White, FontSize = 13, FontWeight = FontWeights.SemiBold } });
        foreach (var i in itens) marcas.Children.Add(i);
        var m = new MarcaIris { Janela = janela, Base = janela != IntPtr.Zero ? Visao.Ret(janela) : System.Drawing.Rectangle.Empty, Itens = itens.ToArray(), X = x - 4, Y = y - 4, Fim = DateTime.Now.AddSeconds(Math.Max(0.5, segundos)) };
        daIris.Add(m); Posiciona(m, 0, 0); if (!IsVisible) Show();
    }
    void Posiciona(MarcaIris m, double dx, double dy)
    {
        Canvas.SetLeft(m.Itens[0], m.X + dx); Canvas.SetTop(m.Itens[0], m.Y + dy);
        if (m.Itens.Length > 1) { Canvas.SetLeft(m.Itens[1], m.X + dx); Canvas.SetTop(m.Itens[1], Math.Max(0, m.Y + dy - 26)); }
    }
    public static void TiraDaIris() { foreach (var l in abertas.Values.ToList()) { l.marcas.Children.Clear(); l.daIris.Clear(); if (!l.Desenhando && l.Vazia) l.Hide(); } }
    public static int MarcasDaIris { get { return abertas.Values.Sum(x => x.daIris.Count); } }
    // Marcas velhas saem: prazo vencido, janela fechada ou minimizada; se a janela andou, a marca anda junto.
    void Vigia()
    {
        foreach (var m in daIris.ToList())
        {
            bool vale = DateTime.Now < m.Fim && (m.Janela == IntPtr.Zero || IsWindow(m.Janela) && IsWindowVisible(m.Janela) && !IsIconic(m.Janela));
            if (!vale) { foreach (var i in m.Itens) marcas.Children.Remove(i); daIris.Remove(m); continue; }
            if (m.Janela != IntPtr.Zero) { var r = Visao.Ret(m.Janela); Posiciona(m, (r.X - m.Base.X) / escala, (r.Y - m.Base.Y) / escala); }
        }
        if (!Desenhando && Vazia && IsVisible) Hide();
    }

    // ---------- deixar o mouse passar ----------
    void Passa(bool sim)
    {
        if (h == IntPtr.Zero) return; int ex = GetWindowLong(h, -20);
        ex |= 0x80 | 0x80000; ex = sim ? ex | 0x20 | 0x08000000 : ex & ~0x20 & ~0x08000000; SetWindowLong(h, -20, ex);
    }

    struct POINT { public int X, Y; }
    [DllImport("user32.dll")] static extern bool GetCursorPos(out POINT p);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
    [DllImport("user32.dll")] static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
}
