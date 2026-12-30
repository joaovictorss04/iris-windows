// Quando o computador acaba de ligar: a Íris aparece no meio da tela dormindo ("z z"), boceja se espreguiçando, pisca,
// fica contente e voa até o topo, onde vira a ilha de sempre. Uns 4 segundos; não rouba o foco nem bloqueia cliques.
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

public class Despertar : Window
{
    // Só logo depois de ligar o computador (menos de 10 minutos), ou quando pedem para ver (IRIS_DESPERTAR=1). Nunca nos testes.
    public static bool Deve()
    {
        if (Environment.GetEnvironmentVariable("IRIS_DESPERTAR") == "1") return true;
        foreach (string v in new[] { "IRIS_SEM_DESPERTAR", "IRIS_SEM_BARRA", "IRIS_OUVIDO_TESTE", "IRIS_PASTA_TESTE", "IRIS_SO_PROCESSO" }) if (!string.IsNullOrEmpty(Environment.GetEnvironmentVariable(v))) return false;
        long ligado = Environment.TickCount & int.MaxValue; return ligado < 10 * 60 * 1000;
    }

    readonly Action fim; readonly Canvas tela = new Canvas(); readonly Border corpo; readonly ScaleTransform estica = new ScaleTransform(), olhosAbre = new ScaleTransform(1, .1), boca = new ScaleTransform(1, 0); readonly RotateTransform inclina = new RotateTransform();
    const double L0 = 210, A0 = 64, LF = 300, AF = 42; // tamanho no meio da tela e no topo

    public Despertar(Action quandoChegar)
    {
        fim = quandoChegar; Title = "Íris acordando"; WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent; ShowInTaskbar = false; Topmost = true; ResizeMode = ResizeMode.NoResize; ShowActivated = false; Focusable = false; IsHitTestVisible = false;
        Left = 0; Top = 0; Width = SystemParameters.PrimaryScreenWidth; Height = SystemParameters.PrimaryScreenHeight; Content = tela;

        var olhos = new Grid { Width = 32, Height = 18, HorizontalAlignment = HorizontalAlignment.Center, RenderTransformOrigin = new Point(.5, .5), RenderTransform = olhosAbre };
        olhos.Children.Add(new Border { Width = 8, Height = 18, CornerRadius = new CornerRadius(4), Background = Brushes.White, HorizontalAlignment = HorizontalAlignment.Left, RenderTransform = new RotateTransform(-3) });
        olhos.Children.Add(new Border { Width = 8, Height = 18, CornerRadius = new CornerRadius(4), Background = Brushes.White, HorizontalAlignment = HorizontalAlignment.Right, RenderTransform = new RotateTransform(-3) });
        var bocejo = new Ellipse { Width = 15, Height = 17, Fill = (Brush)new BrushConverter().ConvertFromString("#F8EDD6"), HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 4, 0, -6), RenderTransformOrigin = new Point(.5, 0), RenderTransform = boca };
        var rosto = new StackPanel { VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center }; rosto.Children.Add(olhos); rosto.Children.Add(bocejo);
        var g = new TransformGroup(); g.Children.Add(estica); g.Children.Add(inclina);
        corpo = new Border { Width = L0, Height = A0, CornerRadius = new CornerRadius(32), Background = Brushes.Black, Child = rosto, RenderTransformOrigin = new Point(.5, .5), RenderTransform = g, Opacity = 0,
            Effect = new DropShadowEffect { Color = Color.FromRgb(0xCC, 0x62, 0x38), BlurRadius = 46, ShadowDepth = 0, Opacity = .55 } };
        Canvas.SetLeft(corpo, (Width - L0) / 2); Canvas.SetTop(corpo, (Height - A0) / 2 - 40); tela.Children.Add(corpo);
        Loaded += delegate { Anima(); };
    }

    static DoubleAnimationUsingKeyFrames K(params double[] tv) // pares: segundos, valor (suave)
    {
        var k = new DoubleAnimationUsingKeyFrames(); for (int i = 0; i + 1 < tv.Length; i += 2) k.KeyFrames.Add(new SplineDoubleKeyFrame(tv[i + 1], KeyTime.FromTimeSpan(TimeSpan.FromSeconds(tv[i])), new KeySpline(.45, 0, .25, 1))); return k;
    }
    void Z(double atraso, double dx, double tamanho)
    {
        var z = new TextBlock { Text = "z", FontFamily = new FontFamily("Newsreader, Georgia"), FontSize = tamanho, FontStyle = FontStyles.Italic, Foreground = (Brush)new BrushConverter().ConvertFromString("#F8EDD6"), Opacity = 0 };
        double x = Canvas.GetLeft(corpo) + L0 - 34 + dx, y = Canvas.GetTop(corpo) - 6; Canvas.SetLeft(z, x); Canvas.SetTop(z, y); tela.Children.Add(z);
        z.BeginAnimation(OpacityProperty, K(0, 0, atraso, 0, atraso + .25, .9, atraso + .8, 0));
        z.BeginAnimation(Canvas.TopProperty, K(0, y, atraso, y, atraso + .8, y - 34)); z.BeginAnimation(Canvas.LeftProperty, K(0, x, atraso, x, atraso + .8, x + 14));
    }
    void Anima()
    {
        // 0 a 0,5 s: aparece dormindo, e saem uns "z"
        corpo.BeginAnimation(OpacityProperty, K(0, 0, .45, 1));
        estica.BeginAnimation(ScaleTransform.ScaleXProperty, K(0, .86, .45, 1, .95, 1, 1.35, 1.1, 1.9, 1.1, 2.15, .97, 2.3, 1));
        estica.BeginAnimation(ScaleTransform.ScaleYProperty, K(0, .86, .45, 1, .95, 1, 1.35, 1.07, 1.9, 1.07, 2.15, 1.02, 2.3, 1));
        Z(.15, 0, 15); Z(.45, 10, 19);
        // 0,9 a 2,1 s: o bocejo (olhos apertados, boca abre devagar, cabeça inclina), depois pisca acordando
        olhosAbre.BeginAnimation(ScaleTransform.ScaleYProperty, K(0, .1, .75, .1, .85, .35, .95, .1, 2.05, .1, 2.25, 1, 2.4, .1, 2.5, 1.12, 2.65, 1));
        boca.BeginAnimation(ScaleTransform.ScaleYProperty, K(0, 0, 1.0, 0, 1.4, 1, 1.85, 1, 2.1, 0));
        inclina.BeginAnimation(RotateTransform.AngleProperty, K(0, 0, 1.0, 0, 1.4, -5, 1.85, -5, 2.15, 2, 2.35, 0));
        // 2,8 a 3,6 s: voa para o topo e vira a ilha
        double x0 = Canvas.GetLeft(corpo), y0 = Canvas.GetTop(corpo), xf = (Width - LF) / 2;
        corpo.BeginAnimation(Canvas.TopProperty, K(0, y0, 2.75, y0, 2.9, y0 + 10, 3.6, 0));
        corpo.BeginAnimation(Canvas.LeftProperty, K(0, x0, 2.85, x0, 3.6, xf));
        corpo.BeginAnimation(WidthProperty, K(0, L0, 2.85, L0, 3.6, LF)); corpo.BeginAnimation(HeightProperty, K(0, A0, 2.85, A0, 3.6, AF));
        var sombra = (DropShadowEffect)corpo.Effect; sombra.BeginAnimation(DropShadowEffect.OpacityProperty, K(0, .55, 2.9, .55, 3.6, 0));
        var chega = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(3.55) };
        chega.Tick += delegate { chega.Stop(); if (fim != null) fim(); var some = new DoubleAnimation(0, TimeSpan.FromSeconds(.3)); some.Completed += delegate { Close(); }; corpo.BeginAnimation(OpacityProperty, some); };
        chega.Start();
    }
}
