// Percepção (23/12/2026): a foto de cada monitor com hora, tamanho, origem e escala; a conta entre a imagem e a tela; o texto que só existe na imagem;
// e a conferência, na hora do clique, de que aquele pedaço da tela ainda é o mesmo que ela viu. Nada é gravado em disco nem sai do PC.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;

public class FotoTela : IDisposable
{
    public DateTime Quando = DateTime.Now; public Visor Mon; public Rectangle R; public double Escala = 1; public Bitmap Foto; // Escala: pixels da imagem por pixel da tela
    // Do ponto da imagem (em pixels dela) para o ponto da tela, em qualquer monitor, mesmo com origem negativa.
    public Point ParaTela(double x, double y) { return Dentro(new Point(R.X + (int)Math.Round(x / Escala), R.Y + (int)Math.Round(y / Escala))); }
    public Point DeMil(double x, double y) { return Dentro(new Point(R.X + (int)Math.Round(x / 1000.0 * R.Width), R.Y + (int)Math.Round(y / 1000.0 * R.Height))); }
    public PointF ParaImagem(Point p) { return new PointF((float)((p.X - R.X) * Escala), (float)((p.Y - R.Y) * Escala)); }
    Point Dentro(Point p) { return new Point(Math.Max(R.Left, Math.Min(R.Right - 1, p.X)), Math.Max(R.Top, Math.Min(R.Bottom - 1, p.Y))); }
    public string Diz { get { return "monitor " + (Mon == null ? 1 : Mon.N) + ", " + R.Width + "x" + R.Height + " em " + R.X + "," + R.Y + ", escala " + (Mon == null ? 100 : Mon.Dpi * 100 / 96) + "%, às " + Quando.ToString("HH:mm:ss.fff"); } }
    public void Dispose() { if (Foto != null) Foto.Dispose(); Foto = null; }
}

public static class Percepcao
{
    public static FotoTela Tira(Rectangle r, int lado = 0) // lado: maior lado da imagem (0 = tamanho real)
    {
        var c = new FotoTela { R = r, Mon = Visao.DoPonto(r.X + r.Width / 2, r.Y + r.Height / 2) }; var b = Visao.Foto(r); double e = lado <= 0 ? 1 : Math.Min(1.0, lado / (double)Math.Max(r.Width, r.Height));
        if (e < 1) { var p = new Bitmap(b, Math.Max(1, (int)(r.Width * e)), Math.Max(1, (int)(r.Height * e))); b.Dispose(); b = p; } c.Foto = b; c.Escala = e; return c;
    }
    public static List<FotoTela> Monitores(int lado = 0) { return Visao.Monitores().Select(m => { var c = Tira(m.R, lado); c.Mon = m; return c; }).ToList(); }

    // O que está escrito na imagem e o Windows não descreve vira marca também ("texto lido"), sem repetir o que já se sabe.
    public static int ComTexto(Olhar o, Bitmap foto, int max = 60)
    {
        if (!Leitor.Tem || foto == null) return 0; int n = 0, prox = o.Marcas.Count == 0 ? 1 : o.Marcas.Max(m => m.N) + 1;
        foreach (var l in Leitor.Le(foto, new Rectangle(0, 0, foto.Width, foto.Height), foto.Width > 1700 ? 1.3 : 1.8))
            foreach (var g in Pedacos(l))
            {
                if (n >= max) return n; string t = string.Join(" ", g.Select(x => x.T)).Trim(); if (t.Length < 2 || !t.Any(char.IsLetterOrDigit)) continue;
                var q = g.Select(x => x.R).Aggregate(Rectangle.Union); q.Offset(o.R.X, o.R.Y); var meio = new Point(q.X + q.Width / 2, q.Y + q.Height / 2); string lt = Cerebro.Limpa(t);
                if (o.Marcas.Any(m => m.R.Contains(meio) && m.Tipo != "documento" && m.R.Height < 160 && m.Nome != "" && (Cerebro.Limpa(m.Nome).Contains(lt) || lt.Contains(Cerebro.Limpa(m.Nome))))) continue;
                o.Marcas.Add(new Marca { N = prox++, Nome = t, Tipo = "texto lido", R = q }); n++;
            }
        return n;
    }
    // Uma linha com vãos grandes são coisas diferentes: "Arquivo   Editar   Exibir".
    static IEnumerable<List<Palavra>> Pedacos(List<Palavra> l)
    {
        var g = new List<Palavra>(); foreach (var p in l) { if (g.Count > 0 && p.R.X - g[g.Count - 1].R.Right > Math.Max(14, p.R.Height * 1.3)) { yield return g; g = new List<Palavra>(); } g.Add(p); } if (g.Count > 0) yield return g;
    }
    public static string EscritoEm(Point p) // o que está escrito em volta de um ponto: para saber se ele é um botão delicado
    {
        try { var r = new Rectangle(p.X - 130, p.Y - 24, 260, 48); using (var b = Visao.Foto(r)) return string.Join(" ", Leitor.Le(b, new Rectangle(0, 0, r.Width, r.Height), 2.5).SelectMany(x => Pedacos(x)).Where(g => { var q = g.Select(x => x.R).Aggregate(Rectangle.Union); q.Inflate(34, 14); return q.Contains(130, 24); }).Select(g => string.Join(" ", g.Select(x => x.T)))); } catch (Exception) { return ""; }
    }
    // Aquele pedaço da tela mudou desde que ela olhou? (0 = igual, 1 = tudo diferente)
    public static double Mudou(Bitmap antes, Rectangle origem, Point p, int raio = 28)
    {
        if (antes == null) return 0; var r = Rectangle.Intersect(origem, new Rectangle(p.X - raio * 2, p.Y - raio, raio * 4, raio * 2)); if (r.Width < 6 || r.Height < 6) return 0;
        using (var agora = Visao.Foto(r)) { long s = 0; int n = 0; for (int y = 0; y < r.Height; y += 3) for (int x = 0; x < r.Width; x += 3) { var a = antes.GetPixel(r.X - origem.X + x, r.Y - origem.Y + y); var b = agora.GetPixel(x, y); s += Math.Abs(a.R - b.R) + Math.Abs(a.G - b.G) + Math.Abs(a.B - b.B); n++; } return s / (double)n / 765.0; }
    }
    public static double Claridade(Rectangle r) { try { using (var b = Visao.Foto(r)) using (var p = new Bitmap(b, 8, 8)) { double s = 0; for (int y = 0; y < 8; y++) for (int x = 0; x < 8; x++) { var c = p.GetPixel(x, y); s += (c.R * .299 + c.G * .587 + c.B * .114) / 255; } return s / 64; } } catch (Exception) { return 1; } }

    // ---------- as camadas da Íris não aparecem nas fotos que ela mesma tira ----------
    static readonly HashSet<IntPtr> camadas = new HashSet<IntPtr>(); static int escondendo;
    public static void Camada(IntPtr h) { lock (camadas) { camadas.RemoveWhere(x => !IsWindow(x)); camadas.Add(h); if (escondendo > 0) SetWindowDisplayAffinity(h, 0x11); } }
    public static void Esconde(bool sim)
    {
        lock (camadas) { escondendo = Math.Max(0, escondendo + (sim ? 1 : -1)); if (sim && escondendo != 1 || !sim && escondendo != 0) return; foreach (var h in camadas) if (IsWindow(h)) SetWindowDisplayAffinity(h, sim ? 0x11u : 0u); }
        if (sim) Thread.Sleep(40); // o Windows leva um quadro para tirar da foto
    }
    // Um clique num ponto coberto por uma janelinha da própria Íris tem de chegar ao programa de baixo: por um instante ela deixa o mouse passar.
    public static IDisposable Fura(int x, int y)
    {
        IntPtr w = GetAncestor(WindowFromPoint(new Point(x, y)), 2); lock (camadas) if (w == IntPtr.Zero || !camadas.Contains(w)) return null; int ex = GetWindowLong(w, -20); if ((ex & 0x20) != 0) return null;
        SetWindowLong(w, -20, ex | 0x20 | 0x80000); return new Tampa { W = w };
    }
    class Tampa : IDisposable { public IntPtr W; public void Dispose() { var w = W; W = IntPtr.Zero; if (w != IntPtr.Zero) System.Threading.Tasks.Task.Delay(160).ContinueWith(t => SetWindowLong(w, -20, GetWindowLong(w, -20) & ~0x20)); } }
    [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(Point p);
    [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr h, uint f);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
    public static T SemMim<T>(Func<T> f) { Esconde(true); try { return f(); } finally { Esconde(false); } }

    // ---------- onde pôr uma coisa sem tapar o que importa ----------
    // Tudo em pixels da tela. "peso" maior = mais importante não tapar.
    public static Rectangle Encaixa(Rectangle alvo, Size s, Rectangle area, IEnumerable<KeyValuePair<Rectangle, double>> evitar, string prefere = "")
    {
        var ev = evitar.ToList(); Rectangle melhor = Rectangle.Empty; double nota = double.MaxValue; int cx = alvo.X + alvo.Width / 2, cy = alvo.Y + alvo.Height / 2;
        foreach (int v in new[] { 16, 48, 100, 170, 260 })
        {
            var l = new List<KeyValuePair<string, Point>> { P("direita", alvo.Right + v, cy - s.Height / 2), P("esquerda", alvo.Left - v - s.Width, cy - s.Height / 2), P("baixo", cx - s.Width / 2, alvo.Bottom + v), P("cima", cx - s.Width / 2, alvo.Top - v - s.Height),
                P("baixo", alvo.Right + v / 2, alvo.Bottom + v / 2), P("baixo", alvo.Left - v / 2 - s.Width, alvo.Bottom + v / 2), P("cima", alvo.Right + v / 2, alvo.Top - v / 2 - s.Height), P("cima", alvo.Left - v / 2 - s.Width, alvo.Top - v / 2 - s.Height) };
            foreach (var q in l)
            {
                var r = Prende(new Rectangle(q.Value, s), area); double n = Cobre(r, alvo) * 40 + ev.Sum(e => Cobre(r, e.Key) * e.Value) + v * 6 + (Math.Abs(r.X - q.Value.X) + Math.Abs(r.Y - q.Value.Y)) * 4 + (prefere != "" && q.Key != prefere ? 2500 : 0);
                if (n < nota) { nota = n; melhor = r; }
            }
        }
        return melhor;
    }
    static KeyValuePair<string, Point> P(string n, int x, int y) { return new KeyValuePair<string, Point>(n, new Point(x, y)); }
    static double Cobre(Rectangle a, Rectangle b) { var i = Rectangle.Intersect(a, b); return i.IsEmpty ? 0 : (double)i.Width * i.Height; }
    public static Rectangle Prende(Rectangle r, Rectangle area) { return new Rectangle(Math.Max(area.X, Math.Min(area.Right - r.Width, r.X)), Math.Max(area.Y, Math.Min(area.Bottom - r.Height, r.Y)), r.Width, r.Height); }
    // O canto do monitor com menos coisa importante embaixo.
    public static Rectangle Canto(Size s, Rectangle area, IEnumerable<KeyValuePair<Rectangle, double>> evitar)
    {
        var ev = evitar.ToList(); int m = 14; var l = new[] { new Rectangle(area.Right - s.Width - m, area.Bottom - s.Height - m, s.Width, s.Height), new Rectangle(area.X + m, area.Bottom - s.Height - m, s.Width, s.Height), new Rectangle(area.Right - s.Width - m, area.Y + m, s.Width, s.Height), new Rectangle(area.X + m, area.Y + m, s.Width, s.Height) };
        return l.Select((r, i) => new { r, n = ev.Sum(e => Cobre(r, e.Key) * e.Value) + i * 800 }).OrderBy(x => x.n).First().r;
    }
    public static List<KeyValuePair<Rectangle, double>> Importantes(Olhar o)
    {
        return o == null ? new List<KeyValuePair<Rectangle, double>>() : o.Marcas.Where(m => m.Tipo != "documento" && m.R.Width * (long)m.R.Height < o.R.Width * (long)o.R.Height / 4).Select(m => new KeyValuePair<Rectangle, double>(m.R, m.Tipo.StartsWith("texto") ? 1 : m.Tipo == "imagem" || m.Tipo == "elemento" ? .6 : 3)).ToList();
    }
    [DllImport("user32.dll")] static extern bool SetWindowDisplayAffinity(IntPtr h, uint a);
    [DllImport("user32.dll")] static extern bool IsWindow(IntPtr h);
}
