// Mãos (20/12/2026): mouse e teclado de verdade (SendInput), em pixels físicos de qualquer monitor.
// Clique, clique duplo, botão direito, arrastar e soltar, rolar, digitar texto e atalhos. Cada gesto confere antes se o alvo ainda está lá
// e o que está por cima dele; campo de senha nunca recebe texto da Íris.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Automation;

public static class Maos
{
    public static int UltimoX = int.MinValue, UltimoY = int.MinValue; // onde a Íris deixou o mouse: se ele sair daí, foi a pessoa

    // ---------- mouse ----------
    static void Move(int x, int y)
    {
        int vx = GetSystemMetrics(76), vy = GetSystemMetrics(77), vw = Math.Max(2, GetSystemMetrics(78)), vh = Math.Max(2, GetSystemMetrics(79));
        var e = new ENTRADA { Tipo = 0, M = new RATO { X = (int)Math.Round((x - vx) * 65535.0 / (vw - 1)), Y = (int)Math.Round((y - vy) * 65535.0 / (vh - 1)), F = 0x0001 | 0x8000 | 0x4000 } };
        Manda(e); UltimoX = x; UltimoY = y;
    }
    static void Botao(string b, bool solta) { uint f = b == "direito" ? (solta ? 0x0010u : 0x0008u) : b == "meio" ? (solta ? 0x0040u : 0x0020u) : (solta ? 0x0004u : 0x0002u); Manda(new ENTRADA { Tipo = 0, M = new RATO { F = f } }); }
    static void Manda(params ENTRADA[] e) { foreach (var x in e) Anota(x); SendInput((uint)e.Length, e, Marshal.SizeOf(typeof(ENTRADA))); }
    // 23/12/2026: o que está apertado agora. Se a tarefa parar no meio de um arrasto ou de um atalho, tudo é solto.
    static readonly HashSet<int> apertados = new HashSet<int>(); [ThreadStatic] public static Func<bool> Interrompe; public const string NoMeio = "Parei no meio";
    static bool Parou() { var f = Interrompe; return f != null && f(); }
    static void Anota(ENTRADA e)
    {
        lock (apertados)
        {
            if (e.Tipo == 1) { if ((e.K.F & 4) != 0) return; if ((e.K.F & 2) != 0) apertados.Remove(e.K.Vk); else apertados.Add(e.K.Vk); return; }
            for (int i = 0; i < 3; i++) { if ((e.M.F & (2u << (i * 2))) != 0) apertados.Add(1000 + i); if ((e.M.F & (4u << (i * 2))) != 0) apertados.Remove(1000 + i); }
        }
    }
    public static int Apertados { get { lock (apertados) return apertados.Count; } }
    public static void Solta() { int[] l; lock (apertados) l = apertados.ToArray(); foreach (int k in l) if (k >= 1000) Manda(new ENTRADA { Tipo = 0, M = new RATO { F = 4u << ((k - 1000) * 2) } }); else Manda(Tecla((ushort)k, true)); }
    internal static void Anotado(int k, bool solto) { if (k >= 1000) Anota(new ENTRADA { Tipo = 0, M = new RATO { F = (solto ? 4u : 2u) << ((k - 1000) * 2) } }); else Anota(Tecla((ushort)k, solto)); } // só para a prova: não aperta nada de verdade
    internal static void Aperta(ushort vk) { Manda(Tecla(vk, false)); } // só para a prova do Solta

    [ThreadStatic] static bool conferido; // o clique num controle já passou pelo Cuidado
    public static string Clica(int x, int y, string botao = "esquerdo", int vezes = 1)
    {
        if (!conferido) using (new Visao.Fisico()) if (!Fora(x, y) && !Cuidado.Ponto(x, y)) return Cuidado.Negado + ".";
        using (new Visao.Fisico()) { if (Fora(x, y)) return ""; using (Percepcao.Fura(x, y)) { Move(x, y); Thread.Sleep(30); for (int i = 0; i < Math.Max(1, Math.Min(3, vezes)); i++) { if (Parou()) return ""; Botao(botao, false); Thread.Sleep(20); Botao(botao, true); Thread.Sleep(45); } } } return "";
    }
    // Arrasta como uma mão: aperta, anda em passos (os programas precisam ver o movimento), espera um pouco e solta.
    public static void Arrasta(int x1, int y1, int x2, int y2)
    {
        using (new Visao.Fisico()) using (Percepcao.Fura(x1, y1)) using (Percepcao.Fura(x2, y2))
        {
            Move(x1, y1); Thread.Sleep(60); Botao("esquerdo", false); Thread.Sleep(90);
            int passos = Math.Max(8, Math.Min(40, (int)(Math.Sqrt((x2 - x1) * (x2 - x1) + (y2 - y1) * (y2 - y1)) / 25)));
            for (int i = 1; i <= passos; i++) { if (Parou()) { Move(x1, y1); Thread.Sleep(30); Botao("esquerdo", true); return; } /* volta para onde pegou: não larga a coisa no lugar errado */ Move(x1 + (x2 - x1) * i / passos, y1 + (y2 - y1) * i / passos); Thread.Sleep(12); }
            Thread.Sleep(120); Botao("esquerdo", true); Thread.Sleep(60);
        }
    }
    public static void Rola(int x, int y, int quanto, bool lado = false) // quanto > 0 desce (ou vai para a direita)
    {
        using (new Visao.Fisico()) using (Percepcao.Fura(x, y))
        {
            Move(x, y); Thread.Sleep(30);
            for (int i = 0; i < Math.Min(25, Math.Abs(quanto)); i++) { if (Parou()) return; Manda(new ENTRADA { Tipo = 0, M = new RATO { F = lado ? 0x1000u : 0x0800u, D = (uint)((lado ? 1 : -1) * Math.Sign(quanto) * 120) } }); Thread.Sleep(25); }
        }
    }

    // ---------- teclado ----------
    public static string Digita(string texto)
    {
        if (CampoDeSenha()) return "Isso é um campo de senha: aí eu não escrevo. Digite você."; if (!Cuidado.Escreve(texto)) return Cuidado.Negado + ".";
        var l = new List<ENTRADA>();
        foreach (char c in (texto ?? "").Replace("\r", ""))
        {
            if (c == '\n') { l.Add(Tecla(0x0D, false)); l.Add(Tecla(0x0D, true)); continue; }
            if (c == '\t') { l.Add(Tecla(0x09, false)); l.Add(Tecla(0x09, true)); continue; }
            l.Add(new ENTRADA { Tipo = 1, K = new TECLA { Scan = (ushort)c, F = 4 } }); l.Add(new ENTRADA { Tipo = 1, K = new TECLA { Scan = (ushort)c, F = 4 | 2 } });
        }
        for (int i = 0; i < l.Count; i += 40) { if (Parou()) return NoMeio + ": já tinha digitado “" + (texto ?? "").Replace("\r", "").Substring(0, Math.Min(i / 2, (texto ?? "").Replace("\r", "").Length)) + "”"; var p = l.Skip(i).Take(40).ToArray(); foreach (var q in p) Anota(q); SendInput((uint)p.Length, p, Marshal.SizeOf(typeof(ENTRADA))); Thread.Sleep(12); }
        return "";
    }
    static ENTRADA Tecla(ushort vk, bool solta) { return new ENTRADA { Tipo = 1, K = new TECLA { Vk = vk, F = (Estendida(vk) ? 1u : 0u) | (solta ? 2u : 0u) } }; }
    static bool Estendida(ushort v) { return v >= 0x21 && v <= 0x2E || v == 0x5B || v == 0x5C; }
    static readonly Dictionary<string, ushort> Vk = new Dictionary<string, ushort>(StringComparer.OrdinalIgnoreCase) {
        { "ctrl", 0x11 }, { "control", 0x11 }, { "shift", 0x10 }, { "alt", 0x12 }, { "win", 0x5B }, { "windows", 0x5B }, { "enter", 0x0D }, { "return", 0x0D }, { "esc", 0x1B }, { "escape", 0x1B },
        { "tab", 0x09 }, { "espaco", 0x20 }, { "space", 0x20 }, { "backspace", 0x08 }, { "apagar", 0x08 }, { "delete", 0x2E }, { "del", 0x2E }, { "insert", 0x2D }, { "home", 0x24 }, { "end", 0x23 },
        { "pageup", 0x21 }, { "pagedown", 0x22 }, { "up", 0x26 }, { "down", 0x28 }, { "left", 0x25 }, { "right", 0x27 }, { "cima", 0x26 }, { "baixo", 0x28 }, { "esquerda", 0x25 }, { "direita", 0x27 },
        { "menu", 0x5D }, { "printscreen", 0x2C }, { "+", 0xBB }, { "-", 0xBD }, { ",", 0xBC }, { ".", 0xBE }, { "<", 0xBC }, { ">", 0xBE },
        { "num0", 0x60 }, { "num1", 0x61 }, { "num3", 0x63 }, { "num7", 0x67 }, { "num.", 0x6E } };
    // "ctrl+shift+t", "alt+tab", "f5", "enter", "shift+." — devolve "" ou o motivo de não ter feito.
    [DllImport("user32.dll")] static extern uint MapVirtualKey(uint c, uint t);
    public static bool Lento; // Blender: ele perde a tecla que chega junto com o Shift ou o Ctrl
    public static string Atalho(string combo)
    {
        var partes = Regex.Split((combo ?? "").Trim().ToLowerInvariant().Replace(" ", ""), @"\+(?=.)").Where(x => x != "").ToList(); if (partes.Count == 0 || partes.Count > 4) return "Atalho inválido."; if (!Cuidado.Aperta(string.Join("+", partes))) return Cuidado.Negado + ".";
        var vks = new List<ushort>();
        foreach (string p in partes)
        {
            ushort v; if (Vk.TryGetValue(p, out v)) { vks.Add(v); continue; }
            var f = Regex.Match(p, @"^f([1-9]|1[0-2])$"); if (f.Success) { vks.Add((ushort)(0x6F + int.Parse(f.Groups[1].Value))); continue; }
            if (p.Length == 1 && char.IsLetterOrDigit(p[0])) { vks.Add((ushort)char.ToUpperInvariant(p[0])); continue; }
            return "Não conheço a tecla “" + p + "”.";
        }
        var l = new List<ENTRADA>(); foreach (var v in vks) l.Add(Tecla(v, false)); for (int i = vks.Count - 1; i >= 0; i--) l.Add(Tecla(vks[i], true));
        if (Parou()) return NoMeio; foreach (var q in l) Anota(q);
        if (Lento) { foreach (var t0 in l) { var t = t0; t.K.Scan = (ushort)MapVirtualKey(t.K.Vk, 0); SendInput(1, new[] { t }, Marshal.SizeOf(typeof(ENTRADA))); Thread.Sleep(30); } return ""; }
        SendInput((uint)l.Count, l.ToArray(), Marshal.SizeOf(typeof(ENTRADA))); Thread.Sleep(50); return "";
    }
    public static bool CampoDeSenha() { try { var f = AutomationElement.FocusedElement; return f != null && (bool)f.GetCurrentPropertyValue(AutomationElement.IsPasswordProperty); } catch (Exception) { return false; } }

    // O campo onde ela vai escrever está mesmo com o foco? Se não, pede o foco; "" = pode escrever.
    public static string Foca(Marca m)
    {
        if (m == null || m.E == null) return "";
        for (int i = 0; i < 6; i++)
        {
            try { var f = AutomationElement.FocusedElement; if (f != null) { var c = f.Current; if (Automation.Compare(f, m.E)) return ""; var r = c.BoundingRectangle; var q = m.E.Current.BoundingRectangle; bool escreve = c.ControlType == ControlType.Edit || c.ControlType == ControlType.Document || c.ControlType == ControlType.ComboBox || c.ControlType == ControlType.Custom || c.ControlType == ControlType.Pane || c.ControlType == ControlType.ListItem || c.ControlType == ControlType.DataItem; if (escreve && !r.IsEmpty && !q.IsEmpty && r.IntersectsWith(q)) return ""; } } catch (ElementNotAvailableException) { return "Esse campo sumiu da tela."; } catch (Exception) { return ""; }
            if (i == 2) try { m.E.SetFocus(); } catch (Exception) { } Thread.Sleep(70);
        }
        return "O campo “" + m.Nome + "” não ficou pronto para escrever. Não digitei.";
    }
    // ---------- janela da frente ----------
    public static bool Frente(IntPtr h)
    {
        if (h == IntPtr.Zero) return false; if (IsIconic(h)) ShowWindow(h, 9);
        for (int i = 0; i < 3 && GetForegroundWindow() != h; i++) { if (!SetForegroundWindow(h)) { Manda(Tecla(0x12, false), Tecla(0x12, true)); SetForegroundWindow(h); } Thread.Sleep(120); }
        return GetForegroundWindow() == h;
    }

    // ---------- clicar num controle marcado ----------
    // Primeiro confere se o ponto ainda é dele (pode ter algo por cima); usa o "apertar" da acessibilidade quando o mouse não alcança.
    public static string ClicaMarca(Marca m, IntPtr janela, string botao = "esquerdo", int vezes = 1)
    {
        if (m == null) return "Esse controle não existe."; if (!Cuidado.Clique(m.Nome, m.Tipo, m.E, janela)) return Cuidado.Negado + ".";
        using (new Visao.Fisico())
        {
            if (janela != IntPtr.Zero && GetForegroundWindow() != janela) Frente(janela);
            int x = m.Cx, y = m.Cy; bool meu = true;
            try { if (m.E != null) { var r = m.E.Current.BoundingRectangle; if (!r.IsEmpty) { x = (int)(r.X + r.Width / 2); y = (int)(r.Y + r.Height / 2); } } } catch (ElementNotAvailableException) { return "Esse controle sumiu da tela. Vou olhar de novo."; } catch (Exception) { }
            var furo = Percepcao.Fura(x, y); if (furo != null) furo.Dispose(); if (janela != IntPtr.Zero) { IntPtr w = GetAncestor(WindowFromPoint(new PONTO { X = x, Y = y }), 2); uint pa, pb; GetWindowThreadProcessId(w, out pa); GetWindowThreadProcessId(janela, out pb); meu = w == janela || w == IntPtr.Zero || pa == pb; }
            bool fora = Fora(x, y); if (fora) meu = false; // 22/12/2026: botão fora do monitor: o clique caía na beirada da tela e ela dizia “cliquei” // menus e listas que abrem por cima são do mesmo programa
            if (!meu && botao == "esquerdo" && vezes == 1 && m.E != null)
            {
                object p; try { if (m.E.TryGetCurrentPattern(InvokePattern.Pattern, out p)) { ((InvokePattern)p).Invoke(); return ""; } if (m.E.TryGetCurrentPattern(TogglePattern.Pattern, out p)) { ((TogglePattern)p).Toggle(); return ""; } if (m.E.TryGetCurrentPattern(SelectionItemPattern.Pattern, out p)) { ((SelectionItemPattern)p).Select(); return ""; } if (m.E.TryGetCurrentPattern(ExpandCollapsePattern.Pattern, out p)) { ((ExpandCollapsePattern)p).Expand(); return ""; } } catch (Exception) { }
                return fora ? "“" + m.Nome + "” está fora da tela. Não cliquei." : "Tem outra coisa por cima de “" + m.Nome + "”.";
            }
            if (fora) return "“" + m.Nome + "” está fora da tela. Não cliquei."; conferido = true; try { return Clica(x, y, botao, vezes); } finally { conferido = false; }
        }
    }
    static bool Fora(int x, int y) { return MonitorFromPoint(new PONTO { X = x, Y = y }, 0) == IntPtr.Zero; }
    [DllImport("user32.dll")] static extern IntPtr MonitorFromPoint(PONTO p, uint f);

    [StructLayout(LayoutKind.Sequential)] struct RATO { public int X, Y; public uint D, F, T; public IntPtr Extra; }
    [StructLayout(LayoutKind.Sequential)] struct TECLA { public ushort Vk; public ushort Scan; public uint F, T; public IntPtr Extra; }
    [StructLayout(LayoutKind.Explicit)] struct ENTRADA { [FieldOffset(0)] public uint Tipo; [FieldOffset(8)] public RATO M; [FieldOffset(8)] public TECLA K; }
    struct PONTO { public int X, Y; }
    [DllImport("user32.dll")] static extern uint SendInput(uint n, ENTRADA[] e, int tam);
    [DllImport("user32.dll")] static extern int GetSystemMetrics(int i);
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("user32.dll")] static extern bool IsIconic(IntPtr h);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int n);
    [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(PONTO p);
    [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr h, uint f);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint p);
}
