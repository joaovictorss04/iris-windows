// O microfone, um só para todo mundo que escuta na Íris: o pedido, a conversa e o nome com som tocando (28/12/2026).
// Quando o computador está tocando alguma coisa, o som passa antes pelo TiraEco (SemEco.cs), que tira a música ou o vídeo e deixa a voz.
// Abre com o primeiro que escuta e fecha 2,5 s depois do último, para a conversa não ter buraco nem reaprender a sala a cada frase.
// IRIS_SEM_ECO=1 desliga a limpeza. IRIS_MIC_TESTE=<começo do nome>: nas provas, lê <nome>-mic.wav e <nome>-pc.wav em vez do microfone e da caixa de som.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;

public static class Microfone
{
    static readonly object trava = new object(); static Linha atual;
    public static readonly bool SemEco = Environment.GetEnvironmentVariable("IRIS_SEM_ECO") == "1"; public static readonly string Teste = Environment.GetEnvironmentVariable("IRIS_MIC_TESTE");
    public static bool ComSom { get { var l = atual; return l != null && l.ComSom; } } // o computador está tocando algo, e a voz já chega limpa
    public static string Medida { get { var l = atual; return l == null ? "" : l.Medida; } }
    public static string Entra(Captura c) { lock (trava) { if (atual != null && atual.Recebe(c)) return null; var l = new Linha(); string e = l.Abre(); if (e != null) return e; l.Recebe(c); atual = l; return null; } }
    public static void Sai(Captura c) { Linha l = atual; if (l != null) l.Larga(c); }
}

class Linha
{
    const int Pedaco = 1600; readonly List<Captura> quem = new List<Captura>(); bool fechada; DateTime vazia = DateTime.UtcNow; IntPtr h; SomDoPc pc; TiraEco eco; Thread fio;
    readonly float[] cru = new float[1 << 15]; long brutos, limpos, entregue; public volatile bool ComSom;
    static double Agora { get { return Stopwatch.GetTimestamp() / (double)Stopwatch.Frequency * 16000; } }
    public string Medida { get { var e = eco; return e == null || !ComSom ? "" : " com_som=sim tirou_db=" + Math.Round(e.Tirou) + " relogio_ppm=" + Math.Round(TiraEco.Ppm * 1e6); } }

    public bool Recebe(Captura c) { lock (quem) { if (fechada) return false; quem.Add(c); return true; } }
    public void Larga(Captura c) { lock (quem) { if (quem.Remove(c) && quem.Count == 0) vazia = DateTime.UtcNow; } }
    bool Fim() { lock (quem) { if (quem.Count > 0 || (DateTime.UtcNow - vazia).TotalSeconds < 2.5) return false; return fechada = true; } }
    void Da(byte[] b, int n) { if (n <= 0) return; lock (quem) foreach (var c in quem) c.Guarda(b, n); }

    public string Abre()
    {
        if (Microfone.Teste != null) { eco = new TiraEco(); fio = new Thread(DeArquivo) { IsBackground = true }; fio.Start(); return null; }
        string e = AbreMicrofone(); if (e != null) return e;
        if (!Microfone.SemEco) { eco = new TiraEco(); pc = new SomDoPc { Cru = DoPc }; pc.Abre(); }
        fio = new Thread(Le) { IsBackground = true, Priority = ThreadPriority.AboveNormal, Name = "microfone" }; fio.Start(); return null;
    }
    string AbreMicrofone()
    {
        var f = new FORMATO { Tag = 1, Canais = 1, Taxa = 16000, PorSeg = 32000, Bloco = 2, Bits = 16 }; int e = waveInOpen(out h, -1, ref f, IntPtr.Zero, IntPtr.Zero, 0);
        return e == 0 ? null : e == 2 || e == 6 ? "Não achei o microfone." : "O Windows não deixou abrir o microfone.";
    }

    // ---------- o som do computador: estéreo, em 16 kHz, com a hora em que saiu ----------
    readonly Reamostra rm = new Reamostra(), rs = new Reamostra();
    void DoPc(float[] x, int canais, int n, int taxa, double hora)
    {
        var m = new float[n]; var s = new float[n]; for (int i = 0; i < n; i++) { float l = x[i * canais], r = canais > 1 ? x[i * canais + 1] : l; m[i] = (l + r) / 2; s[i] = (l - r) / 2; }
        double agora = Agora, quando = hora / 1e7 * 16000; if (hora <= 0 || Math.Abs(agora - quando) > 32000) quando = agora - n * 16000.0 / taxa; // sem a hora do Windows, vale a da chegada
        m = rm.Passa(m, taxa); s = rs.Passa(s, taxa); if (m.Length > 0) lock (eco) eco.Toca(m, s, m.Length, quando);
    }

    // ---------- o microfone ----------
    void Chegou(byte[] b, int n)
    {
        if (eco == null) { Da(b, n); return; }
        int k = n / 2; var f = new float[k]; for (int i = 0; i < k; i++) { f[i] = BitConverter.ToInt16(b, i * 2) / 32768f; cru[(int)((brutos + i) & (cru.Length - 1))] = f[i]; } brutos += k;
        float[] r; bool som; lock (eco) { if (Microfone.Teste == null) eco.Quieto(Agora); r = eco.Passa(f, k); som = eco.Tocando; } long de = limpos - (TiraEco.W - TiraEco.H); limpos += r.Length; ComSom = som;
        // Cada instante é entregue uma vez só: limpo quando há som tocando, cru (na hora) quando não há.
        if (!som) { if (brutos - entregue > cru.Length) entregue = brutos - k; int q = (int)(brutos - entregue); var o = new byte[q * 2]; for (int i = 0; i < q; i++) Poe(o, i, cru[(int)((entregue + i) & (cru.Length - 1))]); entregue = brutos; Da(o, o.Length); return; }
        int pula = (int)Math.Max(0, entregue - de), t = r.Length - pula; if (t <= 0) return; var l = new byte[t * 2]; for (int i = 0; i < t; i++) Poe(l, i, r[pula + i]); entregue = de + r.Length; Da(l, l.Length);
    }
    static void Poe(byte[] b, int i, float v) { short s = (short)Math.Max(-32768, Math.Min(32767, Math.Round(v * 32768))); b[i * 2] = (byte)s; b[i * 2 + 1] = (byte)(s >> 8); }

    void Le()
    {
        int t = Marshal.SizeOf(typeof(CABECA)); bool fim = false;
        while (!fim)
        {
            var hs = new IntPtr[8]; for (int i = 0; i < 8; i++) { hs[i] = Marshal.AllocHGlobal(t); Marshal.StructureToPtr(new CABECA { Dados = Marshal.AllocHGlobal(Pedaco), Tam = Pedaco }, hs[i], false); waveInPrepareHeader(h, hs[i], t); waveInAddBuffer(h, hs[i], t); }
            waveInStart(h); int v = 0; var b = new byte[Pedaco]; var ultimo = Stopwatch.StartNew(); bool parado = false;
            while (!(fim = Fim()) && !parado)
            {
                var c = (CABECA)Marshal.PtrToStructure(hs[v], typeof(CABECA)); if ((c.Flags & 1) == 0) { Thread.Sleep(8); parado = ultimo.ElapsedMilliseconds > 2500; continue; } ultimo.Restart();
                if (c.Veio > 0) { Marshal.Copy(c.Dados, b, 0, c.Veio); try { Chegou(b, c.Veio); } catch (Exception e) { Voz.Anota("microfone: a limpeza falhou (" + e.GetType().Name + "), sigo sem ela"); FechaPc(); eco = null; ComSom = false; } } waveInAddBuffer(h, hs[v], t); v = (v + 1) % 8;
            }
            waveInReset(h); foreach (IntPtr x in hs) { var c = (CABECA)Marshal.PtrToStructure(x, typeof(CABECA)); waveInUnprepareHeader(h, x, t); Marshal.FreeHGlobal(c.Dados); Marshal.FreeHGlobal(x); } waveInClose(h);
            if (parado) { Voz.Anota("microfone: parou de mandar som, abrindo de novo"); while (!(fim = Fim()) && AbreMicrofone() != null) Thread.Sleep(1000); } // trocou ou tirou o microfone
        }
        FechaPc();
    }
    void FechaPc() { var p = pc; pc = null; if (p != null) p.Fecha(); }

    // Provas: o microfone e a caixa de som vêm de dois arquivos, no tempo certo.
    void DeArquivo()
    {
        byte[] m = File.ReadAllBytes(Microfone.Teste + "-mic.wav"), p = File.ReadAllBytes(Microfone.Teste + "-pc.wav"); var r = Stopwatch.StartNew(); var b = new byte[Pedaco]; int n = (m.Length - 44) / Pedaco;
        for (int i = 0; !Fim(); i++)
        {
            Array.Clear(b, 0, Pedaco); if (i < n) { Buffer.BlockCopy(m, 44 + i * Pedaco, b, 0, Pedaco); var x = new float[800]; var y = new float[800]; for (int j = 0; j < 800; j++) { int q = 44 + (i * 800 + j) * 4; if (q + 4 > p.Length) break; float l = BitConverter.ToInt16(p, q) / 32768f, d = BitConverter.ToInt16(p, q + 2) / 32768f; x[j] = (l + d) / 2; y[j] = (l - d) / 2; } eco.Toca(x, y, 800, i * 800.0); } else eco.Quieto(i * 800.0 + 800);
            Chegou(b, Pedaco); int falta = (int)((i + 1) * 50 - r.ElapsedMilliseconds); if (falta > 0) Thread.Sleep(falta);
        }
    }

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

// De qualquer taxa para 16 kHz sem chiado: a subtração só funciona se o som do PC chegar igual ao que saiu da caixa.
public class Reamostra
{
    const int Fases = 128; int taxa, meia; float[] tab; float[] resto = new float[0]; double onde;
    void Monta(int t)
    {
        taxa = t; double corte = Math.Min(1, 16000.0 / t) * .94; meia = (int)Math.Ceiling(16 / corte); int n = meia * 2; tab = new float[(Fases + 1) * n];
        for (int q = 0; q <= Fases; q++) { double soma = 0; for (int i = 0; i < n; i++) { double x = i - meia + 1 - q / (double)Fases, w = .5 + .5 * Math.Cos(Math.PI * Math.Max(-1, Math.Min(1, x / meia))), v = (Math.Abs(x) < 1e-9 ? corte : Math.Sin(Math.PI * corte * x) / (Math.PI * x)) * w; tab[q * n + i] = (float)v; soma += v; } for (int i = 0; i < n; i++) tab[q * n + i] /= (float)soma; }
        resto = new float[meia]; onde = meia - 1;
    }
    public float[] Passa(float[] x, int t)
    {
        if (t != taxa) Monta(t); int n = meia * 2; var j = new float[resto.Length + x.Length]; resto.CopyTo(j, 0); x.CopyTo(j, resto.Length); double passo = taxa / 16000.0; int k = Math.Max(0, (int)Math.Ceiling((j.Length - meia - onde) / passo)); var r = new float[k]; int f = 0;
        for (; f < k; f++) { int b = (int)onde; if (b + meia >= j.Length) break; int q = (int)((onde - b) * Fases + .5) * n; float s = 0; for (int i = 0; i < n; i++) s += j[b - meia + 1 + i] * tab[q + i]; r[f] = s; onde += passo; }
        int fica = Math.Max(0, Math.Min(j.Length, (int)onde - meia + 1)); resto = new float[j.Length - fica]; Array.Copy(j, fica, resto, 0, resto.Length); onde -= fica; if (f < k) Array.Resize(ref r, f); return r;
    }
}

// Chamar pelo nome com música ou vídeo tocando. O reconhecedor do Windows abre o microfone sozinho e não aceita o som limpo; com alguém cantando ele rejeita tudo.
// Então, só enquanto o computador toca alguma coisa, o ouvido de sempre (o Whisper, aqui no PC) também procura o nome no som já limpo. O que não é o nome é jogado fora: não é mostrado, guardado nem enviado.
public static class NomeComSom
{
    static Thread fio; static Captura c; static DateTime somAte, guardaAte; static double inicio, ini, visto = -1; static bool pendente; static double piso = .002;
    public static bool Acordou; public static string Texto = ""; // a última chamada veio daqui, e o que ela ouviu
    public static byte[] Desde() { var a = c; return a == null ? null : a.Ultimos(Math.Min(8, Math.Max(1, a.Total / 32000.0 - inicio + .3))); }
    public static void Liga() { if (fio != null || Microfone.SemEco) return; fio = new Thread(Vigia) { IsBackground = true, Name = "nome com som" }; fio.Start(); }
    static bool Tocando() { if (Microfone.Teste != null) return true; try { if (Som.Saindo() > .003) somAte = DateTime.Now.AddSeconds(15); } catch (Exception) { } return DateTime.Now < somAte; }
    static void Vigia()
    {
        while (true) try
        {
            Thread.Sleep(c == null ? 400 : 110); bool quer = Chamado.Ligado && !Chamado.Pausado && Motor.OuvidoPronto && Tocando();
            if (!quer) { if (c != null && DateTime.Now > guardaAte) { c.Fecha(); c = null; } continue; }
            if (c == null) { var n = new Captura(null) { Limite = 9 }; if (n.Abre() != null) { Thread.Sleep(3000); continue; } c = n; ini = 0; pendente = false; Voz.Anota("nome: som tocando, atenta também pelo ouvido"); }
            if (DateTime.Now < guardaAte) { ini = c.Total / 32000.0; continue; } double total = c.Total / 32000.0;
            // Só chama o Whisper quando há voz. Depois de "Íris," vem uma pausa: guarda o que ouviu e julga de novo quando o resto da frase chegar.
            double alto = Ouvido.Pico(c.Ultimos(.25)); if (!pendente) { piso = alto < piso ? piso * .8 + alto * .2 : Math.Min(.02, piso * 1.004); if (alto < Math.Max(.003, piso * 2.2)) { ini = Math.Max(ini, total - .6); continue; } pendente = true; visto = -1; }
            if (total - ini < .7) continue; if (total - ini > 6) { ini = total - 6; } double de = ini; var r = Motor.Manda("nome", c.Ultimos(total - ini), false, (visto < 0 ? -1 : visto - ini).ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)); object t;
            if (!(bool)r["fala"]) { if (total - ini > 1.4) { ini = total - .6; pendente = false; } continue; } double fim = de + Convert.ToDouble(r["fim"]);
            if (!r.TryGetValue("texto", out t)) { if (visto > 0 && total - Math.Max(fim, visto) > 1.3) { ini = total - .6; pendente = false; } continue; } // ainda está falando, ou nada de novo
            string x = (string)t, sem = (string)r["sem"]; if (Microfone.Teste != null) Voz.Anota("nome: ouvi \"" + x + "\" / \"" + sem + "\" em " + total.ToString("0.0")); // só nas provas
            if (Chamou(x, sem)) { inicio = de + Convert.ToDouble(r["inicio"]); Texto = x; Acordou = true; guardaAte = DateTime.Now.AddSeconds(4); ini = total; pendente = false; Chamado.PeloOuvido(); }
            else { visto = fim; if (total - ini > 4.5) { ini = total - fim > .2 ? fim : total - .9; visto = -1; } }
        }
        catch (Exception e) { Voz.Anota("nome com som: " + e.GetType().Name + " " + e.Message); Thread.Sleep(3000); }
    }
    // Com a dica do nome, o Whisper acerta "Íris", mas também o inventa em cima de música. Sem a dica ele nunca inventa, só troca ("e eles", "e diz").
    // Vale quando as duas escutas contam a mesma história: o resto da frase bate, ou é só o nome dito sozinho.
    public static bool Chamou(string com, string sem)
    {
        if (Jeito.Chamada(com) < 0) return false; string a = Limpa(com), b = Limpa(sem); if (Regex.IsMatch(b, @"\biris\b")) return true; if (Regex.Matches(a, @"\biris\b").Count > 1) return false;
        var resto = new List<string>(Regex.Replace(a, @"\b(?:iris|ei|oi|o|ola|e|fala)\b", " ").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries)); var bs = b.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        if (resto.Count == 0) return bs.Length > 0 && bs.Length <= 3 && Regex.IsMatch(b, @"^(?:(?:e|ei|oi|o|a|ai|he|hi) ?){0,2}(?:\w{0,3}(?:ir|ri|er|is|iz|es|ez)\w{0,3})$"); int bate = 0; foreach (string w in resto) if (Array.Exists(bs, z => z == w || w.Length > 3 && z.Length > 3 && z.Substring(0, 4) == w.Substring(0, 4))) bate++; return bate * 2 >= resto.Count;
    }
    static string Limpa(string s) { return Regex.Replace(Cerebro.Limpa(s ?? ""), @"\b(?:hiris|isis|yris|ires)\b", "iris").Trim(); }
}
