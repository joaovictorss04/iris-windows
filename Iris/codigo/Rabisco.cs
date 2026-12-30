// Rabisco (23/12/2026): o que a ÍRIS desenha e escreve por cima da tela: círculo, seta, sublinhado, marca-texto, risco, desenhos prontos e caixas de texto.
// Cada peça tem número, pode ser movida, mudada e apagada (pela voz ou com o mouse, no "selecionar"), fica no monitor do alvo e anda junto com ele.
// É uma janela transparente que deixa o mouse passar: o programa de baixo não muda em nada.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using R4 = System.Drawing.Rectangle;

public class Peca
{
    public int Id; public string Tipo = "", Nome = "", Texto = "", Cor = "", Svg = ""; public double Peso = 4, Tamanho = 1; // Peso: espessura; Tamanho: 1 = normal
    public R4 Alvo, Ret; public IntPtr Janela; public R4 Base; public AutomationElement E; public DateTime Fim = DateTime.MaxValue; // Ret: onde está, em pixels da tela
    internal FrameworkElement V; internal Lousa L; internal bool Mexida;
}

public partial class Lousa
{
    static readonly List<Peca> pecas = new List<Peca>(); static int ultimoId;
    public static List<Peca> Pecas { get { Limpas(); return pecas.ToList(); } }
    static void Limpas() { pecas.RemoveAll(p => p.L == null || !p.L.tinta.Children.Contains(p.V)); }
    static Color CorDe(string nome, string padrao) { Color c; if (Cores.TryGetValue(nome ?? "", out c)) return c; try { if ((nome ?? "").StartsWith("#")) return (Color)ColorConverter.ConvertFromString(nome); } catch (Exception) { } return Cores.TryGetValue(padrao, out c) ? c : Color.FromRgb(255, 40, 120); }
    // Contraste entre duas cores (de 1 a 21, a conta do WCAG). Texto bom de ler: 4,5 ou mais.
    public static double Contraste(Color a, Color b) { double x = Luz(a), y = Luz(b); return (Math.Max(x, y) + .05) / (Math.Min(x, y) + .05); }
    static double Luz(Color c) { Func<byte, double> f = v => { double s = v / 255.0; return s <= .03928 ? s / 12.92 : Math.Pow((s + .055) / 1.055, 2.4); }; return .2126 * f(c.R) + .7152 * f(c.G) + .0722 * f(c.B); }
    public static Color LetraPara(Color fundo) { var esc = Color.FromRgb(8, 8, 12); return Contraste(esc, fundo) >= Contraste(Colors.White, fundo) ? esc : Colors.White; }

    // ---------- pôr ----------
    public static Peca Poe(Peca p, IEnumerable<KeyValuePair<R4, double>> evitar = null, string lado = "")
    {
        Limpas(); if (p.Id == 0) p.Id = ++ultimoId; if (p.Alvo.Width <= 0) p.Alvo = new R4(p.Alvo.X, p.Alvo.Y, 1, 1); if (p.Janela != IntPtr.Zero && p.Base.Width == 0) p.Base = Visao.Ret(p.Janela);
        var v = Visao.DoPonto(p.Ret.Width > 0 ? p.Ret.X + p.Ret.Width / 2 : p.Alvo.X + p.Alvo.Width / 2, p.Ret.Width > 0 ? p.Ret.Y + p.Ret.Height / 2 : p.Alvo.Y + p.Alvo.Height / 2); var l = Da(v);
        var ev = (evitar ?? new KeyValuePair<R4, double>[0]).Concat(pecas.Where(x => x != p).Select(x => new KeyValuePair<R4, double>(x.Ret, 5))).ToList(); l.Monta(p, ev, lado); if (!pecas.Contains(p)) pecas.Add(p); if (!l.IsVisible) l.Show(); return p;
    }
    void Monta(Peca p, List<KeyValuePair<R4, double>> evitar, string lado)
    {
        if (p.L != null && p.V != null) p.L.tinta.Children.Remove(p.V); p.L = this; double k = escala; var a = p.Alvo; FrameworkElement v; Func<double, int> px = d => (int)Math.Round(d * k);
        if (p.Tipo == "caixa" || p.Tipo == "texto" || p.Tipo == "numero")
        {
            v = Caixa(p); v.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); var s = new System.Drawing.Size(px(v.DesiredSize.Width), px(v.DesiredSize.Height));
            p.Ret = p.Ret.Width > 0 ? Percepcao.Prende(new R4(p.Ret.Location, s), tela.Trab) : Percepcao.Encaixa(a, s, tela.Trab, evitar, lado); if (p.Cor == "" && p.Tipo == "caixa") Contrasta((Border)v, Percepcao.Claridade(p.Ret));
        }
        else if (p.Tipo == "desenho") { double t = 170 * p.Tamanho; v = Vetor.De(p.Svg, t, t); var s = new System.Drawing.Size(px(t), px(t)); p.Ret = p.Ret.Width > 0 ? Percepcao.Prende(new R4(p.Ret.Location, s), tela.Trab) : Percepcao.Encaixa(a, s, tela.Trab, evitar, lado); }
        else if (p.Tipo == "seta") { int t = px(120 * p.Tamanho); var de = p.Ret.Width > 0 ? p.Ret : Percepcao.Encaixa(a, new System.Drawing.Size(t, t * 2 / 3), tela.Trab, evitar, lado); p.Ret = de; v = Seta(p, de, a); }
        else
        {
            int f = p.Tipo == "circulo" ? px(12 * p.Tamanho) : p.Tipo == "retangulo" ? px(7 * p.Tamanho) : p.Tipo == "destaque" ? px(3) : 0; if (p.Ret.Width <= 0) p.Ret = p.Tipo == "sublinhado" ? new R4(a.X, a.Bottom - px(1), a.Width, px(10)) : R4.Inflate(a, p.Tipo == "circulo" ? Math.Max(f, a.Width / 9) : f, f); v = Forma(p, p.Ret.Width / k, p.Ret.Height / k);
        }
        p.V = v; if (p.Tipo != "seta") { InkCanvas.SetLeft(v, (p.Ret.X - tela.R.X) / k); InkCanvas.SetTop(v, (p.Ret.Y - tela.R.Y) / k); } tinta.Children.Add(v); ultimoFoiTexto = true; Nasce(v, p.Tipo);
    }
    static void Contrasta(Border b, double claro) { bool escuro = claro > .55; b.Background = new SolidColorBrush(escuro ? Color.FromArgb(244, 26, 27, 36) : Color.FromArgb(248, 255, 252, 240)); ((TextBlock)b.Child).Foreground = new SolidColorBrush(escuro ? Colors.White : Color.FromRgb(20, 20, 26)); b.BorderBrush = new SolidColorBrush(escuro ? Color.FromArgb(90, 255, 255, 255) : Color.FromArgb(120, 0, 0, 0)); }
    static FrameworkElement Caixa(Peca p)
    {
        bool num = p.Tipo == "numero"; var fundo = CorDe(p.Cor, num ? "vermelho" : "preto"); var t = new TextBlock { Text = p.Texto, TextWrapping = TextWrapping.Wrap, MaxWidth = 330 * Math.Max(1, p.Tamanho), FontFamily = new FontFamily("Segoe UI"), FontSize = (num ? 17 : 15.5) * p.Tamanho, LineHeight = 21 * p.Tamanho, FontWeight = num ? FontWeights.Bold : FontWeights.SemiBold, Foreground = new SolidColorBrush(LetraPara(fundo)), TextAlignment = num ? TextAlignment.Center : TextAlignment.Left };
        if (p.Tipo == "texto") { var c = CorDe(p.Cor, "vermelho"); t.Foreground = new SolidColorBrush(c); t.FontSize = 24 * p.Tamanho; t.LineHeight = 31 * p.Tamanho; bool clara = Luz(c) > .4; t.Effect = new System.Windows.Media.Effects.DropShadowEffect { ShadowDepth = 0, BlurRadius = 7, Opacity = 1, Color = clara ? Colors.Black : Colors.White }; return new Border { Child = t, Padding = new Thickness(4) }; }
        return new Border { Child = t, Background = new SolidColorBrush(fundo), CornerRadius = new CornerRadius(num ? 16 : 10), Padding = num ? new Thickness(6, 4, 6, 4) : new Thickness(12, 8, 12, 9), MinWidth = num ? 32 : 0, BorderThickness = new Thickness(1), BorderBrush = new SolidColorBrush(Color.FromArgb(110, 255, 255, 255)) };
    }
    FrameworkElement Forma(Peca p, double w, double h)
    {
        var c = CorDe(p.Cor, p.Tipo == "destaque" ? "amarelo" : "vermelho"); w = Math.Max(8, w); h = Math.Max(4, h); double g = p.Peso; Geometry q;
        if (p.Tipo == "destaque") return new Rectangle { Width = w, Height = h, RadiusX = 3, RadiusY = 3, Fill = new SolidColorBrush(Color.FromArgb(105, c.R, c.G, c.B)) };
        if (p.Tipo == "sublinhado") q = Geometry.Parse(F("M0 {1} Q{2} {3} {0} {1}", w, h * .45, w / 2, h * .8));
        else if (p.Tipo == "risco") q = Geometry.Parse(F("M0 0 L{0} {1} M{0} 0 L0 {1}", w, h));
        else if (p.Tipo == "retangulo") q = new RectangleGeometry(new Rect(0, 0, w, h), 8, 8);
        else q = Circulo(w, h);
        return Traco(q, c, g, w, h);
    }
    // Um círculo com jeito de mão: passa um pouco do começo.
    static Geometry Circulo(double w, double h)
    {
        var f = new PathFigure { StartPoint = Pt(w, h, -100, 1.0) }; var pts = new PointCollection(); for (int a = -96; a <= 282; a += 6) pts.Add(Pt(w, h, a, 1.0 + (a > 230 ? (a - 230) * .0009 : 0))); f.Segments.Add(new PolyLineSegment(pts, true) { IsSmoothJoin = true }); return new PathGeometry(new[] { f });
    }
    static Point Pt(double w, double h, double grau, double r) { double t = grau * Math.PI / 180; return new Point(w / 2 + Math.Cos(t) * w / 2 * r, h / 2 + Math.Sin(t) * h / 2 * r); }
    static string F(string f, params object[] v) { return string.Format(System.Globalization.CultureInfo.InvariantCulture, f, v); }
    FrameworkElement Seta(Peca p, R4 de, R4 alvo)
    {
        double k = escala; Func<double, double, Point> L = (x, y) => new Point((x - tela.R.X) / k, (y - tela.R.Y) / k); var c0 = new Point(de.X + de.Width / 2.0, de.Y + de.Height / 2.0); var ca = new Point(alvo.X + alvo.Width / 2.0, alvo.Y + alvo.Height / 2.0);
        // a ponta para na beirada do alvo, sem tapar
        double dx = ca.X - c0.X, dy = ca.Y - c0.Y, d = Math.Max(1, Math.Sqrt(dx * dx + dy * dy)), corta = Math.Min(d - 20, Math.Min(Math.Abs(dx) < 1 ? 1e9 : (alvo.Width / 2.0 + 8 * k) * d / Math.Abs(dx), Math.Abs(dy) < 1 ? 1e9 : (alvo.Height / 2.0 + 8 * k) * d / Math.Abs(dy)));
        var fim = new Point(ca.X - dx / d * corta, ca.Y - dy / d * corta); var a = L(c0.X, c0.Y); var b = L(fim.X, fim.Y); double x0 = Math.Min(a.X, b.X) - 16, y0 = Math.Min(a.Y, b.Y) - 16; a.Offset(-x0, -y0); b.Offset(-x0, -y0);
        var u = b - a; double n = Math.Max(1, u.Length); u /= n; var perp = new Vector(-u.Y, u.X); double t = Math.Min(n * .45, 9 + p.Peso * 2.6); var meio = a + (b - a) * .5 + perp * n * .1; var tg = b - meio; tg.Normalize(); var pp = new Vector(-tg.Y, tg.X); var p1 = b - tg * t + pp * t * .62; var p2 = b - tg * t - pp * t * .62;
        var g = Geometry.Parse(F("M{0} {1} Q{2} {3} {4} {5} M{6} {7} L{4} {5} L{8} {9}", a.X, a.Y, meio.X, meio.Y, b.X, b.Y, p1.X, p1.Y, p2.X, p2.Y)); var bb = g.Bounds; var v = Traco(g, CorDe(p.Cor, "vermelho"), p.Peso, bb.Right + 14, bb.Bottom + 14); InkCanvas.SetLeft(v, x0); InkCanvas.SetTop(v, y0);
        p.Ret = R4.Round(new System.Drawing.RectangleF((float)(tela.R.X + (x0 + bb.X) * k), (float)(tela.R.Y + (y0 + bb.Y) * k), (float)(bb.Width * k), (float)(bb.Height * k))); return v;
    }
    // Todo traço tem uma beirada da cor contrária: aparece em fundo claro e em fundo escuro.
    static FrameworkElement Traco(Geometry q, Color c, double g, double w, double h)
    {
        bool clara = Luz(c) > .4; var v = new Canvas { Width = w, Height = h, Background = null }; foreach (int i in new[] { 0, 1 }) v.Children.Add(new Path { Data = q, Stroke = new SolidColorBrush(i == 1 ? c : clara ? Color.FromArgb(170, 0, 0, 0) : Color.FromArgb(190, 255, 255, 255)), StrokeThickness = i == 1 ? g : g + 3, StrokeStartLineCap = PenLineCap.Round, StrokeEndLineCap = PenLineCap.Round, StrokeLineJoin = PenLineJoin.Round }); return v;
    }
    static bool Quieta { get { try { return Cerebro.Dados != null && Cerebro.Dados.SemAnimacoes; } catch (Exception) { return false; } } }
    static void Nasce(FrameworkElement v, string tipo) // o traço aparece como se fosse desenhado; o resto surge de leve
    {
        if (Quieta) return; var c = v as Canvas; var suave = new CubicEase { EasingMode = EasingMode.EaseOut };
        if (c != null) foreach (var p in c.Children.OfType<Path>()) { double l = Comprimento(p.Data) / p.StrokeThickness; if (l <= 0) continue; p.StrokeDashArray = new DoubleCollection { l, l }; var a = new DoubleAnimation(l, 0, TimeSpan.FromMilliseconds(420)) { EasingFunction = suave }; var pp = p; a.Completed += delegate { pp.StrokeDashArray = null; }; p.BeginAnimation(Shape.StrokeDashOffsetProperty, a); }
        else { v.RenderTransformOrigin = new Point(.5, .5); var s = new ScaleTransform(.92, .92); v.RenderTransform = s; v.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180))); var a = new DoubleAnimation(.92, 1, TimeSpan.FromMilliseconds(200)) { EasingFunction = suave }; s.BeginAnimation(ScaleTransform.ScaleXProperty, a); s.BeginAnimation(ScaleTransform.ScaleYProperty, a); }
    }
    static double Comprimento(Geometry g) { double s = 0; foreach (var f in g.GetFlattenedPathGeometry().Figures) { var a = f.StartPoint; foreach (var x in f.Segments) { var pl = x as PolyLineSegment; var ln = x as LineSegment; if (pl != null) foreach (var b in pl.Points) { s += (b - a).Length; a = b; } else if (ln != null) { s += (ln.Point - a).Length; a = ln.Point; } } } return s; }

    // ---------- achar, mover, mudar, apagar ----------
    // "seta", "a última", "a caixa", "o gato", "tudo"; plural = todas daquele tipo.
    public static List<Peca> Quais(string dito)
    {
        Limpas(); string f = " " + Cerebro.Limpa(dito ?? "") + " "; if (pecas.Count == 0) return new List<Peca>(); if (System.Text.RegularExpressions.Regex.IsMatch(f, @" (?:tudo|todos|todas|anotacoes|marcas|marcacoes|rabiscos|desenhos) ") && !f.Contains(" setas ")) return pecas.ToList();
        var tipos = new[] { "seta|seta|flecha", "caixa|caixa|caixinha|balao|recado|etiqueta", "circulo|circulo|bolinha|bola|volta", "sublinhado|sublinhado|linha|risquinho", "destaque|destaque|marca texto|grifo|realce", "retangulo|retangulo|quadro|moldura|quadrado", "risco|risco|x|xis", "texto|texto|letra|frase|escrito", "numero|numero", "desenho|desenho|ilustracao|figura" };
        foreach (string t in tipos) { var x = t.Split('|'); foreach (string n in x.Skip(1)) { bool pl = f.Contains(" " + n + "s "); if (!pl && !f.Contains(" " + n + " ")) continue; var l = pecas.Where(p => p.Tipo == x[0] || x[0] == "texto" && p.Tipo == "caixa").ToList(); if (l.Count == 0) break; if (pl) return l; if (f.Contains(" primeir")) return new List<Peca> { l[0] }; return new List<Peca> { l[l.Count - 1] }; } }
        var no = pecas.LastOrDefault(p => p.Nome != "" && f.Contains(" " + Cerebro.Limpa(p.Nome) + " ")); if (no != null) return new List<Peca> { no };
        return System.Text.RegularExpressions.Regex.IsMatch(f, @"^ (?:(?:o|a|isso|esse|essa|ele|ela|ultim[oa]|que|voce|fez|por|agora|desenhou|colocou|marca) )*$") ? new List<Peca> { pecas[pecas.Count - 1] } : new List<Peca>();
    }
    public static void LimpaPecas() { foreach (var p in Pecas) Tira(p); }
    public static void LimpaTudo() { foreach (var l in abertas.Values.ToList()) l.Limpa(true); pecas.Clear(); }
    public static void Refaz(Peca p) { if (p.Tipo == "seta" && !p.Mexida) p.Ret = R4.Empty; else if (p.Tipo != "caixa" && p.Tipo != "texto" && p.Tipo != "desenho" && p.Tipo != "numero" && !p.Mexida) p.Ret = R4.Empty; Poe(p); }
    public static void Leva(Peca p, int dx, int dy) { p.Mexida = true; if (p.Tipo == "seta") { p.Alvo.Offset(dx, dy); p.Ret = R4.Empty; } else p.Ret.Offset(dx, dy); p.E = null; /* continua presa à janela, no lugar novo */ if (p.Janela != IntPtr.Zero) p.Base = Visao.Ret(p.Janela); Poe(p); }
    public static void Tira(Peca p) { if (p.L != null) { p.L.tinta.Children.Remove(p.V); if (!p.L.Desenhando && p.L.Vazia) p.L.Hide(); } pecas.Remove(p); }

    // A peça anda com a janela e com o próprio controle (se a página rolar), e some da vista quando ele não está visível.
    static bool seguindo;
    void Acompanha()
    {
        if (Desenhando) { foreach (var p in pecas.Where(x => x.L == this)) { double x = InkCanvas.GetLeft(p.V), y = InkCanvas.GetTop(p.V); if (p.Tipo == "seta" || double.IsNaN(x)) continue; int nx = tela.R.X + (int)(x * escala), ny = tela.R.Y + (int)(y * escala); if (Math.Abs(nx - p.Ret.X) > 2 || Math.Abs(ny - p.Ret.Y) > 2) { p.Ret.X = nx; p.Ret.Y = ny; p.Mexida = true; p.E = null; p.Janela = IntPtr.Zero; } } return; } // mexida com o mouse: fica onde ele pôs
        foreach (var p in pecas.Where(x => x.L == this).ToList())
        {
            if (DateTime.Now > p.Fim || p.Janela != IntPtr.Zero && !IsWindow(p.Janela)) { Tira(p); continue; } if (p.Janela == IntPtr.Zero) continue;
            bool ve = !IsIconic(p.Janela) && IsWindowVisible(p.Janela); if (ve && Visao.SoJanela == IntPtr.Zero) { IntPtr w; using (new Visao.Fisico()) w = GetAncestor(WindowFromPoint(new POINT { X = p.Alvo.X + p.Alvo.Width / 2, Y = p.Alvo.Y + p.Alvo.Height / 2 }), 2); uint a, b; GetWindowThreadProcessId(w, out a); GetWindowThreadProcessId(p.Janela, out b); ve = w == IntPtr.Zero || a == b || a == (uint)System.Diagnostics.Process.GetCurrentProcess().Id; }
            p.V.Visibility = ve ? Visibility.Visible : Visibility.Hidden; if (!ve || p.E != null) continue; var r = Visao.Ret(p.Janela); if (r.X != p.Base.X || r.Y != p.Base.Y) Anda(p, r.X - p.Base.X, r.Y - p.Base.Y); p.Base = r;
        }
        var comE = pecas.Where(x => x.L == this && x.E != null).ToList(); if (comE.Count == 0 || seguindo) return; seguindo = true;
        Task.Run(() => { var l = new List<Tuple<Peca, Rect, bool>>(); using (new Visao.Fisico()) foreach (var p in comE) try { var c = p.E.Current; l.Add(Tuple.Create(p, c.BoundingRectangle, c.IsOffscreen)); } catch (ElementNotAvailableException) { l.Add(Tuple.Create(p, Rect.Empty, true)); } catch (Exception) { } return l; })
            .ContinueWith(t => Dispatcher.BeginInvoke(new Action(delegate { seguindo = false; if (t.IsFaulted) return; foreach (var x in t.Result) { var p = x.Item1; if (p.E == null || !tinta.Children.Contains(p.V)) continue; if (x.Item3 || x.Item2.IsEmpty) { p.V.Visibility = Visibility.Hidden; continue; } int dx = (int)x.Item2.X - p.Alvo.X, dy = (int)x.Item2.Y - p.Alvo.Y; if (Math.Abs(dx) > 1 || Math.Abs(dy) > 1) Anda(p, dx, dy); } })));
    }
    void Anda(Peca p, int dx, int dy) { p.Alvo.Offset(dx, dy); p.Ret.Offset(dx, dy); InkCanvas.SetLeft(p.V, InkCanvas.GetLeft(p.V) + dx / escala); InkCanvas.SetTop(p.V, InkCanvas.GetTop(p.V) + dy / escala); }
    [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(POINT p);
    [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr h, uint f);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr z, int x, int y, int w, int a, uint f);
}
