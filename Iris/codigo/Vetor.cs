// Vetor (23/12/2026): mostra na tela os mesmos desenhos (SVG simples) que ela põe no Figma: retângulo, círculo, elipse, linha, polígono, caminho e texto.
using System;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Xml.Linq;

public static class Vetor
{
    public static FrameworkElement De(string svg, double largura, double altura)
    {
        var x = XElement.Parse(svg); var vb = (At(x, "viewBox") ?? "0 0 " + (At(x, "width") ?? "400") + " " + (At(x, "height") ?? "400")).Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries).Select(D).ToArray();
        var g = new DrawingGroup(); g.Children.Add(new GeometryDrawing(Brushes.Transparent, null, new RectangleGeometry(new Rect(vb[0], vb[1], vb[2], vb[3])))); foreach (var e in x.Elements()) Junta(g, e, new Estilo());
        g.ClipGeometry = new RectangleGeometry(new Rect(vb[0], vb[1], vb[2], vb[3])); return new Image { Source = new DrawingImage(g), Stretch = Stretch.Uniform, Width = largura, Height = altura };
    }
    class Estilo { public string Fill = "#000000", Stroke = "none"; public double Sw = 1; public string Cap = "butt", Join = "miter"; public Estilo Com(XElement e) { return new Estilo { Fill = At(e, "fill") ?? Fill, Stroke = At(e, "stroke") ?? Stroke, Sw = At(e, "stroke-width") != null ? D(At(e, "stroke-width")) : Sw, Cap = At(e, "stroke-linecap") ?? Cap, Join = At(e, "stroke-linejoin") ?? Join }; } }
    static string At(XElement e, string n) { var a = e.Attribute(n); return a == null ? null : a.Value; }
    static double D(string s) { double v; return double.TryParse(Regex.Match(s ?? "", @"-?[\d.]+").Value, NumberStyles.Any, CultureInfo.InvariantCulture, out v) ? v : 0; }
    static Brush Pinta(string c) { if (string.IsNullOrEmpty(c) || c == "none") return null; try { var b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(c)); b.Freeze(); return b; } catch (Exception) { return Brushes.Gray; } }
    static void Junta(DrawingGroup g, XElement e, Estilo pai)
    {
        var s = pai.Com(e); Func<string, double> n = k => D(At(e, k)); var tr = Muda(At(e, "transform")); var alvo = g; if (tr != null) { alvo = new DrawingGroup { Transform = tr }; g.Children.Add(alvo); }
        Geometry q = null;
        switch (e.Name.LocalName)
        {
            case "g": foreach (var f in e.Elements()) Junta(alvo, f, s); return;
            case "rect": q = new RectangleGeometry(new Rect(n("x"), n("y"), Math.Max(0, n("width")), Math.Max(0, n("height"))), n("rx"), At(e, "ry") != null ? n("ry") : n("rx")); break;
            case "circle": q = new EllipseGeometry(new Point(n("cx"), n("cy")), n("r"), n("r")); break;
            case "ellipse": q = new EllipseGeometry(new Point(n("cx"), n("cy")), n("rx"), n("ry")); break;
            case "line": q = new LineGeometry(new Point(n("x1"), n("y1")), new Point(n("x2"), n("y2"))); break;
            case "polygon": q = Geometry.Parse("M" + (At(e, "points") ?? "0,0") + " Z"); break;
            case "polyline": q = Geometry.Parse("M" + (At(e, "points") ?? "0,0")); break;
            case "path": q = Geometry.Parse(At(e, "d") ?? "M0 0"); break;
            case "text":
                { var t = new FormattedText(e.Value, CultureInfo.InvariantCulture, FlowDirection.LeftToRight, new Typeface(new FontFamily("Segoe UI"), FontStyles.Normal, FontWeights.SemiBold, FontStretches.Normal), Math.Max(4, D(At(e, "font-size") ?? "16")), Brushes.Black); string an = At(e, "text-anchor") ?? "start"; q = t.BuildGeometry(new Point(n("x") - (an == "middle" ? t.Width / 2 : an == "end" ? t.Width : 0), n("y") - t.Baseline)); break; }
        }
        if (q == null) return; var pb = Pinta(s.Stroke); var pen = pb == null ? null : new Pen(pb, s.Sw) { StartLineCap = s.Cap == "round" ? PenLineCap.Round : PenLineCap.Flat, EndLineCap = s.Cap == "round" ? PenLineCap.Round : PenLineCap.Flat, LineJoin = s.Join == "round" ? PenLineJoin.Round : PenLineJoin.Miter }; alvo.Children.Add(new GeometryDrawing(Pinta(s.Fill), pen, q));
    }
    static Transform Muda(string t)
    {
        if (string.IsNullOrEmpty(t)) return null; var g = new TransformGroup();
        foreach (Match m in Regex.Matches(t, @"(translate|scale|rotate)\(([^)]*)\)").Cast<Match>().Reverse()) { var v = m.Groups[2].Value.Split(new[] { ' ', ',' }, StringSplitOptions.RemoveEmptyEntries).Select(D).ToArray(); if (v.Length == 0) continue; g.Children.Add(m.Groups[1].Value == "translate" ? new TranslateTransform(v[0], v.Length > 1 ? v[1] : 0) : m.Groups[1].Value == "scale" ? new ScaleTransform(v[0], v.Length > 1 ? v[1] : v[0]) : (Transform)new RotateTransform(v[0], v.Length > 1 ? v[1] : 0, v.Length > 2 ? v[2] : 0)); } return g;
    }
}
