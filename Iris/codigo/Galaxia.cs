// Modo galáxia (20/12/2026): a Íris grande no meio da tela, olhando para a pessoa, com uma galáxia interativa no fundo.
// O mouse empurra as estrelas, o clique solta uma onda, mexer o mouse inclina a galáxia. Sai com qualquer tecla, clicando na Íris ou chamando "Íris".
// Leve: as estrelas são pintadas num bitmap pela metade da resolução, 30 quadros por segundo.
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using System.Windows.Threading;

public partial class Galaxia : Window
{
    const int N = 2600; const double Escala = .5;
    readonly int bw, bh; readonly WriteableBitmap tela; readonly int[] px;
    readonly double[] raio, ang, vel, tam, brilho, prof, dx, dy, vx, vy; readonly int[] cor;
    readonly Random rnd = new Random(); double giro, mx, my, alvoX, alvoY; DateTime ultimo = DateTime.Now, inicio = DateTime.Now;
    readonly System.Collections.Generic.List<double[]> ondas = new System.Collections.Generic.List<double[]>(); // x, y, idade
    readonly TranslateTransform olhar = new TranslateTransform(); readonly ScaleTransform piscar = new ScaleTransform(1, 1); readonly Ellipse aura; readonly TextBlock hora, dica;
    readonly DispatcherTimer quadro;

    public Galaxia()
    {
        Title = "Íris, modo galáxia"; WindowStyle = WindowStyle.None; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false; Topmost = true; Left = Top = 0;
        Width = SystemParameters.PrimaryScreenWidth; Height = SystemParameters.PrimaryScreenHeight; Background = Brushes.Black;
        bw = (int)(Width * Escala); bh = (int)(Height * Escala); tela = new WriteableBitmap(bw, bh, 96, 96, PixelFormats.Pbgra32, null); px = new int[bw * bh];
        raio = new double[N]; ang = new double[N]; vel = new double[N]; tam = new double[N]; brilho = new double[N]; prof = new double[N]; dx = new double[N]; dy = new double[N]; vx = new double[N]; vy = new double[N]; cor = new int[N];
        int[] paleta = { 0xFFF4E0, 0xFFE2B0, 0xC9D8FF, 0xFFD08A, 0xE8C8FF, 0xFFFFFF };
        double R = Math.Min(Width, Height) * .62;
        for (int i = 0; i < N; i++)
        {
            bool fundo = i < N / 4; double r = fundo ? Math.Sqrt(rnd.NextDouble()) * Math.Max(Width, Height) * .8 : Math.Pow(rnd.NextDouble(), 1.6) * R;
            int braco = rnd.Next(3); double a = fundo ? rnd.NextDouble() * Math.PI * 2 : braco * Math.PI * 2 / 3 + r / R * 4.2 + (rnd.NextDouble() - .5) * (0.9 - r / R * .5);
            raio[i] = r; ang[i] = a; vel[i] = fundo ? 0 : 0.018 / (0.25 + r / R); prof[i] = fundo ? .15 : .4 + rnd.NextDouble() * .6;
            tam[i] = rnd.NextDouble() < .06 ? 2 : 1; brilho[i] = .35 + rnd.NextDouble() * .65; cor[i] = r < R * .18 && !fundo ? paleta[rnd.Next(2) == 0 ? 1 : 3] : paleta[rnd.Next(paleta.Length)];
        }

        var g = new Grid { Background = Brushes.Black };
        // névoa da galáxia (gradientes, pintados pela placa de vídeo) e as estrelas por cima
        var nevoa = new Grid { Margin = new Thickness(-Width), IsHitTestVisible = false, RenderTransformOrigin = new Point(.5, .5) }; var gira = new RotateTransform(); nevoa.RenderTransform = gira;
        nevoa.Children.Add(Brilho(Color.FromArgb(70, 120, 70, 200), 1.3, 1.0)); nevoa.Children.Add(Brilho(Color.FromArgb(60, 230, 140, 60), .55, .5)); nevoa.Children.Add(Brilho(Color.FromArgb(90, 255, 220, 160), .22, .2));
        gira.BeginAnimation(RotateTransform.AngleProperty, new DoubleAnimation(0, 360, TimeSpan.FromMinutes(6)) { RepeatBehavior = RepeatBehavior.Forever });
        g.Children.Add(nevoa);
        g.Children.Add(new Image { Source = tela, Stretch = Stretch.Fill, IsHitTestVisible = false });

        // a Íris: uma bolinha preta grande com um halo quente e os olhos que seguem o mouse
        var ilha = new Grid { Width = 230, Height = 230, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Cursor = Cursors.Hand, ToolTip = "Clique para sair" };
        aura = new Ellipse { Width = 420, Height = 420, IsHitTestVisible = false, Margin = new Thickness(-95), Fill = Aura() }; ilha.Children.Add(aura);
        aura.BeginAnimation(OpacityProperty, new DoubleAnimation(.55, 1, TimeSpan.FromSeconds(3.2)) { AutoReverse = true, RepeatBehavior = RepeatBehavior.Forever, EasingFunction = new SineEase() });
        ilha.Children.Add(new Ellipse { Fill = Brushes.Black, Stroke = new SolidColorBrush(Color.FromArgb(90, 255, 214, 150)), StrokeThickness = 1.5 });
        var olhos = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, -14, 0, 0), IsHitTestVisible = false, RenderTransformOrigin = new Point(.5, .5) };
        var tg = new TransformGroup(); tg.Children.Add(piscar); tg.Children.Add(olhar); olhos.RenderTransform = tg;
        olhos.Children.Add(new Rectangle { Width = 26, Height = 40, RadiusX = 13, RadiusY = 13, Fill = Brushes.White, Margin = new Thickness(0, 0, 30, 0) });
        olhos.Children.Add(new Rectangle { Width = 26, Height = 40, RadiusX = 13, RadiusY = 13, Fill = Brushes.White });
        ilha.Children.Add(olhos);
        ilha.MouseLeftButtonUp += delegate (object s, MouseButtonEventArgs e) { e.Handled = true; Sai(); };
        g.Children.Add(ilha);

        hora = new TextBlock { FontFamily = new FontFamily("Newsreader, Georgia"), FontSize = 64, Foreground = new SolidColorBrush(Color.FromArgb(200, 248, 237, 214)), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, 90), IsHitTestVisible = false };
        dica = new TextBlock { Text = "Mexa o mouse e clique nas estrelas · qualquer tecla, clicar na Íris ou chamar “Íris” para sair", FontSize = 15, Foreground = new SolidColorBrush(Color.FromArgb(160, 220, 202, 166)), HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, 48), IsHitTestVisible = false };
        dica.BeginAnimation(OpacityProperty, new DoubleAnimation(1, 0, TimeSpan.FromSeconds(2)) { BeginTime = TimeSpan.FromSeconds(7) });
        g.Children.Add(hora); g.Children.Add(dica);
        Vive(g, ilha, nevoa, olhos); // GalaxiaVida.cs
        Content = g; mx = alvoX = Width / 2; my = alvoY = Height / 2;

        MouseMove += delegate (object s, MouseEventArgs e) { var p = e.GetPosition(this); alvoX = p.X; alvoY = p.Y; Mexeu(p); };
        MouseLeftButtonDown += delegate (object s, MouseButtonEventArgs e) { var p = e.GetPosition(this); ondas.Add(new[] { p.X, p.Y, 0.0 }); if (ondas.Count > 6) ondas.RemoveAt(0); Clicou(p); };
        KeyDown += delegate { Sai(); };
        quadro = new DispatcherTimer(DispatcherPriority.Render) { Interval = TimeSpan.FromMilliseconds(33) }; quadro.Tick += delegate { Passo(); }; quadro.Start();
        var pisca = new DispatcherTimer { Interval = TimeSpan.FromSeconds(4.5) }; pisca.Tick += delegate { if (some >= 0) return; pisca.Interval = TimeSpan.FromSeconds(3 + rnd.NextDouble() * 4); piscar.BeginAnimation(ScaleTransform.ScaleYProperty, new DoubleAnimation(1, .08, TimeSpan.FromMilliseconds(90)) { AutoReverse = true }); }; pisca.Start();
        Closed += delegate { quadro.Stop(); pisca.Stop(); cena.Fim = null; cena.Corta(); };
    }
    public void Toque(double x, double y) { alvoX = x; alvoY = y; ondas.Add(new[] { x, y, 0.0 }); } // para a foto de teste
    static Ellipse Brilho(Color c, double w, double h)
    {
        var b = new RadialGradientBrush(); b.GradientStops.Add(new GradientStop(c, 0)); b.GradientStops.Add(new GradientStop(Color.FromArgb(0, c.R, c.G, c.B), 1)); b.Freeze();
        return new Ellipse { Fill = b, Width = SystemParameters.PrimaryScreenHeight * w * 1.6, Height = SystemParameters.PrimaryScreenHeight * h, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center };
    }
    static Brush Aura()
    {
        var b = new RadialGradientBrush(); b.GradientStops.Add(new GradientStop(Color.FromArgb(0, 255, 200, 120), .5)); b.GradientStops.Add(new GradientStop(Color.FromArgb(110, 255, 196, 120), .56)); b.GradientStops.Add(new GradientStop(Color.FromArgb(0, 255, 180, 100), 1)); b.Freeze(); return b;
    }

    void Passo()
    {
        double dt = Math.Min(.1, (DateTime.Now - ultimo).TotalSeconds); ultimo = DateTime.Now; giro += dt; Pulsa(dt); if (!quadro.IsEnabled) return;
        mx += (alvoX - mx) * Math.Min(1, dt * 4); my += (alvoY - my) * Math.Min(1, dt * 4);
        double cx = Width / 2, cy = Height / 2, incl = (my - cy) / Height * .35, px0 = (mx - cx) / Width, py0 = (my - cy) / Height;
        Olha(dt); string agora = DateTime.Now.ToString("HH:mm"); if (hora.Text != agora) { hora.Text = agora; if (viva) hora.BeginAnimation(OpacityProperty, new DoubleAnimation(0, 1, TimeSpan.FromSeconds(.9))); }
        for (int k = ondas.Count - 1; k >= 0; k--) { ondas[k][2] += dt; if (ondas[k][2] > 2.2) ondas.RemoveAt(k); }

        Array.Clear(px, 0, px.Length);
        double achata = .55 + incl, abre = 1 - Math.Pow(1 - nasce, 3), torce = (1 - abre) * 2.4, suga = some < 0 ? 1 : 1 - Suave(some / .45), infla = .05 * batida;
        for (int i = 0; i < N; i++)
        {
            ang[i] += vel[i] * dt;
            double rr = raio[i], an = ang[i]; if (viva) { rr *= abre * suga; if (vel[i] != 0) rr *= 1 + infla * prof[i]; an -= torce * prof[i] + (1 - suga) * 1.6; } double x = cx + Math.Cos(an) * rr, y = cy + Math.Sin(an) * rr * (vel[i] == 0 ? 1 : achata), jj = 0;
            x -= px0 * 90 * prof[i]; y -= py0 * 60 * prof[i]; // as estrelas mais perto andam mais (profundidade)
            if (junta > 0 && faz[i]) { jj = Suave(junta * 1.45 - .45 * prof[i]); x += (fx[i] - x) * jj; y += (fy[i] - y) * jj; }
            // o mouse empurra as estrelas por perto; uma mola traz de volta
            double ax = x + dx[i] - mx, ay = y + dy[i] - my, d2 = ax * ax + ay * ay;
            if (d2 < 150 * 150 && d2 > 1) { double d = Math.Sqrt(d2), f = (150 - d) / 150 * 900 * prof[i]; vx[i] += ax / d * f * dt; vy[i] += ay / d * f * dt; }
            foreach (var o in ondas) { double ox = x + dx[i] - o[0], oy = y + dy[i] - o[1], od = Math.Sqrt(ox * ox + oy * oy), frente = o[2] * 520; if (od > 1 && Math.Abs(od - frente) < 40) { double f = (1 - o[2] / 2.2) * 2600 * prof[i]; vx[i] += ox / od * f * dt; vy[i] += oy / od * f * dt; } }
            vx[i] += -dx[i] * 6 * dt; vy[i] += -dy[i] * 6 * dt; vx[i] *= 1 - Math.Min(1, 3 * dt); vy[i] *= 1 - Math.Min(1, 3 * dt); dx[i] += vx[i] * dt; dy[i] += vy[i] * dt;
            double luz = brilho[i] * (.75 + .25 * Math.Sin(giro * (1.3 + i % 7 * .3) + i)) + Math.Min(.6, Math.Sqrt(vx[i] * vx[i] + vy[i] * vy[i]) / 300) + .55 * jj + .35 * batida * prof[i];
            Ponto((int)((x + dx[i]) * Escala), (int)((y + dy[i]) * Escala), cor[i], Math.Min(1, luz), jj > .55 ? 2 : (int)tam[i]);
        }
        PintaCometa(dt);
        tela.WritePixels(new Int32Rect(0, 0, bw, bh), px, bw * 4, 0);
    }
    void Ponto(int x, int y, int c, double a, int t)
    {
        for (int j = 0; j < t; j++) for (int k = 0; k < t; k++)
        {
            int xx = x + k, yy = y + j; if (xx < 0 || yy < 0 || xx >= bw || yy >= bh) continue; int q = yy * bw + xx, o = px[q];
            int r = Math.Min(255, ((o >> 16) & 255) + (int)(((c >> 16) & 255) * a)), g = Math.Min(255, ((o >> 8) & 255) + (int)(((c >> 8) & 255) * a)), b = Math.Min(255, (o & 255) + (int)((c & 255) * a));
            px[q] = (Math.Max(r, Math.Max(g, b)) << 24) | (r << 16) | (g << 8) | b;
        }
    }
}
