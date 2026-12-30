// Dividir a tela (20/12/2026): "abre a tela do Claude e a do ChatGPT lado a lado". Acha cada janela pelo nome (ou abre o programa/site)
// e põe uma na metade esquerda e a outra na metade direita do monitor da primeira. Não fecha nem muda nada dentro das janelas.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;

public static class Divide
{
    // nomes que o ouvido costuma trocar
    public static string Apelido(string n)
    {
        string f = Cerebro.Limpa(n); f = Regex.Replace(f, @"^((a )?(tela|janela|aba) (do|da|de) |d[oa] |o |a )", "");
        if (Regex.IsMatch(f, @"^(cloud|claude|clode|clald|claud)( code| cod| coud)?$")) return "claude";
        if (Regex.IsMatch(f, @"^(chat ?gpt|chat ?g ?p ?t|chatgpt|chat jpt|chat gepete|gpt)$")) return "chatgpt";
        return f;
    }
    public static string Faz(string a, string b)
    {
        string na = Apelido(a), nb = Apelido(b);
        IntPtr ha = Acha(na, IntPtr.Zero), hb = Acha(nb, ha);
        if (ha == IntPtr.Zero && hb == IntPtr.Zero) return "Não achei nem abri “" + a + "” nem “" + b + "”.";
        if (ha == IntPtr.Zero || hb == IntPtr.Zero) return "Não achei nem consegui abrir “" + (ha == IntPtr.Zero ? a : b) + "”. Abre ele e me pede de novo.";
        var mi = new INFO { T = Marshal.SizeOf(typeof(INFO)) }; GetMonitorInfo(MonitorFromWindow(ha, 2), ref mi); RET w = mi.Trab; int meio = (w.L + w.R) / 2;
        Poe(ha, w.L, w.T, meio - w.L, w.B - w.T); Poe(hb, meio, w.T, w.R - meio, w.B - w.T);
        SetForegroundWindow(hb); Thread.Sleep(80); SetForegroundWindow(ha);
        return "Pronto: " + Bonito(a) + " na esquerda e " + Bonito(b) + " na direita.";
    }
    static string Bonito(string n) { string a = Apelido(n); return a == "claude" ? "Claude" : a == "chatgpt" ? "ChatGPT" : Regex.Replace(n, @"^((a )?(tela|janela|aba) (do|da|de) |d[oa] |o |a )", "", RegexOptions.IgnoreCase); }

    public static IntPtr Acha(string nome, IntPtr menos)
    {
        var antes = Telas.Lista(); var r = Telas.Acha(antes.Where(x => x.H != menos).ToList(), Telas.Essencia(nome)); if (r.Count > 0) return r[0].H;
        // não está aberto: abre. Site vai numa janela nova do Chrome, para não cair na mesma janela da outra metade.
        Acao ac; try { ac = Cerebro.Compreende("abre " + nome); } catch (Exception) { return IntPtr.Zero; }
        if (ac.Tipo == "site" || ac.Tipo == "site-sem-app") { string url = ac.Alvo.Split('|')[0]; if (!url.StartsWith("http")) url = "https://" + url; string c = Cerebro.Chrome; if (c != null) Process.Start(new ProcessStartInfo(c, "--new-window \"" + url + "\"") { UseShellExecute = false }); else Process.Start(url); }
        else if (ac.Tipo == "app" || ac.Tipo == "projeto" || ac.Tipo == "pasta") { try { Cerebro.Faz(ac); } catch (Exception) { return IntPtr.Zero; } }
        else return IntPtr.Zero;
        var velhas = new HashSet<IntPtr>(antes.Select(x => x.H));
        for (int i = 0; i < 40; i++) // espera até ~12 s a janela nova aparecer
        {
            Thread.Sleep(300); var agora = Telas.Lista().Where(x => x.H != menos).ToList(); var nova = agora.Where(x => !velhas.Contains(x.H)).ToList();
            var bate = Telas.Acha(nova.Count > 0 ? nova : agora, Telas.Essencia(nome)); if (bate.Count > 0) return bate[0].H;
            if (nova.Count > 0 && i > 6) return nova[0].H;
        }
        return IntPtr.Zero;
    }
    // Põe a janela no retângulo, descontando a borda invisível do Windows 10/11 para encostar certinho.
    public static void Poe(IntPtr h, int x, int y, int lw, int lh)
    {
        ShowWindow(h, 9); Thread.Sleep(60); RET wr, ex; GetWindowRect(h, out wr);
        if (DwmGetWindowAttribute(h, 9, out ex, Marshal.SizeOf(typeof(RET))) != 0) ex = wr;
        int l = ex.L - wr.L, t = ex.T - wr.T, r = wr.R - ex.R, b = wr.B - ex.B;
        SetWindowPos(h, IntPtr.Zero, x - l, y - t, lw + l + r, lh + t + b, 0x0004 | 0x0040);
    }

    [StructLayout(LayoutKind.Sequential)] struct RET { public int L, T, R, B; }
    [StructLayout(LayoutKind.Sequential)] struct INFO { public int T; public RET Tela, Trab; public int F; }
    [DllImport("user32.dll")] static extern IntPtr MonitorFromWindow(IntPtr h, int f);
    [DllImport("user32.dll")] static extern bool GetMonitorInfo(IntPtr m, ref INFO i);
    [DllImport("user32.dll")] static extern bool ShowWindow(IntPtr h, int n);
    [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr h, out RET r);
    [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h, IntPtr d, int x, int y, int w, int a, uint f);
    [DllImport("user32.dll")] static extern bool SetForegroundWindow(IntPtr h);
    [DllImport("dwmapi.dll")] static extern int DwmGetWindowAttribute(IntPtr h, int a, out RET v, int n);
}
