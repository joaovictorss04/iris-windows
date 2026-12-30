// Liga e desliga os dois motores que já estão no PC: o Qwen (pensa) e o Whisper (ouve). Nada sai do computador.
// Os dois só carregam quando você chama, soltam a memória depois de um tempo parados e fecham junto com a Íris.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;

public static class Motor
{
    const int MinutosParado = 10;
    // 20/12/2026: medido: com o ouvido desligado, a primeira escuta esperava ~7 s o Whisper carregar. Enquanto ela fica atenta ao nome, o ouvido fica carregado.
    public static bool ManterOuvido;
    public static bool OuvidoPronto { get { return pronto && ou != null && !ou.HasExited; } }
    static readonly string casa = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), chave = Guid.NewGuid().ToString("N"); static readonly bool semIa = Environment.GetEnvironmentVariable("IRIS_SEM_IA") != null;
    static readonly object tIa = new object(), tOu = new object(); static Process ia, ou; static string url; static DateTime usoIa = DateTime.Now, usoOu = DateTime.Now; static int ocupada; static IntPtr grupo; static Timer faxina;
    static string Existe(params string[] l) { return l.FirstOrDefault(x => !string.IsNullOrEmpty(x) && File.Exists(x)); }
    static string Servidor { get { return Existe(Cerebro.Dados.IaServidor, casa + @"\Wingover\llama\llama-server.exe"); } }
    static string Modelo { get { string p = casa + @"\Wingover\models"; return Existe(Cerebro.Dados.IaArquivo, Directory.Exists(p) ? Directory.GetFiles(p, "*.gguf").Where(x => !Path.GetFileName(x).StartsWith("mmproj")).OrderBy(x => x).FirstOrDefault() : null); } }
    static string Python { get { string p = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData) + @"\Programs\Python"; var l = new List<string> { Cerebro.Dados.Python }; if (Directory.Exists(p)) l.AddRange(Directory.GetDirectories(p, "Python3*").OrderByDescending(x => x).Select(x => x + @"\python.exe")); return l.FirstOrDefault(x => !string.IsNullOrEmpty(x) && File.Exists(x) && Directory.Exists(Path.Combine(Path.GetDirectoryName(x), @"Lib\site-packages\faster_whisper"))); } }
    static string Ajudante { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ouvido.py"); } }
    // 20/12/2026: o "olho" do Qwen3-VL (o arquivo mmproj que já está na pasta dos modelos): com ele a IA local lê a imagem da tela. Sem ele, ela segue só com texto.
    static string Olhos(string modelo) { if (Environment.GetEnvironmentVariable("IRIS_SEM_OLHOS") == "1") return ""; try { string p = Path.GetDirectoryName(modelo); var m = Directory.GetFiles(p, "mmproj*.gguf").OrderBy(x => x).FirstOrDefault(); return m == null ? "" : " --mmproj \"" + m + "\" --image-max-tokens 768"; } catch (Exception) { return ""; } }
    // Só nas provas: pensa no processador, para não disputar a placa de vídeo com a Íris que ele está usando.
    public static readonly bool NoProcessador = Environment.GetEnvironmentVariable("IRIS_IA_CPU") == "1";
    public static bool TemIa { get { return !semIa && Servidor != null && Modelo != null; } }
    static bool falhou;
    public static bool TemOuvido
    {
        get
        {
            string cache = casa + @"\.cache\huggingface\hub\models--";
            return !falhou && !semIa && File.Exists(Ajudante) && Python != null &&
                (Directory.Exists(cache + "Systran--faster-whisper-small") || Directory.Exists(cache + "mobiuslabsgmbh--faster-whisper-large-v3-turbo"));
        }
    }

    // ---------- pensar ----------
    public static string Chave { get { return url != null && ia != null ? chave : null; } }
    static string Pega(string u, int espera) { try { var q = (HttpWebRequest)WebRequest.Create(u); q.Proxy = null; q.Timeout = espera; using (var r = q.GetResponse()) using (var s = new StreamReader(r.GetResponseStream(), Encoding.UTF8)) return s.ReadToEnd(); } catch (Exception) { return null; } }
    // A interface consulta o estado enquanto a IA carrega em outra thread.
    // Não pode esperar pela trava que cobre toda a inicialização do servidor.
    public static bool IaAcordada
    {
        get
        {
            if (!Monitor.TryEnter(tIa)) return false;
            try { return url != null && (ia == null || !ia.HasExited); }
            finally { Monitor.Exit(tIa); }
        }
    }
    // Devolve o endereço do Qwen, carregando se preciso. Se o Wingover já estiver com ele aberto, usa o mesmo, para não ocupar a placa duas vezes.
    public static string AcordaIa()
    {
        lock (tIa)
        {
            usoIa = DateTime.Now; if (url != null) { if (ia != null && !ia.HasExited) return url; if (ia == null && Pega(url + "/health", 600) != null) return url; url = null; ia = null; }
            string m = Pega("http://127.0.0.1:8080/v1/models", 400); if (m != null && m.Contains("qwen3-vl-8b-instruct")) return url = "http://127.0.0.1:8080";
            string s = Servidor, a = Modelo; if (s == null || a == null) return null; int porta; var l = new TcpListener(IPAddress.Loopback, 0); l.Start(); porta = ((IPEndPoint)l.LocalEndpoint).Port; l.Stop(); string u = "http://127.0.0.1:" + porta;
            var i = new ProcessStartInfo(s, "--host 127.0.0.1 --port " + porta + " -m \"" + a + "\" -ngl " + (NoProcessador ? "0 -t 6" : "99") + " -c 12288 -np 1 -fa " + (NoProcessador ? "auto" : "on") + " --jinja --no-webui -a iris" + (Path.GetFileName(a).ToLowerInvariant().Contains("qwen3.5") ? " --chat-template-kwargs \"{\\\"enable_thinking\\\":false}\"" : "") + Olhos(a)) { UseShellExecute = false, CreateNoWindow = true, WorkingDirectory = Path.GetDirectoryName(s) }; i.EnvironmentVariables["LLAMA_API_KEY"] = chave; if (NoProcessador) i.EnvironmentVariables["CUDA_VISIBLE_DEVICES"] = "-1";
            var p = Process.Start(i); Prende(p); if (NoProcessador) try { p.PriorityClass = ProcessPriorityClass.BelowNormal; } catch (Exception) { } var fim = DateTime.Now.AddSeconds(240); while (DateTime.Now < fim && !p.HasExited) { if (Pega(u + "/health", 1500) != null) { ia = p; usoIa = DateTime.Now; Faxina(); return url = u; } Thread.Sleep(150); }
            try { if (!p.HasExited) p.Kill(); } catch (Exception) { } return null;
        }
    }
    public static List<Process> Ligados() { var l = new List<Process>(); lock (tIa) if (ia != null && !ia.HasExited) l.Add(ia); lock (tOu) if (ou != null && !ou.HasExited) l.Add(ou); return l; } // a IA e o ouvido, quando acordados
    public static void Ocupa(bool sim) { usoIa = DateTime.Now; if (sim) Interlocked.Increment(ref ocupada); else Interlocked.Decrement(ref ocupada); }

    // ---------- ouvir ----------
    public static bool Rapido; static bool pronto;
    public static bool AcordaOuvido()
    {
        lock (tOu)
        {
            usoOu = DateTime.Now; if (pronto && ou != null && !ou.HasExited) return true; pronto = false; string py = Python; if (py == null) return false;
            string cuda = casa + @"\Wingover\wingover\.venv\Lib\site-packages\nvidia\cublas\bin"; var p = Process.Start(new ProcessStartInfo(py, "-I -u \"" + Ajudante + "\" \"" + cuda + "\"") { UseShellExecute = false, CreateNoWindow = true, RedirectStandardInput = true, RedirectStandardOutput = true, RedirectStandardError = true, StandardOutputEncoding = Encoding.UTF8 });
            Prende(p); p.ErrorDataReceived += delegate { }; p.BeginErrorReadLine(); string l = p.StandardOutput.ReadLine(); if (l == null || !l.Contains("\"pronto\"")) { falhou = true; try { p.Kill(); } catch (Exception) { } return false; }
            Rapido = l.Contains("\"rapido\": true"); ou = p; pronto = true; Faxina(); return true;
        }
    }
    public static Dictionary<string, object> Manda(string op, byte[] som, bool parcial, string nomes)
    {
        lock (tOu)
        {
            usoOu = DateTime.Now; if (ou == null || ou.HasExited) throw new IOException("o ouvido fechou"); var js = new JavaScriptSerializer { MaxJsonLength = 20000000 };
            byte[] b = Encoding.UTF8.GetBytes(js.Serialize(new Dictionary<string, object> { { "op", op }, { "som", Convert.ToBase64String(som) }, { "parcial", parcial }, { "nomes", nomes } }) + "\n"); ou.StandardInput.BaseStream.Write(b, 0, b.Length); ou.StandardInput.BaseStream.Flush();
            string l = ou.StandardOutput.ReadLine(); if (l == null) throw new IOException("o ouvido fechou"); var r = (Dictionary<string, object>)js.DeserializeObject(l); if (r.ContainsKey("erro")) throw new IOException((string)r["erro"]); return r;
        }
    }

    // ---------- faxina ----------
    static void Faxina() { if (faxina == null) faxina = new Timer(delegate { if (ocupada == 0 && (DateTime.Now - usoIa).TotalMinutes > MinutosParado && Monitor.TryEnter(tIa)) try { Fecha(ref ia); url = null; } finally { Monitor.Exit(tIa); } if (!ManterOuvido && (DateTime.Now - usoOu).TotalMinutes > MinutosParado && Monitor.TryEnter(tOu)) try { pronto = false; Fecha(ref ou); } finally { Monitor.Exit(tOu); } }, null, 60000, 60000); }
    static void Fecha(ref Process p) { if (p == null) return; try { if (!p.HasExited) p.Kill(); } catch (Exception) { } p = null; }
    public static void Encerra() { Fecha(ref ia); Fecha(ref ou); }

    // Amarra os motores à Íris: se ela fechar, mesmo por erro, o Windows fecha os dois.
    static void Prende(Process p)
    {
        if (grupo == IntPtr.Zero) { grupo = CreateJobObject(IntPtr.Zero, null); int t = Marshal.SizeOf(typeof(LIMITES)); IntPtr m = Marshal.AllocHGlobal(t); Marshal.StructureToPtr(new LIMITES { Flags = 0x2000 }, m, false); SetInformationJobObject(grupo, 9, m, (uint)t); Marshal.FreeHGlobal(m); }
        AssignProcessToJobObject(grupo, p.Handle);
    }
    [StructLayout(LayoutKind.Sequential)] struct LIMITES { public long T1, T2; public uint Flags; public UIntPtr Min, Max; public uint Ativos; public UIntPtr Afin; public uint Pri, Esc; public ulong I1, I2, I3, I4, I5, I6; public UIntPtr M1, M2, M3, M4; }
    [DllImport("kernel32.dll", CharSet = CharSet.Unicode)] static extern IntPtr CreateJobObject(IntPtr a, string n);
    [DllImport("kernel32.dll")] static extern bool SetInformationJobObject(IntPtr j, int c, IntPtr i, uint t);
    [DllImport("kernel32.dll")] static extern bool AssignProcessToJobObject(IntPtr j, IntPtr p);
}

// O som do microfone, guardado só na memória enquanto você fala. Nos testes, o som vem de um arquivo e o microfone não abre.
public class Captura
{
    const int Taxa = 16000, Pedaco = 1600; readonly MemoryStream tudo = new MemoryStream(); readonly string arquivo; IntPtr h; volatile bool fechou; public double Nivel; Thread fio;
    public Captura(string wav) { arquivo = wav; }
    public Captura(string wav, byte[] antes) { arquivo = wav; if (antes != null) tudo.Write(antes, 0, antes.Length); }
    public double Limite; // > 0: guarda só os últimos tantos segundos (o "antes" que fica atento junto com o nome)
    public byte[] Ultimos(double seg) { lock (tudo) { long n = Math.Min(tudo.Length, (long)(seg * Taxa) * 2); var b = new byte[n]; Buffer.BlockCopy(tudo.GetBuffer(), (int)(tudo.Length - n), b, 0, (int)n); return b; } }
    public double Segundos { get { lock (tudo) return tudo.Length / 2.0 / Taxa; } }
    public byte[] Bytes() { lock (tudo) return tudo.ToArray(); }
    // Só o fim do som (os últimos "seg" segundos) e de que segundo ele começa: o ouvido não precisa reler tudo a cada 0,1 s.
    public byte[] Cauda(double seg, out double desde) { lock (tudo) { long n = Math.Min(tudo.Length, (long)(seg * Taxa) * 2); var b = new byte[n]; Buffer.BlockCopy(tudo.GetBuffer(), (int)(tudo.Length - n), b, 0, (int)n); desde = (tudo.Length - n) / 2.0 / Taxa; return b; } }
    void Guarda(byte[] b, int n) { int pico = 0; for (int i = 0; i + 1 < n; i += 2) pico = Math.Max(pico, Math.Abs((int)BitConverter.ToInt16(b, i))); Nivel = Math.Max(pico / 32768.0, Nivel * .7); lock (tudo) { tudo.Write(b, 0, n); long max = (long)(Limite * Taxa) * 2; if (Limite > 0 && tudo.Length > max + Taxa * 2) { var buf = tudo.GetBuffer(); long tira = tudo.Length - max; Buffer.BlockCopy(buf, (int)tira, buf, 0, (int)max); tudo.SetLength(max); tudo.Position = max; } } }
    public string Abre()
    {
        if (arquivo != null) { byte[] w = File.ReadAllBytes(arquivo); fio = new Thread(delegate() { int p = 44; var r = Stopwatch.StartNew(); long n = 0; while (!fechou) { var b = new byte[Pedaco]; int k = Math.Min(Pedaco, Math.Max(0, w.Length - p)); Array.Copy(w, Math.Min(p, w.Length), b, 0, k); p += k; Guarda(b, Pedaco); n += 50; int falta = (int)(n - r.ElapsedMilliseconds); if (falta > 0) Thread.Sleep(falta); } }) { IsBackground = true }; fio.Start(); return null; }
        var f = new FORMATO { Tag = 1, Canais = 1, Taxa = Taxa, PorSeg = Taxa * 2, Bloco = 2, Bits = 16 }; int e = waveInOpen(out h, -1, ref f, IntPtr.Zero, IntPtr.Zero, 0); if (e != 0) return e == 2 || e == 6 ? "Não achei o microfone." : "O Windows não deixou abrir o microfone.";
        fio = new Thread(Le) { IsBackground = true, Priority = ThreadPriority.AboveNormal }; fio.Start(); return null;
    }
    void Le()
    {
        int t = Marshal.SizeOf(typeof(CABECA)); var hs = new IntPtr[8]; for (int i = 0; i < 8; i++) { hs[i] = Marshal.AllocHGlobal(t); Marshal.StructureToPtr(new CABECA { Dados = Marshal.AllocHGlobal(Pedaco), Tam = Pedaco }, hs[i], false); waveInPrepareHeader(h, hs[i], t); waveInAddBuffer(h, hs[i], t); }
        waveInStart(h); int v = 0; var b = new byte[Pedaco];
        while (!fechou) { var c = (CABECA)Marshal.PtrToStructure(hs[v], typeof(CABECA)); if ((c.Flags & 1) == 0) { Thread.Sleep(8); continue; } if (c.Veio > 0) { Marshal.Copy(c.Dados, b, 0, c.Veio); Guarda(b, c.Veio); } waveInAddBuffer(h, hs[v], t); v = (v + 1) % 8; }
        waveInReset(h); foreach (IntPtr x in hs) { var c = (CABECA)Marshal.PtrToStructure(x, typeof(CABECA)); waveInUnprepareHeader(h, x, t); Marshal.FreeHGlobal(c.Dados); Marshal.FreeHGlobal(x); } waveInClose(h);
    }
    public void Fecha() { if (fechou) return; fechou = true; if (fio != null) fio.Join(600); Nivel = 0; }
    [StructLayout(LayoutKind.Sequential, Pack = 2)] struct FORMATO { public short Tag, Canais; public int Taxa, PorSeg; public short Bloco, Bits, Extra; }
    [StructLayout(LayoutKind.Sequential)] struct CABECA { public IntPtr Dados; public int Tam, Veio; public IntPtr U; public int Flags, Voltas; public IntPtr P, R; }
    [DllImport("winmm.dll")] static extern int waveInOpen(out IntPtr h, int d, ref FORMATO f, IntPtr c, IntPtr i, int fl);
    [DllImport("winmm.dll")] static extern int waveInPrepareHeader(IntPtr h, IntPtr c, int t);
    [DllImport("winmm.dll")] static extern int waveInUnprepareHeader(IntPtr h, IntPtr c, int t);
    [DllImport("winmm.dll")] static extern int waveInAddBuffer(IntPtr h, IntPtr c, int t);
    [DllImport("winmm.dll")] static extern int waveInStart(IntPtr h);
    [DllImport("winmm.dll")] static extern int waveInReset(IntPtr h);
    [DllImport("winmm.dll")] static extern int waveInClose(IntPtr h);
}
