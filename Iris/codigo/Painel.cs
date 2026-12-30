// As abas do painel que trabalham para ele: Meu dia, Lembretes, Vídeos, Música e Aprendi (gostos e o que ele ensinou).
// Tudo aqui também funciona falando; o painel só mostra e deixa ajustar com o mouse.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

public partial class Iris
{
    static Brush Cor(string c) { return (Brush)new BrushConverter().ConvertFromString(c); }
    static readonly Brush tinta = Cor("#F8EDD6"), ambar = Cor("#E0AE5A"), linhaCor = Cor("#33ECCA8A"), fundoCampo = Cor("#1FF6DAA4"), apagado = Cor("#B5A585");
    static readonly FontFamily icones = new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets"), serifa = new FontFamily("Newsreader, Georgia");

    // ---------- peças ----------
    static TextBlock Txt(string t, double tam = 14, Brush cor = null, bool forte = false) { return new TextBlock { Text = t, FontSize = tam, Foreground = cor ?? tinta, FontWeight = forte ? FontWeights.SemiBold : FontWeights.Normal, TextTrimming = TextTrimming.CharacterEllipsis, VerticalAlignment = VerticalAlignment.Center }; }
    static TextBlock Nota(string t) { return new TextBlock { Text = t, FontSize = 12.5, Foreground = ouro, TextWrapping = TextWrapping.Wrap, Margin = new Thickness(2, 6, 0, 0) }; }
    static TextBlock Cabeca(string t) { var x = Txt(t, 14, null, true); x.Margin = new Thickness(2, 0, 0, 8); return x; }
    // Botãozinho só com ícone. O nome fica na dica e para o leitor de tela.
    static Button Icone(string glifo, string dica, Action f, double lado = 26, Brush cor = null)
    {
        var b = new Button { Content = new TextBlock { Text = glifo, FontFamily = icones, FontSize = lado * .46 }, Width = lado, Height = lado, Padding = new Thickness(0), ToolTip = dica, Foreground = cor ?? ouro, Background = Brushes.Transparent, BorderBrush = Brushes.Transparent, VerticalAlignment = VerticalAlignment.Center };
        System.Windows.Automation.AutomationProperties.SetName(b, dica); b.Click += (s, e) => { e.Handled = true; f(); }; return b;
    }
    static Button Bt(string t, Action f, bool forte = false) { var b = new Button { Content = t, FontSize = 13, Padding = new Thickness(12, 6, 12, 6), Margin = new Thickness(0, 0, 7, 7) }; if (forte) { b.Background = brasa; b.Foreground = escuro; b.FontWeight = FontWeights.SemiBold; } b.Click += delegate { f(); }; return b; }
    // Um gosto na lista: o nome e um × para tirar.
    static Border Etiqueta(string t, bool gosta, Action tira)
    {
        var p = new StackPanel { Orientation = Orientation.Horizontal }; var n = Txt(t, 13, gosta ? tinta : ouro); n.MaxWidth = 140; if (!gosta) n.TextDecorations = TextDecorations.Strikethrough; p.Children.Add(n); p.Children.Add(Icone("\uE711", "Tirar " + t, tira, 20));
        return new Border { Child = p, CornerRadius = new CornerRadius(14), Background = gosta ? fundoCampo : Brushes.Transparent, BorderBrush = linhaCor, BorderThickness = new Thickness(1), Padding = new Thickness(11, 3, 4, 3), Margin = new Thickness(0, 0, 6, 6), ToolTip = t };
    }
    Border Campo(string dica, Action<string> envia, out TextBox caixa)
    {
        var t = new TextBox { Background = Brushes.Transparent, Foreground = tinta, CaretBrush = brasa, BorderThickness = new Thickness(0), FontSize = 13.5, VerticalContentAlignment = VerticalAlignment.Center, MaxLength = 160, Margin = new Thickness(10, 0, 6, 0) }; var d = Txt(dica, 13.5, apagado); d.Margin = new Thickness(13, 0, 6, 0); d.IsHitTestVisible = false;
        System.Windows.Automation.AutomationProperties.SetName(t, dica); t.TextChanged += delegate { d.Visibility = t.Text == "" ? Visibility.Visible : Visibility.Collapsed; if (t.Text != "") { abertaPelaVoz = false; if (escutando) Cala(); } }; /* está digitando: não ouve nem fecha sozinho */ t.PreviewKeyDown += (s, e) => { if (e.Key == Key.Enter) { e.Handled = true; string x = t.Text.Trim(); if (x != "") envia(x); } };
        var g = new Grid(); g.Children.Add(d); g.Children.Add(t); caixa = t; return new Border { Child = g, Height = 34, CornerRadius = new CornerRadius(17), Background = fundoCampo, BorderBrush = linhaCor, BorderThickness = new Thickness(1) };
    }
    static Grid Colunas(params double[] w) { var g = new Grid(); foreach (double x in w) g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(x, GridUnitType.Star) }); return g; }
    static StackPanel Coluna(Grid g, int i) { var s = new StackPanel { Margin = new Thickness(i == 0 ? 0 : 18, 0, 0, 0) }; Grid.SetColumn(s, i); g.Children.Add(s); return s; }
    // Conteúdo da aba: rola se não couber.
    void PoeGuia(UIElement x, double altura) { guia.Child = new ScrollViewer { Content = x, MaxHeight = altura, VerticalScrollBarVisibility = ScrollBarVisibility.Auto, HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled, Focusable = false, Padding = new Thickness(0, 0, 4, 0), Margin = new Thickness(0, 0, -8, 0) }; if (Modo == "aberta") Desenha(); }
    void Recado(string t) { Fala(t); Desenha(); }

    // ---------- Meu dia ----------
    void MeuDia()
    {
        var g = Colunas(1.15, 1, 1); var a = Coluna(g, 0); a.Children.Add(Cabeca("Próximos lembretes")); var l = Agenda.Proximos().Take(3).ToList();
        if (l.Count == 0) a.Children.Add(Nota("Nada marcado. Diga “me lembra amanhã às 9 de ligar para o médico”.")); foreach (var x in l) a.Children.Add(Lembra1(x, false, () => MeuDia()));
        var ver = Bt(l.Count == 0 ? "Criar lembrete" : "Ver todos", () => AbreGuia("Lembretes")); ver.HorizontalAlignment = HorizontalAlignment.Left; ver.Margin = new Thickness(0, 8, 0, 0); a.Children.Add(ver);
        var b = Coluna(g, 1); b.Children.Add(Cabeca("Para ouvir agora")); var w = new WrapPanel(); var m = Gostos.ParaOuvir(4); foreach (string s in m) { string q = s; w.Children.Add(Bt(q, () => TocaIsto(q))); }
        if (m.Count == 0) foreach (string s in new[] { "Lo-fi", "Animada", "Calma" }) { string q = s; w.Children.Add(Bt(q, () => TocaIsto(q))); } b.Children.Add(w); if (m.Count == 0) b.Children.Add(Nota("Ainda estou conhecendo seu gosto. Marque o que você curte na aba Música."));
        var c = Coluna(g, 2); c.Children.Add(Cabeca("Rápidos")); var r = new WrapPanel(); r.Children.Add(Bt(foco ? "Parar o foco" : "Foco de " + Cerebro.Dados.MinutosDeFoco + " min", () => { string p = foco ? "para o foco" : "foco " + Cerebro.Dados.MinutosDeFoco; AbreGuia(null); PedeAqui(p); })); r.Children.Add(Bt("Vídeos para mim", () => AbreGuia("Vídeos"))); r.Children.Add(Bt("Resumo do dia", () => PedeAqui("resumo do dia"))); c.Children.Add(r);
        PoeGuia(g, 200);
    }
    void PedeAqui(string p) { porVoz = false; Pede(p); }
    void TocaIsto(string q) { PedeAqui("toca " + (Gostos.EhEstilo(q) || q == "Animada" || q == "Calma" ? "música " + q.ToLower() : q)); }

    // ---------- Lembretes ----------
    static string QuandoCurto(Lembrete x) { DateTime d = Agenda.Data(x.Quando); int k = (d.Date - DateTime.Today).Days; string s = k < 0 ? "passou, " + d.ToString("dd/MM") : k == 0 ? "hoje" : k == 1 ? "amanhã" : k < 7 ? d.ToString("dddd", ptBR).Replace("-feira", "") : d.ToString("d 'de' MMM", ptBR).TrimEnd('.'); return (x.Prazo ? "até " : "") + s + (x.TemHora ? ", " + d.ToString("HH:mm") : ""); }
    UIElement Lembra1(Lembrete x, bool mexe, Action refaz)
    {
        var p = new DockPanel { Margin = new Thickness(0, 0, 0, 4), LastChildFill = true, Background = Brushes.Transparent }; var feito = Icone("\uE73E", "Já fiz: " + (x.Texto == "" ? "aviso" : x.Texto), () => { Agenda.Apaga(x); refaz(); }, 24, ambar); feito.BorderBrush = Cor("#66ECCA8A"); var marca = (UIElement)feito.Content; marca.Opacity = 0; feito.MouseEnter += delegate { marca.Opacity = 1; }; feito.MouseLeave += delegate { marca.Opacity = 0; }; feito.Margin = new Thickness(0, 0, 9, 0); DockPanel.SetDock(feito, Dock.Left); p.Children.Add(feito);
        if (mexe) { var ad = new Button { Content = "+1 hora", FontSize = 12, Padding = new Thickness(9, 3, 9, 3), Margin = new Thickness(6, 0, 0, 0), ToolTip = "Adiar uma hora" }; ad.Click += delegate { Agenda.Adia(x, 60); refaz(); }; DockPanel.SetDock(ad, Dock.Right); var am = new Button { Content = "+1 dia", FontSize = 12, Padding = new Thickness(9, 3, 9, 3), Margin = new Thickness(6, 0, 0, 0), ToolTip = "Adiar um dia" }; am.Click += delegate { Agenda.Adia(x, 1440); refaz(); }; DockPanel.SetDock(am, Dock.Right); p.Children.Add(am); p.Children.Add(ad); }
        var s = new StackPanel(); string t = x.Texto == "" ? "Aviso" : char.ToUpper(x.Texto[0]) + x.Texto.Substring(1); var n = Txt(t, 13.5); n.ToolTip = t; s.Children.Add(n); bool passou = Agenda.Data(x.Quando) < DateTime.Now; s.Children.Add(Txt(QuandoCurto(x), 12, passou ? brasa : ouro)); p.Children.Add(s); return p;
    }
    void LembretesGuia(string resto = "", string erro = null)
    {
        var g = Colunas(1.55, 1); var a = Coluna(g, 0); TextBox cx = null;
        Action<string> guarda = t => { string r = Agenda.Novo(t); if (r.StartsWith("!")) LembretesGuia(t, r.Substring(1)); else { LembretesGuia(); Recado(r); } };
        var linha = new DockPanel(); var ok = Bt("Guardar", () => { if (cx.Text.Trim() != "") guarda(cx.Text.Trim()); }, true); ok.Margin = new Thickness(8, 0, 0, 0); DockPanel.SetDock(ok, Dock.Right); linha.Children.Add(ok); linha.Children.Add(Campo("Ex.: ligar para o médico amanhã às 9", guarda, out cx)); a.Children.Add(linha); cx.Text = resto; cx.CaretIndex = resto.Length;
        var w = new WrapPanel { Margin = new Thickness(0, 8, 0, 4) }; foreach (string q in new[] { "em 10 minutos", "em 1 hora", "hoje às 20h", "amanhã às 9h" }) { string k = q; w.Children.Add(Bt(char.ToUpper(k[0]) + k.Substring(1), () => { string t = Agenda.SemData(cx.Text); if (t == "") { cx.Text = ""; Dica(cx); return; } guarda(t + " " + k); })); } a.Children.Add(w); if (erro != null) { var e = Nota(erro); e.Foreground = ambar; e.Margin = new Thickness(2, 0, 0, 6); a.Children.Add(e); }
        var l = Agenda.Proximos(); if (l.Count == 0) a.Children.Add(Nota("Nenhum lembrete ainda. Escreva em cima, ou diga “me lembra em 20 minutos de tirar o bolo”.")); string grupo = null;
        foreach (var x in l)
        {
            int k = (Agenda.Data(x.Quando).Date - DateTime.Today).Days; string gr = k < 0 ? "Atrasados" : k == 0 ? "Hoje" : k == 1 ? "Amanhã" : k < 7 ? "Esta semana" : "Mais para frente"; if (gr != grupo) { grupo = gr; var h2 = Txt(gr, 12.5, ambar, true); h2.Margin = new Thickness(2, 6, 0, 6); a.Children.Add(h2); } a.Children.Add(Lembra1(x, true, () => LembretesGuia()));
        }
        var b = Coluna(g, 1); b.Children.Add(Cabeca("Tarefas")); TextBox ct; b.Children.Add(Campo("Nova tarefa", t => { Cerebro.Dados.Tarefas.Add(new Tarefa { Texto = t }); Cerebro.Salva(); LembretesGuia(); }, out ct)); var ts = Cerebro.Dados.Tarefas.Where(x => !x.Feita).ToList(); if (ts.Count == 0) b.Children.Add(Nota("Nada pendente."));
        foreach (Tarefa t in ts.Take(12)) { Tarefa q = t; var c = new CheckBox { Content = new TextBlock { Text = t.Texto, TextWrapping = TextWrapping.Wrap, MaxWidth = 230, FontSize = 13.5 }, Foreground = tinta, Margin = new Thickness(3, 9, 0, 0), Cursor = Cursors.Hand }; c.Checked += delegate { q.Feita = true; Cerebro.Salva(); LembretesGuia(); }; b.Children.Add(c); }
        PoeGuia(g, 400); if (!Parado) cx.Focus();
    }
    static void Dica(TextBox t) { t.Focus(); }

    // ---------- Vídeos ----------
    string assuntoVideos = ""; bool buscandoVideos;
    async void VideosGuia(string assunto, bool deNovo)
    {
        assuntoVideos = assunto ?? "";
        if (!Cerebro.Dados.PodeVerYoutube) { var s = new StackPanel(); s.Children.Add(Txt("Para recomendar vídeos com a sua cara, eu olho quais vídeos do YouTube você viu no Chrome.", 14)); s.Children.Add(Nota("Olho só os endereços de vídeos do YouTube, só na hora. Nada é copiado nem enviado.")); var b = Bt("Pode olhar", () => { Cerebro.Dados.PodeVerYoutube = true; Cerebro.Salva(); VideosGuia("", true); }, true); b.HorizontalAlignment = HorizontalAlignment.Left; b.Margin = new Thickness(0, 12, 0, 0); s.Children.Add(b); PoeGuia(s, 200); return; }
        if (!deNovo && Youtube.Ultimos.Count > 0 && Youtube.FeitoDe == assuntoVideos && (DateTime.Now - Youtube.Feito).TotalHours < 2) { MostraVideos(); return; }
        if (Parado) { MostraVideos(); return; } if (buscandoVideos) return; buscandoVideos = true; var espera = new StackPanel(); espera.Children.Add(FiltroVideos()); espera.Children.Add(Nota(assuntoVideos == "" ? "Escolhendo vídeos para você…" : "Procurando vídeos de " + assuntoVideos + "…")); PoeGuia(espera, 440);
        string q = assuntoVideos; try { await Task.Run(() => Youtube.Recomenda(6, q)); } catch (Exception) { Youtube.Motivo = "O YouTube não respondeu agora."; } buscandoVideos = false; if (guiaAberta != "Vídeos") return; if (q != assuntoVideos) { VideosGuia(assuntoVideos, true); return; } MostraVideos();
    }
    UIElement FiltroVideos()
    {
        var d = new DockPanel { LastChildFill = true }; var troca = Icone("\uE72C", "Trocar os vídeos", () => VideosGuia(assuntoVideos, true), 30); troca.BorderBrush = linhaCor; troca.VerticalAlignment = VerticalAlignment.Top; DockPanel.SetDock(troca, Dock.Right); d.Children.Add(troca);
        var w = new WrapPanel(); var l = new List<string> { "" }; l.AddRange(Youtube.Assuntos(5)); if (!l.Any(x => Cerebro.Limpa(x) == Cerebro.Limpa(assuntoVideos))) l.Add(assuntoVideos);
        foreach (string s in l) { string q = s; var b = Bt(q == "" ? "Para você" : q, () => VideosGuia(q, false)); if (Cerebro.Limpa(q) == Cerebro.Limpa(assuntoVideos)) { b.Background = Cor("#F8EDD6"); b.Foreground = escuro; } w.Children.Add(b); } d.Children.Add(w); return d;
    }
    public void MostraVideos()
    {
        var s = new StackPanel(); s.Children.Add(FiltroVideos()); var l = Youtube.Ultimos; if (l.Count == 0) { s.Children.Add(Nota(Youtube.Motivo == "" ? "Nenhum vídeo por enquanto." : Youtube.Motivo)); PoeGuia(s, 440); return; }
        var u = new UniformGrid { Columns = 3, Margin = new Thickness(0, 4, -14, 0) }; foreach (Video v in l) u.Children.Add(CartaoDeVideo(v)); s.Children.Add(u); PoeGuia(s, 440);
    }
    static string Idade(DateTime d) { if (d == DateTime.MinValue) return ""; double x = (DateTime.UtcNow - d).TotalDays; int n; return x < 1 ? " · hoje" : x < 2 ? " · ontem" : x < 14 ? " · há " + (int)x + " dias" : x < 60 ? " · há " + (int)(x / 7) + " semanas" : x < 365 ? " · há " + (int)(x / 30) + " meses" : " · há " + (n = (int)(x / 365)) + (n == 1 ? " ano" : " anos"); }
    UIElement CartaoDeVideo(Video v)
    {
        var p = new StackPanel { Margin = new Thickness(0, 0, 14, 12), Background = Brushes.Transparent, ToolTip = v.Titulo }; Brush q = Cor("#2D2318");
        if (v.Foto != null) try { var b = new BitmapImage(); b.BeginInit(); b.CacheOption = BitmapCacheOption.OnLoad; b.StreamSource = new MemoryStream(v.Foto); b.EndInit(); b.Freeze(); q = new ImageBrush(b) { Stretch = Stretch.UniformToFill }; } catch (Exception) { }
        var foto = new Grid { Height = 104, Cursor = Cursors.Hand }; foto.Children.Add(new Border { CornerRadius = new CornerRadius(10), Background = q }); if (v.Duracao != "") foto.Children.Add(new Border { Child = new TextBlock { Text = v.Duracao, FontSize = 11.5, Foreground = Brushes.White }, Background = Cor("#CC000000"), CornerRadius = new CornerRadius(5), Padding = new Thickness(5, 1, 5, 2), HorizontalAlignment = HorizontalAlignment.Right, VerticalAlignment = VerticalAlignment.Bottom, Margin = new Thickness(0, 0, 6, 6) });
        foto.MouseLeftButtonUp += delegate { AbreVideo(v); }; p.Children.Add(foto); var t = new TextBlock { Text = v.Titulo, FontWeight = FontWeights.SemiBold, FontSize = 13, TextWrapping = TextWrapping.Wrap, MaxHeight = 36, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(2, 6, 2, 0), Cursor = Cursors.Hand }; t.MouseLeftButtonUp += delegate { AbreVideo(v); }; p.Children.Add(t);
        var baixo = new DockPanel { Margin = new Thickness(2, 1, 0, 0) }; var nao = Icone("\uE8E0", "Não quero ver isso", () => RecusaVideo(v)); DockPanel.SetDock(nao, Dock.Right); Button sim = null; sim = Icone("\uE8E1", "Mais assim", () => { Gostos.MarcaVideo(v, 2); sim.Foreground = ambar; sim.ToolTip = "Anotado"; }); DockPanel.SetDock(sim, Dock.Right); baixo.Children.Add(nao); baixo.Children.Add(sim);
        var tx = new StackPanel(); tx.Children.Add(Txt(v.Canal + Idade(v.Quando), 12, ouro)); if (v.Motivo != "") tx.Children.Add(Txt(v.Motivo, 12, ambar)); baixo.Children.Add(tx); p.Children.Add(baixo);
        var menu = new ContextMenu(); Item(menu, "Gosto desse canal (mostrar mais dele)", async delegate { Recado(await Task.Run(() => Youtube.Gosto(v, v.Canal))); }); Item(menu, "Não quero mais vídeos desse canal", delegate { string r = Youtube.NaoGosto(v.Canal); TiraVideosBloqueados(); Recado(r); }); p.ContextMenu = menu; return p;
    }
    void AbreVideo(Video v) { Gostos.MarcaVideo(v, 1); Cerebro.Navega("https://www.youtube.com/watch?v=" + v.Id); Muda("repouso"); }
    async void RecusaVideo(Video v) { Gostos.MarcaVideo(v, -1); await Task.Run(() => Youtube.Troca(v)); if (guiaAberta == "Vídeos") MostraVideos(); }
    void TiraVideosBloqueados() { foreach (Video v in Youtube.Ultimos.Where(x => Youtube.Bloqueado(x.Canal)).ToList()) Youtube.Ultimos.Remove(v); if (guiaAberta == "Vídeos") MostraVideos(); }
    // Chega aqui quando ele pede vídeos falando.
    public void PoeVideos(List<Video> l) { assuntoVideos = Youtube.FeitoDe; if (guiaRelogio != null) guiaRelogio.Stop(); MarcaGuia("Vídeos"); MostraVideos(); }

    // ---------- Música ----------
    void MusicaGuia()
    {
        var g = Colunas(1.5, 1); var a = Coluna(g, 0); a.Children.Add(Cabeca("Seus estilos")); var w = new WrapPanel();
        foreach (string s in Gostos.Estilos)
        {
            string q = s; int n = Gostos.De(Gostos.Musica, q); var b = Bt(q, () => { int k = Gostos.De(Gostos.Musica, q); if (k == 0) Gostos.Marca(Gostos.Musica, q, true); else if (k > 0) Gostos.Marca(Gostos.Musica, q, false); else Gostos.Tira(Gostos.Musica, q); MusicaGuia(); });
            b.Margin = new Thickness(0, 0, 6, 6); b.Padding = new Thickness(11, 5, 11, 5); if (n > 0) { b.Background = ambar; b.Foreground = escuro; b.ToolTip = "Você gosta. Clique de novo se não gosta."; } else if (n < 0) { b.Content = new TextBlock { Text = q, TextDecorations = TextDecorations.Strikethrough }; b.Foreground = ouro; b.Background = Brushes.Transparent; b.ToolTip = "Você não gosta. Clique para limpar."; } else b.ToolTip = "Clique se você gosta"; w.Children.Add(b);
        }
        a.Children.Add(w); a.Children.Add(Nota("Um clique: gosto. Dois: não gosto. Três: limpa."));
        var bx = Coluna(g, 1); var linha = new WrapPanel(); linha.Children.Add(Bt("Tocar do meu gosto", () => PedeAqui("toca algo que eu gosto"), true)); linha.Children.Add(Bt("Minhas mais ouvidas", () => PedeAqui("toca as músicas que eu mais escuto"))); bx.Children.Add(linha);
        TextBox cx; bx.Children.Add(Campo("Adicionar artista ou banda", t => { Gostos.Marca(Gostos.Musica, t, true); MusicaGuia(); }, out cx)); var art = new WrapPanel { Margin = new Thickness(0, 8, 0, 0) };
        foreach (var x in Gostos.Lista(Gostos.Musica, true).Where(x => !Gostos.Estilos.Contains(x.Nome)).Take(10)) art.Children.Add(Tocavel(x.Nome)); foreach (var x in Gostos.Lista(Gostos.Musica, false).Where(x => !Gostos.Estilos.Contains(x.Nome)).Take(6)) { string n = x.Nome; art.Children.Add(Etiqueta(n, false, () => { Gostos.Tira(Gostos.Musica, n); MusicaGuia(); })); } bx.Children.Add(art);
        var o = Gostos.MaisOuvidos(4); if (o.Count > 0) { var h2 = Txt("Percebi que você ouve bastante", 12.5, ambar, true); h2.Margin = new Thickness(2, 4, 0, 6); bx.Children.Add(h2); foreach (var x in o) bx.Children.Add(Percebi(x.Artista, x.Vezes + (x.Vezes == 1 ? " vez" : " vezes"), () => MusicaGuia())); }
        PoeGuia(g, 300);
    }
    UIElement Tocavel(string n) { var e = Etiqueta(n, true, () => { Gostos.Tira(Gostos.Musica, n); MusicaGuia(); }); e.Cursor = Cursors.Hand; e.ToolTip = "Tocar " + n; e.MouseLeftButtonUp += (s, ev) => { if (!ev.Handled) TocaIsto(n); }; return e; }
    UIElement Percebi(string nome, string conta, Action refaz)
    {
        var d = new DockPanel { Margin = new Thickness(2, 0, 0, 2) }; if (Gostos.De(Gostos.Musica, nome) == 0) { var nao = Icone("\uE8E0", "Não gosto de " + nome, () => { Gostos.Marca(Gostos.Musica, nome, false); refaz(); }); DockPanel.SetDock(nao, Dock.Right); d.Children.Add(nao); var sim = Icone("\uE8E1", "Gosto de " + nome, () => { Gostos.Marca(Gostos.Musica, nome, true); refaz(); }); DockPanel.SetDock(sim, Dock.Right); d.Children.Add(sim); }
        var c = Txt(conta, 12, ouro); c.Margin = new Thickness(8, 0, 6, 0); DockPanel.SetDock(c, Dock.Right); d.Children.Add(c); d.Children.Add(Txt(nome, 13.5)); return d;
    }

    // ---------- Aprendi: os gostos e o que ele ensinou ----------
    void AprendiGuia()
    {
        var tudo = new StackPanel(); var g = Colunas(1, 1, 1); string[] areas = { Gostos.Musica, Gostos.Video, Gostos.Geral }, nomes = { "Música", "Vídeos", "Outras coisas" }, dicas = { "Artista ou estilo", "Assunto ou criador", "Comida, jogo, time…" };
        for (int i = 0; i < 3; i++)
        {
            string area = areas[i]; var c = Coluna(g, i); c.Children.Add(Cabeca(nomes[i])); TextBox cx = null; var linha = new DockPanel(); var nao = Icone("\uE8E0", "Não gosto disso", () => { if (cx.Text.Trim() != "") { Gostos.Marca(area, cx.Text, false); AprendiGuia(); } }, 30); var sim = Icone("\uE8E1", "Gosto disso", () => { if (cx.Text.Trim() != "") { Gostos.Marca(area, cx.Text, true); AprendiGuia(); } }, 30, ambar);
            DockPanel.SetDock(nao, Dock.Right); DockPanel.SetDock(sim, Dock.Right); linha.Children.Add(nao); linha.Children.Add(sim); linha.Children.Add(Campo(dicas[i], t => { Gostos.Marca(area, t, true); AprendiGuia(); }, out cx)); c.Children.Add(linha); var w = new WrapPanel { Margin = new Thickness(0, 9, 0, 0) };
            foreach (var x in Gostos.Lista(area, true).Take(12).Concat(Gostos.Lista(area, false).Take(10))) { string n = x.Nome; w.Children.Add(Etiqueta(n, x.Gosta, () => { Gostos.Tira(area, n); AprendiGuia(); })); }
            if (area == Gostos.Video) { foreach (string s in Youtube.Favoritos().Take(8)) { string n = s; w.Children.Add(Etiqueta(n, true, () => { Youtube.Esquece(n); AprendiGuia(); })); } foreach (string s in Youtube.Bloqueados().Where(x => Gostos.De(Gostos.Video, x) == 0).Take(8)) { string n = s; w.Children.Add(Etiqueta(n, false, () => { Youtube.Esquece(n); AprendiGuia(); })); } }
            if (w.Children.Count == 0) w.Children.Add(Nota(i == 0 ? "Diga “eu adoro rock”." : i == 1 ? "Diga “não gosto de vídeos de terror”." : "Diga “eu gosto de café sem açúcar”.")); c.Children.Add(w);
        }
        tudo.Children.Add(g); tudo.Children.Add(new Border { Height = 1, Background = linhaCor, Margin = new Thickness(0, 10, 0, 12) });
        var e = Colunas(1, 1); var a = Coluna(e, 0); a.Children.Add(Cabeca("Me ensine")); TextBox q1, q2 = null; Action ensina = null; a.Children.Add(Campo("Quando eu disser… (ex.: hora do filme)", t => q2.Focus(), out q1)); var f2 = Campo("…faça (ex.: abre a Netflix e coloca em tela cheia)", t => ensina(), out q2); f2.Margin = new Thickness(0, 7, 0, 8); a.Children.Add(f2);
        ensina = () => { if (q1.Text.Trim() != "" && q2.Text.Trim() != "") PedeAqui("quando eu disser " + q1.Text.Trim() + ", " + q2.Text.Trim()); }; var be = Bt("Ensinar", ensina, true); be.HorizontalAlignment = HorizontalAlignment.Left; a.Children.Add(be);
        var b = Coluna(e, 1); var topo = new DockPanel(); var liga = new CheckBox { Content = Txt("Reparar no que ouço e vejo", 12.5, ouro), IsChecked = Gostos.Aprendendo, VerticalAlignment = VerticalAlignment.Top, Cursor = Cursors.Hand, ToolTip = "Músicas que você ouve ou pula e vídeos que você abre por aqui. Fica só neste computador." }; liga.Click += delegate { Cerebro.Dados.NaoAprender = liga.IsChecked != true; Cerebro.Salva(); }; DockPanel.SetDock(liga, Dock.Right); topo.Children.Add(liga); topo.Children.Add(Cabeca("O que você me ensinou")); b.Children.Add(topo);
        var fr = Atalhos.Frases(); if (fr.Length == 0) b.Children.Add(Nota("Nada ainda. Também dá para falar: “quero te ensinar uma coisa”.")); foreach (string s in fr.Reverse().Take(8)) { string n = s; var d = new DockPanel { Margin = new Thickness(2, 0, 0, 3) }; var x = Icone("\uE711", "Esquecer “" + n + "”", () => PedeAqui("esquece o atalho " + n), 22); DockPanel.SetDock(x, Dock.Right); d.Children.Add(x); var t = Txt("“" + n + "”: " + Atalhos.Pedido(n), 13); t.ToolTip = t.Text; d.Children.Add(t); b.Children.Add(d); }
        tudo.Children.Add(e); PoeGuia(tudo, 440);
    }
}
