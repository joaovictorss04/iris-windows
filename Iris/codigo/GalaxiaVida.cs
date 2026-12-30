// A galáxia viva (22/12/2026): ela nasce do centro, o rosto reage (Cenas.cs), passam estrelas cadentes e planetas, as estrelas se juntam em desenhos
// e tudo pulsa com o som que está tocando. Do som só se lê a altura, como no medidor de volume do Windows; nada é gravado.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;

public partial class Galaxia
{
    readonly bool viva = !Cerebro.Dados.SemAnimacoes && SystemParameters.ClientAreaAnimation;
    readonly Cena cena = new Cena { Gordo = 1.39 }; readonly ScaleTransform corpo = new ScaleTransform(1, 1); FrameworkElement olhosNormais; Grid bola, fundoNevoa;
    double tempo, nasce = 1, some = -1, junta, faseForma, nivel, media, batida, bx, by; int pt, formas, cenas, cliques; bool dormiu; DateTime ultimoClique;
    double proxCometa = 6, proxForma = 3.6, proxCena = 1.5, proxOlhar, ultimoMouse, somDesde = -1, proxBatida; double olhoX, olhoY;
    readonly bool[] faz = new bool[N]; readonly double[] fx = new double[N], fy = new double[N]; double[] cometa; // cometa: x, y, vx, vy, idade
    readonly List<Planeta> planetas = new List<Planeta>(); Medidor medidor;
    class Planeta { public FrameworkElement E; public TranslateTransform T; public ScaleTransform S; public double Raio, Vel, Fase, Chato; }

    void Vive(Grid g, Grid ilha, Grid nevoa, FrameworkElement olhos)
    {
        bola = ilha; fundoNevoa = nevoa; olhosNormais = olhos; if (!viva) return;
        nasce = 0; ilha.RenderTransformOrigin = new Point(.5, .5); ilha.RenderTransform = corpo; corpo.ScaleX = corpo.ScaleY = 0; Panel.SetZIndex(ilha, 2); Panel.SetZIndex(hora, 4); Panel.SetZIndex(dica, 4);
        var t = new TransformGroup(); t.Children.Add(new ScaleTransform(2.333, 2.333)); t.Children.Add(new TranslateTransform(115 - 16 * 2.333, 108 - 9 * 2.333)); t.Children.Add(olhar); cena.RenderTransform = t; cena.Fim = () => { olhosNormais.Visibility = Visibility.Visible; }; ilha.Children.Add(cena);
        Orbita(g, 34, 210, .30, 0, .40, Color.FromRgb(255, 196, 138), Color.FromRgb(120, 52, 60), true); Orbita(g, 20, 300, -.19, 2.2, .34, Color.FromRgb(170, 205, 255), Color.FromRgb(40, 48, 110), false);
        try { medidor = new Medidor(); } catch (Exception) { medidor = null; }
    }
    void Orbita(Grid g, double tam, double raio, double vel, double fase, double chato, Color luz, Color sombra, bool anel)
    {
        var b = new RadialGradientBrush(luz, sombra) { GradientOrigin = new Point(.32, .3), Center = new Point(.42, .4), RadiusX = .62, RadiusY = .62 }; b.Freeze(); var p = new Grid { Width = tam * 2, Height = tam * 2, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, IsHitTestVisible = false, RenderTransformOrigin = new Point(.5, .5), Opacity = 0 };
        p.Children.Add(new Ellipse { Width = tam, Height = tam, Fill = b }); if (anel) p.Children.Add(new Ellipse { Width = tam * 1.8, Height = tam * .5, Stroke = new SolidColorBrush(Color.FromArgb(190, 255, 226, 180)), StrokeThickness = 2, RenderTransformOrigin = new Point(.5, .5), RenderTransform = new RotateTransform(-18) });
        var t = new TranslateTransform(); var s = new ScaleTransform(1, 1); var tg = new TransformGroup(); tg.Children.Add(s); tg.Children.Add(t); p.RenderTransform = tg; g.Children.Add(p); planetas.Add(new Planeta { E = p, T = t, S = s, Raio = raio, Vel = vel, Fase = fase, Chato = chato }); p.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromSeconds(1.2)) { BeginTime = TimeSpan.FromSeconds(1.2) });
    }

    // ---------- o rosto ----------
    public void Reage(string n) { if (!viva || some >= 0 || n == null) return; cena.Toca(n); olhosNormais.Visibility = Visibility.Hidden; proxCena = tempo + cena.DuraDe(n) + 13 + rnd.NextDouble() * 14; }
    static bool Natal { get { var d = DateTime.Now; return d.Month == 12 && d.Day >= 20 && d.Day <= 25; } }
    string Proxima()
    {
        int h = DateTime.Now.Hour; if (cenas++ == 0) return Natal ? "natal" : h >= 20 || h < 5 ? "boanoite" : h < 11 ? "cafe" : "acena"; if (tempo - ultimoMouse > 240) { dormiu = true; return "sono"; } if (Tocando && cenas % 3 != 0) return cenas % 2 == 0 ? "danca" : "fone";
        var l = new List<string> { "pisca", "borboleta", "espia", "amor", "pula", "acena", "oculos", "gira", "luz", "espreguica" }; if (h >= 22 || h < 6) { l.Insert(1, "boceja"); l.Insert(4, "boanoite"); } if (Natal) l.Insert(3, "natal"); if (Tempo.Tem) l.Insert(2, Cena.Tempinho("")); return l[(cenas + l.Count - 1) % l.Count];
    }
    bool Tocando { get { return somDesde >= 0 && tempo - somDesde > 4; } }
    void Clicou(Point p)
    {
        if (!viva) return; cliques = (DateTime.Now - ultimoClique).TotalSeconds < 1.2 ? cliques + 1 : 1; ultimoClique = DateTime.Now; ultimoMouse = tempo; if (cliques == 4) { Reage("gira"); return; } if (cena.Ativa) return; double d = Math.Sqrt(Math.Pow(p.X - Width / 2, 2) + Math.Pow(p.Y - Height / 2, 2)); if (d < 260) Reage("susto"); else if (rnd.Next(4) == 0) Reage("pula");
    }
    void Mexeu(Point p) { if (Math.Abs(p.X - bx) + Math.Abs(p.Y - by) < 6) return; bx = p.X; by = p.Y; ultimoMouse = tempo; if (dormiu) { dormiu = false; Reage("acorda"); } }

    // ---------- estrela cadente ----------
    public void Cometa() { bool dir = rnd.Next(2) == 0; double v = Width * (.55 + .3 * rnd.NextDouble()); cometa = new[] { dir ? -60 : Width + 60, Height * (.05 + .3 * rnd.NextDouble()), dir ? v : -v, v * (.22 + .22 * rnd.NextDouble()), 0.0 }; }
    void PintaCometa(double dt)
    {
        if (cometa == null) return; cometa[4] += dt; cometa[0] += cometa[2] * dt; cometa[1] += cometa[3] * dt; if (cometa[0] < -700 || cometa[0] > Width + 700 || cometa[4] > 5) { cometa = null; return; }
        double v = Math.Sqrt(cometa[2] * cometa[2] + cometa[3] * cometa[3]), ux = cometa[2] / v, uy = cometa[3] / v; for (int k = 0; k < 170; k++) { double q = 1 - k / 170.0; Ponto((int)((cometa[0] - ux * k * 2.2) * Escala), (int)((cometa[1] - uy * k * 2.2) * Escala), k < 40 ? 0xFFFFFF : 0xFFD9A0, q * q, k < 14 ? 3 : k < 60 ? 2 : 1); }
    }

    // ---------- as estrelas se juntam num desenho ----------
    static readonly Dictionary<string, string> figuras = new Dictionary<string, string> {
        { "coracao", "M0,4.6 C-7.4,-0.4 -4.2,-6 0,-2.6 C4.2,-6 7.4,-0.4 0,4.6 Z" }, { "lua", "M2,-6.4 A6.6,6.6 0 1 0 6,3 A5.6,5.6 0 0 1 2,-6.4 Z" }, { "nota", "M-3.6,-5 L4.6,-6.6 L4.6,2.6 A2.1,1.7 0 1 1 3.4,1.2 L3.4,-3.8 L-2.4,-2.6 L-2.4,4 A2.1,1.7 0 1 1 -3.6,2.6 Z" },
        { "pinheiro", "M0,-7 L3.4,-2.6 L1.8,-2.6 L4.8,1.4 L2.6,1.4 L6,5.4 L1.1,5.4 L1.1,7.4 L-1.1,7.4 L-1.1,5.4 L-6,5.4 L-2.6,1.4 L-4.8,1.4 L-1.8,-2.6 L-3.4,-2.6 Z" }, { "estrela", "M0,-6 L1.6,-2 L5.8,-1.8 L2.5,.9 L3.6,5 L0,2.6 L-3.6,5 L-2.5,.9 L-5.8,-1.8 L-1.6,-2 Z" }, { "sorriso", "M-6,0 A6,6 0 1 1 6,0 A6,6 0 1 1 -6,0 Z M-2.6,-2.6 L-2.6,-.6 M2.6,-2.6 L2.6,-.6 M-3,2 Q0,4.8 3,2" } };
    public void Forma(string nome)
    {
        string d; bool texto = !figuras.TryGetValue(nome, out d); Geometry g = texto ? new FormattedText(nome, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily("Newsreader, Georgia"), FontStyles.Normal, FontWeights.Normal, FontStretches.Normal), 100, Brushes.White).BuildGeometry(new Point(0, 0)) : Geometry.Parse(d);
        var plana = PathGeometry.CreateFromGeometry(g).GetFlattenedPathGeometry(texto ? .4 : .02, ToleranceType.Absolute); var tr = new List<Point[]>(); double total = 0;
        foreach (PathFigure f in plana.Figures) { Point a = f.StartPoint, ini = a; foreach (PathSegment s in f.Segments) { var pts = s is PolyLineSegment ? ((PolyLineSegment)s).Points.ToArray() : s is LineSegment ? new[] { ((LineSegment)s).Point } : new Point[0]; foreach (Point b in pts) { tr.Add(new[] { a, b }); total += (b - a).Length; a = b; } } if (f.IsClosed) { tr.Add(new[] { a, ini }); total += (ini - a).Length; } } if (total <= 0) return;
        Rect r = plana.Bounds; double esc = texto ? Math.Min(Height * .11 / 72, Width * .62 / r.Width) : Height * .2 / r.Height, cx = r.X + r.Width / 2, cy = r.Y + r.Height / 2; int n = Math.Min(texto ? 900 : 420, (int)(total * esc / 5.5)), k = 0; double passo = total / n, sobra = 0; Array.Clear(faz, 0, N);
        foreach (var t in tr) { double c = (t[1] - t[0]).Length; while (sobra < c && k < n) { Point p = t[0] + (t[1] - t[0]) * (sobra / c); int i = N / 4 + k * 7 % (N * 3 / 4); faz[i] = true; fx[i] = Width / 2 + (p.X - cx) * esc; fy[i] = Height * .185 + (p.Y - cy) * esc; k++; sobra += passo; } sobra -= c; }
        faseForma = .0001;
    }
    static string Nome { get { string u = Environment.UserName ?? ""; return u.Length > 1 && u.Length < 12 && u.All(char.IsLetter) ? char.ToUpper(u[0]) + u.Substring(1) : ""; } }
    string ProximaForma()
    {
        int h = DateTime.Now.Hour; string oi = h >= 5 && h < 12 ? "Bom dia" : h >= 12 && h < 18 ? "Boa tarde" : "Boa noite"; if (formas++ == 0) return oi + (Nome == "" ? "" : ", " + Nome); if (Tocando && formas % 2 == 0) return "nota";
        var l = new List<string> { "coracao", "Íris", "sorriso", "estrela" }; if (h >= 18 || h < 5) l.Insert(1, "lua"); if (Natal) { l.Insert(0, "pinheiro"); l.Insert(3, "Feliz Natal"); } if (Nome != "") l.Add(Nome); return l[(formas - 2) % l.Count];
    }

    // ---------- a cada quadro ----------
    static double Suave(double x) { x = Math.Max(0, Math.Min(1, x)); return x * x * (3 - 2 * x); }
    void Pulsa(double dt)
    {
        tempo += dt; if (!viva) return; nasce = Math.Min(1, tempo / 1.8);
        if (medidor != null) { float p = medidor.Le(); nivel += (p - nivel) * Math.Min(1, dt * (p > nivel ? 22 : 7)); media += (p - media) * Math.Min(1, dt * .9); if (p > .02) { if (somDesde < 0) somDesde = tempo; } else if (media < .01) somDesde = -1; if (p > .05 && p > media * 1.3 && tempo > proxBatida) { batida = 1; proxBatida = tempo + .26; } }
        batida *= Math.Exp(-6 * dt); if (somDesde < 0) batida = 0;
        if (faseForma > 0) { faseForma += dt; junta = faseForma < 6.4 ? Suave(faseForma / 1.9) : 1 - Suave((faseForma - 6.4) / 1.8); if (faseForma > 8.2) { faseForma = 0; junta = 0; Array.Clear(faz, 0, N); } }
        if (some < 0)
        {
            if (tempo > proxCometa) { Cometa(); proxCometa = tempo + 7 + rnd.NextDouble() * 11; } if (tempo > proxForma && faseForma == 0) { Forma(ProximaForma()); proxForma = tempo + 30 + rnd.NextDouble() * 18; } if (tempo > proxCena && !cena.Ativa) Reage(Proxima());
        }
        double e = Math.Min(1, tempo / .8) - 1, entra = tempo < .8 ? 1 + 2.2 * e * e * e + 1.2 * e * e : 1; if (some >= 0) { some += dt; entra *= 1 - Suave((some - .18) / .3); if (some > .52) { Close(); return; } }
        corpo.ScaleX = corpo.ScaleY = Math.Max(0, entra * (1 + .012 * Math.Sin(tempo * 1.9) + .055 * batida)); double nev = Math.Min(1, tempo / 1.6) * (some < 0 ? .82 + .10 * Math.Sin(tempo * .5) + .3 * Math.Min(.6, nivel) : 1 - Suave(some / .45)); if (Math.Abs(fundoNevoa.Opacity - nev) > .02) fundoNevoa.Opacity = nev; // em degraus pequenos: repintar o céu inteiro a cada quadro pesa
        foreach (Planeta p in planetas) { double a = p.Fase + tempo * p.Vel, s = Math.Sin(a), z = 1 + .22 * s, r = p.Raio * (some < 0 ? 1 : 1 - Suave(some / .4)); p.T.X = Math.Cos(a) * r; p.T.Y = s * r * p.Chato + (Math.Cos(a) * r) * -.12; p.S.ScaleX = p.S.ScaleY = z * (some < 0 ? 1 : 1 - Suave(some / .4)); int ordem = s > 0 ? 3 : 1; if (Panel.GetZIndex(p.E) != ordem) Panel.SetZIndex(p.E, ordem); }
    }
    // Para onde os olhos vão: estrela cadente, mouse ou, com o mouse parado, um passeio pelo céu.
    void Olha(double dt)
    {
        double cx = Width / 2, cy = Height / 2, ax = mx, ay = my; if (viva) { if (cena.Ativa) { ax = cx; ay = cy; } else if (cometa != null && cometa[0] > 0 && cometa[0] < Width) { ax = cometa[0]; ay = cometa[1]; } else if (faseForma > .8 && faseForma < 5) { ax = cx; ay = Height * .1; } else if (tempo - ultimoMouse > 5) { if (tempo > proxOlhar) { proxOlhar = tempo + 1.6 + rnd.NextDouble() * 2.6; bool frente = rnd.Next(3) == 0; olhoX = frente ? cx : cx + (rnd.NextDouble() - .5) * Width * .8; olhoY = frente ? cy : cy + (rnd.NextDouble() - .5) * Height * .7; } ax = olhoX; ay = olhoY; } }
        double tx = Math.Max(-1, Math.Min(1, (ax - cx) / (Width * .35))) * 26, ty = Math.Max(-1, Math.Min(1, (ay - cy) / (Height * .35))) * 18, k = viva ? Math.Min(1, dt * 9) : 1; olhar.X += (tx - olhar.X) * k; olhar.Y += (ty - olhar.Y) * k;
    }
    // Sair: as estrelas são sugadas para dentro dela, em meio segundo.
    public void Sai() { if (!viva || some >= 0 || tempo < .3) { Close(); return; } some = 0; cena.Corta(); piscar.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(1, .1, TimeSpan.FromMilliseconds(180))); hora.BeginAnimation(OpacityProperty, new DoubleAnimation(0, TimeSpan.FromMilliseconds(350))); }
    public void PoeTempo(double t) { tempo = t; } public bool TemCometa { get { return cometa != null; } } public bool Formando { get { return faseForma > 0; } } public bool Animando { get { return cena.Ativa; } } public string CenaAtual { get { return cena.Nome; } } // provas
    public void AdiaTudo() { proxCometa = proxForma = proxCena = 1e9; } public bool Ligado { get { return quadro.IsEnabled; } } public double Som { get { return nivel; } } public bool Ouve { get { return medidor != null; } }

    // Só a altura do som que sai do computador (o mesmo número do medidor de volume).
    class Medidor
    {
        [ComImport, Guid("A95664D2-9614-4F35-A746-DE8DB63617E6"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IEnum { [PreserveSig] int Lista(int f, int m, out IntPtr l); [PreserveSig] int Padrao(int f, int r, out IAparelho a); }
        [ComImport, Guid("D666063F-1587-4E43-81F1-B948E807363F"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IAparelho { [PreserveSig] int Ativa(ref Guid i, int c, IntPtr p, [MarshalAs(UnmanagedType.IUnknown)] out object o); }
        [ComImport, Guid("C02216F6-8C67-4B5B-9D00-D008E73E0064"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IMede { [PreserveSig] int Pico(out float v); }
        readonly IMede m; public Medidor() { var e = (IEnum)Activator.CreateInstance(Type.GetTypeFromCLSID(new Guid("BCDE0395-E52F-467C-8E3D-C4579291692E"))); IAparelho a; if (e.Padrao(0, 1, out a) != 0) throw new Exception("sem som"); Guid g = typeof(IMede).GUID; object o; if (a.Ativa(ref g, 23, IntPtr.Zero, out o) != 0) throw new Exception("sem medidor"); m = (IMede)o; }
        public float Le() { float v; return m.Pico(out v) == 0 ? v : 0; }
    }
}
