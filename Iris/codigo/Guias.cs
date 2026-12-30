// As guias do painel, por assunto. Clicar abre o conteúdo embaixo; clicar de novo fecha.
// Aqui: Clima (7 dias) e PC (o computador agora, e quanto a própria Íris gasta). As outras abas ficam em Painel.cs.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Threading;

public partial class Iris
{
    static readonly string[] Guias = { "Meu dia", "Lembretes", "Vídeos", "Música", "Aprendi", "Clima", "Desempenho" };
    static readonly string[] GuiaIcone = { "\uE787", "\uEA8F", "\uE714", "\uE8D6", "\uE734", "\uE753", "\uE9D9" };
    string guiaAberta; DispatcherTimer guiaRelogio; Border guia; StackPanel guiasBotoes;
    static readonly Brush ouro = (Brush)new BrushConverter().ConvertFromString("#DCCAA6"), brasa = (Brush)new BrushConverter().ConvertFromString("#CC6238"), trilhoCor = (Brush)new BrushConverter().ConvertFromString("#33ECCA8A"), escuro = (Brush)new BrushConverter().ConvertFromString("#17100A"), fundoBotao = (Brush)new BrushConverter().ConvertFromString("#1FF6DAA4");
    static readonly CultureInfo ptBR = new CultureInfo("pt-BR");

    void MontaGuias()
    {
        guiasBotoes = sugestoes; guia = N<Border>("guia"); sugestoes.Children.Clear();
        for (int i = 0; i < Guias.Length; i++)
        {
            string g = Guias[i]; var c = new StackPanel { Orientation = Orientation.Horizontal };
            c.Children.Add(new TextBlock { Text = GuiaIcone[i], FontFamily = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"), FontSize = 13, VerticalAlignment = VerticalAlignment.Center, Margin = new Thickness(0, 1, 7, 0) });
            c.Children.Add(new TextBlock { Text = g == "Desempenho" ? "PC" : g, VerticalAlignment = VerticalAlignment.Center });
            var b = new Button { Content = c, Margin = new Thickness(0, 0, 7, 0), Padding = new Thickness(12, 8, 12, 8), FontSize = 13.5, Tag = g }; b.Click += delegate { AbreGuia(guiaAberta == g ? null : g); }; sugestoes.Children.Add(b);
        }
    }
    void AbreGuia(string g)
    {
        if (guiaRelogio != null) { guiaRelogio.Stop(); guiaRelogio = null; } MarcaGuia(g);
        if (g == null) { guia.Child = null; guia.Visibility = Visibility.Collapsed; Desenha(); return; }
        guia.Visibility = Visibility.Visible;
        if (g == "Desempenho") { Desempenho(); guiaRelogio = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) }; guiaRelogio.Tick += delegate { if (guiaAberta == "Desempenho" && Modo == "aberta") Desempenho(); else { guiaRelogio.Stop(); } }; guiaRelogio.Start(); }
        else if (g == "Clima") Clima();
        else if (g == "Música") MusicaGuia(); else if (g == "Vídeos") VideosGuia("", false); else if (g == "Lembretes") LembretesGuia(); else if (g == "Aprendi") AprendiGuia(); else MeuDia(); // Painel.cs
        Desenha();
    }
    void MarcaGuia(string g)
    {
        guiaAberta = g; N<FrameworkElement>("rodape").Visibility = V(g != "Vídeos" && g != "Aprendi" && g != "Lembretes"); /* abas grandes usam o lugar da fileira de baixo */ if (g != null) guia.Visibility = Visibility.Visible;
        foreach (Button b in guiasBotoes.Children.OfType<Button>()) { bool sel = (string)b.Tag == g; b.Background = sel ? brasa : fundoBotao; b.Foreground = sel ? escuro : (Brush)new BrushConverter().ConvertFromString("#F8EDD6"); }
    }
    // ---------- Desempenho ----------
    async void Desempenho()
    {
        var m = await Task.Run(() => Medidas.Agora()); if (guiaAberta != "Desempenho") return; MostraDesempenho(m);
    }
    void MostraDesempenho(Medidas m)
    {
        var g = new Grid(); for (int i = 0; i < 3; i++) g.ColumnDefinitions.Add(new ColumnDefinition()); g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.3, GridUnitType.Star) });
        Barra(g, 0, "Processador", m.Cpu, Environment.ProcessorCount + " núcleos, uso agora");
        Barra(g, 1, "Memória", m.Mem, m.MemUsada + " de " + m.MemTotal);
        Barra(g, 2, "Disco", m.Disco, m.DiscoLivre + " livres");
        var info = new StackPanel { Margin = new Thickness(18, 0, 0, 0) }; Grid.SetColumn(info, 3);
        info.Children.Add(new TextBlock { Text = (m.Cpu < 70 && m.Mem < 85 ? "Está tranquilo." : "Está puxado."), FontWeight = FontWeights.SemiBold });
        info.Children.Add(new TextBlock { Text = "A Íris usa " + m.Iris + (m.Cerebro != "" ? " (a IA e o ouvido ligados: mais " + m.Cerebro + ")" : " (a IA e o ouvido dormindo)"), Foreground = ouro, FontSize = 12.5, Margin = new Thickness(0, 4, 0, 0), TextWrapping = TextWrapping.Wrap });
        if (m.Pesados != "") info.Children.Add(new TextBlock { Text = "Mais pesados: " + m.Pesados, Foreground = ouro, FontSize = 12.5, Margin = new Thickness(0, 4, 0, 0), TextWrapping = TextWrapping.Wrap });
        g.Children.Add(info); guia.Child = g; if (Modo == "aberta") Desenha();
    }
    void Barra(Grid g, int col, string nome, int pct, string valor)
    {
        var s = new StackPanel { Margin = new Thickness(col == 0 ? 0 : 18, 0, 0, 0) }; Grid.SetColumn(s, col);
        var topo = new DockPanel(); var v = new TextBlock { Text = pct + "%", FontFamily = new FontFamily("Newsreader, Georgia"), FontSize = 17 }; DockPanel.SetDock(v, Dock.Right); topo.Children.Add(v); topo.Children.Add(new TextBlock { Text = nome, FontWeight = FontWeights.SemiBold, VerticalAlignment = VerticalAlignment.Center });
        s.Children.Add(topo);
        var t = new Grid { Height = 4, Margin = new Thickness(0, 8, 0, 0) }; t.Children.Add(new Border { Background = trilhoCor, CornerRadius = new CornerRadius(2) });
        var cheio = new Border { Background = pct >= 85 ? brasa : (Brush)new BrushConverter().ConvertFromString("#E0AE5A"), CornerRadius = new CornerRadius(2), HorizontalAlignment = HorizontalAlignment.Left };
        t.SizeChanged += delegate { cheio.Width = t.ActualWidth * Math.Max(0, Math.Min(100, pct)) / 100.0; }; t.Children.Add(cheio); s.Children.Add(t);
        s.Children.Add(new TextBlock { Text = valor, Foreground = ouro, FontSize = 12.5, Margin = new Thickness(0, 6, 0, 0) });
        g.Children.Add(s);
    }

    // ---------- Clima: os próximos 7 dias ----------
    async void Clima()
    {
        if (string.IsNullOrEmpty(Cerebro.Dados.Cidade)) { guia.Child = new TextBlock { Text = "Ainda não sei sua cidade. Diga “usa minha localização” ou “minha cidade é…”.", Foreground = ouro }; return; }
        guia.Child = new TextBlock { Text = "Buscando a previsão de " + Cerebro.Dados.Cidade + "…", Foreground = ouro };
        List<Dia> l = await Task.Run(() => { try { return Tempo.Semana(); } catch (Exception) { return null; } }); if (guiaAberta != "Clima") return;
        if (l == null || l.Count == 0) { guia.Child = new TextBlock { Text = "A previsão não respondeu agora. Tenta de novo daqui a pouco.", Foreground = ouro }; return; }
        MostraClima(l);
    }
    void MostraClima(List<Dia> l)
    {
        var p = new StackPanel(); p.Children.Add(new TextBlock { Text = "Próximos 7 dias em " + Cerebro.Dados.Cidade, FontWeight = FontWeights.SemiBold, Margin = new Thickness(2, 0, 0, 10) });
        var u = new UniformGrid { Rows = 1 };
        foreach (Dia d in l)
        {
            var c = new StackPanel { HorizontalAlignment = HorizontalAlignment.Center, ToolTip = d.Ceu };
            string nome = d.Data.Date == DateTime.Today ? "Hoje" : d.Data.Date == DateTime.Today.AddDays(1) ? "Amanhã" : ptBR.TextInfo.ToTitleCase(d.Data.ToString("ddd", ptBR).TrimEnd('.'));
            c.Children.Add(new TextBlock { Text = nome, HorizontalAlignment = HorizontalAlignment.Center, FontWeight = FontWeights.SemiBold, FontSize = 13 });
            c.Children.Add(new TextBlock { Text = d.Icone, FontFamily = new FontFamily(d.Icone == "\u2602" ? "Segoe UI Symbol" : "Segoe Fluent Icons, Segoe MDL2 Assets"), FontSize = 20, Foreground = (Brush)new BrushConverter().ConvertFromString("#E0AE5A"), HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 6, 0, 4) });
            c.Children.Add(new TextBlock { Text = d.Max + "°  " + d.Min + "°", HorizontalAlignment = HorizontalAlignment.Center });
            c.Children.Add(new TextBlock { Text = d.Chuva > 0 ? "chuva " + d.Chuva + "%" : "sem chuva", Foreground = d.Chuva >= 60 ? brasa : ouro, FontSize = 12, HorizontalAlignment = HorizontalAlignment.Center, Margin = new Thickness(0, 2, 0, 0) });
            u.Children.Add(c);
        }
        p.Children.Add(u); guia.Child = p; if (Modo == "aberta") Desenha();
    }
}

public class Dia { public DateTime Data; public int Max, Min, Chuva, Codigo; public string Ceu { get { return Tempo.Nome(Codigo); } } public string Icone { get { int k = Codigo; return k <= 1 ? "\uE706" : k <= 3 ? "\uE753" : k <= 48 ? "\uE753" : k >= 95 ? "\uE945" : "\u2602"; } } }

// O computador agora: processador, memória, disco, quanto a Íris gasta e os programas mais pesados.
public class Medidas
{
    public int Cpu, Mem, Disco; public string MemUsada, MemTotal, DiscoLivre, Iris, Cerebro = "", Pesados = "";
    [StructLayout(LayoutKind.Sequential)] struct MEMORIA { public uint Tam, Uso; public ulong Total, Livre, C, D, E, F, G; }
    [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx(ref MEMORIA m);
    [DllImport("kernel32.dll")] static extern bool GetSystemTimes(out long o, out long k, out long u);
    static long o0, k0, u0; static readonly object trava = new object();
    static string Tam(double b) { return b >= 1073741824 ? (b / 1073741824.0).ToString("0.0", new CultureInfo("pt-BR")) + " GB" : Math.Max(1, (long)(b / 1048576)) + " MB"; }
    public static Medidas Agora()
    {
        var r = new Medidas();
        lock (trava)
        {
            long o, k, u; GetSystemTimes(out o, out k, out u);
            if (k0 == 0) { o0 = o; k0 = k; u0 = u; System.Threading.Thread.Sleep(600); GetSystemTimes(out o, out k, out u); }
            double tudo = (k - k0) + (u - u0); r.Cpu = tudo <= 0 ? 0 : (int)Math.Round(100 * (tudo - (o - o0)) / tudo); r.Cpu = Math.Max(0, Math.Min(100, r.Cpu)); o0 = o; k0 = k; u0 = u;
        }
        var m = new MEMORIA { Tam = 64 }; GlobalMemoryStatusEx(ref m); r.Mem = (int)m.Uso; r.MemTotal = Tam(m.Total); r.MemUsada = Tam(m.Total - m.Livre);
        try { var d = new System.IO.DriveInfo(System.IO.Path.GetPathRoot(Environment.SystemDirectory)); r.Disco = (int)Math.Round(100.0 * (d.TotalSize - d.AvailableFreeSpace) / d.TotalSize); r.DiscoLivre = Tam(d.AvailableFreeSpace); } catch (Exception) { r.DiscoLivre = "?"; }
        var eu = Process.GetCurrentProcess(); eu.Refresh(); r.Iris = Tam(eu.PrivateMemorySize64);
        long cab = 0; foreach (var p in Motor.Ligados()) try { p.Refresh(); cab += p.PrivateMemorySize64; } catch (Exception) { } if (cab > 0) r.Cerebro = Tam(cab);
        try
        {
            var g = Process.GetProcesses().Select(p => { try { return new { N = p.ProcessName, M = p.WorkingSet64 }; } catch (Exception) { return null; } }).Where(x => x != null && x.N != "Idle" && x.N != "System" && x.N != "Memory Compression" && x.N != "Registry")
                .GroupBy(x => x.N, StringComparer.OrdinalIgnoreCase).Select(x => new { N = x.Key, M = x.Sum(y => y.M) }).OrderByDescending(x => x.M).Take(3);
            r.Pesados = string.Join(", ", g.Select(x => Bonito(x.N) + " " + Tam(x.M)));
        }
        catch (Exception) { }
        return r;
    }
    static string Bonito(string n)
    {
        switch (n.ToLowerInvariant()) { case "chrome": return "Chrome"; case "msedge": return "Edge"; case "msedgewebview2": return "Edge (apps)"; case "claude": return "Claude"; case "spotify": return "Spotify"; case "iris": return "Íris"; case "llama-server": return "IA da Íris"; case "python": return "Python"; case "explorer": return "Explorador"; case "code": return "VS Code"; case "dwm": return "Janelas do Windows"; case "blender": return "Blender"; default: return n.Length > 0 ? char.ToUpper(n[0]) + n.Substring(1) : n; }
    }
}
