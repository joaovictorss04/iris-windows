// A nuvenzinha de quando ele está ouvindo: névoa azulada com poeirinha, que cresce e brilha conforme a sua voz.
using System;
using System.Windows;
using System.Windows.Media;

public class Nuvem : FrameworkElement
{
    public Func<double> Nivel; public double Raio = 26; double n, t; DateTime antes = DateTime.Now; bool ligada; readonly double[,] po = new double[110, 5]; readonly Brush[] nevoa; static readonly Brush Grao = Pincel(Color.FromRgb(0xBF, 0xD6, 0xE6));
    static Brush Pincel(Color c) { var b = new SolidColorBrush(c); b.Freeze(); return b; }
    static Brush Nevoa(Color c) { var b = new RadialGradientBrush(); b.GradientStops.Add(new GradientStop(c, 0)); b.GradientStops.Add(new GradientStop(Color.FromArgb((byte)(c.A * .45), c.R, c.G, c.B), .45)); b.GradientStops.Add(new GradientStop(Color.FromArgb(0, c.R, c.G, c.B), 1)); b.Freeze(); return b; }
    public Nuvem()
    {
        IsHitTestVisible = false; Visibility = Visibility.Collapsed; nevoa = new[] { Nevoa(Color.FromArgb(235, 62, 92, 116)), Nevoa(Color.FromArgb(220, 84, 122, 150)), Nevoa(Color.FromArgb(200, 50, 78, 104)), Nevoa(Color.FromArgb(150, 132, 96, 84)) };
        var r = new Random(7); for (int i = 0; i < po.GetLength(0); i++) { po[i, 0] = r.NextDouble(); po[i, 1] = r.NextDouble(); po[i, 2] = .03 + r.NextDouble() * .09; po[i, 3] = r.NextDouble() * 6.28; po[i, 4] = .45 + r.NextDouble() * .8; }
    }
    public void Liga(bool on)
    {
        if (on == ligada) return; ligada = on; Visibility = on ? Visibility.Visible : Visibility.Collapsed; n = 0; antes = DateTime.Now;
        if (on) CompositionTarget.Rendering += Quadro; else CompositionTarget.Rendering -= Quadro;
    }
    public void Congela(double nivel) { Visibility = Visibility.Visible; n = nivel; t = 4.2; InvalidateVisual(); }
    void Quadro(object s, EventArgs e)
    {
        double d = (DateTime.Now - antes).TotalSeconds; if (d < .03) return; antes = DateTime.Now; double v = 0; try { if (Nivel != null) v = Math.Min(1, Math.Sqrt(Math.Max(0, Nivel())) * 1.35); } catch (Exception) { }
        n += (v - n) * (v > n ? .45 : .12); t += d * (1 + n * 1.6); InvalidateVisual(); // sobe rápido, desce devagar
    }
    protected override void OnRender(DrawingContext c)
    {
        double w = ActualWidth, h = ActualHeight; if (w < 2 || h < 2) return; c.PushClip(new RectangleGeometry(new Rect(0, -60, w, h + 60), Raio, Raio)); double alt = Math.Min(h, 190), respira = .5 + .5 * Math.Sin(t * 1.1);
        for (int i = 0; i < 4; i++)
        {
            double x = w * (.2 + .2 * i + .07 * Math.Sin(t * .45 + i * 1.9)), rx = w * (.2 + .07 * n + .02 * Math.Sin(t * .7 + i)), ry = alt * (.5 + .12 * respira + .55 * n * (.75 + .25 * Math.Sin(t * 2.3 + i * 2.1)));
            c.PushOpacity(Math.Min(1, .42 + .12 * respira + .5 * n)); c.DrawEllipse(nevoa[i], null, new Point(x, h + alt * .06), rx, ry); c.Pop();
        }
        for (int i = 0; i < po.GetLength(0); i++)
        {
            double y = (po[i, 1] + t * po[i, 2]) % 1, x = po[i, 0] + .012 * Math.Sin(t + po[i, 3]), meio = 1 - Math.Pow(Math.Abs(x - .5) * 1.9, 2), o = meio * (1 - y) * (.35 + .65 * Math.Abs(Math.Sin(t * 1.3 + po[i, 3]))) * (.3 + .7 * n); if (o < .03) continue;
            c.PushOpacity(Math.Min(1, o)); c.DrawEllipse(Grao, null, new Point(x * w, h - y * alt * (.65 + .35 * n)), po[i, 4], po[i, 4]); c.Pop();
        }
        c.Pop();
    }
}
