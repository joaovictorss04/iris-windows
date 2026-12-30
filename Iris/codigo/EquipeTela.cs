// O cartão dos trabalhos (28/12/2026): “Vou por partes” quando é um só, “Fazendo 4 coisas…” quando são vários, “Tudo pronto.” no fim.
// Não rouba o foco e não aparece nas fotos que a Íris tira. Cada trabalho pronto tem o botão de abrir; cada um andando tem o de parar.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;

public class CartaoEquipe : Window
{
    static CartaoEquipe um; readonly TextBlock titulo; readonly StackPanel linhas; readonly DispatcherTimer t; DateTime fecha = DateTime.MaxValue; string antes = ""; IntPtr h; bool posto, fechado; readonly List<int> meus = new List<int>();
    public static Action<Trabalho> Mostra = delegate { }; public static bool Aberto { get { return um != null; } }
    static readonly Brush Fundo = Cor(244, 24, 25, 34), Claro = Cor(255, 240, 240, 246), Apagado = Cor(255, 158, 160, 176), Verde = Cor(255, 86, 211, 140), Rosa = Cor(255, 255, 110, 170), Ambar = Cor(255, 255, 196, 84), Faixa = Cor(38, 255, 255, 255), FaixaViva = Cor(70, 255, 255, 255);
    static Brush Cor(byte a, byte r, byte g, byte b) { var x = new SolidColorBrush(Color.FromArgb(a, r, g, b)); x.Freeze(); return x; }
    public static void Abre(Trabalho novo) { if (um == null) { um = new CartaoEquipe(); foreach (var x in Equipe.Andando()) um.meus.Add(x.N); um.Show(); } if (novo != null && !um.meus.Contains(novo.N)) um.meus.Add(novo.N); um.fecha = DateTime.MaxValue; um.antes = ""; um.Atualiza(); }
    public static void Mexeu() { if (um != null) um.Atualiza(); }
    public static void Fecha() { if (um != null) um.Close(); }
    CartaoEquipe()
    {
        WindowStyle = WindowStyle.None; AllowsTransparency = true; ResizeMode = ResizeMode.NoResize; ShowInTaskbar = false; Topmost = true; ShowActivated = false; Background = Brushes.Transparent; SizeToContent = SizeToContent.Height; Width = 330; Title = "Íris — trabalhos"; FontFamily = new FontFamily("Segoe UI");
        var p = new StackPanel { Margin = new Thickness(16, 12, 16, 14) }; var topo = new DockPanel(); var x = Bt("✕", () => { fechado = true; Close(); }); x.ToolTip = "Esconder (os trabalhos continuam)"; DockPanel.SetDock(x, Dock.Right); topo.Children.Add(x); titulo = new TextBlock { FontSize = 15, FontWeight = FontWeights.SemiBold, Foreground = Claro, VerticalAlignment = VerticalAlignment.Center }; topo.Children.Add(titulo); linhas = new StackPanel { Margin = new Thickness(0, 4, 0, 0) }; p.Children.Add(topo); p.Children.Add(linhas);
        Content = new Border { Child = p, Background = Fundo, CornerRadius = new CornerRadius(14), BorderBrush = Cor(60, 255, 255, 255), BorderThickness = new Thickness(1) };
        SourceInitialized += delegate { h = new WindowInteropHelper(this).Handle; SetWindowLong(h, -20, GetWindowLong(h, -20) | 0x80 | 0x08000000); Percepcao.Camada(h); }; t = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) }; t.Tick += delegate { if (DateTime.Now > fecha && !IsMouseOver) Close(); }; t.Start(); Closed += delegate { t.Stop(); um = null; }; SizeChanged += delegate { Poe(); };
    }
    static Button Bt(string x, Action a)
    {
        var f = new FrameworkElementFactory(typeof(Border)); f.SetValue(Border.CornerRadiusProperty, new CornerRadius(7)); f.SetBinding(Border.BackgroundProperty, new System.Windows.Data.Binding("Background") { RelativeSource = System.Windows.Data.RelativeSource.TemplatedParent }); f.SetValue(Border.PaddingProperty, new Thickness(9, 3, 9, 4)); var c = new FrameworkElementFactory(typeof(ContentPresenter)); f.AppendChild(c);
        var b = new Button { Content = x, Focusable = false, Margin = new Thickness(6, 0, 0, 0), FontSize = 12, Foreground = Claro, Background = Faixa, VerticalAlignment = VerticalAlignment.Center, Cursor = System.Windows.Input.Cursors.Hand, Template = new ControlTemplate(typeof(Button)) { VisualTree = f } }; b.MouseEnter += delegate { b.Background = FaixaViva; }; b.MouseLeave += delegate { b.Background = Faixa; }; b.Click += delegate { a(); }; return b;
    }
    static TextBlock Tx(string s, double tam, Brush cor, bool forte = false) { return new TextBlock { Text = s, FontSize = tam, Foreground = cor, FontWeight = forte ? FontWeights.SemiBold : FontWeights.Normal, TextTrimming = TextTrimming.CharacterEllipsis }; }
    // Texto à esquerda e a etiqueta (ou o botão) à direita.
    static DockPanel Linha(UIElement esq, UIElement dir) { var d = new DockPanel { Margin = new Thickness(0, 2, 0, 2), LastChildFill = true }; if (dir != null) { DockPanel.SetDock(dir, Dock.Right); d.Children.Add(dir); } d.Children.Add(esq); return d; }
    void Atualiza()
    {
        if (fechado) return; var l = Equipe.Todos().Where(x => meus.Contains(x.N)).ToList(); int anda = l.Count(x => x.Estado == 1); if (l.Count == 0) { Close(); return; } if (anda == 0 && fecha == DateTime.MaxValue) fecha = DateTime.Now.AddSeconds(l.Count > 1 ? 45 : 14); if (anda > 0) fecha = DateTime.MaxValue;
        string chave = string.Join("|", l.Select(x => x.N + "," + x.Estado + "," + x.Agora + "," + string.Concat(x.Copia().Select(p => p.Estado + p.Texto)))); if (chave == antes) return; antes = chave; linhas.Children.Clear();
        if (l.Count == 1)
        {
            var x = l[0]; titulo.Text = anda == 1 ? "Vou por partes" : x.Estado == 2 ? "Pronto." : x.Estado == 4 ? "Parei" : "Não consegui"; foreach (var p in x.Copia()) linhas.Children.Add(Linha(Tx((p.Estado == 2 ? "✓  " : p.Estado == 1 ? "➤  " : p.Estado == 3 ? "✗  " : "○  ") + p.Texto, 13, p.Estado == 2 ? Verde : p.Estado == 1 ? Claro : p.Estado == 3 ? Ambar : Apagado, p.Estado == 1), p.Nota == "" ? null : Etiqueta(p.Nota)));
            if (anda == 1 && x.Agora != "") { var a = Tx(x.Agora, 12.5, Rosa); a.Margin = new Thickness(0, 6, 0, 0); a.TextWrapping = TextWrapping.Wrap; a.MaxHeight = 52; linhas.Children.Add(a); }
            var b = new WrapPanel { Margin = new Thickness(-6, 8, 0, 0) }; if (anda == 1) b.Children.Add(Bt("Parar", () => { x.Parar = true; x.Diz("Parando…"); })); else if (x.Estado == 2) b.Children.Add(Bt(x.Arquivo != "" ? "Abrir" : "Ver", () => Mostra(x))); if (b.Children.Count > 0) linhas.Children.Add(b);
        }
        else
        {
            titulo.Text = anda == 0 ? "Tudo pronto." : anda == 1 ? "Falta uma" : "Fazendo " + anda + " coisas…"; foreach (var q in l)
            {
                var x = q; UIElement dir = x.Estado == 1 ? Bt("Parar", () => { x.Parar = true; x.Diz("Parando…"); }) : x.Estado == 2 && x.Arquivo + x.Resultado != "" ? Bt(x.Arquivo != "" ? "Abrir" : "Ver", () => Mostra(x)) : null; var e = new StackPanel(); e.Children.Add(Tx((x.Estado == 1 ? "➤  " : x.Estado == 2 ? "✓  " : "✗  ") + x.Nome, 13.5, x.Estado == 1 ? Claro : x.Estado == 2 ? Verde : Ambar, true)); var a = Tx(x.Estado == 1 ? x.Agora : x.Estado == 2 ? "pronto" : x.Estado == 4 ? "parei" : x.Resultado, 12, Apagado); a.Margin = new Thickness(21, 0, 0, 2); e.Children.Add(a); linhas.Children.Add(Linha(e, dir));
            }
        }
        if (!posto) Poe();
    }
    static UIElement Etiqueta(string s) { return new Border { Background = Faixa, CornerRadius = new CornerRadius(6), Padding = new Thickness(7, 1, 7, 2), Margin = new Thickness(6, 0, 0, 0), Child = Tx(s, 11, Apagado) }; }
    void Poe()
    {
        if (h == IntPtr.Zero || ActualHeight < 10) return; if (!posto) { posto = true; var r = Visao.Ret(Visao.Frente()); monitor = Visao.DoPonto(r.X + r.Width / 2, r.Y + r.Height / 2); } if (monitor == null) return; double k = Math.Max(48, monitor.Dpi) / 96.0; int w = (int)(ActualWidth * k), a = (int)(ActualHeight * k); var z = monitor.Trab; using (new Visao.Fisico()) SetWindowPos(h, (IntPtr)(-1), z.Right - w - 14, z.Bottom - a - 14, 0, 0, 0x11); // sempre no mesmo canto: ele sabe onde olhar
    }
    Visor monitor;
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr z, int x, int y, int w, int a, uint f);
}

public partial class Iris
{
    bool equipeLigada;
    void LigaEquipe()
    {
        if (equipeLigada) return; equipeLigada = true; Equipe.Mudou = () => Dispatcher.BeginInvoke(new Action(() => { CartaoEquipe.Mexeu(); if (Equipe.Frente != null && Equipe.Frente.Estado == 1 && pensando && Modo == "aviso") { string f = Equipe.Frase(); if (aviso.Text != f) { aviso.Text = f; Desenha(); } } }));
        Equipe.Acabou = t => Dispatcher.BeginInvoke(new Action(() => { if (t != Equipe.Frente) Entrega(t); })); CartaoEquipe.Mostra = MostraTrabalho;
    }
    static string Comeco(Acao a) { return a.Tipo == "base" ? a.Alvo.EndsWith("|p") ? "Vou por partes…" : "Procurando a planilha…" : a.Tipo == "garimpo" ? a.Alvo.StartsWith("abre") ? "Abrindo…" : "Procurando…" : a.Tipo == "investiga" ? "Pesquisando…" : a.Tipo == "programa" ? "Escrevendo o programa…" : a.Tipo == "mundo" ? "Montando o relatório…" : Jeito.Demora(a) ? Jeito.Aviso(a) : "Fazendo…"; }
    // Faz o pedido demorado sem prender a Íris. Se ele pedir outra coisa no meio, este continua e avisa quando acabar.
    async Task<string> NaEquipe(Acao a)
    {
        LigaEquipe(); int meu = vez; string conversa = Ia.Ultimas(6); var t = Equipe.Comeca(a, pedida, Comeco(a), x => FazTrabalho(a, conversa, x), true); pensando = true; Muda("aviso", Equipe.Frase()); if (t.Passos.Count > 1 || Equipe.Andando().Count > 1 || a.Tipo == "base" || a.Tipo == "programa" || a.Tipo == "mundo" || a.Tipo == "investiga" && Pesquisador.AFundo(a.Alvo)) CartaoEquipe.Abre(t); string r = await t.Fim;
        if (meu != vez) { if (Equipe.Frente == t) { Equipe.Frente = null; Entrega(t); } return ""; } Equipe.Frente = null; t.Entregue = true; pensando = false; var l = t.Links as List<Achado>; if (l != null && l.Count > 0) linksAgora = l; return r;
    }
    // Roda fora da tela.
    string FazTrabalho(Acao a, string conversa, Trabalho t)
    {
        switch (a.Tipo)
        {
            case "base": return PowerBi.Faz(a.Alvo, t);
            case "investiga": return Pesquisa(a, conversa, t);
            case "garimpo": { List<Achado> lg; string rg = Garimpo.Faz(a, t.Diz, () => t.Parar, Equipe.PodeAbrir(t), out lg); if (lg != null) t.Links = lg; return rg; } // a busca do próprio site, já filtrada (Garimpo.cs)
            case "programa": return Programa.Faz(a.Alvo, t);
            case "mundo": return Mundo.Faz(a.Alvo, t);
            case "estudar": case "cursos":
                {
                    bool cursos = a.Tipo == "cursos"; t.Diz((cursos ? "Procurando cursos de " : "Pesquisando ") + a.Alvo + "…"); List<Achado> l; try { l = Busca.Procura(cursos ? "curso " + a.Alvo : a.Alvo, 6); } catch (Exception) { l = new List<Achado>(); } t.Olha(); if (l.Count == 0) return "Não consegui pesquisar agora. Confere a internet e me pede de novo.";
                    t.Diz("Lendo o que achei…"); string res = Busca.Resume(a.Alvo, l, cursos); t.Links = l; return (res ?? (cursos ? "Achei estes cursos de " + a.Alvo + "." : "Achei estes links sobre " + a.Alvo + ".")) + " Clica num link para abrir.";
                }
            default: return Jeito.Faz(a, "");
        }
    }
    static string Pesquisa(Acao a, string conversa, Trabalho t)
    {
        if (!Ia.Ligada() && a.Num == 8) { Cerebro.Navega("https://www.google.com/search?q=" + Uri.EscapeDataString(a.Alvo)); return "Minha inteligência está desligada, então abri a busca no Google."; } if (!Ia.Ligada()) return "Não consegui: minha inteligência não ligou, e sem ela eu não consigo comparar o que acho."; bool fundo = Pesquisador.AFundo(a.Alvo); if (fundo) t.Plano("Procurar", "Ler as páginas", "Comparar", "Responder"); int passo = 0; if (fundo) t.Vai(0); Action<string> diz = x => { if (!fundo) { t.Diz(x); return; } int k = x.StartsWith("Lendo") || x.StartsWith("Procurando o que") ? 1 : x.StartsWith("Comparando") ? 2 : 0; passo = Math.Max(passo, k); t.Vai(passo, x); };
        var r = Pesquisador.Responde(a.Alvo, conversa, diz, () => t.Parar, Equipe.PodeAbrir(t)); if (t.Parar) return "";
        Voz.Anota("pesquisa: buscas=" + r.Buscas.Count + " paginas=" + r.Lidas + " ms=" + r.Ms); if (r.Falta != "") return r.Falta; if (r.Fontes.Count == 0) return "Não consegui pesquisar agora: a internet ou o buscador não respondeu."; t.Links = r.Fontes.Take(6).ToList(); return r.Texto == "" ? "Achei estas páginas, mas não consegui resumir. Clica numa para abrir." : r.Texto;
    }
    // Terminou enquanto ele fazia outra coisa: avisa sem atropelar.
    void Entrega(Trabalho t)
    {
        if (t.Entregue) return; t.Entregue = true; int faltam = Equipe.Andando().Count; CartaoEquipe.Abre(t); bool livre = !pensando && (Modo == "repouso" || Modo == "aviso" && (DateTime.Now - ultimaVez).TotalSeconds > 6) && !Reuniao; /* ainda está mostrando a resposta de outra coisa: só o cartão avisa */ if (t.Estado == 4) return;
        string r = t.Estado == 2 && t.Aviso != "" ? t.Aviso : t.Estado == 3 ? t.Resultado : faltam > 0 ? "✓ " + t.Nome + ": pronto." : Equipe.Todos().Count(x => x.Estado == 2 && (DateTime.Now - x.Acabou).TotalMinutes < 30) > 1 ? "Tudo pronto." : "✓ " + t.Nome + ": pronto. Diga “mostra o resultado”."; ultimaDita = r; if (!string.IsNullOrEmpty(t.Resultado) && t.Pedido != "") Ia.Registra(t.Pedido, t.Resultado); if (livre) { Muda("aviso", r); if (faltam == 0) { Anima("comemora"); Falar(r, false); } }
    }
    void MostraTrabalho(Trabalho t)
    {
        if (t.Arquivo != "" && (System.IO.File.Exists(t.Arquivo) || System.IO.Directory.Exists(t.Arquivo))) { if (t.Arquivo.EndsWith(".py")) Programa.Abre(t.Arquivo); else Criar.AbreEm(t.Arquivo); return; } if (Modo != "aberta") Muda("aberta"); Fala(t.Resultado); var l = t.Links as List<Achado>; if (l != null && l.Count > 0) PoeLinks(l); Desenha();
    }
    // "o que você está fazendo?", "para a pesquisa", "mostra o que você achou". true = era sobre os trabalhos.
    bool ConduzEquipe(string frase)
    {
        string o = Equipe.Entende(frase, Equipe.Frente != null && Equipe.Frente.Estado == 1 && pensando); if (o == "") return false; if (o.StartsWith("mostra")) { int n = int.Parse(o.Split('|')[1]); var t = Equipe.Todos().FirstOrDefault(x => x.N == n); if (t == null) return false; vez++; pensando = false; MostraTrabalho(t); return true; }
        string r = Equipe.Manda(o); if (o.StartsWith("para")) { vez++; pensando = false; Equipe.Frente = null; } Muda("aviso", r); Falar(r, false); return true;
    }
    // Vários pedidos demorados numa frase: todos ao mesmo tempo.
    async Task<string> FazJuntos(Varios v)
    {
        LigaEquipe(); int meu = vez; string conversa = Ia.Ultimas(6); var l = new List<Trabalho>(); for (int i = 0; i < v.Lista.Count; i++) { Acao a = v.Lista[i]; l.Add(Equipe.Comeca(a, v.Textos[i], Comeco(a), x => FazTrabalho(a, conversa, x))); } Equipe.Frente = l[l.Count - 1]; pensando = true; Muda("aviso", Equipe.Frase()); foreach (var t in l) { t.Entregue = true; CartaoEquipe.Abre(t); }
        await Task.WhenAll(l.Select(t => t.Fim)); foreach (var t in l) if (!string.IsNullOrEmpty(t.Resultado)) Ia.Registra(t.Pedido, t.Resultado); var ruins = l.Where(t => t.Estado == 3).ToList(); string r = ruins.Count == 0 ? "Tudo pronto." : "Terminei " + (l.Count - ruins.Count) + " de " + l.Count + ". " + string.Join(" ", ruins.Select(t => t.Nome + ": " + t.Resultado)); CartaoEquipe.Abre(null); if (meu != vez) { if (!pensando && (Modo == "repouso" || Modo == "aviso")) Muda("aviso", r); return ""; } Equipe.Frente = null; pensando = false; return r;
    }
}
