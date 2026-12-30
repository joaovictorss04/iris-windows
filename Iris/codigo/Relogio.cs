// Números altos, desenhados à mão: quando esticam, só as retas crescem; as curvas e a grossura do traço continuam iguais.
using System;
using System.Windows;
using System.Windows.Media;

public class Relogio : FrameworkElement
{
    const double L = 25, Traco = 8.5, Entre = 18; string texto = ""; double alto = 170; readonly Pen pena;
    public Relogio(Brush cor) { pena = new Pen(cor, Traco) { StartLineCap = PenLineCap.Round, EndLineCap = PenLineCap.Round, LineJoin = PenLineJoin.Round }; pena.Freeze(); Width = 2 * L + Entre + Traco; Height = alto; }
    public string Texto { get { return texto; } set { if (texto == value) return; texto = value; InvalidateVisual(); } }
    public double Alto { get { return alto; } set { alto = value; Height = value; InvalidateVisual(); } }
    protected override void OnRender(DrawingContext c) { c.DrawRectangle(Brushes.Transparent, null, new Rect(0, 0, ActualWidth, alto)); double x = Traco / 2; foreach (char d in texto) { c.PushTransform(new TranslateTransform(x, Traco / 2)); c.DrawGeometry(null, pena, Forma(d, L, alto - Traco)); c.Pop(); x += L + Entre; } }

    static Geometry Forma(char d, double w, double h)
    {
        double r = w / 2, m = h / 2; var raio = new Size(r, r); var g = new StreamGeometry();
        using (var x = g.Open())
        {
            Action<double, double> ini = (a, b) => x.BeginFigure(new Point(a, b), false, false), reta = (a, b) => x.LineTo(new Point(a, b), true, true);
            Action<double, double, bool> arco = (a, b, hora) => x.ArcTo(new Point(a, b), raio, 0, false, hora ? SweepDirection.Clockwise : SweepDirection.Counterclockwise, true, true);
            Action<double, double> anel = (t, b) => { ini(0, t + r); arco(w, t + r, true); reta(w, b - r); arco(0, b - r, true); reta(0, t + r); };
            switch (d)
            {
                case '0': anel(0, h); break;
                case '1': ini(w * .1, r * .95); reta(w * .62, 0); reta(w * .62, h); break;
                case '2': ini(0, r); arco(w, r, true); reta(w, m * .72); x.BezierTo(new Point(w, m * 1.12), new Point(0, m * 1.2), new Point(0, h - r * .9), true, true); reta(0, h); reta(w, h); break;
                case '3': ini(0, r); arco(w, r, true); reta(w, m - r); x.ArcTo(new Point(w * .42, m), raio, 0, false, SweepDirection.Clockwise, true, true); ini(w * .42, m); x.ArcTo(new Point(w, m + r), raio, 0, false, SweepDirection.Clockwise, true, true); reta(w, h - r); arco(0, h - r, true); break;
                case '4': ini(w * .78, h); reta(w * .78, 0); reta(0, h * .7); reta(w, h * .7); break;
                case '5': ini(w * .94, 0); reta(w * .04, 0); reta(0, m * .92 + r); arco(w, m * .92 + r, true); reta(w, h - r); arco(0, h - r, true); break;
                case '6': ini(w, r); arco(0, r, false); reta(0, h - r); arco(w, h - r, false); reta(w, m + r * .7); arco(0, m + r * .7, false); break;
                case '7': ini(0, 0); reta(w, 0); x.BezierTo(new Point(w, h * .36), new Point(w * .34, h * .5), new Point(w * .34, h), true, true); break;
                case '8': anel(0, m); anel(m, h); break;
                case '9': ini(0, h - r); arco(w, h - r, false); reta(w, r); arco(0, r, false); reta(0, m - r * .7); arco(w, m - r * .7, false); break;
            }
        }
        g.Freeze(); return g;
    }
}
