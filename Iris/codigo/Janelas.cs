// As mãos para qualquer programa (21/12/2026): acha a janela pelo nome, abre se precisar, faz e CONFERE. Só diz que fez quando viu acontecer.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

public static class Janelas
{
    static string C(string s) { return Regex.Replace(Cerebro.Limpa(s), @"\s+", " ").Trim(); }
    // Quanto esta janela é "do" programa pedido. O programa vale mais que o título: "claude.md - Visual Studio Code" não é o Claude.
    static int Nota(Aberta w, string n)
    {
        string p = C(w.Programa), t = C(w.Titulo); bool navegador = Regex.IsMatch(p, @"\b(chrome|edge|firefox|brave|opera|vivaldi)\b");
        if (p == n || p == "google " + n || p == "microsoft " + n || (p + " ").StartsWith(n + " ") || (n + " ").StartsWith(p + " ") && p.Length >= 4) return 100; if (t == n) return 95;
        var partes = Regex.Split(w.Titulo, @"\s[-–—|]\s").Select(C).Where(x => x != "").ToList(); if (navegador && partes.Count > 1) partes.RemoveAt(partes.Count - 1);
        if (partes.Contains(n)) return navegador ? 80 : 85; if ((" " + p + " ").Contains(" " + n + " ")) return 75; if ((" " + t + " ").Contains(" " + n + " ")) return navegador ? 60 : 55; return 0;
    }
    static string Norma(string nome) { App a = Cerebro.AchaApp(C(nome)); return a != null ? a.Norm : C(nome); }
    // As janelas do programa, da mais certa para a menos certa (empate: a mais recente).
    public static List<Aberta> Do(string nome)
    {
        string n = Norma(nome), cru = C(nome); if (n == "") return new List<Aberta>(); var l = Telas.Lista();
        var r = l.Select((w, i) => new { w, i, k = Math.Max(Nota(w, n), Nota(w, cru)) }).Where(x => x.k > 0).OrderByDescending(x => x.k).ThenBy(x => x.i).ToList(); if (r.Count == 0) return Telas.Acha(l, Telas.Essencia(nome));
        int melhor = r[0].k; return r.Where(x => x.k == melhor).Select(x => x.w).ToList();
    }
    public static bool Aberto(string nome) { return Do(nome).Count > 0; }

    // ---------- abrir um programa e ver se abriu mesmo ----------
    public static string Abre(App p)
    {
        var antes = new HashSet<IntPtr>(Telas.Lista().Select(x => x.H)); IntPtr frente0 = GetForegroundWindow();
        Process.Start(new ProcessStartInfo("explorer.exe", "\"shell:AppsFolder\\" + p.Id + "\"") { UseShellExecute = true });
        IntPtr h = Espera(p.Norm, antes, 12000, frente0); if (h == IntPtr.Zero) return "Pedi para abrir o " + p.Nome + ", mas não vi a janela aparecer ainda.";
        if (GetForegroundWindow() != h) Maos.Frente(h); return "Abrindo " + p.Nome + ".";
    }
    // Espera a janela do programa: uma nova, ou a que já existia vindo para a frente. Zero se não apareceu.
    static IntPtr Espera(string nome, HashSet<IntPtr> antes, int ms, IntPtr frente0)
    {
        var w = Stopwatch.StartNew();
        while (w.ElapsedMilliseconds < ms)
        {
            Thread.Sleep(150); var l = Do(nome); if (l.Count == 0) continue; var nova = l.FirstOrDefault(x => !antes.Contains(x.H)); if (nova != null) return nova.H;
            IntPtr f = GetForegroundWindow(); if (l.Any(x => x.H == f) && (f != frente0 || w.ElapsedMilliseconds > 900)) return f;
            if (w.ElapsedMilliseconds > 2500) return l[0].H; // já estava aberto e o programa não veio sozinho: eu trago
        }
        return IntPtr.Zero;
    }

    // ---------- "nome|ação" ----------
    public static string Faz(Acao a, CancellationToken parar = default(CancellationToken))
    {
        var p = a.Alvo.Split('|'); string nome = p[0], acao = p.Length > 1 ? p[1] : "frente", bonito = nome; IntPtr h = IntPtr.Zero;
        if (nome == "ativa") { h = Visao.Frente(); if (h == IntPtr.Zero) return "Não tem janela aberta na tela."; var w = Telas.Lista().FirstOrDefault(x => x.H == h); bonito = w == null ? "a janela" : Telas.Curto(w); }
        else
        {
            var l = Do(nome); if (l.Count > 0) h = l[0].H;
            else
            {
                if (acao == "minimizar" || acao == "normal") return "Não achei o " + bonito + " aberto.";
                bool certo; Acao ab = Nomes.Abre(nome, out certo); if (ab == null || !certo) return "Não achei “" + nome + "” aberto nem instalado."; bonito = Nomes.Bonito(ab, nome);
                var antes = new HashSet<IntPtr>(Telas.Lista().Select(x => x.H)); IntPtr f0 = GetForegroundWindow(); Cerebro.Faz(ab); parar.ThrowIfCancellationRequested();
                h = Do(bonito).Select(x => x.H).FirstOrDefault(); if (h == IntPtr.Zero && !ab.Tipo.StartsWith("app")) h = Espera(C(bonito), antes, 12000, f0);
                if (h == IntPtr.Zero && ab.Tipo.StartsWith("site")) { IntPtr nav; string t; if (Clica.Navegador(out nav, out t)) h = nav; }
                if (h == IntPtr.Zero) return "Pedi para abrir o " + bonito + ", mas não vi a janela aparecer."; Assenta(h);
            }
        }
        parar.ThrowIfCancellationRequested(); string r = Age(h, acao, bonito); return r;
    }
    // Programa recém-aberto muda de tamanho sozinho: espera a janela parar quieta.
    static void Assenta(IntPtr h) { Rectangle u = Visao.Ret(h); int igual = 0; for (int i = 0; i < 20 && igual < 4; i++) { Thread.Sleep(150); var r = Visao.Ret(h); igual = r == u && r.Width > 200 ? igual + 1 : 0; u = r; } }

    // A janela que está na frente, sem precisar dizer o nome.
    public static string Atual(string acao)
    {
        IntPtr h = Visao.Frente(); if (h == IntPtr.Zero) return "Não tem janela aberta."; var w = Telas.Lista().FirstOrDefault(x => x.H == h); string nome = w == null ? "programa" : Telas.Curto(w); if (acao != "centro") return Age(h, acao, nome);
        if (IsZoomed(h)) { ShowWindow(h, 9); Ate(() => !IsZoomed(h), 900); } var r = Visao.Ret(h); var t = Visao.DoPonto(r.X + r.Width / 2, r.Y + 40).Trab; int l = Math.Min(r.Width, t.Width), al = Math.Min(r.Height, t.Height), x0 = t.X + (t.Width - l) / 2, y0 = t.Y + (t.Height - al) / 2; using (new Visao.Fisico()) Divide.Poe(h, x0, y0, l, al); return Ate(() => Math.Abs(Visao.Ret(h).X - x0) <= 14, 900) ? "Pus o " + nome + " no centro." : "Não consegui centralizar o " + nome + ".";
    }
    static string Age(IntPtr h, string acao, string nome)
    {
        if (!IsWindow(h)) return "Não achei a janela: ela fechou.";
        if (acao == "minimizar") { ShowWindow(h, 6); return Ate(() => IsIconic(h), 900) ? "Minimizei o " + nome + "." : "Não consegui minimizar o " + nome + "."; }
        if (!Maos.Frente(h)) { Thread.Sleep(250); if (!Maos.Frente(h)) return "Não consegui trazer o " + nome + " para a frente."; }
        if (acao == "frente") return nome + " na frente.";
        if (acao == "cheia") return EntraCheia(h, nome);
        if (Cheia(h) && !SaiCheia(h)) return "Não consegui tirar o " + nome + " da tela cheia.";
        if (acao == "normal") { if (IsZoomed(h)) { ShowWindow(h, 9); if (!Ate(() => !IsZoomed(h), 900)) return "Não consegui restaurar o " + nome + "."; } return "Pronto, " + nome + " no tamanho normal."; }
        if (acao == "maximizar") { ShowWindow(h, 3); return Ate(() => IsZoomed(h), 1200) ? nome + " maximizado." : "Não consegui maximizar o " + nome + "."; }
        if (acao == "monitor") return OutroMonitor(h, nome);
        if (acao == "esquerda" || acao == "direita")
        {
            var t = Visao.DoPonto(Visao.Ret(h).X + Visao.Ret(h).Width / 2, Visao.Ret(h).Y + 40).Trab; int meio = t.Width / 2; var quer = new Rectangle(acao == "esquerda" ? t.X : t.X + meio, t.Y, meio, t.Height);
            using (new Visao.Fisico()) Divide.Poe(h, quer.X, quer.Y, quer.Width, quer.Height);
            // tem programa com largura mínima maior que metade da tela: vale se encostou no lado certo
            Func<bool> foi = () => { var r = Visao.Ret(h); return acao == "esquerda" ? Math.Abs(r.X - quer.X) <= 12 && r.Right < t.Right - 40 : Math.Abs(r.X - quer.X) <= 12 || Math.Abs(r.Right - t.Right) <= 12 && r.X > t.X + 40; };
            return Ate(foi, 900) ? nome + " na " + acao + "." : "Não consegui pôr o " + nome + " na " + acao + ".";
        }
        return "Não sei fazer isso com a janela.";
    }
    static bool Ate(Func<bool> foi, int ms) { var w = Stopwatch.StartNew(); while (true) { if (foi()) return true; if (w.ElapsedMilliseconds > ms) return false; Thread.Sleep(60); } }

    // ---------- tela cheia ----------
    // F11 só nos programas em que ele é mesmo "tela cheia". No Excel, Blender ou Visual Studio, F11 faz outra coisa.
    static readonly Regex TemF11 = new Regex(@"^(chrome|msedge|firefox|brave|opera|vivaldi|code|cursor|claude|chatgpt|obsidian|notion|discord|slack|figma|windowsterminal|explorer|github ?desktop|postman|whatsapp.*|applicationframehost|telegram)$", RegexOptions.IgnoreCase);
    static readonly Regex EscSai = new Regex(@"^(chrome|msedge|firefox|brave|opera|vivaldi|vlc|mpc-hc.*|potplayer.*)$", RegexOptions.IgnoreCase);
    static readonly Dictionary<IntPtr, int[]> semBorda = new Dictionary<IntPtr, int[]>();
    public static bool Cheia(IntPtr h) { if (IsIconic(h)) return false; var r = Visao.Ret(h); var m = Visao.DoPonto(r.X + r.Width / 2, r.Y + r.Height / 2); return m != null && !IsZoomed(h) && r.X <= m.R.X && r.Y <= m.R.Y && r.Right >= m.R.Right && r.Bottom >= m.R.Bottom || m != null && IsZoomed(h) && r.Contains(m.R) && m.Trab != m.R; }
    static string Exe(IntPtr h) { uint pid; GetWindowThreadProcessId(h, out pid); try { using (var p = Process.GetProcessById((int)pid)) return p.ProcessName; } catch (Exception) { return ""; } }
    static string EntraCheia(IntPtr h, string nome)
    {
        if (Cheia(h)) return nome + " em tela cheia."; string exe = Exe(h);
        if (TemF11.IsMatch(exe) && GetForegroundWindow() == h)
        {
            Maos.Atalho(exe.Equals("ApplicationFrameHost", StringComparison.OrdinalIgnoreCase) ? "win+shift+enter" : "f11"); if (Ate(() => Cheia(h), 1500)) return nome + " em tela cheia.";
        }
        if (Borda(h)) return nome + " em tela cheia.";
        ShowWindow(h, 3); return Ate(() => IsZoomed(h), 1200) ? "O " + nome + " não tem tela cheia, então maximizei." : "Não consegui pôr o " + nome + " em tela cheia.";
    }
    // Para quem não tem tela cheia própria: tira a moldura e cobre o monitor. "Tira da tela cheia" devolve como era.
    static bool Borda(IntPtr h)
    {
        if (Regex.IsMatch(Exe(h), @"^(excel|winword|powerpnt|outlook|onenote|applicationframehost|taskmgr|systemsettings)$", RegexOptions.IgnoreCase)) return false; // estes desenham a própria moldura: maximizar fica melhor
        using (new Visao.Fisico())
        {
            bool zoom = IsZoomed(h); if (zoom) { ShowWindow(h, 9); Thread.Sleep(150); } RET r; if (!GetWindowRect(h, out r)) return false; int estilo = GetWindowLong(h, -16);
            semBorda[h] = new[] { estilo, r.L, r.T, r.R - r.L, r.B - r.T, zoom ? 1 : 0 }; var m = Visao.DoPonto((r.L + r.R) / 2, (r.T + r.B) / 2).R;
            SetWindowLong(h, -16, estilo & ~0x00C40000); SetWindowPos(h, IntPtr.Zero, m.X, m.Y, m.Width, m.Height, 0x0024);
            if (Ate(() => Cheia(h), 800)) return true; Devolve(h); return false;
        }
    }
    static bool Devolve(IntPtr h) { int[] g; if (!semBorda.TryGetValue(h, out g)) return false; semBorda.Remove(h); using (new Visao.Fisico()) { SetWindowLong(h, -16, g[0]); SetWindowPos(h, IntPtr.Zero, g[1], g[2], g[3], g[4], 0x0024); if (g[5] == 1) ShowWindow(h, 3); } return true; }
    static bool SaiCheia(IntPtr h)
    {
        if (Devolve(h)) return Ate(() => !Cheia(h) || IsZoomed(h), 900); string exe = Exe(h); if (GetForegroundWindow() != h) return false;
        if (TemF11.IsMatch(exe)) { Maos.Atalho(exe.Equals("ApplicationFrameHost", StringComparison.OrdinalIgnoreCase) ? "win+shift+enter" : "f11"); if (Ate(() => !Cheia(h), 1500)) return true; }
        // Esc só em navegador e player, onde ele é "sair da tela cheia". No Claude e em outros programas, Esc cancela o que está em andamento (22/12/2026: interrompeu um trabalho em andamento).
        if (EscSai.IsMatch(exe)) { Maos.Atalho("esc"); if (Ate(() => !Cheia(h), 900)) return true; }
        using (new Visao.Fisico()) { int estilo = GetWindowLong(h, -16); if ((estilo & 0x00C00000) == 0) { SetWindowLong(h, -16, estilo | 0x00C40000); SetWindowPos(h, IntPtr.Zero, 0, 0, 0, 0, 0x0027); ShowWindow(h, 3); return Ate(() => !Cheia(h) || IsZoomed(h), 900); } } // ela tirou a moldura e foi reaberta no meio: devolve
        ShowWindow(h, 9); return Ate(() => !Cheia(h), 900);
    }
    static string OutroMonitor(IntPtr h, string nome)
    {
        var l = Visao.Monitores(); if (l.Count < 2) return "Não achei outro monitor ligado: só tem um."; var r = Visao.Ret(h); var de = Visao.DoPonto(r.X + r.Width / 2, r.Y + r.Height / 2); var para = l[(l.FindIndex(m => m.R == de.R) + 1) % l.Count]; bool zoom = IsZoomed(h);
        using (new Visao.Fisico()) { if (zoom) ShowWindow(h, 9); int w = Math.Min(r.Width, para.Trab.Width), a = Math.Min(r.Height, para.Trab.Height); SetWindowPos(h, IntPtr.Zero, para.Trab.X + (para.Trab.Width - w) / 2, para.Trab.Y + (para.Trab.Height - a) / 2, w, a, 0x0044); if (zoom) ShowWindow(h, 3); }
        return Ate(() => { var n = Visao.Ret(h); return para.R.Contains(n.X + n.Width / 2, n.Y + n.Height / 2); }, 900) ? nome + " no outro monitor." : "Não consegui levar o " + nome + " para o outro monitor.";
    }

    // ---------- fechar, e ver se fechou ----------
    public static string Fecha(string nome)
    {
        var l = Do(nome); string n = Norma(nome); if (l.Count == 0) return "Não achei " + nome + " aberto."; App ap = Cerebro.AchaApp(C(nome)); string bonito = ap != null ? ap.Nome : nome;
        if (Nota(l[0], n) < 85) { if (l.Count > 1) return "Tem " + l.Count + " janelas com “" + nome + "”. Diga mais um pedaço do nome."; bonito = Telas.Curto(l[0]); } // só o título bateu: uma aba do navegador, um documento
        foreach (var w in l) Telas.Fecha(w.H, w.Titulo); return Fechou(l, bonito);
    }
    public static string FechaUma(IntPtr h, string titulo) { string r = Telas.Fecha(h, titulo); if (r != "Pedi para fechar.") return r; return Fechou(new List<Aberta> { new Aberta { H = h, Titulo = titulo, Programa = "" } }, "“" + Telas.Curto(new Aberta { Titulo = titulo, Programa = "" }) + "”"); }
    static string Fechou(List<Aberta> l, string nome)
    {
        if (Ate(() => l.All(w => !IsWindow(w.H) || !IsWindowVisible(w.H)), 3500)) return "Fechei " + nome + ".";
        var presa = l.First(w => IsWindow(w.H) && IsWindowVisible(w.H)); Maos.Frente(presa.H); return "Não fechou ainda: " + nome + " deve estar perguntando se você quer salvar.";
    }

    // ---------- teclas ----------
    static readonly Dictionary<string, string> Efeito = new Dictionary<string, string> { { "ctrl+s", "Mandei salvar" }, { "ctrl+c", "Copiei" }, { "ctrl+v", "Colei" }, { "ctrl+x", "Recortei" }, { "ctrl+a", "Selecionei tudo" }, { "ctrl+z", "Desfiz" }, { "ctrl+y", "Refiz" }, { "ctrl+b", "Mudei o negrito" }, { "ctrl+i", "Mudei o itálico" }, { "ctrl+u", "Mudei o sublinhado" }, { "ctrl+backspace", "Apaguei a última palavra" }, { "shift+enter", "Pulei uma linha" }, { "ctrl+home", "Fui para o começo" }, { "ctrl+end", "Fui para o fim" }, { "ctrl+shift+v", "Colei só o texto" }, { "ctrl+shift+s", "Pedi para salvar como" }, { "ctrl+p", "Abri a impressão" }, { "ctrl+h", "Abri o histórico" }, { "ctrl+j", "Abri os downloads" }, { "ctrl+d", "Salvei nos favoritos" }, { "ctrl+shift+o", "Abri os favoritos" }, { "ctrl+shift+delete", "Abri a tela de limpar o histórico. Confira e confirme" }, { "alt+printscreen", "Copiei a imagem da janela. É só colar" } };
    static readonly Dictionary<string, string> DoWindows = new Dictionary<string, string> { { "win", "Abri o menu Iniciar." }, { "win+shift+s", "Marque com o mouse o pedaço que você quer." }, { "win+shift+m", "Trouxe as janelas de volta." }, { "win+home", "Escondi as outras janelas. Peça de novo para trazer de volta." }, { "win+n", "Abri as notificações." }, { "win+v", "Aqui está o que você copiou." }, { "win+h", "Ditado ligado. Pode falar." }, { "win+.", "Abri os emojis." }, { "win+alt+r", "Pedi ao Windows para começar ou parar a gravação da janela da frente. O vídeo fica em Vídeos, na pasta Capturas." } };
    public static string TituloFrente() { IntPtr h = Visao.Frente(); var w = Telas.Lista().FirstOrDefault(x => x.H == h); return w == null ? "" : w.Titulo + " " + w.Programa; }
    public static string Teclas(string combo)
    {
        IntPtr h = Visao.Frente(); bool sistema = Regex.IsMatch(combo, @"^(win|alt\+tab|printscreen)"); if (!sistema && h == IntPtr.Zero) return "Não tem janela aberta para receber a tecla.";
        if (!sistema && !Maos.Frente(h)) return "Não consegui trazer a janela para a frente."; var w = Telas.Lista().FirstOrDefault(x => x.H == h); string onde = w == null ? "" : " em “" + Telas.Curto(w) + "”";
        uint antes = GetClipboardSequenceNumber(); string r = Maos.Atalho(combo); if (r != "") return r;
        if (combo == "alt+tab") return Ate(() => GetForegroundWindow() != h, 900) ? "Troquei de janela." : "Não consegui trocar de janela.";
        if ((combo == "ctrl+c" || combo == "ctrl+x") && !Ate(() => GetClipboardSequenceNumber() != antes, 700)) return "Não copiei nada: não tem nada selecionado" + onde + ".";
        string e; if (DoWindows.TryGetValue(combo, out e)) return e; return Efeito.TryGetValue(combo, out e) ? e + onde + "." : "Apertei " + combo.Replace("+", " + ") + onde + ".";
    }

    [StructLayout(LayoutKind.Sequential)] struct RET { public int L, T, R, B; }
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool IsWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsWindowVisible(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr h);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int n);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RET r);
    [DllImport("user32.dll")] static extern int GetWindowLong(IntPtr h, int i);
    [DllImport("user32.dll")] static extern int SetWindowLong(IntPtr h, int i, int v);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr d, int x, int y, int w, int a, uint f);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
    [DllImport("user32.dll")] static extern uint GetClipboardSequenceNumber();
}
