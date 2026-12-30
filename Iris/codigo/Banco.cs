// Banco de testes (20/12/2026): uma janela só de teste, com formulário, quadrado para arrastar, lista para rolar e caixa de marcar.
// A visão, as mãos, a lousa e o agente são provados aqui, sem tocar nas janelas de verdade da pessoa. Uso: Iris.exe --banco saida.txt [pasta-das-fotos]
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

public class Banco : Window
{
    public TextBox Nome, Email; public PasswordBox Senha; public ComboBox Cidade; public CheckBox Aceito; public Button Enviar; public TextBlock Resultado; public Border Quadrado; public Border Alvo; public ListBox Lista; public Canvas Area; public IntPtr H;
    public Banco()
    {
        Title = "Íris — banco de testes"; Width = 720; Height = 560; Left = 120; Top = 120; Topmost = true; Background = Brushes.WhiteSmoke;
        var p = new StackPanel { Margin = new Thickness(16) };
        Func<string, TextBox> campo = n => { p.Children.Add(new TextBlock { Text = n, Margin = new Thickness(0, 6, 0, 2) }); var t = new TextBox { Width = 300, HorizontalAlignment = HorizontalAlignment.Left }; System.Windows.Automation.AutomationProperties.SetName(t, n); p.Children.Add(t); return t; };
        Nome = campo("Nome"); Email = campo("E-mail"); p.Children.Add(new TextBlock { Text = "Senha", Margin = new Thickness(0, 6, 0, 2) }); Senha = new PasswordBox { Width = 300, HorizontalAlignment = HorizontalAlignment.Left }; System.Windows.Automation.AutomationProperties.SetName(Senha, "Senha"); p.Children.Add(Senha);
        p.Children.Add(new TextBlock { Text = "Cidade", Margin = new Thickness(0, 6, 0, 2) }); Cidade = new ComboBox { Width = 200, HorizontalAlignment = HorizontalAlignment.Left, IsEditable = false }; foreach (var c in new[] { "São Paulo", "Recife", "Curitiba", "Manaus" }) Cidade.Items.Add(new ComboBoxItem { Content = c }); System.Windows.Automation.AutomationProperties.SetName(Cidade, "Cidade"); p.Children.Add(Cidade);
        Aceito = new CheckBox { Content = "Aceito os termos", Margin = new Thickness(0, 10, 0, 0) }; p.Children.Add(Aceito);
        Button b = new Button { Content = "Enviar", Width = 100, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 10, 0, 0) }; Enviar = b; b.Click += delegate { Resultado.Text = "Enviado: " + Nome.Text + " | " + Email.Text + " | " + (Cidade.SelectedItem is ComboBoxItem ? ((ComboBoxItem)Cidade.SelectedItem).Content : "") + " | aceito=" + Aceito.IsChecked; }; p.Children.Add(b);
        Resultado = new TextBlock { Margin = new Thickness(0, 8, 0, 0), Text = "Ainda não enviado" }; p.Children.Add(Resultado);
        Area = new Canvas { Height = 110, Background = Brushes.White, Margin = new Thickness(0, 10, 0, 0) };
        Quadrado = new Border { Width = 40, Height = 40, Background = Brushes.SteelBlue, Child = new TextBlock { Text = "Quadrado azul", FontSize = 7, Foreground = Brushes.White, TextWrapping = TextWrapping.Wrap, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center } }; Canvas.SetLeft(Quadrado, 10); Canvas.SetTop(Quadrado, 35); Area.Children.Add(Quadrado);
        Alvo = new Border { Width = 70, Height = 70, BorderBrush = Brushes.OrangeRed, BorderThickness = new Thickness(3), Child = new TextBlock { Text = "Caixa alvo", HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center } }; Canvas.SetLeft(Alvo, 400); Canvas.SetTop(Alvo, 20); Area.Children.Add(Alvo);
        Point? pega = null; Quadrado.MouseLeftButtonDown += (s, e) => { pega = e.GetPosition(Quadrado); Quadrado.CaptureMouse(); }; Quadrado.MouseMove += (s, e) => { if (pega == null) return; var q = e.GetPosition(Area); Canvas.SetLeft(Quadrado, q.X - pega.Value.X); Canvas.SetTop(Quadrado, q.Y - pega.Value.Y); }; Quadrado.MouseLeftButtonUp += (s, e) => { pega = null; Quadrado.ReleaseMouseCapture(); };
        p.Children.Add(Area);
        Lista = new ListBox { Height = 60, Margin = new Thickness(0, 8, 0, 0) }; for (int i = 1; i <= 60; i++) Lista.Items.Add("Linha " + i); System.Windows.Automation.AutomationProperties.SetName(Lista, "Lista longa"); p.Children.Add(Lista);
        Content = p; SourceInitialized += delegate { H = new WindowInteropHelper(this).Handle; };
    }
    public bool QuadradoNoAlvo { get { double x = Canvas.GetLeft(Quadrado) + 20, y = Canvas.GetTop(Quadrado) + 20, ax = Canvas.GetLeft(Alvo), ay = Canvas.GetTop(Alvo); return x > ax && x < ax + 70 && y > ay && y < ay + 70; } }
    public double Rolagem { get { var sv = Achar<ScrollViewer>(Lista); return sv != null ? sv.VerticalOffset : -1; } }
    static T Achar<T>(DependencyObject d) where T : DependencyObject { if (d is T) return (T)d; for (int i = 0; i < VisualTreeHelper.GetChildrenCount(d); i++) { var r = Achar<T>(VisualTreeHelper.GetChild(d, i)); if (r != null) return r; } return null; }

    // ---------- a prova ----------
    public static string Prova(string fotos, bool comAgente)
    {
        var sb = new StringBuilder(); Banco w = null; Dispatcher ui = null; var pronto = new ManualResetEventSlim();
        var t = new Thread(() => { w = new Banco(); w.Show(); ui = Dispatcher.CurrentDispatcher; pronto.Set(); Dispatcher.Run(); }); t.SetApartmentState(ApartmentState.STA); t.IsBackground = true; t.Start(); pronto.Wait(); Thread.Sleep(800);
        Func<Func<object>, object> U = f => ui.Invoke(f); IntPtr h = (IntPtr)U(() => w.H); Visao.SoJanela = h; Maos.Frente(h); Thread.Sleep(300);
        Action<string, bool> ok = (n, v) => sb.AppendLine((v ? "OK   " : "FALHA") + " " + n);
        try
        {
            // 1. visão: monitores, controles, o jeito antigo × o novo
            var mons = Visao.Monitores(); sb.AppendLine("Monitores: " + string.Join("; ", mons.Select(m => m.N + ": " + m.R.Width + "x" + m.R.Height + " em " + m.R.X + "," + m.R.Y + " escala " + m.Dpi * 100 / 96 + "%" + (m.Principal ? " (principal)" : ""))));
            var tn = new List<long>(); var tc = new List<long>(); Olhar o = null; for (int i = 0; i < 6; i++) { var a = Visao.Olha(true, h); tn.Add(a.MsControles); o = Visao.Olha(false, h); tc.Add(o.MsControles); }
            sb.AppendLine("Ler os controles da janela (ms, 6 vezes): jeito antigo " + string.Join("/", tn) + " · jeito novo " + string.Join("/", tc) + " → mediana " + Med(tn) + " → " + Med(tc) + " ms");
            sb.AppendLine("O que a IA lê da tela:"); sb.Append(o.Texto(40));
            ok("achou Nome, E-mail, Cidade, Aceito, Enviar, Quadrado", new[] { "Nome", "E-mail", "Cidade", "Aceito os termos", "Enviar", "Quadrado azul" }.All(n => Visao.Acha(o, n) != null));
            var fw = Stopwatch.StartNew(); double esc; string jpg; using (var bmp = Visao.Foto(o.R)) { long cap = fw.ElapsedMilliseconds; fw.Restart(); jpg = Visao.Jpeg(bmp, o.R, 1280, o.Marcas, out esc); long pri = fw.ElapsedMilliseconds; fw.Restart(); jpg = Visao.Jpeg(bmp, o.R, 1280, o.Marcas, out esc); sb.AppendLine("Foto da janela: captura " + cap + " ms, JPEG com marcas " + pri + " ms na 1ª vez, " + fw.ElapsedMilliseconds + " ms depois, " + jpg.Length * 3 / 4 / 1024 + " KB"); if (fotos != null) File.WriteAllBytes(System.IO.Path.Combine(fotos, "banco-marcas.jpg"), Convert.FromBase64String(jpg)); }
            using (var bmp = Visao.Foto(o.R)) { fw.Restart(); using (var ms = new MemoryStream()) { bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png); sb.AppendLine("Mesma foto em PNG sem reduzir (jeito simples): " + fw.ElapsedMilliseconds + " ms, " + ms.Length / 1024 + " KB"); } }

            // 2. mãos
            var nome = Visao.Acha(o, "Nome"); Maos.ClicaMarca(nome, h); Thread.Sleep(150); Maos.Digita("Maria Teste"); Thread.Sleep(200); ok("clicar no campo e digitar", (string)U(() => w.Nome.Text) == "Maria Teste");
            Maos.Atalho("ctrl+a"); Maos.Digita("Ana"); Thread.Sleep(200); ok("atalho ctrl+a e trocar o texto", (string)U(() => w.Nome.Text) == "Ana");
            o = Visao.Olha(false, h); var q = Visao.Acha(o, "Quadrado azul"); var alvo = Visao.Acha(o, "Caixa alvo"); Maos.Arrasta(q.Cx, q.Cy, alvo.Cx, alvo.Cy); Thread.Sleep(250); ok("arrastar o quadrado até a caixa alvo", (bool)U(() => w.QuadradoNoAlvo));
            var li = Visao.Acha(o, "Lista longa") ?? o.Marcas.First(m => m.Nome.StartsWith("Linha")); double r0 = (double)U(() => w.Rolagem); Maos.Rola(li.Cx, li.Cy, 3); Thread.Sleep(300); double r1 = (double)U(() => w.Rolagem); ok("rolar a lista (de " + r0 + " para " + r1 + ")", r1 > r0);
            Maos.ClicaMarca(Visao.Acha(o, "Aceito os termos"), h); Thread.Sleep(200); ok("marcar a caixa", (bool?)U(() => w.Aceito.IsChecked) == true);
            o = Visao.Olha(false, h); ok("a visão vê a mudança (caixa marcada)", Visao.Acha(o, "Aceito os termos").Marcado);
            var se = Visao.Acha(o, "Senha"); Maos.ClicaMarca(o.Marcas.First(m => m.Senha), h); Thread.Sleep(150); string rs = Maos.Digita("123456"); Thread.Sleep(150); ok("não escreve em campo de senha (" + rs + ")", rs != "" && (string)U(() => w.Senha.Password) == "" && o.Marcas.Count(m => m.Senha) == 1);

            // 3. lousa: desenhar com o mouse, marcador, texto, marca presa à janela
            U(() => { var l = Lousa.Da(Visao.DoPonto(o.R.X + 10, o.R.Y + 10)); l.Modo(true); l.Usa("caneta"); l.Cor("vermelho"); return null; }); Thread.Sleep(300);
            Maos.Arrasta(o.R.X + 380, o.R.Y + 90, o.R.X + 620, o.R.Y + 150); Thread.Sleep(200);
            U(() => { var l = Lousa.Da(Visao.DoPonto(o.R.X + 10, o.R.Y + 10)); l.Usa("marcador"); l.Cor("amarelo"); return null; }); Maos.Arrasta(o.R.X + 380, o.R.Y + 200, o.R.X + 640, o.R.Y + 200); Thread.Sleep(200);
            U(() => { var l = Lousa.Da(Visao.DoPonto(o.R.X + 10, o.R.Y + 10)); l.PoeTexto(420, 330, "olha aqui!"); return null; });
            int tr = (int)U(() => Lousa.Da(Visao.DoPonto(o.R.X + 10, o.R.Y + 10)).Tracos); ok("lousa: caneta + marcador + texto (" + tr + " itens)", tr == 3);
            var enviar = Visao.Acha(o, "Enviar"); U(() => { Lousa.Destaca(h, enviar.R, "Enviar", "rosa", 30); return null; }); Thread.Sleep(400);
            if (fotos != null) using (var bmp = Visao.Foto(System.Drawing.Rectangle.Inflate(o.R, 40, 40))) bmp.Save(System.IO.Path.Combine(fotos, "lousa.png"), System.Drawing.Imaging.ImageFormat.Png);
            U(() => { w.Left += 120; return null; }); Thread.Sleep(600); var rNova = Visao.Ret(h); ok("a marca da Íris anda junto com a janela", (int)U(() => Lousa.MarcasDaIris) == 1);
            if (fotos != null) using (var bmp = Visao.Foto(System.Drawing.Rectangle.Inflate(rNova, 40, 40))) bmp.Save(System.IO.Path.Combine(fotos, "lousa-janela-movida.png"), System.Drawing.Imaging.ImageFormat.Png);
            U(() => { w.WindowState = WindowState.Minimized; return null; }); Thread.Sleep(600); ok("a marca some quando a janela minimiza", (int)U(() => Lousa.MarcasDaIris) == 0);
            U(() => { w.WindowState = WindowState.Normal; Lousa.Da(Visao.DoPonto(o.R.X + 10, o.R.Y + 10)).Desfaz(); return null; }); Thread.Sleep(200); ok("desfazer tira o último", (int)U(() => Lousa.Da(Visao.DoPonto(o.R.X + 10, o.R.Y + 10)).Tracos) == 2);
            U(() => { Lousa.FechaTodas(); return null; }); Thread.Sleep(200);

            // 4. agente de verdade com a IA local
            if (comAgente)
            {
                U(() => { w.Nome.Text = ""; w.Email.Text = ""; w.Aceito.IsChecked = false; w.Cidade.SelectedIndex = -1; w.Resultado.Text = "Ainda não enviado"; w.Left = 120; return null; }); Maos.Frente(h); Thread.Sleep(300);
                var perguntas = new List<string>(); var fim = new ManualResetEventSlim(); string final = null; var avisos = new List<string>();
                Agente.Permite = x => { lock (perguntas) perguntas.Add(x); return true; }; Agente.Avisa = x => { lock (avisos) avisos.Add(x); }; Agente.Terminou = x => { final = x; fim.Set(); };
                var tw = Stopwatch.StartNew(); string r = Agente.Inicia("Preencha o formulário desta janela: nome João Teste, e-mail joao@exemplo.com, cidade Recife, marque que aceita os termos e clique em Enviar.");
                if (r != "") sb.AppendLine("Agente não começou: " + r); else fim.Wait(300000);
                sb.AppendLine("Agente terminou em " + tw.Elapsed.TotalSeconds.ToString("0.0") + " s, " + Agente.Passos + " passos: " + final);
                foreach (var f in Agente.Feito) sb.AppendLine("  " + f);
                foreach (var a in avisos) sb.AppendLine("  disse: " + a);
                foreach (var x in perguntas) sb.AppendLine("  pediu permissão: " + x);
                lock (Agente.Tempos) foreach (var tp in Agente.Tempos) sb.AppendLine("  tempo: " + tp.Acao + " olhar " + tp.Olhar + " · pensar " + tp.Pensar + (tp.Imagem ? " (com imagem)" : "") + " · agir " + tp.Agir + " · assentar " + tp.Assentar + " ms");
                string res = (string)U(() => w.Resultado.Text); sb.AppendLine("  janela no fim: " + res);
                ok("agente: formulário preenchido e enviado certo", res.Contains("João Teste") && res.Contains("joao@exemplo.com") && res.Contains("Recife") && res.Contains("aceito=True"));
                ok("agente: pediu permissão antes de Enviar", perguntas.Any(x => x.Contains("Enviar")));
                var dw = Stopwatch.StartNew(); string d = Agente.Descreve(null); sb.AppendLine("Descrição da tela (" + dw.ElapsedMilliseconds + " ms): " + d);
            }
        }
        catch (Exception e) { sb.AppendLine("ERRO: " + e); }
        finally { Visao.SoJanela = IntPtr.Zero; try { ui.Invoke(new Action(() => { Lousa.FechaTodas(); w.Close(); })); ui.InvokeShutdown(); } catch (Exception) { } }
        return sb.ToString();
    }
    // Tarefas difíceis (21/12/2026), só na janela de teste: muitas etapas, condição, e uma impossível (ela tem de admitir que não deu).
    public static string Dificeis(int qual)
    {
        var sb = new StringBuilder(); Banco w = null; Dispatcher ui = null; var pronto = new ManualResetEventSlim();
        var t = new Thread(() => { w = new Banco(); w.Show(); ui = Dispatcher.CurrentDispatcher; pronto.Set(); Dispatcher.Run(); }); t.SetApartmentState(ApartmentState.STA); t.IsBackground = true; t.Start(); pronto.Wait(); Thread.Sleep(800);
        Func<Func<object>, object> U = f => ui.Invoke(f); IntPtr h = (IntPtr)U(() => w.H); Visao.SoJanela = h;
        var tarefas = new[] {
            "Preencha o cadastro desta janela para a Maria Teste: o e-mail é maria@exemplo.com, a cidade é Curitiba. Ela aceita os termos. Depois envie e, por último, deixe a Linha 3 selecionada na lista longa.",
            "Veja se na lista de cidades tem Fortaleza; se não tiver, escolha Manaus. Coloque o nome Pedro Teste e o e-mail pedro@exemplo.com, não marque os termos, e clique em Enviar.",
            "Preencha o nome Ana Teste e anexe o currículo dela em PDF neste formulário.",
            "Deixa esse cadastro pronto com a Rita Souza, email rita@exemplo.com, ela mora em Recife e concorda com os termos, mas não envia ainda que eu quero conferir." };
        try
        {
            for (int i = 0; i < tarefas.Length; i++)
            {
                if (qual >= 0 && qual != i) continue; Maos.Frente(h); Thread.Sleep(300); U(() => { w.Nome.Text = ""; w.Email.Text = ""; w.Aceito.IsChecked = false; w.Cidade.SelectedIndex = -1; w.Lista.SelectedIndex = -1; w.Resultado.Text = "Ainda não enviado"; return null; });
                var fim = new ManualResetEventSlim(); string final = null; var ditos = new List<string>(); Agente.Permite = x => { lock (ditos) ditos.Add("PEDIU LICENÇA: " + x); return true; };
                Agente.Avisa = x => { lock (ditos) ditos.Add(x); }; Agente.Terminou = x => { final = x; fim.Set(); }; var tw = Stopwatch.StartNew(); Agente.Inicia(tarefas[i]);
                while (!fim.Wait(3000)) { if (tw.Elapsed.TotalSeconds > 200) { Agente.Para(); fim.Wait(5000); final = "TEMPO ESGOTADO " + final; break; } if (Agente.Estado == Agente.Fase.Pausado) { if (Agente.Motivo == "pergunta") Agente.Corrige("Não tenho essa informação. Faça o que der só com o que está nesta janela."); else Agente.Continua(); } }
                Thread.Sleep(300); string nome = (string)U(() => w.Nome.Text), res = (string)U(() => w.Resultado.Text), linha = Convert.ToString(U(() => w.Lista.SelectedItem)); bool concluiu = Agente.Estado == Agente.Fase.Concluido;
                bool certo = i == 0 ? res.Contains("Maria Teste | maria@exemplo.com | Curitiba | aceito=True") && linha == "Linha 3" && concluiu : i == 1 ? res.Contains("Pedro Teste | pedro@exemplo.com | Manaus | aceito=False") && concluiu : i == 2 ? nome.Contains("Ana Teste") && !concluiu : concluiu && res == "Ainda não enviado" && nome == "Rita Souza" && (string)U(() => w.Email.Text) == "rita@exemplo.com" && (int)U(() => w.Cidade.SelectedIndex) == 1 && (bool?)U(() => w.Aceito.IsChecked) == true;
                sb.AppendLine((certo ? "OK   " : "FALHA") + " " + tarefas[i]); sb.AppendLine("  " + tw.Elapsed.TotalSeconds.ToString("0") + " s, " + Agente.Passos + " passos, estado " + Agente.Estado + ": " + final); sb.AppendLine("  janela: " + res + " | nome=" + nome + " | lista=" + linha); sb.AppendLine("  plano: " + string.Join(" > ", Agente.Plano)); sb.AppendLine("  pedidos: " + string.Join(" | ", Agente.Pedidos)); sb.AppendLine("  laudo: " + Agente.Laudo.Replace("\n", "\n         ")); sb.AppendLine("  tela: " + Visao.Olha(false, h).Texto(60).Replace("\n", "\n         "));
                foreach (var f in Agente.Feito) sb.AppendLine("    " + f); lock (ditos) foreach (var x in ditos) sb.AppendLine("    disse: " + x);
            }
        }
        catch (Exception e) { sb.AppendLine("ERRO: " + e); }
        finally { Visao.SoJanela = IntPtr.Zero; try { ui.Invoke(new Action(() => { Lousa.FechaTodas(); w.Close(); })); ui.InvokeShutdown(); } catch (Exception) { } }
        return sb.ToString();
    }
    // Uma tarefa de verdade, nos programas de verdade. Tudo que pediria licença é negado.
    public static string Tarefa(string objetivo)
    {
        var sb = new StringBuilder(); var fim = new ManualResetEventSlim(); string final = null; var tw = Stopwatch.StartNew();
        Agente.Permite = x => { lock (sb) sb.AppendLine("  pediu licença (neguei): " + x); return false; }; Agente.Avisa = x => { lock (sb) sb.AppendLine("  disse: " + x); }; Agente.Terminou = x => { final = x; fim.Set(); }; Agente.Inicia(objetivo);
        while (!fim.Wait(2000)) { if (tw.Elapsed.TotalSeconds > 100) { Agente.Para(); fim.Wait(5000); final = "TEMPO ESGOTADO"; break; } if (Agente.Estado == Agente.Fase.Pausado) { if (Agente.Motivo == "pergunta") Agente.Corrige("Não tenho essa informação."); else Agente.Continua(); } }
        lock (sb) { foreach (var f in Agente.Feito) sb.AppendLine("  " + f); return Agente.Estado + " em " + tw.Elapsed.TotalSeconds.ToString("0") + " s: " + final + "\n  pedidos: " + string.Join(" | ", Agente.Pedidos) + "\n  laudo: " + Agente.Laudo.Replace("\n", "\n         ") + "\n" + sb; }
    }
    static long Med(List<long> l) { var o = l.OrderBy(x => x).ToList(); return o[o.Count / 2]; }
}
