// Coisas do computador: internet, rede, desempenho, limpeza, pastas, janelas e energia.
// O que apaga, move, desinstala ou desliga sempre pergunta antes, com o número de arquivos ou o tamanho na pergunta.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Web.Script.Serialization;
using Microsoft.Win32;

public static class Pc
{
    static readonly HashSet<string> Meus = new HashSet<string>("internet|rede|ip|computador|disco|limpeza|lixeira|lixeira-ver|organizar|organizar-desfaz|mesa|minimizar|maximizar|esquerda|direita|fechar-atual|fechar-tudo|desligar|reiniciar|sair|desligar-cancela|config|fala|ajuda|data|desinstalar|clicar|pular-anuncio".Split('|'));
    static readonly CultureInfo pt = new CultureInfo("pt-BR"); static readonly Random acaso = new Random();
    public static bool Sabe(string t) { return Meus.Contains(t); }
    static string N(double v) { return v >= 10 ? v.ToString("0", pt) : v.ToString("0.0", pt); }
    static string Tam(long b) { return b >= 1L << 30 ? (b / 1073741824.0).ToString("0.0", pt) + " GB" : Math.Max(1, b / 1048576) + " MB"; }
    static void Roda(string f, string a) { Process.Start(new ProcessStartInfo(f, a) { UseShellExecute = false, CreateNoWindow = true }); }
    static void Abre(string f) { Process.Start(new ProcessStartInfo(f) { UseShellExecute = true }); }

    // A pergunta antes do que é sério. Começando com "!", não há o que fazer: só avisa.
    public static string Pergunta(Acao a)
    {
        switch (a.Tipo)
        {
            case "vida": { string qv = Vida.Pergunta(a.Alvo); return qv ?? "!Não tem nada marcado numa pasta aberta. Clique uma vez no arquivo e me peça de novo."; }
            case "limpeza": long t = Velhos().Sum(x => x.Value); return t < 5 << 20 ? "!Está tudo limpo. Não achei temporário velho para apagar." : "Apagar " + Tam(t) + " de arquivos temporários?";
            case "lixeira": long n, b; Lixeira(out n, out b); return n == 0 ? "!A lixeira já está vazia." : "Esvaziar a lixeira de vez? São " + Tam(b) + ".";
            case "organizar": int k = Soltos(a.Alvo).Count; return k == 0 ? "!Já está organizado. Não tem arquivo solto." : "Organizar " + k + (k == 1 ? " arquivo" : " arquivos") + " de " + Nome(a.Alvo) + " em pastas?";
            case "desinstalar": App p = Cerebro.AchaApp(Cerebro.Limpa(a.Alvo)); if (p == null) return "!Não achei “" + a.Alvo + "” no computador."; a.Alvo = p.Nome; return "Desinstalar " + p.Nome + "?";
            case "fechar-tudo": int j = Telas.Lista().Count; return j == 0 ? "!Não tem janela aberta." : "Fechar " + (j == 1 ? "a janela aberta?" : "as " + j + " janelas abertas?");
            default: return a.Tipo == "desligar" ? "Desligar o computador?" : a.Tipo == "reiniciar" ? "Reiniciar o computador?" : a.Tipo == "sair" ? "Sair da sua conta do Windows?" : "Posso fazer isso?";
        }
    }

    public static string Faz(Acao a, Action<string> vai)
    {
        switch (a.Tipo)
        {
            case "fala": var o = a.Alvo.Split('|'); return o[acaso.Next(o.Length)].Trim();
            case "ajuda": return Habilidades.Resumo();
            case "clicar": return Clica.Faz(a);
            case "pular-anuncio": return Clica.PulaAnuncio();
            case "data": return "Hoje é " + DateTime.Now.ToString("dddd, d 'de' MMMM", pt) + ".";
            case "config": if (!a.Alvo.StartsWith("ms-settings:")) return "Não reconheci essa configuração."; Abre(a.Alvo); return "Abri as configurações.";
            case "internet": return Internet(vai);
            case "rede": return Rede();
            case "ip": var ip = Placa(); return ip == null ? "O computador está sem rede." : "Seu IP na rede de casa é " + Ip(ip) + ".";
            case "computador": return Computador();
            case "disco": var d = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory)); return "Tem " + Tam(d.AvailableFreeSpace) + " livres de " + Tam(d.TotalSize) + ".";
            case "limpeza": return Limpa();
            case "lixeira-ver": Process.Start("explorer.exe", "shell:RecycleBinFolder"); return "Abri a lixeira.";
            case "lixeira": return SHEmptyRecycleBin(IntPtr.Zero, null, 7) == 0 ? "Lixeira vazia." : "Não consegui esvaziar a lixeira.";
            case "organizar": return Organiza(a.Alvo);
            case "organizar-desfaz": return Desfaz();
            case "desinstalar": return Desinstala(a.Alvo);
            case "mesa": Shell(); return "";
            case "minimizar": case "maximizar": case "esquerda": case "direita": case "fechar-atual": { if (a.Tipo == "fechar-atual") { IntPtr hf = Visao.Frente(); var wf = Telas.Lista().FirstOrDefault(x => x.H == hf); return wf == null ? "Não tem janela aberta na tela." : Janelas.FechaUma(wf.H, wf.Titulo); } string rj = Janelas.Faz(new Acao { Tipo = "janela-app", Alvo = "ativa|" + a.Tipo }); return Comando.Falhou(rj) ? rj : ""; }
            case "fechar-tudo": var l = Telas.Lista(); foreach (var w in l) Telas.Fecha(w.H, w.Titulo); return "Pedi para fechar " + l.Count + (l.Count == 1 ? " janela." : " janelas.");
            case "desligar": Roda("shutdown.exe", "/s /t 15"); return "Desligando em 15 segundos. Diga “cancela o desligamento” se mudar de ideia.";
            case "reiniciar": Roda("shutdown.exe", "/r /t 15"); return "Reiniciando em 15 segundos. Diga “cancela o desligamento” se mudar de ideia.";
            case "desligar-cancela": Roda("shutdown.exe", "/a"); return "Cancelado. O computador fica ligado.";
            case "sair": Roda("shutdown.exe", "/l"); return "";
        }
        return "Isso eu ainda não sei fazer.";
    }
    static void Shell() { var t = new Thread(() => { try { dynamic s = Activator.CreateInstance(Type.GetTypeFromProgID("Shell.Application")); s.ToggleDesktop(); } catch (Exception) { } }); t.SetApartmentState(ApartmentState.STA); t.Start(); t.Join(4000); }

    // ---------- internet: baixa e envia dados vazios do teste público da Cloudflare por poucos segundos ----------
    static HttpWebRequest Req(string u) { var q = (HttpWebRequest)WebRequest.Create("https://speed.cloudflare.com/" + u); q.Timeout = q.ReadWriteTimeout = 9000; q.UserAgent = "Mozilla/5.0"; q.ServicePoint.ConnectionLimit = 12; return q; }
    static string Internet(Action<string> vai)
    {
        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; double ping = 9999; for (int i = 0, bom = 0; i < 8 && bom < 5; i++) try { var r = Stopwatch.StartNew(); using (var x = Req("__down?bytes=0").GetResponse()) { } if (bom++ > 0) ping = Math.Min(ping, r.Elapsed.TotalMilliseconds); } catch (Exception) { if (Placa() == null) return "Não consegui medir: o computador está sem internet."; Thread.Sleep(500); } // uma falha solta não derruba a medição
        if (ping == 9999) return "Não consegui medir agora. Tenta daqui a pouco.";
        double desce = Mede(5, 6.5, conta => { using (var r = Req("__down?bytes=50000000").GetResponse()) using (var s = r.GetResponseStream()) { var b = new byte[65536]; int n; while ((n = s.Read(b, 0, b.Length)) > 0 && conta(n)) { } } }, v => vai("Medindo a internet: " + N(v / 8) + " MB por segundo")); var lixo = new byte[65536];
        double sobe = Mede(3, 4.5, conta => { var q = Req("__up"); q.Method = "POST"; q.ContentType = "application/octet-stream"; q.ContentLength = 20000000; q.AllowWriteStreamBuffering = false; using (var s = q.GetRequestStream()) for (int i = 0; i < 20000000; i += lixo.Length) { int n = Math.Min(lixo.Length, 20000000 - i); s.Write(lixo, 0, n); if (!conta(n)) { q.Abort(); return; } } using (q.GetResponse()) { } }, v => vai("Agora enviando: " + N(v / 8) + " MB por segundo"));
        if (desce < .05) return "Não consegui medir a internet agora."; return (desce >= 200 ? "Muito rápida" : desce >= 50 ? "Está boa" : desce >= 10 ? "Está mais ou menos" : "Está lenta") + ": baixa " + N(desce / 8) + " MB/s (" + N(desce) + " mega), envia " + N(sobe / 8) + " MB/s, responde em " + N(ping) + " ms.";
    }
    static double Mede(int fios, double seg, Action<Func<int, bool>> f, Action<double> mostra)
    {
        long total = 0, base0 = 0; bool fim = false; var r = Stopwatch.StartNew(); for (int i = 0; i < fios; i++) { var t = new Thread(() => { while (!fim) try { f(n => { Interlocked.Add(ref total, n); return !fim; }); } catch (Exception) { Thread.Sleep(150); } }) { IsBackground = true }; t.Start(); }
        Thread.Sleep(1000); base0 = Interlocked.Read(ref total); double t0 = r.Elapsed.TotalSeconds, v = 0; while (r.Elapsed.TotalSeconds < seg) { Thread.Sleep(300); v = (Interlocked.Read(ref total) - base0) * 8 / 1e6 / (r.Elapsed.TotalSeconds - t0); mostra(v); } fim = true; return v; // o primeiro segundo não conta: a conexão ainda está acelerando
    }
    static NetworkInterface Placa() { return NetworkInterface.GetAllNetworkInterfaces().Where(x => x.OperationalStatus == OperationalStatus.Up && x.NetworkInterfaceType != NetworkInterfaceType.Loopback && x.GetIPProperties().GatewayAddresses.Any(g => g.Address.AddressFamily == AddressFamily.InterNetwork)).OrderByDescending(x => x.Speed).FirstOrDefault(); }
    static string Ip(NetworkInterface x) { var e = x.GetIPProperties().UnicastAddresses.FirstOrDefault(u => u.Address.AddressFamily == AddressFamily.InterNetwork); return e == null ? "?" : e.Address.ToString(); }
    static string Rede()
    {
        var x = Placa(); if (x == null) return "O computador está sem rede agora."; bool sem = x.NetworkInterfaceType == NetworkInterfaceType.Wireless80211; var t = new List<long>(); int perdeu = 0; using (var p = new Ping()) for (int i = 0; i < 5; i++) try { var r = p.Send("1.1.1.1", 1200); if (r.Status == IPStatus.Success) t.Add(r.RoundtripTime); else perdeu++; } catch (Exception) { perdeu++; }
        string como = sem ? "Wi-Fi" : "cabo"; if (t.Count == 0) return "Ligado por " + como + ", mas a internet não responde."; double m = t.Average(); return "Internet funcionando por " + como + ". Responde em " + N(Math.Max(1, m)) + " ms" + (perdeu > 0 ? ", com falhas: perdeu " + perdeu + " de 5." : m < 40 ? ", sem falhas." : ", um pouco devagar.");
    }
    static string Computador()
    {
        var m = new MEMORIA { Tam = 64 }; GlobalMemoryStatusEx(ref m); long o1, k1, u1, o2, k2, u2; GetSystemTimes(out o1, out k1, out u1); Thread.Sleep(900); GetSystemTimes(out o2, out k2, out u2); double tudo = (k2 - k1) + (u2 - u1); int cpu = tudo <= 0 ? 0 : (int)Math.Round(100 * (tudo - (o2 - o1)) / tudo); var d = new DriveInfo(Path.GetPathRoot(Environment.SystemDirectory));
        return (cpu < 70 && m.Uso < 85 ? "Está tranquilo" : "Está puxado") + ": processador em " + cpu + "%, memória em " + m.Uso + "%, " + Tam(d.AvailableFreeSpace) + " livres no disco.";
    }

    // ---------- limpeza: só a pasta temporária do Windows, e só o que ninguém mexe há uma semana ----------
    static string Temporaria { get { return Environment.GetEnvironmentVariable("IRIS_PASTA_TESTE") != null ? Path.Combine(Environment.GetEnvironmentVariable("IRIS_PASTA_TESTE"), "temp") : Path.GetTempPath(); } }
    static List<KeyValuePair<string, long>> Velhos()
    {
        var l = new List<KeyValuePair<string, long>>(); DateTime corte = DateTime.Now.AddDays(-7); if (!Directory.Exists(Temporaria)) return l;
        foreach (string x in Directory.GetFileSystemEntries(Temporaria)) try
        {
            if ((File.GetAttributes(x) & FileAttributes.ReparsePoint) != 0) continue; if (Path.GetFileName(x).Equals("claude", StringComparison.OrdinalIgnoreCase)) continue;
            if (File.Exists(x)) { var f = new FileInfo(x); if (f.LastWriteTime < corte && f.CreationTime < corte) l.Add(new KeyValuePair<string, long>(x, f.Length)); continue; }
            if (Directory.GetCreationTime(x) >= corte || Directory.GetLastWriteTime(x) >= corte) continue; var fs = new DirectoryInfo(x).GetFileSystemInfos("*", SearchOption.AllDirectories); if (fs.Any(f => (f.Attributes & FileAttributes.ReparsePoint) != 0 || f.LastWriteTime >= corte)) continue; l.Add(new KeyValuePair<string, long>(x, fs.OfType<FileInfo>().Sum(f => f.Length)));
        }
        catch (Exception) { }
        return l;
    }
    static string Limpa() { long t = 0; int n = 0; foreach (var x in Velhos()) try { if (File.Exists(x.Key)) File.Delete(x.Key); else Directory.Delete(x.Key, true); t += x.Value; n++; } catch (Exception) { } return n == 0 ? "Não consegui apagar nada: está tudo em uso." : "Pronto, liberei " + Tam(t) + "."; }
    static void Lixeira(out long n, out long b) { var i = new LIXO { Tam = Marshal.SizeOf(typeof(LIXO)) }; SHQueryRecycleBin(null, ref i); n = i.Itens; b = i.Bytes; }

    // ---------- pastas: move os arquivos soltos para subpastas por tipo. Nunca apaga nem escreve por cima, e dá para desfazer ----------
    static readonly string[] Tipos = { "Imagens|jpg jpeg png gif webp bmp svg heic ico psd ai", "Documentos|pdf doc docx txt rtf odt md ppt pptx epub", "Planilhas|xls xlsx xlsm csv ods pbix", "Vídeos|mp4 mkv mov avi webm wmv", "Músicas e áudios|mp3 wav flac ogg m4a opus", "Compactados|zip rar 7z gz tar", "Instaladores|exe msi msix appx iso" };
    static string Pasta(string q) { string t = Environment.GetEnvironmentVariable("IRIS_PASTA_TESTE"); if (t != null) return t; if (q == "mesa") return Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory); IntPtr p; Guid g = new Guid("374DE290-123F-4565-9164-39C4925E467B"); if (SHGetKnownFolderPath(ref g, 0, IntPtr.Zero, out p) != 0) return ""; string r = Marshal.PtrToStringUni(p); Marshal.FreeCoTaskMem(p); return r; }
    static string Nome(string q) { return q == "mesa" ? "Área de Trabalho" : "Downloads"; }
    static string Para(string f) { string e = Path.GetExtension(f).TrimStart('.').ToLowerInvariant(); var t = Tipos.FirstOrDefault(x => x.Split('|')[1].Split(' ').Contains(e)); return t == null ? "Outros" : t.Split('|')[0]; }
    static List<string> Soltos(string q) { string d = Pasta(q); return d == "" || !Directory.Exists(d) ? new List<string>() : Directory.GetFiles(d).Where(f => (File.GetAttributes(f) & (FileAttributes.Hidden | FileAttributes.System)) == 0 && !Regex.IsMatch(f, @"\.(lnk|url|crdownload|part|tmp|ini)$", RegexOptions.IgnoreCase)).ToList(); }
    static string Diario { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ultima-organizacao.json"); } }
    static string Organiza(string q)
    {
        var feito = new List<string[]>(); string d = Pasta(q); foreach (string f in Soltos(q)) try { string p = Path.Combine(d, Para(f)), n = Path.Combine(p, Path.GetFileName(f)); Directory.CreateDirectory(p); for (int i = 2; File.Exists(n); i++) n = Path.Combine(p, Path.GetFileNameWithoutExtension(f) + " (" + i + ")" + Path.GetExtension(f)); File.Move(f, n); feito.Add(new[] { f, n }); } catch (Exception) { }
        File.WriteAllText(Diario, new JavaScriptSerializer { MaxJsonLength = 20000000 }.Serialize(feito), new UTF8Encoding(false)); return "Organizei " + feito.Count + (feito.Count == 1 ? " arquivo" : " arquivos") + ". Para voltar, diga “desfaz a organização”.";
    }
    static string Desfaz() { if (!File.Exists(Diario)) return "Não tem organização para desfazer."; int n = 0; foreach (var p in new JavaScriptSerializer { MaxJsonLength = 20000000 }.Deserialize<List<string[]>>(File.ReadAllText(Diario, Encoding.UTF8))) try { if (File.Exists(p[1]) && !File.Exists(p[0])) { File.Move(p[1], p[0]); n++; string d = Path.GetDirectoryName(p[1]); if (!Directory.EnumerateFileSystemEntries(d).Any()) Directory.Delete(d); } } catch (Exception) { } File.Delete(Diario); return "Voltei " + n + (n == 1 ? " arquivo" : " arquivos") + " para o lugar."; }

    // ---------- desinstalar: abre o desinstalador do próprio programa; os da loja, pela tela do Windows ----------
    static string Desinstala(string nome)
    {
        string alvo = Cerebro.Limpa(nome); foreach (var r in new[] { Registry.CurrentUser, Registry.LocalMachine }) foreach (string c in new[] { @"Software\Microsoft\Windows\CurrentVersion\Uninstall", @"Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Uninstall" }) using (var k = r.OpenSubKey(c)) if (k != null) foreach (string s in k.GetSubKeyNames()) using (var x = k.OpenSubKey(s))
        {
            string n = x.GetValue("DisplayName") as string, u = x.GetValue("UninstallString") as string; if (string.IsNullOrEmpty(n) || string.IsNullOrEmpty(u)) continue; string ln = Cerebro.Limpa(n); if (ln != alvo && !Regex.IsMatch(ln, "^" + Regex.Escape(alvo) + @"( (version )?\d[\d .]*| x64| 64 bit)*$")) continue;
            var m = Regex.Match(u, "^\\s*\"([^\"]+)\"\\s*(.*)$"); if (!m.Success) m = Regex.Match(u, @"^\s*(.+?\.exe)\s*(.*)$", RegexOptions.IgnoreCase); if (!m.Success) break; Process.Start(new ProcessStartInfo(m.Groups[1].Value, m.Groups[2].Value) { UseShellExecute = true }); return "Abri o desinstalador de " + nome + ".";
        }
        Abre("ms-settings:appsfeatures"); return "Esse sai pela tela do Windows, que eu abri. Procure " + nome + ".";
    }

    static string Janela(string q)
    {
        var a = Telas.Lista().FirstOrDefault(x => !x.Minimizada); if (a == null) return "Não tem janela aberta na tela."; if (q == "fechar-atual") return Telas.Fecha(a.H, a.Titulo); if (q == "minimizar") { ShowWindow(a.H, 6); return ""; } if (q == "maximizar") { ShowWindow(a.H, 3); return ""; }
        ShowWindow(a.H, 9); var w = System.Windows.Forms.Screen.PrimaryScreen.WorkingArea; SetWindowPos(a.H, IntPtr.Zero, q == "esquerda" ? w.Left : w.Left + w.Width / 2, w.Top, w.Width / 2, w.Height, 0x14); return "";
    }
    [StructLayout(LayoutKind.Sequential)] struct MEMORIA { public uint Tam, Uso; public ulong A, B, C, D, E, F, G; } [StructLayout(LayoutKind.Sequential)] struct LIXO { public int Tam; public long Bytes, Itens; }
    [DllImport("kernel32.dll")] static extern bool GlobalMemoryStatusEx(ref MEMORIA m);
    [DllImport("kernel32.dll")] static extern bool GetSystemTimes(out long o, out long k, out long u);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern int SHQueryRecycleBin(string r, ref LIXO i);
    [DllImport("shell32.dll", CharSet = CharSet.Unicode)] static extern int SHEmptyRecycleBin(IntPtr h, string r, uint f);
    [DllImport("shell32.dll")] static extern int SHGetKnownFolderPath(ref Guid g, uint f, IntPtr t, out IntPtr p);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int n);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr d, int x, int y, int w, int a, uint f);
}
