// Quando ela cai ou fecha: anota o motivo em por-que-fechou.txt e, se foi um erro, volta sozinha.
using System; using System.Collections.Generic; using System.Diagnostics; using System.IO; using System.Text; using System.Threading; using System.Windows;
public static class Queda
{
    public static string Pasta = AppDomain.CurrentDomain.BaseDirectory, Volta = "--volta", Motivo; static readonly object tranca = new object(); static readonly List<DateTime> erros = new List<DateTime>(); static bool caindo;
    static string Arquivo { get { return Path.Combine(Pasta, "por-que-fechou.txt"); } }
    public static void Anota(string x)
    {
        lock (tranca) try { if (File.Exists(Arquivo) && new FileInfo(Arquivo).Length > 200000) { string[] l = File.ReadAllLines(Arquivo, Encoding.UTF8); File.WriteAllText(Arquivo, string.Join("\r\n", l, l.Length / 2, l.Length - l.Length / 2) + "\r\n", Encoding.UTF8); } File.AppendAllText(Arquivo, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " | " + x + "\r\n", Encoding.UTF8); } catch (Exception) { }
    }
    // erro num clique ou numa animação não derruba o programa; muitos seguidos, sim (melhor recomeçar limpa do que ficar quebrada)
    public static bool Aguenta(Exception e)
    {
        DateTime a = DateTime.Now; erros.RemoveAll(x => (a - x).TotalSeconds > 10); erros.Add(a); Anota("erro, continuei aberta: " + e); return erros.Count < 8;
    }
    public static void Protege(Application app)
    {
        app.DispatcherUnhandledException += (s, e) => { if (Aguenta(e.Exception)) e.Handled = true; };
        app.SessionEnding += delegate { Motivo = "o Windows está desligando ou saindo da conta"; };
        app.Exit += delegate { Anota("fechei: " + (Motivo ?? "outro programa pediu para fechar (instalador, atualização ou o próprio Windows)")); };
        AppDomain.CurrentDomain.UnhandledException += (s, e) => Cai(e.ExceptionObject);
    }
    // só uma Íris por vez; quem volta de uma queda espera a outra terminar de sair
    public static Mutex Unica(string nome, bool volta)
    {
        bool nova; var m = new Mutex(true, nome, out nova); if (nova) return m;
        if (volta) try { if (m.WaitOne(12000)) return m; } catch (AbandonedMutexException) { return m; }
        m.Dispose(); return null;
    }
    static void Cai(object erro)
    {
        lock (tranca) { if (caindo) return; caindo = true; }
        try { bool volto = (DateTime.Now - Process.GetCurrentProcess().StartTime).TotalSeconds > 45 || Environment.GetEnvironmentVariable("IRIS_PROVA_QUEDA") == "1"; // caiu logo ao abrir: não fica abrindo e caindo sem parar
            Anota((volto ? "caí por um erro e vou voltar: " : "caí por um erro logo ao abrir: ") + erro); try { Doca.Devolve(); } catch (Exception) { }
            if (volto && Volta != null) Process.Start(new ProcessStartInfo(Process.GetCurrentProcess().MainModule.FileName, Volta) { WorkingDirectory = AppDomain.CurrentDomain.BaseDirectory, UseShellExecute = false }); } catch (Exception) { }
        Environment.Exit(1); // sem a caixa "parou de funcionar" do Windows
    }
}
