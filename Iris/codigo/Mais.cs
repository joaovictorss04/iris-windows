// Coisas do dia a dia que ela aprendeu em 20/12/2026: mexer no navegador (rolar, voltar, abas), procurar no YouTube, previsão de amanhã e da semana,
// achar arquivos, ditar texto no campo aberto, deixar mensagem e e-mail prontos (quem envia é você), brilho do monitor e Wi-Fi.
// Nada aqui apaga, envia ou desliga sem você: mensagem e e-mail só ficam escritos; desligar o Wi-Fi pergunta antes.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

public static class Mais
{
    static readonly CultureInfo pt = new CultureInfo("pt-BR");

    // ---------- teclas ----------
    const byte Ctrl = 0x11, Shift = 0x10, Alt = 0x12;
    static bool Frente(IntPtr h)
    {
        if (IsIconic(h)) ShowWindow(h, 9);
        for (int i = 0; i < 3 && GetForegroundWindow() != h; i++) { if (!SetForegroundWindow(h)) { keybd_event(Alt, 0, 0, UIntPtr.Zero); keybd_event(Alt, 0, 2, UIntPtr.Zero); SetForegroundWindow(h); } Thread.Sleep(150); }
        return GetForegroundWindow() == h;
    }
    static void Teclas(params byte[] k) { foreach (byte x in k) keybd_event(x, 0, Estendida(x) ? 1u : 0u, UIntPtr.Zero); for (int i = k.Length - 1; i >= 0; i--) keybd_event(k[i], 0, (Estendida(k[i]) ? 1u : 0u) | 2u, UIntPtr.Zero); Thread.Sleep(60); }
    static bool Estendida(byte x) { return x >= 0x21 && x <= 0x28; } // PageUp, PageDown, End, Home, setas

    // ---------- navegador ----------
    public static string Navegador(string q, int vezes)
    {
        IntPtr h; string t; int quanto = vezes; vezes = Math.Max(1, Math.Min(10, vezes));
        // Descer e subir valem para o programa que está na frente, qualquer que seja, e ela confere se a página andou.
        if (q == "desce" || q == "sobe" || q == "topo" || q == "fim") { h = Visao.Frente(); return h == IntPtr.Zero ? "Não tem nenhuma janela na frente." : Rolagem.Anda(h, q == "fim" ? 2000 : q == "topo" ? -2000 : Rolagem.Telas(quanto) * (q == "sobe" ? -1 : 1)); }
        if (!Clica.Navegador(out h, out t)) return "Não achei um navegador aberto.";
        if (!Frente(h)) return "Não consegui trazer o navegador para a frente. Clica nele e me pede de novo.";
        switch (q)
        {
            case "voltar": for (int i = 0; i < vezes; i++) Teclas(Alt, 0x25); return "";
            case "avancar": Teclas(Alt, 0x27); return "";
            case "recarregar": Teclas(0x74); return "Recarreguei a página.";
            case "nova-aba": Teclas(Ctrl, 0x54); return "";
            case "fecha-aba": Teclas(Ctrl, 0x57); return "Fechei a aba.";
            case "proxima-aba": for (int i = 0; i < vezes; i++) Teclas(Ctrl, 0x09); return "";
            case "aba-anterior": for (int i = 0; i < vezes; i++) Teclas(Ctrl, Shift, 0x09); return "";
            case "reabre-aba": Teclas(Ctrl, Shift, 0x54); return "Reabri a última aba fechada.";
            case "tela-cheia": Teclas(0x7A); return "";
            case "zoom-mais": Teclas(Ctrl, 0xBB); return "";
            case "zoom-menos": Teclas(Ctrl, 0xBD); return "";
            default: return "Isso eu ainda não sei fazer no navegador.";
        }
    }

    // A busca explícita continua disponível. Nunca presumir que o primeiro resultado é o pedido.
    public static string Youtube(string busca, bool toca)
    {
        IntPtr h;
        if (toca && Clica.YoutubeNaFrente(out h)) return Capa.Faz(busca, Capa.Nome);
        Cerebro.Navega("https://www.youtube.com/results?search_query=" + Uri.EscapeDataString(busca));
        return "Procurando “" + busca + "” no YouTube.";
    }

    // ---------- previsão: amanhã, um dia da semana, ou a semana toda ----------
    static readonly string[] Dias = { "domingo", "segunda", "terca", "quarta", "quinta", "sexta", "sabado" };
    public static string Previsao(string quando)
    {
        if (string.IsNullOrEmpty(Cerebro.Dados.Cidade)) return "Me diga sua cidade. Por exemplo: minha cidade é Recife."; return Previsao(quando, Cerebro.Dados.Cidade, Cerebro.Dados.Lat, Cerebro.Dados.Lon);
    }
    public static string Previsao(string quando, string cidade, double lat, double lon)
    {
        var l = Tempo.Semana(lat, lon); if (l.Count == 0) return "Não consegui a previsão agora.";
        Func<Dia, string> Um = d => Tempo.Nome(d.Codigo).ToLower() + ", máxima de " + d.Max + "° e mínima de " + d.Min + "°, chance de chuva " + d.Chuva + "%";
        if (quando == "semana")
        {
            var p = l.Take(7).Select(d => (d.Data == DateTime.Today ? "hoje" : d.Data == DateTime.Today.AddDays(1) ? "amanhã" : d.Data.ToString("ddd", pt).TrimEnd('.')) + " " + d.Max + "°/" + d.Min + "°" + (d.Chuva >= 50 ? " chuva " + d.Chuva + "%" : ""));
            int quente = l.Max(d => d.Max); var chove = l.Where(d => d.Chuva >= 60).Select(d => d.Data == DateTime.Today ? "hoje" : d.Data == DateTime.Today.AddDays(1) ? "amanhã" : d.Data.ToString("dddd", pt)).ToList();
            return "Semana em " + cidade + ": " + string.Join("; ", p) + ". " + (chove.Count == 0 ? "Sem dia de chuva forte à vista." : "Mais chance de chuva: " + string.Join(", ", chove) + ".");
        }
        DateTime alvo = DateTime.Today.AddDays(1); string nome = "Amanhã";
        if (quando == "depois de amanha") { alvo = DateTime.Today.AddDays(2); nome = "Depois de amanhã"; }
        else { int k = Array.IndexOf(Dias, quando); if (k >= 0) { int falta = (k - (int)DateTime.Today.DayOfWeek + 7) % 7; if (falta == 0) falta = 7; alvo = DateTime.Today.AddDays(falta); nome = Um1(alvo.ToString("dddd", pt)); } }
        var dia = l.FirstOrDefault(d => d.Data == alvo); if (dia == null) return "Só tenho a previsão dos próximos 7 dias.";
        return nome + " em " + cidade + ": " + Um(dia) + "." + (dia.Chuva >= 60 ? " Leva guarda-chuva." : "");
    }
    static string Um1(string s) { return s.Length == 0 ? s : char.ToUpper(s[0]) + s.Substring(1); }

    // ---------- achar arquivos: procura pelo nome nas pastas dele (Área de Trabalho, Documentos, Downloads, Imagens, Vídeos, Músicas, OneDrive) ----------
    static readonly Dictionary<string, string> Tipo = new Dictionary<string, string> {
        { "pdf", "pdf" }, { "planilha", "xlsx xls xlsm csv ods" }, { "excel", "xlsx xls xlsm csv" }, { "documento", "pdf docx doc txt odt rtf md" }, { "word", "docx doc" }, { "texto", "txt md docx doc" },
        { "foto", "jpg jpeg png heic webp gif bmp" }, { "imagem", "jpg jpeg png heic webp gif bmp svg" }, { "print", "png jpg jpeg" }, { "video", "mp4 mkv mov avi webm wmv" },
        { "apresentacao", "pptx ppt key odp pdf" }, { "slide", "pptx ppt pdf" }, { "musica", "mp3 wav flac m4a ogg" }, { "audio", "mp3 wav flac m4a ogg opus" }, { "zip", "zip rar 7z" }, { "instalador", "exe msi" } };
    static readonly HashSet<string> Vazias = new HashSet<string>("o|a|os|as|um|uma|de|do|da|dos|das|que|eu|meu|minha|meus|minhas|aquele|aquela|aqueles|aquelas|esse|essa|este|esta|arquivo|arquivos|pasta|baixei|salvei|fiz|criei|mandei|recebi|ontem|hoje|semana|passada|ultimo|ultima|novo|nova|com|no|na|nos|nas|em|pra|para|sobre|ai|cade|onde|ta|esta|fica|foi|parar|acha|ache|achar|encontra|encontre|procura|procure|busca|busque|computador|pc".Split('|'));
    public static string Acha(string pedido)
    {
        string f = Cerebro.Limpa(pedido); var ext = new HashSet<string>(); var termos = new List<string>(); bool ultimo = Regex.IsMatch(f, @"\b(ultim[oa]s?|mais (novo|nova|recente))\b");
        foreach (string w in f.Split(' '))
        {
            string s = w.EndsWith("s") && w.Length > 4 ? w.Substring(0, w.Length - 1) : w; string e; if (s == "apresentacoe") s = "apresentacao";
            if (Tipo.TryGetValue(s, out e)) { foreach (string x in e.Split(' ')) ext.Add(x); continue; }
            if (w.Length >= 2 && !Vazias.Contains(w)) termos.Add(w.Length > 5 ? w.Substring(0, 5) : w);
        }
        if (termos.Count == 0 && ext.Count == 0) return "Achar o quê? Diga um pedaço do nome, por exemplo “cadê o PDF do hackathon”.";
        var achados = new List<KeyValuePair<FileInfo, int>>(); var r = Stopwatch.StartNew(); int vistos = 0;
        foreach (string raiz in Raizes()) Varre(raiz, 0, x => { vistos++; if (ext.Count > 0 && !ext.Contains(x.Extension.TrimStart('.').ToLowerInvariant())) return; string n = Cerebro.Limpa(Path.GetFileNameWithoutExtension(x.Name) + " " + x.Directory.Name); int nota = termos.Count(t => n.Contains(t)); if (termos.Count == 0 || nota >= Math.Max(1, termos.Count - (termos.Count >= 3 ? 1 : 0))) achados.Add(new KeyValuePair<FileInfo, int>(x, nota)); }, () => r.ElapsedMilliseconds > 6000 || vistos > 150000);
        if (achados.Count == 0) return "Não achei" + (termos.Count > 0 ? " nenhum arquivo com “" + string.Join(" ", f.Split(' ').Where(w => w.Length >= 2 && !Vazias.Contains(w) && !Tipo.ContainsKey(w) && !Tipo.ContainsKey(w.TrimEnd('s')))) + "” no nome" : " esse tipo de arquivo") + " nas suas pastas.";
        var l = achados.OrderByDescending(x => ultimo ? 0 : x.Value).ThenByDescending(x => x.Key.LastWriteTime).Select(x => x.Key).ToList(); var a = l[0];
        if (Environment.GetEnvironmentVariable("IRIS_PASTA_TESTE") == null) Process.Start("explorer.exe", "/select,\"" + a.FullName + "\"");
        string resto = l.Count > 1 ? " Também tem: " + string.Join(", ", l.Skip(1).Take(2).Select(x => "“" + x.Name + "”")) + (l.Count > 3 ? " e mais " + (l.Count - 3) : "") + "." : "";
        return "Achei “" + a.Name + "” em " + Onde(a.DirectoryName) + ", de " + a.LastWriteTime.ToString("dd/MM", pt) + ". Abri a pasta com ele marcado." + resto;
    }
    // Os arquivos com esses pedaços no nome (ou no nome da pasta), do mais parecido e mais novo para o mais antigo. Sem abrir nada.
    public static List<FileInfo> Arquivos(IEnumerable<string> pedacos, string extensoes)
    {
        var ext = new HashSet<string>(extensoes.Split(' ')); var termos = pedacos.Where(w => w.Length >= 2).Select(w => w.Length > 5 ? w.Substring(0, 5) : w).ToList(); var l = new List<KeyValuePair<FileInfo, int>>(); var r = Stopwatch.StartNew(); int vistos = 0;
        foreach (string raiz in Raizes()) Varre(raiz, 0, x => { vistos++; if (!ext.Contains(x.Extension.TrimStart('.').ToLowerInvariant())) return; string n = Cerebro.Limpa(Path.GetFileNameWithoutExtension(x.Name)), d = Cerebro.Limpa(x.Directory.Name); int nota = termos.Sum(t => n.Contains(t) ? 3 : d.Contains(t) ? 1 : 0); if (termos.Count == 0 || termos.All(t => n.Contains(t) || d.Contains(t))) l.Add(new KeyValuePair<FileInfo, int>(x, nota)); }, () => r.ElapsedMilliseconds > 6000 || vistos > 150000);
        return l.OrderByDescending(x => x.Value).ThenByDescending(x => x.Key.LastWriteTime).Select(x => x.Key).ToList();
    }
    static IEnumerable<string> Raizes()
    {
        string t = Environment.GetEnvironmentVariable("IRIS_PASTA_TESTE"); if (t != null) { yield return t; yield break; }
        string u = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile); var vistos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string p in new[] { Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), Path.Combine(u, "Downloads"), Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), Environment.GetFolderPath(Environment.SpecialFolder.MyMusic), Environment.GetEnvironmentVariable("OneDrive") ?? "" })
            if (p != "" && Directory.Exists(p) && vistos.Add(p)) yield return p;
    }
    static readonly HashSet<string> Pula = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "node_modules", ".git", "AppData", "bin", "obj", "__pycache__", ".venv", "venv", "site-packages", ".cache", "$RECYCLE.BIN" };
    static void Varre(string d, int fundo, Action<FileInfo> cada, Func<bool> chega)
    {
        if (fundo > 7 || chega()) return; DirectoryInfo di; try { di = new DirectoryInfo(d); if ((di.Attributes & FileAttributes.ReparsePoint) != 0 && fundo > 0) return; } catch (Exception) { return; }
        try { foreach (var x in di.EnumerateFiles()) { if ((x.Attributes & (FileAttributes.Hidden | FileAttributes.System)) != 0) continue; cada(x); if (chega()) return; } } catch (Exception) { }
        try { foreach (var s in di.EnumerateDirectories()) { if (Pula.Contains(s.Name) || s.Name.StartsWith(".") || (s.Attributes & (FileAttributes.Hidden | FileAttributes.System)) != 0) continue; Varre(s.FullName, fundo + 1, cada, chega); if (chega()) return; } } catch (Exception) { }
    }
    static string Onde(string d)
    {
        string u = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
        foreach (var p in new[] { new[] { Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory), "Área de Trabalho" }, new[] { Path.Combine(u, "Downloads"), "Downloads" }, new[] { Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "Documentos" }, new[] { Environment.GetFolderPath(Environment.SpecialFolder.MyPictures), "Imagens" }, new[] { Environment.GetFolderPath(Environment.SpecialFolder.MyVideos), "Vídeos" } })
            if (d.StartsWith(p[0], StringComparison.OrdinalIgnoreCase)) return p[1] + d.Substring(p[0].Length).Replace('\\', '/');
        return d;
    }

    // ---------- ditar: escreve o texto no campo que está aberto na janela da frente, letra por letra (não mexe na área de transferência) ----------
    public static string Escreve(string texto)
    {
        texto = (texto ?? "").Trim(); if (texto == "") return "Escrever o quê? Diga, por exemplo, “escreve: bom dia, pessoal”.";
        var j = Telas.Lista().FirstOrDefault(x => !x.Minimizada); if (j == null) return "Não tem janela aberta para eu escrever.";
        if (!Frente(j.H)) return "Não consegui chegar no campo. Clica onde quer o texto e me pede de novo.";
        Thread.Sleep(120); if (CampoDeSenha()) return "Isso é um campo de senha: aí eu não escrevo.";
        var l = new List<ENTRADA>(); foreach (char c in texto.Replace("\r", "").Replace('\n', ' ')) { l.Add(Letra(c, false)); l.Add(Letra(c, true)); }
        for (int i = 0; i < l.Count; i += 40) { var p = l.Skip(i).Take(40).ToArray(); SendInput((uint)p.Length, p, Marshal.SizeOf(typeof(ENTRADA))); Thread.Sleep(15); }
        return "Escrevi em “" + Telas.Curto(j) + "”.";
    }
    static bool CampoDeSenha() { try { var f = System.Windows.Automation.AutomationElement.FocusedElement; return f != null && (bool)f.GetCurrentPropertyValue(System.Windows.Automation.AutomationElement.IsPasswordProperty); } catch (Exception) { return false; } }
    static ENTRADA Letra(char c, bool solta) { return new ENTRADA { Tipo = 1, K = new TECLA { Vk = 0, Scan = (ushort)c, Flags = 4u | (solta ? 2u : 0u) } }; }

    // ---------- WhatsApp: abre a conversa de alguém pela busca do próprio WhatsApp (Ctrl+F, o nome, Enter). Não lê nem envia nada ----------
    public static string Conversa(string nome)
    {
        nome = (nome ?? "").Trim().TrimEnd('.', '!', '?'); if (nome == "") return "Conversa com quem? Diga, por exemplo, “abre a conversa do Rodrigo”.";
        IntPtr h = Zap();
        if (h == IntPtr.Zero) { try { Process.Start(new ProcessStartInfo("whatsapp:") { UseShellExecute = true }); } catch (Exception) { return "Não achei o WhatsApp instalado."; } for (int i = 0; i < 40 && h == IntPtr.Zero; i++) { Thread.Sleep(250); h = Zap(); } if (h == IntPtr.Zero) return "O WhatsApp não abriu a tempo. Pede de novo daqui a pouco."; Thread.Sleep(2500); }
        if (!Frente(h)) return "Não consegui trazer o WhatsApp para a frente. Clica nele e me pede de novo.";
        Thread.Sleep(350); Teclas(Ctrl, 0x46); Thread.Sleep(450); Teclas(Ctrl, 0x41); Thread.Sleep(80);
        var l = new List<ENTRADA>(); foreach (char c in nome) { l.Add(Letra(c, false)); l.Add(Letra(c, true)); } SendInput((uint)l.Count, l.ToArray(), Marshal.SizeOf(typeof(ENTRADA)));
        Thread.Sleep(1300); Teclas(0x0D);
        return "Abri a conversa com " + nome + " no WhatsApp. Se abriu a errada, fala o nome do jeito que está salvo.";
    }
    static IntPtr Zap()
    {
        foreach (var p in Process.GetProcesses()) { try { if (p.ProcessName.StartsWith("WhatsApp", StringComparison.OrdinalIgnoreCase) && p.MainWindowHandle != IntPtr.Zero) return p.MainWindowHandle; } catch (Exception) { } }
        return IntPtr.Zero;
    }

    // ---------- mensagem e e-mail: deixa escrito; quem escolhe o contato e aperta enviar é você ----------
    public static string Mensagem(string para, string texto)
    {
        string u = "whatsapp://send" + (texto != "" ? "?text=" + Uri.EscapeDataString(texto) : "");
        try { Process.Start(new ProcessStartInfo(u) { UseShellExecute = true }); }
        catch (Exception) { Cerebro.Navega("https://web.whatsapp.com/send" + (texto != "" ? "?text=" + Uri.EscapeDataString(texto) : "")); }
        if (texto == "") return "Abri o WhatsApp" + (para != "" ? ": procure " + para + " e escreva." : ".") + " Na próxima, diga o texto junto: “manda mensagem pro Pedro dizendo que já chego”.";
        return "Deixei escrito no WhatsApp: “" + texto + "”. " + (para != "" ? "Escolha " + para + " e aperte enviar." : "Escolha o contato e aperte enviar.") + " Eu não envio sozinha.";
    }
    public static string Email(string para, string assunto, string texto)
    {
        string to = Regex.IsMatch(para, @"^\S+@\S+\.\S+$") ? para : "";
        Cerebro.Navega("https://mail.google.com/mail/?view=cm&fs=1" + (to != "" ? "&to=" + Uri.EscapeDataString(to) : "") + (assunto != "" ? "&su=" + Uri.EscapeDataString(assunto) : "") + (texto != "" ? "&body=" + Uri.EscapeDataString(texto) : ""));
        return "Abri um e-mail novo no Gmail" + (texto != "" ? " com o texto" : "") + ". " + (to == "" && para != "" ? "Coloque o e-mail de " + para + " no Para, confira e aperte enviar." : "Confira e aperte enviar.") + " Eu não envio sozinha.";
    }

    // ---------- brilho do monitor, pelo cabo (DDC/CI). Só funciona em monitor que aceita; senão, explica ----------
    public static string Brilho(string como, int n)
    {
        var mons = new List<IntPtr>(); EnumDisplayMonitors(IntPtr.Zero, IntPtr.Zero, (m, dc, r, d) => { mons.Add(m); return true; }, IntPtr.Zero);
        int mudou = 0, valor = -1;
        foreach (var m in mons)
        {
            uint q; if (!GetNumberOfPhysicalMonitorsFromHMONITOR(m, out q) || q == 0) continue; var ps = new FISICO[q]; if (!GetPhysicalMonitorsFromHMONITOR(m, q, ps)) continue;
            try
            {
                foreach (var p in ps)
                {
                    uint min, cur, max; if (!GetMonitorBrightness(p.H, out min, out cur, out max) || max <= min) continue; int pc = (int)Math.Round((cur - min) * 100.0 / (max - min));
                    int novo = como == "ver" ? pc : como == "mais" ? pc + (n > 0 ? n : 20) : como == "menos" ? pc - (n > 0 ? n : 20) : n; novo = Math.Max(0, Math.Min(100, novo));
                    if (como != "ver" && !SetMonitorBrightness(p.H, (uint)(min + (max - min) * novo / 100.0))) continue; mudou++; valor = novo;
                }
            }
            finally { DestroyPhysicalMonitors(q, ps); }
        }
        if (mudou == 0) { Process.Start(new ProcessStartInfo("ms-settings:display") { UseShellExecute = true }); return "Seu monitor não deixa o Windows mudar o brilho pelo cabo. Abri a tela de vídeo; se não tiver a barrinha lá, é pelos botões do próprio monitor."; }
        return como == "ver" ? "O brilho está em " + valor + "%." : "Brilho em " + valor + "%" + (mudou > 1 ? " nos " + mudou + " monitores." : ".");
    }

    // ---------- Wi-Fi: liga e desliga o rádio (desligar pergunta antes, porque corta a internet se ela vier por ele) ----------
    public static async Task<string> WiFi(bool liga)
    {
        try
        {
            var acesso = await Windows.Devices.Radios.Radio.RequestAccessAsync(); if (acesso != Windows.Devices.Radios.RadioAccessStatus.Allowed) return "O Windows não me deixou mexer no Wi-Fi. Abri a tela de rede.";
            var r = (await Windows.Devices.Radios.Radio.GetRadiosAsync()).FirstOrDefault(x => x.Kind == Windows.Devices.Radios.RadioKind.WiFi); if (r == null) return "Não achei Wi-Fi neste computador.";
            var quer = liga ? Windows.Devices.Radios.RadioState.On : Windows.Devices.Radios.RadioState.Off; if (r.State == quer) return liga ? "O Wi-Fi já está ligado." : "O Wi-Fi já está desligado.";
            var f = await r.SetStateAsync(quer); return f == Windows.Devices.Radios.RadioAccessStatus.Allowed ? (liga ? "Liguei o Wi-Fi." : "Desliguei o Wi-Fi.") : "O Windows não deixou mudar o Wi-Fi.";
        }
        catch (Exception) { Process.Start(new ProcessStartInfo("ms-settings:network-wifi") { UseShellExecute = true }); return "Não consegui mexer no Wi-Fi daqui. Abri a tela do Wi-Fi."; }
    }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)] struct FISICO { public IntPtr H; [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)] public string Nome; }
    [StructLayout(LayoutKind.Sequential)] struct TECLA { public ushort Vk; public ushort Scan; public uint Flags, Tempo; public IntPtr Extra; }
    [StructLayout(LayoutKind.Sequential)] struct ENTRADA { public uint Tipo; public TECLA K; public long Sobra; }
    delegate bool CadaMonitor(IntPtr m, IntPtr dc, IntPtr r, IntPtr d);
    [DllImport("user32.dll")] static extern bool EnumDisplayMonitors(IntPtr dc, IntPtr clip, CadaMonitor f, IntPtr d);
    [DllImport("dxva2.dll")] static extern bool GetNumberOfPhysicalMonitorsFromHMONITOR(IntPtr m, out uint n);
    [DllImport("dxva2.dll")] static extern bool GetPhysicalMonitorsFromHMONITOR(IntPtr m, uint n, [Out] FISICO[] l);
    [DllImport("dxva2.dll")] static extern bool DestroyPhysicalMonitors(uint n, FISICO[] l);
    [DllImport("dxva2.dll")] static extern bool GetMonitorBrightness(IntPtr h, out uint min, out uint cur, out uint max);
    [DllImport("dxva2.dll")] static extern bool SetMonitorBrightness(IntPtr h, uint v);
    [DllImport("user32.dll")] static extern uint SendInput(uint n, ENTRADA[] e, int tam);
    [DllImport("user32.dll")] static extern void keybd_event(byte k, byte s, uint f, UIntPtr e);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int n);
}
