// Visão da tela (20/12/2026): a Íris olha a janela da frente e sabe o que tem nela, sem mandar nada para fora do PC.
// - Controles pela acessibilidade do Windows (UI Automation): nome, tipo e posição de cada botão, link, campo... numerados ("marcas").
// - Imagem só quando precisa (a IA local Qwen3-VL lê a foto): só da janela da frente, reduzida, nunca salva em disco.
// - Coordenadas sempre em pixels físicos (a thread fica "per-monitor DPI aware"), em qualquer monitor.
// - Campo de senha: só diz que existe; o que tem dentro nunca é lido.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows.Automation;

public class Visor { public int N; public Rectangle R, Trab; public int Dpi = 96; public bool Principal; public string Nome; }
public class Marca
{
    public int N; public string Nome = "", Tipo = "", Valor = "", Id = "", Dica = ""; public Rectangle R; public bool Senha, Ativo = true, Marcado, Selecionado, Vazio; public AutomationElement E;
    public int Cx { get { return R.X + R.Width / 2; } } public int Cy { get { return R.Y + R.Height / 2; } }
}
public class Olhar
{
    public DateTime Quando = DateTime.Now; public IntPtr Janela; public string Titulo = "", Programa = ""; public Rectangle R; public Visor Mon; public List<Marca> Marcas = new List<Marca>(), Mudos = new List<Marca>(); /* Mudos: botões sem nome, só para achar ícones */ public long MsControles, MsFoto; public string Foco = ""; public Bitmap Foto; public void Larga() { var f = Foto; Foto = null; if (f != null) f.Dispose(); }
    public List<string> Outras = new List<string>(); public bool Admin; public string AvisoDe = ""; // a janela que ficou presa atrás deste aviso
    public Marca Pega(int n) { return Marcas.FirstOrDefault(m => m.N == n); }
    public string Assinatura { get { return Janela + "|" + Titulo + "|" + R + "|" + string.Join(",", Marcas.Take(60).Select(m => m.Nome + m.R.X + "," + m.R.Y + m.Valor + m.Selecionado)); } }
    // O texto que a IA lê: curto, uma linha por controle.
    public string Texto(int max)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Janela da frente: “" + Titulo + "” (" + Programa + "), em " + R.X + "," + R.Y + " tamanho " + R.Width + "x" + R.Height + (Mon != null ? ", no monitor " + Mon.N + " de " + Visao.Monitores().Count + " (" + Mon.R.Width + "x" + Mon.R.Height + ", escala " + Mon.Dpi * 100 / 96 + "%)" : "") + ".");
        if (Admin) sb.AppendLine("ATENÇÃO: esta janela é de administrador: o Windows não me deixa ver nem clicar nela. Vá para outra com a ação abrir e o nome do programa ou da janela; se o objetivo é nela, desista e explique isso.");
        if (AvisoDe != "") sb.AppendLine("ATENÇÃO: isto é um aviso ou janelinha por cima de “" + AvisoDe + "”. Se não faz parte do objetivo, resolva primeiro (Entendi, Agora não, Fechar ou esc; prefira recusar ou fechar a aceitar) e depois volte para “" + AvisoDe + "”.");
        if (Foco != "") sb.AppendLine("Com o foco do teclado: " + Foco);
        if (Outras.Count > 0) sb.AppendLine("Outras janelas abertas: " + string.Join("; ", Outras.Take(8)));
        sb.AppendLine("Controles visíveis [número] tipo “nome” (centro x,y):");
        foreach (var m in Marcas.Take(max))
            sb.AppendLine("[" + m.N + "] " + m.Tipo + " “" + Corta(m.Nome, 70) + "”" + (m.Senha ? " (campo de senha)" : m.Valor != "" ? " valor “" + Corta(m.Valor, 50) + "”" : m.Vazio ? " (VAZIO)" : "") + (m.Marcado ? " (marcado)" : m.Tipo == "caixa de marcar" ? " (desmarcado)" : "") + (m.Selecionado ? " (selecionado)" : "") + (m.Ativo ? "" : " (desativado)") + " (" + m.Cx + "," + m.Cy + ")");
        if (Marcas.Count > max) sb.AppendLine("… e mais " + (Marcas.Count - max) + " controles.");
        if (Marcas.Count == 0) sb.AppendLine("(nenhum controle legível: use a imagem)");
        return sb.ToString();
    }
    static string Corta(string s, int n) { s = (s ?? "").Replace('\n', ' ').Replace('\r', ' ').Trim(); return s.Length > n ? s.Substring(0, n - 1) + "…" : s; }
}

public static class Visao
{
    // ---------- DPI: tudo em pixels físicos ----------
    public sealed class Fisico : IDisposable { IntPtr antes; public Fisico() { try { antes = SetThreadDpiAwarenessContext(new IntPtr(-4)); } catch (Exception) { } } public void Dispose() { try { if (antes != IntPtr.Zero) SetThreadDpiAwarenessContext(antes); } catch (Exception) { } } }

    public static List<Visor> Monitores()
    {
        var l = new List<Visor>();
        using (new Fisico())
            EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (m, dc, r, d) =>
            {
                var i = new INFO { T = Marshal.SizeOf(typeof(INFO)) }; GetMonitorInfo(m, ref i); uint dx = 96, dy = 96; try { GetDpiForMonitor(m, 0, out dx, out dy); } catch (Exception) { }
                l.Add(new Visor { R = Rectangle.FromLTRB(i.Tela.L, i.Tela.T, i.Tela.R, i.Tela.B), Trab = Rectangle.FromLTRB(i.Trab.L, i.Trab.T, i.Trab.R, i.Trab.B), Dpi = (int)dx, Principal = (i.F & 1) != 0, Nome = i.Nome });
                return true;
            }, IntPtr.Zero);
        l = l.OrderBy(x => x.Principal ? 0 : 1).ThenBy(x => x.R.X).ToList(); for (int k = 0; k < l.Count; k++) l[k].N = k + 1; return l;
    }
    public static Visor DoPonto(int x, int y) { var l = Monitores(); return l.FirstOrDefault(m => m.R.Contains(x, y)) ?? l.FirstOrDefault(); }

    // ---------- a janela da frente (a da Íris não conta) ----------
    public static IntPtr SoJanela; // nos testes: só esta janela (o banco de testes), nunca as janelas de verdade
    public static IntPtr Frente()
    {
        if (SoJanela != IntPtr.Zero) return SoJanela;
        IntPtr h = GetForegroundWindow(); uint eu = (uint)Process.GetCurrentProcess().Id, pid; GetWindowThreadProcessId(h, out pid);
        if (h != IntPtr.Zero && pid != eu && !Fundo(h)) return h;
        var l = Telas.Lista().Where(x => !x.Minimizada).ToList(); return l.Count > 0 ? l[0].H : IntPtr.Zero;
    }
    public static string TituloDe(IntPtr h) { var t = new StringBuilder(300); GetWindowText(h, t, 300); return t.ToString(); }
    static bool Fundo(IntPtr h) { var c = new StringBuilder(64); GetClassName(h, c, 64); string k = c.ToString(); return k == "Progman" || k == "WorkerW" || k == "Shell_TrayWnd"; }
    public static Rectangle Ret(IntPtr h) { RET r; using (new Fisico()) { if (DwmGetWindowAttribute(h, 9, out r, Marshal.SizeOf(typeof(RET))) != 0) GetWindowRect(h, out r); } return Rectangle.FromLTRB(r.L, r.T, r.R, r.B); }

    static readonly ControlType[] Uteis = { ControlType.Button, ControlType.Hyperlink, ControlType.Edit, ControlType.ComboBox, ControlType.CheckBox, ControlType.RadioButton, ControlType.ListItem, ControlType.MenuItem, ControlType.TabItem, ControlType.TreeItem, ControlType.DataItem, ControlType.Slider, ControlType.SplitButton, ControlType.Spinner, ControlType.Document, ControlType.Text, ControlType.Image, ControlType.MenuBar, ControlType.Thumb, ControlType.Custom };
    static readonly Dictionary<int, string> Nomes = new Dictionary<int, string> {
        { ControlType.Button.Id, "botão" }, { ControlType.Hyperlink.Id, "link" }, { ControlType.Edit.Id, "campo de texto" }, { ControlType.ComboBox.Id, "caixa de escolha" }, { ControlType.CheckBox.Id, "caixa de marcar" },
        { ControlType.RadioButton.Id, "opção" }, { ControlType.ListItem.Id, "item" }, { ControlType.MenuItem.Id, "menu" }, { ControlType.TabItem.Id, "aba" }, { ControlType.TreeItem.Id, "item da árvore" }, { ControlType.DataItem.Id, "célula" },
        { ControlType.Slider.Id, "controle deslizante" }, { ControlType.SplitButton.Id, "botão com menu" }, { ControlType.Spinner.Id, "número" }, { ControlType.Document.Id, "documento" }, { ControlType.Text.Id, "texto" }, { ControlType.Image.Id, "imagem" },
        { ControlType.MenuBar.Id, "barra de menu" }, { ControlType.Thumb.Id, "alça" }, { ControlType.Custom.Id, "elemento" } };

    static CacheRequest pedido;
    static CacheRequest Pedido()
    {
        if (pedido != null) return pedido;
        var c = new CacheRequest(); c.TreeScope = TreeScope.Element; c.AutomationElementMode = AutomationElementMode.Full;
        foreach (var p in new AutomationProperty[] { AutomationElement.NameProperty, AutomationElement.ControlTypeProperty, AutomationElement.BoundingRectangleProperty, AutomationElement.IsEnabledProperty, AutomationElement.IsPasswordProperty, AutomationElement.AutomationIdProperty, AutomationElement.HelpTextProperty, AutomationElement.ClassNameProperty, AutomationElement.IsOffscreenProperty, AutomationElement.IsValuePatternAvailableProperty, AutomationElement.IsTogglePatternAvailableProperty, AutomationElement.IsInvokePatternAvailableProperty, AutomationElement.IsSelectionItemPatternAvailableProperty, AutomationElement.IsSelectionPatternAvailableProperty })
            c.Add(p);
        c.Add(ValuePattern.ValueProperty); c.Add(TogglePattern.ToggleStateProperty); c.Add(SelectionItemPattern.IsSelectedProperty);
        return pedido = c;
    }
    static Condition filtro;
    static Condition Filtro()
    {
        if (filtro != null) return filtro;
        return filtro = new AndCondition(new PropertyCondition(AutomationElement.IsOffscreenProperty, false), new OrCondition(Uteis.Select(t => (Condition)new PropertyCondition(AutomationElement.ControlTypeProperty, t)).ToArray()));
    }

    [DllImport("user32.dll", EntryPoint = "GetWindow")] static extern IntPtr DonaDe(IntPtr h, uint c); [DllImport("user32.dll", EntryPoint = "IsWindowVisible")] static extern bool AVista(IntPtr h);
    public static int MaxMarcas = 160;
    // Olha a janela da frente. ingenuo = jeito antigo (lê tudo, propriedade por propriedade), só para medir a diferença.
    // Janela de administrador (Serviços, Gerenciador de Tarefas): o Windows não deixa um programa comum enxergar nem clicar nela.
    [DllImport("kernel32.dll")] static extern IntPtr OpenProcess(uint a, bool herda, uint pid);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
    [DllImport("advapi32.dll", SetLastError = true)] static extern bool OpenProcessToken(IntPtr p, uint a, out IntPtr t);
    [DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId")] static extern uint PidDe(IntPtr h, out uint pid);
    [DllImport("advapi32.dll", SetLastError = true)] static extern bool GetTokenInformation(IntPtr t, int classe, out int v, int tam, out int n);
    static readonly bool SouAdministrador = new System.Security.Principal.WindowsPrincipal(System.Security.Principal.WindowsIdentity.GetCurrent()).IsInRole(System.Security.Principal.WindowsBuiltInRole.Administrator);
    public static bool DeAdministrador(IntPtr h)
    {
        if (h == IntPtr.Zero) return false; uint pid; PidDe(h, out pid); IntPtr p = OpenProcess(0x1000, false, pid); if (p == IntPtr.Zero) return false;
        try { IntPtr t; if (!OpenProcessToken(p, 8, out t)) return Marshal.GetLastWin32Error() == 5; int sobe = 0, n; bool leu = GetTokenInformation(t, 20, out sobe, 4, out n); CloseHandle(t); return leu && sobe != 0 && !SouAdministrador; } finally { CloseHandle(p); }
    }
    public static Olhar Olha(bool ingenuo = false, IntPtr janela = default(IntPtr))
    {
        using (new Fisico())
        {
            var o = new Olhar(); IntPtr h = janela != IntPtr.Zero ? janela : Frente(); o.Janela = h; if (h == IntPtr.Zero) return o;
            var t = new StringBuilder(300); GetWindowText(h, t, 300); o.Titulo = t.ToString(); o.R = Ret(h); o.Mon = DoPonto(o.R.X + o.R.Width / 2, o.R.Y + o.R.Height / 2);
            IntPtr dn = DonaDe(h, 4); if (dn != IntPtr.Zero && AVista(dn)) { var td = new StringBuilder(300); GetWindowText(dn, td, 300); var rd = Ret(dn); if (td.Length > 0 && (long)o.R.Width * o.R.Height * 10 < (long)rd.Width * rd.Height * 8) o.AvisoDe = td.ToString(); }
            var a = Telas.Lista().FirstOrDefault(x => x.H == h); o.Programa = a != null ? a.Programa : ""; o.Outras = Telas.Lista().Where(x => x.H != h && !x.Minimizada).Select(x => Telas.Curto(x)).ToList();
            var sw = Stopwatch.StartNew();
            try { o.Marcas = ingenuo ? Ingenuo(h, o.R) : Controles(h, o.R, o.Mudos); } catch (Exception) { }
            try { var f = AutomationElement.FocusedElement; if (f != null) { var fc = f.Current; o.Foco = (Nome(fc.ControlType) + " “" + fc.Name + "”").Trim(); } } catch (Exception) { }
            o.MsControles = sw.ElapsedMilliseconds; o.Admin = DeAdministrador(h); return o;
        }
    }
    static string Nome(ControlType c) { string n; return c != null && Nomes.TryGetValue(c.Id, out n) ? n : "elemento"; }

    static List<Marca> Controles(IntPtr h, Rectangle jr, List<Marca> mudos)
    {
        AutomationElementCollection l; using (Pedido().Activate()) { var raiz = AutomationElement.FromHandle(h); l = raiz.FindAll(TreeScope.Descendants, Filtro()); }
        var r = new List<Marca>(); var vistos = new HashSet<string>();
        foreach (AutomationElement e in l)
        {
            AutomationElement.AutomationElementInformation c; try { c = e.Cached; } catch (Exception) { continue; }
            var b = c.BoundingRectangle; if (b.IsEmpty || b.Width < 3 || b.Height < 3) continue; var R = new Rectangle((int)b.X, (int)b.Y, (int)b.Width, (int)b.Height); if (!R.IntersectsWith(jr)) continue;
            string nome = (c.Name ?? "").Trim(); int tipo = c.ControlType.Id;
            if (tipo == ControlType.Text.Id || tipo == ControlType.Image.Id || tipo == ControlType.Custom.Id || tipo == ControlType.Document.Id || tipo == ControlType.MenuBar.Id) { if (nome == "" || nome.Length < 2) { if (tipo == ControlType.Image.Id && R.Width >= 10 && R.Width <= 110 && R.Height >= 10 && R.Height <= 110 && mudos.Count < 80) mudos.Add(new Marca { Tipo = "imagem", R = R, E = e, Dica = ((c.HelpText ?? "") + " " + (c.AutomationId ?? "")).Trim() }); continue; } }
            var m = new Marca { Nome = nome, Tipo = Nome(c.ControlType), R = R, Senha = c.IsPassword, Ativo = c.IsEnabled, Id = c.AutomationId ?? "", E = e, Dica = ((c.HelpText ?? "") + " " + (c.AutomationId ?? "") + " " + (c.ClassName ?? "")).Trim() };
            try { if (!m.Senha && (bool)e.GetCachedPropertyValue(AutomationElement.IsValuePatternAvailableProperty)) { object v = e.GetCachedPropertyValue(ValuePattern.ValueProperty); if (v is string) { m.Valor = (string)v; m.Vazio = m.Valor.Trim() == "" && (tipo == ControlType.Edit.Id || tipo == ControlType.ComboBox.Id); } } } catch (Exception) { }
            // 22/12/2026: sem isto ela não via a caixa de escolha vazia nem qual item da lista estava selecionado, e dava por feito
            try { if ((bool)e.GetCachedPropertyValue(AutomationElement.IsSelectionItemPatternAvailableProperty)) { object v = e.GetCachedPropertyValue(SelectionItemPattern.IsSelectedProperty); m.Selecionado = v is bool && (bool)v; } } catch (Exception) { }
            try { if (tipo == ControlType.ComboBox.Id && m.Valor.Trim() == "" && (bool)e.GetCachedPropertyValue(AutomationElement.IsSelectionPatternAvailableProperty)) { var sel = ((SelectionPattern)e.GetCurrentPattern(SelectionPattern.Pattern)).Current.GetSelection(); if (sel.Length > 0) m.Valor = sel[0].Current.Name; m.Vazio = sel.Length == 0; } } catch (Exception) { }
            try { if ((bool)e.GetCachedPropertyValue(AutomationElement.IsTogglePatternAvailableProperty)) { object v = e.GetCachedPropertyValue(TogglePattern.ToggleStateProperty); m.Marcado = v is ToggleState && (ToggleState)v == ToggleState.On; } } catch (Exception) { }
            if (m.Nome == "" && m.Valor == "" && tipo != ControlType.Edit.Id && tipo != ControlType.ComboBox.Id) { if (R.Width <= 160 && R.Height <= 120 && mudos.Count < 80) mudos.Add(m); continue; } // sem nome: não vai para a IA ler, mas pode ser o ícone que ele quer
            string k = m.Tipo + m.Nome + R; if (!vistos.Add(k)) continue; r.Add(m);
        }
        // o texto de dentro de um botão (ou caixa) com o mesmo nome é repetição: sai, e a IA lê menos
        r.RemoveAll(t => t.Tipo == "texto" && r.Any(b => b != t && b.Tipo != "texto" && b.Nome == t.Nome && b.R.Contains(t.Cx, t.Cy)));
        return Numera(r);
    }
    static List<Marca> Ingenuo(IntPtr h, Rectangle jr)
    {
        var raiz = AutomationElement.FromHandle(h); var r = new List<Marca>();
        foreach (AutomationElement e in raiz.FindAll(TreeScope.Descendants, Condition.TrueCondition))
        {
            try { var c = e.Current; if (c.IsOffscreen || !Uteis.Contains(c.ControlType)) continue; var b = c.BoundingRectangle; if (b.IsEmpty) continue; var R = new Rectangle((int)b.X, (int)b.Y, (int)b.Width, (int)b.Height); if (!R.IntersectsWith(jr) || (c.Name ?? "") == "") continue; r.Add(new Marca { Nome = c.Name, Tipo = Nome(c.ControlType), R = R, E = e }); } catch (Exception) { }
        }
        return Numera(r);
    }
    // De cima para baixo, da esquerda para a direita (linhas de 12 px), e no máximo MaxMarcas: as que importam primeiro.
    static List<Marca> Numera(List<Marca> l)
    {
        var o = l.OrderBy(m => m.Tipo == "texto" || m.Tipo == "imagem" || m.Tipo == "elemento" || m.Tipo == "documento" ? 1 : 0).Take(MaxMarcas).OrderBy(m => m.R.Y / 12).ThenBy(m => m.R.X).ToList();
        for (int i = 0; i < o.Count; i++) o[i].N = i + 1; return o;
    }

    // Procura um controle pelo nome que a pessoa falou ("clica em salvar", "o campo de e-mail").
    public static Marca Acha(Olhar o, string falado)
    {
        return Melhores(o, falado).FirstOrDefault();
    }
    public static List<Marca> Melhores(Olhar o, string falado)
    {
        string f = Cerebro.Limpa(falado ?? ""); f = System.Text.RegularExpressions.Regex.Replace(f, @"^(o |a |no |na |em |botao |link |campo |aba |opcao |item |menu |de |do |da )+", "").Trim(); if (f == "") return new List<Marca>();
        Func<Marca, int> nota = m =>
        {
            string n = Cerebro.Limpa(m.Nome), v = Cerebro.Limpa(m.Valor); if (n == "" && v == "") return 0;
            int s = n == f ? 100 : n.StartsWith(f + " ") || n.EndsWith(" " + f) ? 80 : (" " + n + " ").Contains(" " + f + " ") ? 70 : n.Contains(f) ? 55 : f.Contains(n) && n.Length >= 4 ? 40 : 0;
            if (s == 0) { var p = f.Split(' ').Where(x => x.Length >= 3).ToArray(); if (p.Length > 0 && p.All(x => n.Contains(x))) s = 45; }
            if (s > 0 && m.Tipo != "texto" && m.Tipo != "imagem" && m.Tipo != "elemento") s += 10; if (!m.Ativo) s -= 30; return s;
        };
        var melhores = o.Marcas.Where(m => m.Ativo).GroupBy(nota).Where(g => g.Key > 0).OrderByDescending(g => g.Key).FirstOrDefault();
        if (melhores == null) return new List<Marca>();
        return melhores.GroupBy(m => m.R).Select(g => g.First()).OrderBy(m => m.Cy).ThenBy(m => m.Cx).ToList();
    }

    public static Marca Escolhe(List<Marca> opcoes, string posicao)
    {
        if (opcoes.Count == 0) return null;
        if (posicao == "ultimo") return opcoes.Last();
        int i = Array.IndexOf(new[] { "primeiro", "segundo", "terceiro", "quarto", "quinto" }, posicao);
        if (i >= 0) return i < opcoes.Count ? opcoes[i] : null;
        if (posicao != "direita" && posicao != "esquerda" && posicao != "cima" && posicao != "baixo") return null;
        Func<Marca,int> eixo = m => posicao == "direita" ? m.Cx : posicao == "esquerda" ? -m.Cx : posicao == "baixo" ? m.Cy : -m.Cy;
        var extremo = opcoes.GroupBy(eixo).OrderByDescending(g => g.Key).First();
        return extremo.Count() == 1 ? extremo.First() : null;
    }

    // ---------- foto: só da janela (ou de um pedaço dela), reduzida ----------
    public static Bitmap Foto(Rectangle r)
    {
        using (new Fisico())
        {
            var b = new Bitmap(Math.Max(1, r.Width), Math.Max(1, r.Height), PixelFormat.Format24bppRgb);
            using (var g = Graphics.FromImage(b)) g.CopyFromScreen(r.X, r.Y, 0, 0, r.Size, CopyPixelOperation.SourceCopy);
            return b;
        }
    }
    // Reduz para no máximo "lado" px e (se pedir) desenha as marcas numeradas por cima, para a IA ligar o número ao lugar.
    public static string Jpeg(Bitmap b, Rectangle origem, int lado, List<Marca> marcas, out double escala, int qualidade = 72)
    {
        escala = Math.Min(1.0, (double)lado / Math.Max(b.Width, b.Height)); int w = Math.Max(1, (int)(b.Width * escala)), hh = Math.Max(1, (int)(b.Height * escala));
        using (var p = new Bitmap(w, hh, PixelFormat.Format24bppRgb))
        {
            using (var g = Graphics.FromImage(p))
            {
                g.InterpolationMode = InterpolationMode.HighQualityBilinear; g.DrawImage(b, 0, 0, w, hh);
                if (marcas != null)
                    using (var caneta = new Pen(Color.FromArgb(230, 255, 40, 120), 2)) using (var fundo = new SolidBrush(Color.FromArgb(230, 255, 40, 120))) using (var letra = new Font("Segoe UI", 9, System.Drawing.FontStyle.Bold))
                        foreach (var m in marcas.Where(x => !x.Tipo.StartsWith("texto") && x.Tipo != "documento").Take(90))
                        {
                            var q = new Rectangle((int)((m.R.X - origem.X) * escala), (int)((m.R.Y - origem.Y) * escala), (int)(m.R.Width * escala), (int)(m.R.Height * escala)); g.DrawRectangle(caneta, q);
                            string n = m.N.ToString(); var t = g.MeasureString(n, letra); g.FillRectangle(fundo, q.X, Math.Max(0, q.Y - t.Height + 2), t.Width, t.Height - 2); g.DrawString(n, letra, Brushes.White, q.X, Math.Max(0, q.Y - t.Height + 2));
                        }
            }
            var cod = ImageCodecInfo.GetImageEncoders().First(c => c.MimeType == "image/jpeg"); var ps = new EncoderParameters(1); ps.Param[0] = new EncoderParameter(System.Drawing.Imaging.Encoder.Quality, (long)qualidade);
            using (var ms = new MemoryStream()) { p.Save(ms, cod, ps); return Convert.ToBase64String(ms.ToArray()); }
        }
    }
    // Uma "impressão digital" pequena da tela (32x18 em cinza), para saber se algo mudou depois de uma ação.
    public static byte[] Digital(Rectangle r)
    {
        if (r.Width < 4 || r.Height < 4) return new byte[0];
        using (var b = Foto(r)) using (var p = new Bitmap(32, 18, PixelFormat.Format24bppRgb))
        {
            using (var g = Graphics.FromImage(p)) { g.InterpolationMode = InterpolationMode.Bilinear; g.DrawImage(b, 0, 0, 32, 18); }
            var d = new byte[32 * 18]; for (int y = 0; y < 18; y++) for (int x = 0; x < 32; x++) { var c = p.GetPixel(x, y); d[y * 32 + x] = (byte)((c.R * 3 + c.G * 6 + c.B) / 10); } return d;
        }
    }
    public static double Diferenca(byte[] a, byte[] b) { if (a == null || b == null || a.Length != b.Length || a.Length == 0) return 1; double s = 0; for (int i = 0; i < a.Length; i++) s += Math.Abs(a[i] - b[i]); return s / a.Length / 255.0; }

    [StructLayout(LayoutKind.Sequential)] struct RET { public int L, T, R, B; }
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct INFO { public int T; public RET Tela, Trab; public int F; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Nome; }
    delegate bool CadaMon(IntPtr m, IntPtr dc, IntPtr r, IntPtr d);
    [DllImport("user32.dll")] static extern bool EnumDisplayMonitors(IntPtr dc, IntPtr clip, CadaMon f, IntPtr d);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool GetMonitorInfo(IntPtr m, ref INFO i);
    [DllImport("shcore.dll")] static extern int GetDpiForMonitor(IntPtr m, int t, out uint x, out uint y);
    [DllImport("user32.dll")] static extern IntPtr SetThreadDpiAwarenessContext(IntPtr c);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RET r);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out RET v, int n);
}
