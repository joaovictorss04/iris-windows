// A tela da pintura em movimento (22/12/2026), sempre calma: o quadro se aproxima devagar, estrelas cintilam, a lua dá a volta no sol,
// passa uma estrela cadente, a luz caminha entre as duas mãos e tudo chega aos poucos. Tudo a 30 quadros, desenhado pela placa de vídeo.
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
using System.Windows.Threading;
using Path = System.Windows.Shapes.Path;

public partial class Descanso
{
    public static bool Ensaia; // só nas provas
    static bool Anda(Iris g) { return (Ensaia || !g.Parado) && SystemParameters.ClientAreaAnimation && !Cerebro.Dados.SemAnimacoes; }
    bool viva; Canvas ceuVivo; readonly RotateTransform discoGira = new RotateTransform(); bool girando; readonly Random sorte = new Random(); DispatcherTimer cadente;
    static DoubleAnimation Vai(double de, double ate, double s, bool volta, double atraso = 0) { var a = new DoubleAnimation(de, ate, TimeSpan.FromSeconds(s)) { BeginTime = TimeSpan.FromSeconds(atraso), EasingFunction = volta ? (IEasingFunction)new SineEase { EasingMode = EasingMode.EaseInOut } : new CubicEase { EasingMode = EasingMode.EaseOut } }; if (volta) { a.AutoReverse = true; a.RepeatBehavior = RepeatBehavior.Forever; } Timeline.SetDesiredFrameRate(a, 30); return a; }
    static Brush Luz(Color c) { var b = new RadialGradientBrush(c, Color.FromArgb(0, c.R, c.G, c.B)); b.Freeze(); return b; }

    void Vive()
    {
        viva = true; var arte = (Grid)N<Viewbox>("arte").Child; ceuVivo = new Canvas { IsHitTestVisible = false }; arte.Children.Add(ceuVivo);
        // o quadro: 60 segundos para chegar perto, 60 para voltar
        var z = new ScaleTransform(1, 1, 720, 420); N<Image>("quadro").RenderTransform = z; var za = Vai(1, 1.055, 60, true); z.BeginAnimation(ScaleTransform.ScaleXProperty, za); z.BeginAnimation(ScaleTransform.ScaleYProperty, za);
        for (int i = 0; i < 34; i++)
        {
            double x = sorte.NextDouble() * 1600, y = i % 4 == 0 ? 640 + sorte.NextDouble() * 60 : 12 + sorte.NextDouble() * 330, t = i % 5 == 0 ? 9 : 4; if (x > 540 && x < 1060 && y > 60 && y < 240) continue;
            FrameworkElement e; if (i % 5 == 0) { var c = new DrawingGroup(); using (var d = c.Open()) Estrela(d, new Point(0, 0), t, Brushes.White); c.Freeze(); e = new Image { Source = new DrawingImage(c), Width = t * 2, Height = t * 2 }; } else e = new Ellipse { Width = t, Height = t, Fill = Luz(Color.FromRgb(244, 246, 255)) };
            Canvas.SetLeft(e, x - e.Width / 2); Canvas.SetTop(e, y - e.Height / 2); e.Opacity = 0; ceuVivo.Children.Add(e); e.BeginAnimation(OpacityProperty, Vai(0, .95, 1.4 + 2.6 * sorte.NextDouble(), true, 4 * sorte.NextDouble()));
        }
        // a lua em volta do sol, na mesma órbita inclinada do desenho
        var lua = new Ellipse { Width = 9, Height = 9, Fill = Brushes.AntiqueWhite }; var orb = new TranslateTransform(); lua.RenderTransform = orb; Canvas.SetLeft(lua, 717.5); Canvas.SetTop(lua, 413.5); ceuVivo.Children.Add(lua);
        var volta = new EllipseGeometry(new Point(0, 0), 147, 36) { Transform = new RotateTransform(-19) }; var caminho = PathGeometry.CreateFromGeometry(volta.GetFlattenedPathGeometry()); caminho.Freeze();
        foreach (var eixo in new[] { PathAnimationSource.X, PathAnimationSource.Y }) { var pa = new DoubleAnimationUsingPath { PathGeometry = caminho, Source = eixo, Duration = TimeSpan.FromSeconds(26), RepeatBehavior = RepeatBehavior.Forever }; Timeline.SetDesiredFrameRate(pa, 30); orb.BeginAnimation(eixo == PathAnimationSource.X ? TranslateTransform.XProperty : TranslateTransform.YProperty, pa); }
        // a luz que caminha de uma mão à outra, passando pelo sol
        var ponte = PathGeometry.CreateFromGeometry(Geometry.Parse("M568,480 Q648,470 722,418 Q800,360 862,382")); ponte.Freeze();
        for (int i = 0; i < 7; i++)
        {
            double tam = 7 + 7 * sorte.NextDouble(), dura = 7 + 3 * sorte.NextDouble(), ini = i * 1.35; var f = new Ellipse { Width = tam, Height = tam, Fill = Luz(Color.FromRgb(255, 231, 166)), Opacity = 0 }; var tf = new TranslateTransform(); f.RenderTransform = tf; Canvas.SetLeft(f, -tam / 2 + 14 * (sorte.NextDouble() - .5)); Canvas.SetTop(f, -tam / 2 + 20 * (sorte.NextDouble() - .5)); ceuVivo.Children.Add(f);
            foreach (var eixo in new[] { PathAnimationSource.X, PathAnimationSource.Y }) { var pa = new DoubleAnimationUsingPath { PathGeometry = ponte, Source = eixo, Duration = TimeSpan.FromSeconds(dura), RepeatBehavior = RepeatBehavior.Forever, BeginTime = TimeSpan.FromSeconds(ini) }; Timeline.SetDesiredFrameRate(pa, 30); tf.BeginAnimation(eixo == PathAnimationSource.X ? TranslateTransform.XProperty : TranslateTransform.YProperty, pa); }
            f.BeginAnimation(OpacityProperty, Vai(0, 1, dura / 2, true, ini));
        }
        // o que não se mexe fica guardado como imagem pronta, em vez de ser redesenhado a cada quadro
        N<Image>("estrelas").CacheMode = new BitmapCache(1.25); N<Path>("hora").CacheMode = new BitmapCache(1.2); foreach (UIElement cx in ((Grid)((StackPanel)N<Viewbox>("rodape").Child).Children[0]).Children) if (Grid.GetColumn(cx) > 0) cx.CacheMode = new BitmapCache(1.5);
        N<Ellipse>("capa").RenderTransformOrigin = new Point(.5, .5); N<Ellipse>("capa").RenderTransform = discoGira;
        cadente = new DispatcherTimer { Interval = TimeSpan.FromSeconds(4) }; cadente.Tick += delegate { cadente.Interval = TimeSpan.FromSeconds(9 + 10 * sorte.NextDouble()); Cadente(); }; if (!Ensaia) cadente.Start(); Closed += delegate { cadente.Stop(); };
        // a chegada: hora, data e cartões, um atrás do outro
        Chega(N<FrameworkElement>("topo"), .1, -26); Chega(N<FrameworkElement>("rodape"), .35, 46); var cartoes = (Grid)((StackPanel)N<Viewbox>("rodape").Child).Children[0]; int n = 0; foreach (FrameworkElement c in cartoes.Children) Chega(c, .45 + .13 * n++, 30);
    }
    static void Chega(FrameworkElement e, double atraso, double dy)
    {
        var t = new TranslateTransform(0, dy); e.RenderTransform = t; e.Opacity = 0; e.BeginAnimation(OpacityProperty, Vai(0, 1, .7, false, atraso)); t.BeginAnimation(TranslateTransform.YProperty, Vai(dy, 0, .9, false, atraso));
    }
    public void Cadente()
    {
        if (!viva) return; double x = 120 + 1000 * sorte.NextDouble(), y = 20 + 170 * sorte.NextDouble(), ang = 16 + 12 * sorte.NextDouble(); var b = new LinearGradientBrush(Color.FromArgb(0, 255, 240, 205), Colors.White, 0); b.Freeze();
        var r2 = new Rectangle { Width = 190, Height = 2.6, RadiusX = 1.3, RadiusY = 1.3, Fill = b, Opacity = 0 }; var t = new TranslateTransform(); var g2 = new TransformGroup(); g2.Children.Add(t); g2.Children.Add(new RotateTransform(ang)); r2.RenderTransform = g2; Canvas.SetLeft(r2, x); Canvas.SetTop(r2, y); ceuVivo.Children.Add(r2);
        var o = new DoubleAnimationUsingKeyFrames(); o.KeyFrames.Add(new LinearDoubleKeyFrame(.95, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(.2)))); o.KeyFrames.Add(new LinearDoubleKeyFrame(0, KeyTime.FromTimeSpan(TimeSpan.FromSeconds(1.15)))); o.Completed += delegate { ceuVivo.Children.Remove(r2); }; r2.BeginAnimation(OpacityProperty, o); t.BeginAnimation(TranslateTransform.XProperty, new DoubleAnimation(0, 520, TimeSpan.FromSeconds(1.15)));
    }
    void TrocaHora() { if (viva) N<FrameworkElement>("hora").BeginAnimation(OpacityProperty, Vai(0, 1, .9, false)); }
    void GiraDisco(bool toca) { if (!viva || toca == girando) return; girando = toca; if (toca) { var a = new DoubleAnimation(discoGira.Angle, discoGira.Angle + 360, TimeSpan.FromSeconds(14)) { RepeatBehavior = RepeatBehavior.Forever }; Timeline.SetDesiredFrameRate(a, 30); discoGira.BeginAnimation(RotateTransform.AngleProperty, a); } else { double v = discoGira.Angle % 360; discoGira.BeginAnimation(RotateTransform.AngleProperty, null); discoGira.Angle = v; } }
    public int Vivos { get { return ceuVivo == null ? 0 : ceuVivo.Children.Count; } }
}
