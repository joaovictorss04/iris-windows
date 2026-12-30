// A barrinha de apps: flutua embaixo, no meio, com fundo translúcido. Primeiro os apps fixos (WhatsApp, Claude, ChatGPT...), depois os que estão abertos agora.
// A barra do Windows continua inteira, só fica oculta pelo recurso do próprio Windows:
// encostou o mouse na borda de baixo, ela aparece com idioma, microfone, conexão, som e relógio.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

public class Doca : Window
{
    const double Alto = 52, Casa = 46, Folga = 10, Raio = 26, Sobra = 28; const int MaisAbertos = 10;
    readonly StackPanel fila = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(13, 0, 13, 0), VerticalAlignment = VerticalAlignment.Center, HorizontalAlignment = HorizontalAlignment.Center };
    readonly Grid pilula = new Grid { Height = Alto, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 0, Folga) };
    readonly Border baseDoca = new Border { CornerRadius = new CornerRadius(Raio), Background = FundoMesa.Padrao };
    readonly TranslateTransform anda = new TranslateTransform(0, 100);
    readonly DispatcherTimer vigia = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(60) }; IntPtr h; double alvo = 100; string mostrados, fundoDe; bool menuAberto; public Func<bool> Some;
    readonly TextBlock nome = new TextBlock { FontSize = 13, FontWeight = FontWeights.SemiBold, Foreground = Creme, HorizontalAlignment = HorizontalAlignment.Left, VerticalAlignment = VerticalAlignment.Bottom, Opacity = 0 };
    static readonly Brush Creme = new SolidColorBrush(Colors.White); static readonly Dictionary<string, ImageSource> icones = new Dictionary<string, ImageSource>();

    public Doca()
    {
        Title = "Apps da Íris"; WindowStyle = WindowStyle.None; AllowsTransparency = true; Background = Brushes.Transparent; ShowInTaskbar = false; ShowActivated = false; Topmost = true; ResizeMode = ResizeMode.NoResize; FontFamily = new FontFamily("Hanken Grotesk, Segoe UI Variable Text, Segoe UI");
        pilula.Children.Add(baseDoca);
        pilula.Children.Add(fila); pilula.RenderTransform = anda;
        nome.RenderTransform = anda; var g = new Grid { ClipToBounds = true }; g.Children.Add(pilula); g.Children.Add(nome); Content = g; Height = 170;
        SourceInitialized += delegate { h = new WindowInteropHelper(this).Handle; SetWindowLong(h, -20, GetWindowLong(h, -20) | 0x08000080); };
        vigia.Tick += delegate { Olha(); }; Loaded += delegate { Monta(); vigia.Start(); }; Closed += delegate { vigia.Stop(); };
    }

    // ---------- os apps fixos ----------
    public static List<string> Apps() { if (Cerebro.Dados.Doca == null) { Cerebro.Dados.Doca = new[] { "WhatsApp", "Claude", "ChatGPT" }.Where(x => Cerebro.Apps.Any(a => a.Nome == x)).ToList(); } return Cerebro.Dados.Doca; }
    public static string Poe(string alvo) { App a = Cerebro.AchaApp(Cerebro.Limpa(alvo)); if (a == null) return "Não achei “" + alvo + "” no computador."; if (Apps().Contains(a.Nome)) return a.Nome + " já está na barrinha."; if (Apps().Count >= 14) return "A barrinha está cheia. Tira um antes."; Apps().Add(a.Nome); Cerebro.Salva(); return a.Nome + " entrou na barrinha."; }
    public static string Tira(string alvo) { App a = Cerebro.AchaApp(Cerebro.Limpa(alvo)); string n = a != null ? a.Nome : alvo; if (!Apps().Remove(n)) return n + " não está na barrinha."; Cerebro.Salva(); return "Tirei " + n + " da barrinha."; }

    // ---------- os apps abertos agora ----------
    // As mesmas janelas que aparecem na barra do Windows, juntadas por app. A ordem não pula: quem abriu primeiro fica antes.
    class Grupo { public string Chave, Nome, Fonte; public App App; public List<IntPtr> Janelas = new List<IntPtr>(); }
    class Proc { public string Exe, Aumid, Desc; }
    static readonly Dictionary<uint, Proc> procs = new Dictionary<uint, Proc>(); static readonly Dictionary<IntPtr, string> aumids = new Dictionary<IntPtr, string>(); static readonly List<string> ordem = new List<string>();

    static List<Grupo> Abertos()
    {
        var l = new List<Grupo>(); var por = new Dictionary<string, Grupo>(); uint eu = (uint)Process.GetCurrentProcess().Id; var vivos = new HashSet<uint>(); var janelas = new HashSet<IntPtr>();
        EnumWindows((w, z) =>
        {
            if (!IsWindowVisible(w)) return true; uint pid; GetWindowThreadProcessId(w, out pid); if (pid == eu) return true;
            int ex = GetWindowLong(w, -20); bool app = (ex & 0x40000) != 0; if ((ex & 0x80) != 0 || !app && ((ex & 0x08000000) != 0 || GetWindow(w, 4) != IntPtr.Zero)) return true;
            int escondida; if (DwmGetWindowAttribute(w, 14, out escondida, 4) == 0 && escondida != 0) return true; if (GetWindowTextLength(w) == 0) return true;
            var c = new StringBuilder(64); GetClassName(w, c, 64); string cl = c.ToString(); if (cl == "Progman" || cl == "WorkerW" || cl == "Shell_TrayWnd" || cl == "Shell_SecondaryTrayWnd") return true;
            vivos.Add(pid); janelas.Add(w); Proc p = InfoDe(pid); string id = AumidDe(w) ?? p.Aumid;
            if (id == null && p.Exe != null && p.Exe.EndsWith("\\ApplicationFrameHost.exe", StringComparison.OrdinalIgnoreCase)) return true; // app da loja que não diz quem é
            App a = Liga(id, p); string chave = a != null ? "app:" + a.Nome : id != null ? "id:" + id : "exe:" + (p.Exe ?? pid.ToString());
            Grupo g; if (!por.TryGetValue(chave, out g))
            {
                var t = new StringBuilder(120); GetWindowText(w, t, 120);
                g = new Grupo { Chave = chave, App = a, Nome = a != null ? a.Nome : !string.IsNullOrEmpty(p.Desc) ? p.Desc : t.ToString(), Fonte = a != null ? "shell:AppsFolder\\" + a.Id : id != null ? "shell:AppsFolder\\" + id : p.Exe };
                por[chave] = g; l.Add(g);
            }
            g.Janelas.Add(w); return true;
        }, IntPtr.Zero);
        foreach (uint velho in procs.Keys.Where(q => !vivos.Contains(q)).ToList()) procs.Remove(velho); foreach (IntPtr velha in aumids.Keys.Where(q => !janelas.Contains(q)).ToList()) aumids.Remove(velha);
        ordem.RemoveAll(q => !por.ContainsKey(q)); foreach (Grupo novo in l) if (!ordem.Contains(novo.Chave)) ordem.Add(novo.Chave);
        return l.OrderBy(x => ordem.IndexOf(x.Chave)).ToList();
    }
    static Proc InfoDe(uint pid)
    {
        Proc p; if (procs.TryGetValue(pid, out p)) return p; p = new Proc(); IntPtr ph = OpenProcess(0x1000, false, pid);
        if (ph != IntPtr.Zero)
        {
            try
            {
                var s = new StringBuilder(1024); int n = s.Capacity; if (QueryFullProcessImageName(ph, 0, s, ref n)) p.Exe = s.ToString();
                var a = new StringBuilder(260); uint m = 260; if (GetApplicationUserModelId(ph, ref m, a) == 0 && a.Length > 0) p.Aumid = a.ToString();
            }
            catch (Exception) { }
            finally { CloseHandle(ph); }
        }
        if (p.Exe != null) try { p.Desc = FileVersionInfo.GetVersionInfo(p.Exe).FileDescription; } catch (Exception) { }
        return procs[pid] = p;
    }
    // O nome que o próprio Windows dá ao app da janela (o mesmo que a barra do Windows usa para juntar janelas).
    static string AumidDe(IntPtr w)
    {
        string s; if (aumids.TryGetValue(w, out s)) return s; s = null; IPropriedades ps = null;
        try
        {
            Guid g = typeof(IPropriedades).GUID; if (SHGetPropertyStoreForWindow(w, ref g, out ps) == 0 && ps != null)
            {
                var k = new PKEY { Fmt = new Guid("9F4C2855-9F79-4B39-A8D0-E1D42DE1D5F3"), Id = 5 }; PROPVAR v;
                if (ps.GetValue(ref k, out v) == 0) { if (v.Tipo == 31 && v.P != IntPtr.Zero) s = Marshal.PtrToStringUni(v.P); PropVariantClear(ref v); }
            }
        }
        catch (Exception) { }
        finally { if (ps != null) Marshal.ReleaseComObject(ps); }
        if (string.IsNullOrEmpty(s)) s = null; aumids[w] = s; return s;
    }
    static readonly Dictionary<string, App> ligados = new Dictionary<string, App>();
    static App Liga(string id, Proc p)
    {
        string k = (id ?? "") + "|" + (p.Exe ?? "") + "|" + Cerebro.Apps.Count; App a; if (ligados.TryGetValue(k, out a)) return a;
        if (id != null) a = Cerebro.Apps.FirstOrDefault(x => string.Equals(x.Id, id, StringComparison.OrdinalIgnoreCase));
        if (a == null && p.Exe != null) { string f = "\\" + System.IO.Path.GetFileName(p.Exe); a = Cerebro.Apps.FirstOrDefault(x => x.Id.EndsWith(f, StringComparison.OrdinalIgnoreCase)); }
        if (a == null && !string.IsNullOrEmpty(p.Desc)) { string d = Cerebro.Limpa(p.Desc); a = Cerebro.Apps.FirstOrDefault(x => x.Norm == d); }
        return ligados[k] = a;
    }

    // ---------- montar a barrinha ----------
    class Item { public string Chave, Nome, Fonte; public App App; public bool Fixo, Aberto; public int Janelas; public IntPtr Uma; }
    readonly TextBlock relogioDoca = new TextBlock { Width = 78, VerticalAlignment = VerticalAlignment.Center, FontSize = 11, TextAlignment = TextAlignment.Center, Foreground = Brushes.White };
    void AtalhoDoca(string nomeBotao, string icone, string combo)
    {
        var b = new Button { Width = 34, Height = 40, Focusable = false, Template = Nua(), Cursor = Cursors.Hand, ToolTip = nomeBotao,
            Content = new TextBlock { FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"), Text = icone, FontSize = 15, Foreground = Brushes.White } };
        AutomationProperties.SetName(b, nomeBotao);
        b.Click += delegate { if (combo == "midia") { TeclaMidia(0xB3, 0, 0, UIntPtr.Zero); TeclaMidia(0xB3, 0, 2, UIntPtr.Zero); } else { if (combo=="ctrl+esc" || combo=="win+a" || combo=="win+n" || combo=="win+b") RecolheAgora(600); Maos.Atalho(combo); } };
        fila.Children.Add(b);
    }
    [DllImport("user32.dll", EntryPoint="keybd_event")] static extern void TeclaMidia(byte vk, byte scan, uint flags, UIntPtr extra);

    void Monta()
    {
        if (!Cerebro.AppsProntos.WaitOne(0)) return; var abertos = Abertos(); var itens = new List<Item>();
        foreach (string n in Apps())
        {
            App a = Cerebro.Apps.FirstOrDefault(x => x.Nome == n); if (a == null) continue; Grupo g = abertos.FirstOrDefault(x => x.App == a);
            itens.Add(new Item { Chave = "app:" + a.Nome, Nome = a.Nome, Fonte = "shell:AppsFolder\\" + a.Id, App = a, Fixo = true, Aberto = g != null, Janelas = g != null ? g.Janelas.Count : 0, Uma = g != null ? g.Janelas[0] : IntPtr.Zero });
        }
        int fixos = itens.Count;
        foreach (Grupo g in abertos.Where(x => x.App == null || !Apps().Contains(x.App.Nome)).Take(MaisAbertos)) itens.Add(new Item { Chave = g.Chave, Nome = g.Nome, Fonte = g.Fonte, App = g.App, Aberto = true, Janelas = g.Janelas.Count, Uma = g.Janelas[0] });
        relogioDoca.Text = DateTime.Now.ToString("HH:mm\ndd/MM/yyyy");
        int limite = Math.Max(1, (int)((SystemParameters.PrimaryScreenWidth - 332) / Casa));
        itens = itens.Take(limite).ToList();
        string k = string.Join("|", itens.Select(x => x.Chave + (x.Aberto ? "*" : "") + x.Janelas)); if (k == mostrados) { AjustaFundo(); return; } mostrados = k; fila.Children.Clear();
        AtalhoDoca("Iniciar", "\uE80A", "ctrl+esc");
        AtalhoDoca("Área de trabalho", "\uE80F", "win+d");
        AtalhoDoca("Explorador", "\uE8B7", "win+e");
        for (int i = 0; i < itens.Count; i++)
        {
            if (i == fixos && fixos > 0) fila.Children.Add(new Border { Width = 1, Height = 34, Margin = new Thickness(6, 0, 6, 0), Background = new SolidColorBrush(Color.FromArgb(0x40, 0xFF, 0xFF, 0xFF)), VerticalAlignment = VerticalAlignment.Center });
            fila.Children.Add(Botao(itens[i]));
        }
        AtalhoDoca("Reproduzir ou pausar", "\uE768", "midia");
        AtalhoDoca("Ícones da bandeja", "\uE70E", "win+b");
        AtalhoDoca("Som e rede", "\uE767", "win+a");
        // Como filho direto, o relógio é liberado por fila.Children.Clear() antes de ser reutilizado.
        fila.Children.Add(relogioDoca);
        AtalhoDoca("Notificações", "\uEA8F", "win+n");
        bool temSeparador = fixos > 0 && itens.Count > fixos; double w = itens.Count * Casa + (temSeparador ? 13 : 0) + Sobra + 316; pilula.Width = w;
        pilula.Visibility = Visibility.Visible; Width = Math.Max(260, w + 120); Left = (SystemParameters.PrimaryScreenWidth - Width) / 2; Top = SystemParameters.PrimaryScreenHeight - Height; AjustaFundo();
    }
    Button Botao(Item it)
    {
        var cresce = new ScaleTransform(1, 1); ImageSource fonte = Icone(it.Fonte); if (fonte == null && it.Uma != IntPtr.Zero) fonte = Telas.Icone(it.Uma);
        var i = new Image { Source = fonte, Width = 32, Height = 32, RenderTransform = cresce, RenderTransformOrigin = new Point(.5, .9) }; i.Clip = new RectangleGeometry(new Rect(0, 0, 32, 32), 8, 8); RenderOptions.SetBitmapScalingMode(i, BitmapScalingMode.HighQuality);
        var dentroBotao = new Grid();
        if (fonte != null) dentroBotao.Children.Add(i);
        else dentroBotao.Children.Add(new Border { Width=31, Height=31, CornerRadius=new CornerRadius(9), Background=Brushes.Transparent, Child=new TextBlock { Text=string.IsNullOrEmpty(it.Nome)?"•":it.Nome.Substring(0,1).ToUpperInvariant(), FontWeight=FontWeights.SemiBold, FontSize=16, Foreground=Brushes.White, VerticalAlignment=VerticalAlignment.Center, HorizontalAlignment=HorizontalAlignment.Center } });
        if (it.Aberto) dentroBotao.Children.Add(new System.Windows.Shapes.Ellipse { Width = 5, Height = 5, Fill = Creme, Opacity = .9, VerticalAlignment = VerticalAlignment.Bottom, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 0, 0, 4) });
        var b = new Button { Content = dentroBotao, Width = Casa, Height = Alto, Cursor = Cursors.Hand, Focusable = false, Template = Nua() }; AutomationProperties.SetName(b, it.Nome); dentroBotao.Width = Casa; dentroBotao.Height = Alto;
        Action<double> tam = v => { var d = new DoubleAnimation(v, TimeSpan.FromSeconds(.16)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } }; cresce.BeginAnimation(ScaleTransform.ScaleXProperty, d); cresce.BeginAnimation(ScaleTransform.ScaleYProperty, d); };
        b.MouseEnter += delegate { tam(1.16); MostraNome(b, it.Nome); }; b.MouseLeave += delegate { tam(1); nome.BeginAnimation(OpacityProperty, new DoubleAnimation(0, TimeSpan.FromSeconds(.12))); };
        b.Click += delegate { Clica(it); };
        var m = new ContextMenu();
        if (it.Fixo) Opcao(m, "Tirar da barrinha", delegate { Tira(it.App.Nome); mostrados = null; Monta(); });
        else if (it.App != null) Opcao(m, "Fixar na barrinha", delegate { Poe(it.App.Nome); mostrados = null; Monta(); });
        if (it.Aberto) Opcao(m, it.Janelas > 1 ? "Fechar as " + it.Janelas + " janelas" : "Fechar", delegate { Fecha(it.Chave); });
        if (m.Items.Count > 0) { FechaAoClicarFora(m); b.ContextMenu = m; }
        return b;
    }
    void MostraNome(Button b, string texto)
    {
        nome.Text = texto; nome.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity)); double meio = b.TransformToAncestor((Visual)Content).Transform(new Point(b.ActualWidth / 2, 0)).X, nw = nome.DesiredSize.Width;
        nome.Margin = new Thickness(Math.Max(4, Math.Min(Width - nw - 4, meio - nw / 2)), 0, 0, Alto + Folga + 8); nome.BeginAnimation(OpacityProperty, new DoubleAnimation(1, TimeSpan.FromSeconds(.12)));
    }
    static void Opcao(ContextMenu m, string texto, RoutedEventHandler faz) { var t = new MenuItem { Header = texto }; t.Click += faz; m.Items.Add(t); }

    // A barrinha nunca rouba o foco das suas janelas, por isso o Windows não avisa o menu quando você clica fora. Aqui ela mesma confere.
    void FechaAoClicarFora(ContextMenu m)
    {
        var t = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(50) }; bool soltou = false;
        t.Tick += delegate
        {
            bool apertado = (GetAsyncKeyState(1) & 0x8000) != 0 || (GetAsyncKeyState(2) & 0x8000) != 0 || (GetAsyncKeyState(4) & 0x8000) != 0;
            if (!apertado) soltou = true; else if (soltou && !m.IsMouseOver) m.IsOpen = false;
            if ((GetAsyncKeyState(0x1B) & 0x8000) != 0) m.IsOpen = false;
        };
        m.Opened += delegate { soltou = false; menuAberto = true; t.Start(); }; m.Closed += delegate { t.Stop(); menuAberto = false; };
    }

    // Clique: se o app não está aberto, abre. Se está, vai para a janela dele (com várias, alterna entre elas). Se já está na frente, minimiza, como a barra do Windows.
    void Clica(Item it)
    {
        Grupo g = Abertos().FirstOrDefault(x => x.Chave == it.Chave);
        if (g == null || g.Janelas.Count == 0) { if (it.App != null) try { Cerebro.Faz(new Acao { Tipo = "app", Alvo = it.App.Nome }); } catch (Exception) { } return; }
        IntPtr frente = GetForegroundWindow(); int i = g.Janelas.IndexOf(frente);
        if (i >= 0 && g.Janelas.Count == 1) { ShowWindow(frente, 6); return; }
        IntPtr w = i >= 0 ? g.Janelas[g.Janelas.Count - 1] : g.Janelas[0]; if (IsIconic(w)) ShowWindow(w, 9);
        if (!SetForegroundWindow(w)) { keybd_event(0x12, 0, 0, UIntPtr.Zero); keybd_event(0x12, 0, 2, UIntPtr.Zero); SetForegroundWindow(w); }
    }
    // Pede para as janelas do app fecharem, do jeito educado: se tiver algo sem salvar, o próprio programa pergunta.
    void Fecha(string chave) { Grupo g = Abertos().FirstOrDefault(x => x.Chave == chave); if (g == null) return; foreach (IntPtr w in g.Janelas) PostMessage(w, 0x10, IntPtr.Zero, IntPtr.Zero); }

    // A luminosidade local determina a opacidade. A cor vem do próprio fundo.
    static BitmapSource papel; static string papelDe;
    internal static string ChavePapel()
    {
        string arq = PapelDeParede(); DateTime quando = DateTime.MinValue;
        try { if (arq != null) quando = File.GetLastWriteTime(arq); } catch (Exception) { }
        return arq + "|" + quando.Ticks + "|" + Estilo() + "|" + GetSystemMetrics(0) + "x" + GetSystemMetrics(1);
    }
    void AjustaFundo()
    {
        if (cobre) { baseDoca.Background=FundoMesa.Padrao; fundoDe=null; return; }
        string k = ChavePapel() + "|" + pilula.Width; if (k == fundoDe) return; fundoDe = k;
        baseDoca.Background=FundoDesktop(new Rect((SystemParameters.PrimaryScreenWidth-pilula.Width)/2,SystemParameters.PrimaryScreenHeight-Folga-Alto,pilula.Width,Alto));

    }
    internal static Brush FundoDesktop(Rect area)
    {
        try
        {
            string arq=PapelDeParede();
            if (arq==null || SystemParameters.HighContrast || Estilo()==-1) return FundoMesa.Padrao;
            var amostra=Corte(arq,File.GetLastWriteTime(arq),area);
            return FundoMesa.Sobre(amostra);
        }
        catch (Exception) { return FundoMesa.Padrao; }
    }
    static BitmapSource Corte(string arq, DateTime quando,Rect area)
    {
        if (arq == null || area.IsEmpty) return null; string chave = arq + "|" + quando.Ticks;
        if (chave != papelDe) { papel = null; papelDe = chave; using (var s = File.OpenRead(arq)) { var f = BitmapFrame.Create(s, BitmapCreateOptions.IgnoreColorProfile, BitmapCacheOption.OnLoad); f.Freeze(); papel = f; } }
        if (papel == null) return null; int W = GetSystemMetrics(0), H = GetSystemMetrics(1), iw = papel.PixelWidth, ih = papel.PixelHeight, estilo = Estilo(); double k = W / SystemParameters.PrimaryScreenWidth;
        double sx, sy, ox, oy;
        if (estilo == 2) { sx = (double)W / iw; sy = (double)H / ih; ox = 0; oy = 0; }                                         // esticar
        else if (estilo == 10 || estilo == 22) { sx = sy = Math.Max((double)W / iw, (double)H / ih); ox = (W - iw * sx) / 2; oy = (H - ih * sy) / 2; } // preencher
        else if (estilo == 6) { sx = sy = Math.Min((double)W / iw, (double)H / ih); ox = (W - iw * sx) / 2; oy = (H - ih * sy) / 2; }               // ajustar
        else { sx = sy = 1; ox = (W - iw) / 2.0; oy = (H - ih) / 2.0; }                                                         // centralizar
        const int margem=0;
        double x=(area.X-margem)*k, y=(area.Y-margem)*k, lw=(area.Width+2*margem)*k, lh=(area.Height+2*margem)*k;
        int cw = Math.Min(iw, (int)Math.Round(lw / sx)), ch = Math.Min(ih, (int)Math.Round(lh / sy)); if (cw < 8 || ch < 8) return null;
        int cx = Math.Max(0, Math.Min(iw - cw, (int)Math.Round((x - ox) / sx))), cy = Math.Max(0, Math.Min(ih - ch, (int)Math.Round((y - oy) / sy))); // na borda da tela, desliza em vez de esticar
        var c = new CroppedBitmap(papel, new Int32Rect(cx, cy, cw, ch)); c.Freeze(); return c;
    }
    static string PapelDeParede() { var s = new StringBuilder(520); if (!SystemParametersInfo(0x73, 520, s, 0)) return null; string p = s.ToString(); return p.Length > 0 && File.Exists(p) ? p : null; }
    static int Estilo() { try { int e; if ((Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Control Panel\Desktop", "TileWallpaper", "0") as string) == "1") return -1; return int.TryParse(Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Control Panel\Desktop", "WallpaperStyle", "10") as string, out e) ? e : 10; } catch (Exception) { return 10; } }

    public static void Foto(string arq) { var d = new Doca(); d.Monta(); d.anda.Y = 0; var c = (FrameworkElement)d.Content; d.Content = null; c.Measure(new Size(d.Width, d.Height)); c.Arrange(new Rect(0, 0, d.Width, d.Height)); c.UpdateLayout(); var r = new RenderTargetBitmap((int)d.Width * 2, (int)d.Height * 2, 192, 192, PixelFormats.Pbgra32); var v = new DrawingVisual(); using (var x = v.RenderOpen()) { x.DrawRectangle(new SolidColorBrush(Color.FromRgb(120, 110, 95)), null, new Rect(0, 0, d.Width, d.Height)); } r.Render(v); r.Render(c); var e = new PngBitmapEncoder(); e.Frames.Add(BitmapFrame.Create(r)); using (var s = System.IO.File.Create(arq)) e.Save(s); }
    static ControlTemplate Nua() { var t = new ControlTemplate(typeof(Button)); var b = new FrameworkElementFactory(typeof(Border)); b.SetValue(Border.BackgroundProperty, new SolidColorBrush(Color.FromArgb(1, 0, 0, 0))); var c = new FrameworkElementFactory(typeof(ContentPresenter)); c.SetValue(HorizontalAlignmentProperty, HorizontalAlignment.Center); c.SetValue(VerticalAlignmentProperty, VerticalAlignment.Center); b.AppendChild(c); t.VisualTree = b; return t; }

    // ---------- aparecer e sair da frente ----------
    // A borda pertence ao Windows. Uma pausa logo acima chama a doca sem empilhar as barras.
    readonly Stopwatch tempoDoca = Stopwatch.StartNew();
    long bloqueadaAte, entrada = -1, manterAte, pedidoAte, inicioAte = -1;
    public void MostrarPorInstantes()
    {
        // Só um pedido explícito permite abrir acima da barra do Windows.
        pedidoAte = tempoDoca.ElapsedMilliseconds + 5000;
    }
    const double Recolhida = Alto + Folga + 30;
    static bool MenuDoSistema(string exe)
    {
        string nome = Path.GetFileNameWithoutExtension(exe ?? "");
        return nome.Equals("StartMenuExperienceHost", StringComparison.OrdinalIgnoreCase)
            || nome.Equals("SearchHost", StringComparison.OrdinalIgnoreCase)
            || nome.Equals("SearchApp", StringComparison.OrdinalIgnoreCase)
            || nome.Equals("ShellExperienceHost", StringComparison.OrdinalIgnoreCase);
    }
    static double AlturaBarraWindows(int largura, int altura, double escala)
    {
        IntPtr barra = FindWindow("Shell_TrayWnd", null); RET r;
        if (barra != IntPtr.Zero && IsWindowVisible(barra) && GetWindowRect(barra, out r)
            && r.L < largura/2 && r.R > largura/2 && r.B >= altura-2 && r.T < altura-4*escala) return (altura-r.T)/escala;
        return 0;
    }
    static bool MenuNaFrente()
    {
        uint pid; GetWindowThreadProcessId(GetForegroundWindow(), out pid);
        return pid != 0 && MenuDoSistema(InfoDe(pid).Exe);
    }
    void RecolheAgora(int pausa)
    {
        bloqueadaAte = tempoDoca.ElapsedMilliseconds + pausa;
        entrada = -1; manterAte = 0;
        if (alvo == Recolhida && anda.Y >= Recolhida) return;
        alvo = Recolhida;
        anda.BeginAnimation(TranslateTransform.YProperty, null);
        anda.Y = Recolhida;
        nome.BeginAnimation(OpacityProperty, null); nome.Opacity = 0;
    }
    bool Mostrar(long agora, bool ocupada, bool centro, double distancia)
    {
        if (agora < bloqueadaAte) return false;
        if (centro && distancia > 3 && distancia <= Alto + Folga)
        {
            if (entrada < 0) entrada = agora;
            if (agora - entrada >= 120) manterAte = agora + 650;
        }
        else entrada = -1;
        if (menuAberto || (alvo == 0 && centro && distancia >= 4 && distancia < Alto + Folga + 12))
            manterAte = agora + 650;
        return !ocupada || agora < manterAte || agora < pedidoAte || agora < inicioAte;
    }
    bool BloqueadaPeloWindows(long agora, double barra, bool borda, bool menu)
    {
        return borda || menu || (barra > 0 && agora >= pedidoAte);
    }
    void Olha()
    {
        int largura = GetSystemMetrics(0), altura = GetSystemMetrics(1);
        double escala = largura / SystemParameters.PrimaryScreenWidth;
        PONTO p; if (!GetCursorPos(out p)) return;
        double distancia = (altura - p.Y) / escala;
        bool borda = p.X >= 0 && p.X < largura && p.Y < altura && distancia <= 3;
        double barra = AlturaBarraWindows(largura, altura, escala);
        if (BloqueadaPeloWindows(tempoDoca.ElapsedMilliseconds, barra, borda, MenuNaFrente()) || (Some != null && Some()))
        {
            RecolheAgora(300); conta = 0; return;
        }
        if (tempoDoca.ElapsedMilliseconds < bloqueadaAte) return;
        if (conta++ % 16 == 0)
        {
            Monta();
            if (fila.Children.Count == 0) return;
            bool antes = cobre; cobre = barra > 0 || Coberta();
            if (antes != cobre) { fundoDe = null; AjustaFundo(); }
        }
        if (fila.Children.Count == 0) return;
        long agora = tempoDoca.ElapsedMilliseconds;
        if (inicioAte < 0) inicioAte = agora + 5000;
        double topo = SystemParameters.PrimaryScreenHeight - Height - barra;
        if (Top != topo) Top = topo;
        distancia -= barra;
        bool centro = Math.Abs(p.X - largura/2) < (pilula.Width/2 + 12)*escala;
        bool ver = Mostrar(agora, cobre || barra > 0, centro, distancia);
        if (barra > 0 && agora < pedidoAte) pedidoAte = Math.Max(pedidoAte, manterAte);
        double novo = ver ? 0 : Recolhida;
        if (alvo == novo) return;
        alvo = novo;
        anda.BeginAnimation(TranslateTransform.YProperty, new DoubleAnimation(novo, TimeSpan.FromSeconds(.2)) { EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut } });
    }
    int conta; bool cobre;
    bool Coberta()
    {
        double k = GetSystemMetrics(0) / SystemParameters.PrimaryScreenWidth; int larg = (int)(pilula.Width * k), x0 = (GetSystemMetrics(0) - larg) / 2, y0 = (int)(GetSystemMetrics(1) - (Alto + Folga) * k); uint eu = (uint)System.Diagnostics.Process.GetCurrentProcess().Id; bool sim = false;
        EnumWindows((w, z) => { if (!IsWindowVisible(w) || IsIconic(w)) return true; uint pid; GetWindowThreadProcessId(w, out pid); if (pid == eu || (GetWindowLong(w, -20) & 0x80) != 0) return true; int esc; if (DwmGetWindowAttribute(w, 14, out esc, 4) == 0 && esc != 0) return true; var c = new StringBuilder(64); GetClassName(w, c, 64); string n = c.ToString(); if (n == "Progman" || n == "WorkerW" || n == "Shell_TrayWnd" || n == "Shell_SecondaryTrayWnd") return true; RET r; GetWindowRect(w, out r); if (r.R > x0 && r.L < x0 + larg && r.B > y0 + 6 && r.T < GetSystemMetrics(1)) { sim = true; return false; } return true; }, IntPtr.Zero); return sim;
    }

    // ---------- a barra do Windows ----------
    // Liga o "ocultar automaticamente" do próprio Windows e guarda como estava, para devolver quando a Íris fechar.
    static bool mexi; static readonly bool teste = Environment.GetEnvironmentVariable("IRIS_SEM_BARRA") != null;
    static APPBAR Dados() { return new APPBAR { Tam = Marshal.SizeOf(typeof(APPBAR)), H = FindWindow("Shell_TrayWnd", null) }; }
    public static bool Oculta { get { var d = Dados(); return ((int)SHAppBarMessage(4, ref d) & 1) != 0; } }
    static void Poe(bool oculta) { var d = Dados(); d.L = (IntPtr)(oculta ? 1 : 0); SHAppBarMessage(10, ref d); }
    public static void Esconde() { if (teste || Cerebro.Dados.BarraDoWindows) return; if (!Oculta) { Cerebro.Dados.EscondiABarra = true; Cerebro.Salva(); Poe(true); } mexi = Cerebro.Dados.EscondiABarra; }
    public static void Devolve() { if (!mexi || teste) return; Poe(false); mexi = false; Cerebro.Dados.EscondiABarra = false; Cerebro.Salva(); }
    public static void Troca() { Cerebro.Dados.BarraDoWindows = !Cerebro.Dados.BarraDoWindows; Cerebro.Salva(); if (Cerebro.Dados.BarraDoWindows) { mexi = true; Devolve(); } else Esconde(); }

    // ---------- ícone grande do app, com transparência ----------
    // "fonte" é shell:AppsFolder\<id do app> ou o caminho do programa (.exe).
    static ImageSource Icone(string fonte)
    {
        ImageSource s; if (string.IsNullOrEmpty(fonte)) return null; if (icones.TryGetValue(fonte, out s)) return s; IntPtr bmp = IntPtr.Zero;
        try
        {
            Guid g = typeof(IFabrica).GUID; IFabrica f; SHCreateItemFromParsingName(fonte, IntPtr.Zero, ref g, out f); if (f.Imagem(new TAM { X = 128, Y = 128 }, 4, out bmp) != 0) return null; DIB d; if (GetObject(bmp, Marshal.SizeOf(typeof(DIB)), out d) == 0 || d.Bits == IntPtr.Zero || d.Bpp != 32) return null;
            int passo = d.Passo, alt = Math.Abs(d.Alto); var b = new byte[passo * alt]; Marshal.Copy(d.Bits, b, 0, b.Length); if (d.Alto2 > 0) { var v = new byte[b.Length]; for (int y = 0; y < alt; y++) Buffer.BlockCopy(b, y * passo, v, (alt - 1 - y) * passo, passo); b = v; }
            int opacos = 0, brancos = 0;
            for (int i = 0; i + 3 < b.Length; i += 4) if (b[i+3] > 128) { opacos++; if (b[i]>232 && b[i+1]>232 && b[i+2]>232) brancos++; }
            if (opacos == 0 || (fonte.StartsWith("shell:") && brancos > opacos*.92)) return icones[fonte] = null;
            var r = BitmapSource.Create(d.Larg, alt, 96, 96, PixelFormats.Pbgra32, null, b, passo); r.Freeze(); return icones[fonte] = r;
        }
        catch (Exception) { return null; } finally { if (bmp != IntPtr.Zero) DeleteObject(bmp); }
    }
    [ComImport, Guid("bcc18b79-ba16-442f-80c4-8a59c30c463b"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IFabrica { [PreserveSig] int Imagem(TAM t, int f, out IntPtr b); }
    [ComImport, Guid("886D8EEB-8CF2-4446-8D02-CDBA1DBDCF99"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] interface IPropriedades { [PreserveSig] int GetCount(out uint n); [PreserveSig] int GetAt(uint i, out PKEY k); [PreserveSig] int GetValue(ref PKEY k, out PROPVAR v); [PreserveSig] int SetValue(ref PKEY k, ref PROPVAR v); [PreserveSig] int Commit(); }
    [StructLayout(LayoutKind.Sequential)] struct PKEY { public Guid Fmt; public uint Id; }
    [StructLayout(LayoutKind.Sequential)] struct PROPVAR { public ushort Tipo, R1, R2, R3; public IntPtr P, P2; }
    [StructLayout(LayoutKind.Sequential)] struct TAM { public int X, Y; } [StructLayout(LayoutKind.Sequential)] struct PONTO { public int X, Y; } [StructLayout(LayoutKind.Sequential)] struct RET { public int L, T, R, B; }
    [StructLayout(LayoutKind.Sequential)] struct APPBAR { public int Tam; public IntPtr H; public int M, E; public RET R; public IntPtr L; }
    [StructLayout(LayoutKind.Sequential)] struct DIB { public int Tipo, Larg, Alto, Passo; public short Planos, Bpp; public IntPtr Bits; public int Tam2, Larg2, Alto2; public short P2, B2; public int C, S, X, Y, U, I, M1, M2, M3; public IntPtr Sec; public int Des; }
    delegate bool Cada(IntPtr h, IntPtr l);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode, PreserveSig = false)] static extern void SHCreateItemFromParsingName(string n, IntPtr b, ref Guid g, out IFabrica f);
    [DllImport("shell32.dll")] static extern int SHGetPropertyStoreForWindow(IntPtr h, ref Guid g, out IPropriedades p);
    [DllImport("ole32.dll")] static extern int PropVariantClear(ref PROPVAR v);
    [DllImport("shell32.dll")] static extern IntPtr SHAppBarMessage(int m, ref APPBAR d);
    [DllImport("gdi32.dll")] static extern int GetObject(IntPtr o, int t, out DIB d);
    [DllImport("gdi32.dll")] static extern bool DeleteObject(IntPtr o);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out int v, int n);
    [DllImport("kernel32.dll")] static extern IntPtr OpenProcess(uint a, bool herda, uint pid);
    [DllImport("kernel32.dll")] static extern bool CloseHandle(IntPtr h);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern bool QueryFullProcessImageName(IntPtr h, int f, StringBuilder s, ref int n);
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern int GetApplicationUserModelId(IntPtr h, ref uint n, StringBuilder s);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern bool SystemParametersInfo(uint a, uint n, StringBuilder s, uint f);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern IntPtr FindWindow(string c, string t);
    [DllImport("user32.dll")] static extern bool EnumWindows(Cada c, IntPtr l);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RET r);
    [DllImport("user32.dll")] static extern bool GetCursorPos(out PONTO p);
    [DllImport("user32.dll")] static extern int GetSystemMetrics(int i);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
    [DllImport("user32.dll")] static extern IntPtr GetWindow(IntPtr h, uint q);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowTextLength(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int n);
    [DllImport("user32.dll")] static extern bool PostMessage(IntPtr h, uint m, IntPtr w, IntPtr l);
    [DllImport("user32.dll")] static extern short GetAsyncKeyState(int k);
    [DllImport("user32.dll")] static extern void keybd_event(byte k, byte s, uint f, UIntPtr e);
}
