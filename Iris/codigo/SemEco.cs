// Ouvir por cima do som do computador (28/12/2026). Com música ou vídeo tocando, o microfone recebe a voz dele misturada com a caixa de som:
// o Whisper lia a letra da música no lugar do pedido e, como sempre havia "fala", o fim da frase nunca chegava.
// O Windows entrega exatamente o que está tocando (SomDoPc, Legenda.cs). Aqui ela aprende como esse som chega ao microfone (atraso, eco da sala, volume) e o subtrai.
//  - o filtro é um mínimos quadrados recursivo por faixa de frequência, com peso pela voz: aprende em 1 a 2 segundos e não desaprende quando ele fala por cima;
//  - microfone e caixa têm relógios diferentes (dezenas de partes por milhão): sem corrigir isso a subtração se desfaz em poucos segundos;
//  - sem nada tocando, o som do microfone passa igual. Tudo na memória; nada é gravado nem enviado.
using System;

public class TiraEco
{
    public const int Taxa = 16000, W = 1024, H = 256; const int Anel = 1 << 17, Meio = W / 2, B = 481, Grave = 160, LG = 10, LA = 6, Alvo = 192; // Alvo: o som direto fica 12 ms dentro do filtro
    const double Esquece = .995;
    // som do PC (meio e lado do estéreo), com índice absoluto; e o microfone cru, para achar o atraso
    readonly float[] rm = new float[Anel], rs = new float[Anel], mc = new float[Anel]; long rn, mn, pm; double pos; /* pos: que ponto do som do PC combina com a amostra pm do microfone */ bool situado, achou; double candidato = double.NaN; int semPico;
    public static double Ppm; // a diferença entre os relógios fica lembrada enquanto ela está aberta
    readonly float[] ym = new float[W], xm = new float[W], xs = new float[W]; readonly double[] saida = new double[W], janela = new double[W];
    readonly float[] fila = new float[Anel]; int nf;
    readonly double[][] w1 = new double[B][], w2 = new double[B][], p1 = new double[B][], p2 = new double[B][]; readonly double[][] h1 = new double[LG * 2][], h2 = new double[LG * 2][]; int volta;
    readonly double[] phi = new double[B], se = new double[B], sd = new double[B], sobra = new double[B], ganho = new double[B];
    readonly double[] a1 = new double[W], a2 = new double[W], b1 = new double[W], b2 = new double[W];
    readonly double[] tx1 = new double[LG * 2], tx2 = new double[LG * 2], px1 = new double[LG * 2], px2 = new double[LG * 2];
    int desdeAcha, calado = 9999, tocou;
    // relógios: a fase entre o som do PC e o microfone gira devagar quando um corre mais que o outro
    readonly double[] c1 = new double[B], c2 = new double[B]; double[][] s1 = new double[3][], s2 = new double[3][]; int nseg, qseg;
    public bool Tocando { get { return calado < 60; } }           // há som saindo do PC (último segundo)
    public bool Pronto { get { return achou && tocou > 90; } }    // já aprendeu a tirar
    public double Tirou, Voz;                                     // quanto tirou (dB) e quanto a sobra passa do piso (voz por cima): só para medir e para o nome
    double eY, eE;

    public TiraEco() { for (int i = 0; i < W; i++) janela[i] = Math.Sqrt(.5 - .5 * Math.Cos(2 * Math.PI * i / W)); for (int i = 0; i < LG * 2; i++) { h1[i] = new double[B]; h2[i] = new double[B]; } for (int i = 0; i < 3; i++) { s1[i] = new double[B]; s2[i] = new double[B]; } Zera(); }
    static int L(int f) { return f < Grave ? LG : LA; }
    void Zera()
    {
        for (int f = 0; f < B; f++) { int k = L(f) * 2; w1[f] = new double[k]; w2[f] = new double[k]; p1[f] = new double[k * k]; p2[f] = new double[k * k]; for (int i = 0; i < k; i++) p1[f][i * k + i] = 100; phi[f] = 1e-3; sobra[f] = .1; ganho[f] = 1; }
        foreach (var h in h1) Array.Clear(h, 0, B); foreach (var h in h2) Array.Clear(h, 0, B); tocou = 0; Relogio();
    }
    void Relogio() { nseg = qseg = 0; Array.Clear(c1, 0, B); Array.Clear(c2, 0, B); foreach (var s in s1) Array.Clear(s, 0, B); foreach (var s in s2) Array.Clear(s, 0, B); }

    // ---------- o que o PC está tocando ----------
    // "quando" = amostra (16 kHz) em que o pedaço começou, pelo relógio do Windows. Buraco de silêncio vira zero, para a linha do tempo não escorregar.
    double atraso = double.NaN;
    public void Toca(float[] meio, float[] lado, int n, double quando)
    {
        double falta = quando - rn; if (double.IsNaN(atraso)) { rn = (long)quando; atraso = 0; falta = 0; }
        if (falta - atraso > 240) Silencio((long)(falta - atraso)); else if (falta - atraso < -240) rn += (long)(falta - atraso); else atraso += .02 * (falta - atraso); // chegou atrasado: o silêncio posto no lugar dá a vez ao som
        for (int i = 0; i < n; i++) { int k = (int)((rn + i) & (Anel - 1)); rm[k] = meio[i]; rs[k] = lado[i]; } rn += n;
    }
    // Nada tocando: a linha do tempo do som do PC anda com o relógio.
    public void Quieto(double agora) { if (double.IsNaN(atraso)) { rn = (long)agora; atraso = 0; } double falta = agora - rn - atraso; if (falta > 960) Silencio((long)falta - 640); }
    void Silencio(long n) { if (n <= 0) return; for (long i = Math.Max(0, n - Anel); i < n; i++) { int k = (int)((rn + i) & (Anel - 1)); rm[k] = rs[k] = 0; } rn += n; }

    // ---------- o microfone ----------
    // Devolve o som limpo que já está pronto (W - H amostras atrás do microfone).
    public float[] Passa(float[] mic, int n)
    {
        for (int i = 0; i < n; i++) { mc[(int)((mn + i) & (Anel - 1))] = mic[i]; fila[nf + i] = mic[i]; } mn += n; nf += n;
        if (!situado) { situado = true; pm = mn - nf; pos = rn - nf - 480; } // o fim deste pedaço combina com o que o PC tocou há 30 ms; o ajuste fino vem do Acha()
        var r = new float[nf / H * H]; int feito = 0;
        while (nf - feito >= H)
        {
            if (pos + H + 8 > rn) { if (nf - feito < 4000) break; pos = rn - (nf - feito) - 480; achou = false; Zera(); } // o som do PC ainda não chegou: espera um pouco
            Quadro(feito, r, feito); feito += H;
        }
        Buffer.BlockCopy(fila, feito * 4, fila, 0, (nf - feito) * 4); nf -= feito; if (feito < r.Length) Array.Resize(ref r, feito); return r;
    }
    // O som do PC no instante "p" (entre duas amostras): sinc curto.
    static readonly float[] sinc = MontaSinc();
    static float[] MontaSinc() { var t = new float[257 * 16]; for (int q = 0; q <= 256; q++) for (int i = 0; i < 16; i++) { double x = i - 7 - q / 256.0, j = .5 + .5 * Math.Cos(Math.PI * x / 8.5); t[q * 16 + i] = (float)(Math.Abs(x) < 1e-9 ? 1 : Math.Sin(Math.PI * x) / (Math.PI * x) * j); } return t; }
    void Puxa(double p, float[] m, float[] s, int onde, int n, double passo)
    {
        for (int i = 0; i < n; i++, p += passo) { long b = (long)Math.Floor(p); int q = (int)((p - b) * 256 + .5) * 16; float u = 0, v = 0; for (int j = 0; j < 16; j++) { int k = (int)((b + j - 7) & (Anel - 1)); float c = sinc[q + j]; u += rm[k] * c; v += rs[k] * c; } m[onde + i] = u; s[onde + i] = v; }
    }

    void Quadro(int de, float[] r, int para)
    {
        Buffer.BlockCopy(ym, H * 4, ym, 0, (W - H) * 4); Buffer.BlockCopy(fila, de * 4, ym, (W - H) * 4, H * 4);
        Buffer.BlockCopy(xm, H * 4, xm, 0, (W - H) * 4); Buffer.BlockCopy(xs, H * 4, xs, 0, (W - H) * 4); Puxa(pos, xm, xs, W - H, H, 1 + Ppm); pos += H * (1 + Ppm); pm += H;
        double er = 0; for (int i = W - H; i < W; i++) er += xm[i] * xm[i] + xs[i] * xs[i]; if (er / H > 1e-8) calado = 0; else if (calado < 9999) calado++;
        if (calado < 60 && ++desdeAcha >= 45 && mn > 40000) { desdeAcha = 0; Acha(); }
        for (int i = 0; i < W; i++) { a1[i] = ym[i] * janela[i]; a2[i] = 0; }
        Fourier.Vai(a1, a2);
        if (calado < 60) Subtrai(); else { Voz = 0; if (calado == 60) Relogio(); }
        for (int i = 1; i < Meio; i++) { a1[W - i] = a1[i]; a2[W - i] = -a2[i]; } a2[0] = a2[Meio] = 0; Fourier.Volta(a1, a2);
        for (int i = 0; i < W; i++) saida[i] += a1[i] * janela[i] / 2;
        for (int i = 0; i < H; i++) r[para + i] = (float)saida[i]; Array.Copy(saida, H, saida, 0, W - H); Array.Clear(saida, W - H, H);
    }

    // Tira do microfone (a1, a2) o que o filtro prevê a partir do som do PC, e aprende com o que sobrou.
    void Subtrai(bool agora = true)
    {
        for (int i = 0; i < W; i++) { b1[i] = xm[i] * janela[i]; b2[i] = xs[i] * janela[i]; } Fourier.Vai(b1, b2); // dois sinais reais numa conta só
        volta = (volta + LG - 1) % LG; double[] m1 = h1[volta], m2 = h2[volta], l1 = h1[LG + volta], l2 = h2[LG + volta];
        for (int f = 0; f < B; f++) { int g = (W - f) & (W - 1); m1[f] = (b1[f] + b1[g]) / 2; m2[f] = (b2[f] - b2[g]) / 2; l1[f] = (b2[f] + b2[g]) / 2; l2[f] = (b1[g] - b1[f]) / 2; }
        tocou++; if (agora) Fase(m1, m2); double sy = 0, sE = 0, so = 0, piso = 0;
        for (int f = 0; f < B; f++)
        {
            int l = L(f), k = l * 2; for (int i = 0; i < l; i++) { int q = (volta + i) % LG; tx1[i] = h1[q][f]; tx2[i] = h2[q][f]; tx1[l + i] = h1[LG + q][f]; tx2[l + i] = h2[LG + q][f]; }
            double[] wr = w1[f], wi = w2[f], pr = p1[f], pi = p2[f]; double d1 = 0, d2 = 0, y1 = a1[f], y2 = a2[f];
            for (int i = 0; i < k; i++) { d1 += wr[i] * tx1[i] + wi[i] * tx2[i]; d2 += wr[i] * tx2[i] - wi[i] * tx1[i]; }
            double e1 = y1 - d1, e2 = y2 - d2, pe = e1 * e1 + e2 * e2, py = y1 * y1 + y2 * y2; phi[f] = Math.Max(.6 * phi[f] + .4 * pe, 1e-6);
            if (tx1[0] * tx1[0] + tx2[0] * tx2[0] + tx1[l] * tx1[l] + tx2[l] * tx2[l] > 1e-7)
            {
                double q0 = 0; for (int i = 0; i < k; i++) { double u = 0, v = 0; int o = i * k; for (int j = 0; j < k; j++) { double r = pr[o + j], s = pi[o + j]; u += r * tx1[j] - s * tx2[j]; v += r * tx2[j] + s * tx1[j]; } px1[i] = u; px2[i] = v; q0 += tx1[i] * u + tx2[i] * v; }
                double den = 1 / (Esquece * phi[f] + Math.Max(0, q0)), tr = 0;
                for (int i = 0; i < k; i++) { double g1 = px1[i] * den, g2 = px2[i] * den; wr[i] += g1 * e1 + g2 * e2; wi[i] += g2 * e1 - g1 * e2; for (int j = i; j < k; j++) { int o = i * k + j, t = j * k + i; double r = (pr[o] - (g1 * px1[j] + g2 * px2[j])) / Esquece, s = (pi[o] - (g2 * px1[j] - g1 * px2[j])) / Esquece; pr[o] = pr[t] = r; pi[o] = s; pi[t] = -s; } pi[i * k + i] = 0; tr += pr[i * k + i]; }
                if (tr > 1e4 * k || double.IsNaN(tr)) { if (double.IsNaN(tr)) { Array.Clear(wr, 0, k); Array.Clear(wi, 0, k); } Array.Clear(pr, 0, k * k); Array.Clear(pi, 0, k * k); for (int i = 0; i < k; i++) pr[i * k + i] = 100; } // som quase sempre igual (um tom): recomeça a conta sem perder o que aprendeu
            }
            // Enquanto não acertou, a subtração não pode deixar pior do que estava.
            if (pe > py) { e1 = y1; e2 = y2; pe = py; }
            // O que ainda sobrou (distorção da caixa, sala que mudou): aprende a proporção nos momentos sem voz e abafa.
            double pd = d1 * d1 + d2 * d2; se[f] = .6 * se[f] + .4 * pe; sd[f] = .6 * sd[f] + .4 * pd; double razao = Math.Min(1, se[f] / (sd[f] + 1e-9)); sobra[f] += (razao < sobra[f] ? .12 : .006) * (razao - sobra[f]);
            double resto = 2.2 * sobra[f] * sd[f]; ganho[f] = Math.Sqrt(Math.Max(.01, 1 - resto / (se[f] + 1e-12))); a1[f] = e1; a2[f] = e2; sy += py; sE += pe; if (f > 12 && f < 260) piso += sobra[f] * sd[f];
        }
        for (int f = 0; f < B; f++) { double g = (ganho[Math.Max(0, f - 1)] + ganho[f] + ganho[Math.Min(B - 1, f + 1)]) / 3; a1[f] *= g; a2[f] *= g; if (f > 12 && f < 260) so += a1[f] * a1[f] + a2[f] * a2[f]; } for (int f = B; f <= Meio; f++) a1[f] = a2[f] = 0;
        eY = .98 * eY + .02 * sy; eE = .98 * eE + .02 * sE; Tirou = 10 * Math.Log10((eY + 1e-9) / (eE + 1e-9)); Voz = so / (piso + 1e-4);
    }

    // ---------- atraso: em que ponto do som do PC está o que o microfone ouve agora ----------
    const int N = 1 << 16, Trecho = 1 << 15, Antes = 9600, Depois = 3200; readonly double[] f1 = new double[N], f2 = new double[N];
    void Acha()
    {
        long m0 = mn - Trecho; m0 = Math.Max(0, m0); int n = (int)(mn - m0); long r0 = (long)(pos - (pm - m0)) - Antes; int nr = Math.Min(N, n + Antes + Depois);
        for (int i = 0; i < N; i++) { f1[i] = i < n ? mc[(int)((m0 + i) & (Anel - 1))] : 0; f2[i] = i < nr && r0 + i >= 0 && r0 + i < rn && r0 + i > rn - Anel ? rm[(int)((r0 + i) & (Anel - 1))] : 0; }
        Fourier.Vai(f1, f2); int b0 = 150 * (N / 16) / 1000, b1x = 6500 * (N / 16) / 1000; var g1 = new double[N]; var g2 = new double[N];
        for (int f = b0; f < b1x; f++) { int g = N - f; double y1 = (f1[f] + f1[g]) / 2, y2 = (f2[f] - f2[g]) / 2, x1 = (f2[f] + f2[g]) / 2, x2 = (f1[g] - f1[f]) / 2, u = x1 * y1 + x2 * y2, v = x2 * y1 - x1 * y2, m = Math.Pow(u * u + v * v + 1e-12, -.42); g1[f] = u * m; g2[f] = v * m; g1[g] = g1[f]; g2[g] = -g2[f]; }
        Fourier.Volta(g1, g2); int faixa = Antes + Depois; double pico = 0, soma = 0; int onde = 0; for (int i = 0; i < faixa; i++) { double v = Math.Abs(g1[i]); soma += v * v; if (v > pico) { pico = v; onde = i; } }
        double forca = pico / Math.Sqrt(soma / faixa + 1e-30); if (forca < 9) { if (++semPico > 12) { semPico = 0; candidato = double.NaN; } return; } semPico = 0;
        double d = Antes - onde; // o microfone está "d" amostras atrás do que o filtro usa agora
        if (Math.Abs(d - Alvo) <= 48 && achou) { candidato = double.NaN; return; }
        if (achou && !(Math.Abs(candidato - d) < 24)) { candidato = d; return; } // já estava situado: só muda quando duas contas seguidas concordam
        candidato = double.NaN; achou = true; pos -= d - Alvo; Zera(); Puxa(pos - W * (1 + Ppm), xm, xs, 0, W, 1 + Ppm);
        // Aprende logo com o último segundo e meio que já tem guardado.
        Reaprende();
    }
    void Reaprende()
    {
        int n = (int)Math.Min(94, (pm - Math.Max(0, mn - Anel) - W) / H); var g = new float[W]; var gm = (float[])xm.Clone(); var gs = (float[])xs.Clone(); double voz = Voz;
        for (int q = n; q >= 1; q--)
        {
            long m0 = pm - W - (long)q * H; double p = pos - (W + (double)q * H) * (1 + Ppm); if (m0 < 0 || p < rn - Anel + 16) continue; for (int i = 0; i < W; i++) g[i] = mc[(int)((m0 + i) & (Anel - 1))]; Puxa(p, xm, xs, 0, W, 1 + Ppm);
            for (int i = 0; i < W; i++) { a1[i] = g[i] * janela[i]; a2[i] = 0; } Fourier.Vai(a1, a2); Subtrai(false);
        }
        Array.Copy(gm, xm, W); Array.Copy(gs, xs, W); Voz = voz;
    }

    // ---------- relógios ----------
    void Fase(double[] m1, double[] m2)
    {
        if (!achou) return; double[] u = s1[0], v = s2[0]; for (int f = 16; f < 380; f++) { u[f] += a1[f] * m1[f] + a2[f] * m2[f]; v[f] += a2[f] * m1[f] - a1[f] * m2[f]; }
        if (++qseg < 62) return; qseg = 0; nseg++; int lag = nseg >= 3 ? 2 : 1;
        if (nseg >= 2)
        {
            double[] x1 = s1[lag], x2 = s2[lag]; if (nseg == 3) { Array.Clear(c1, 0, B); Array.Clear(c2, 0, B); }
            for (int f = 16; f < 380; f++) { double r = u[f] * x1[f] + v[f] * x2[f], i = v[f] * x1[f] - u[f] * x2[f], n = Math.Pow(r * r + i * i + 1e-18, -.35); c1[f] = .8 * c1[f] + r * n; c2[f] = .8 * c2[f] + i * n; }
            double melhor = -1e30, qual = 0, total = 1e-12; for (int f = 16; f < 380; f++) total += Math.Sqrt(c1[f] * c1[f] + c2[f] * c2[f]);
            for (double t = -4.0 * lag; t <= 4.0 * lag; t += .05) { double z = 0, a = -2 * Math.PI * t / W, c = Math.Cos(a), s = Math.Sin(a), q1 = Math.Cos(a * 16), q2 = Math.Sin(a * 16); for (int f = 16; f < 380; f++) { z += c1[f] * q1 + c2[f] * q2; double q = q1 * c - q2 * s; q2 = q1 * s + q2 * c; q1 = q; } if (z > melhor) { melhor = z; qual = t; } }
            Fator = melhor / total; Desvio = qual / (lag * 62.0 * H);
            if (nseg >= 3 && Fator > .3 && Math.Abs(qual) >= .1) { double novo = Ppm - Desvio; if (Math.Abs(novo) < 4e-4) { Ppm = novo; Relogio(); return; } }
        }
        var t1 = s1[2]; var t2 = s2[2]; s1[2] = s1[1]; s2[2] = s2[1]; s1[1] = s1[0]; s2[1] = s2[0]; Array.Clear(t1, 0, B); Array.Clear(t2, 0, B); s1[0] = t1; s2[0] = t2;
    }
    double Fator, Desvio;
}

// Transformada de Fourier (base 2), com as tabelas guardadas por tamanho.
public static class Fourier
{
    static readonly System.Collections.Generic.Dictionary<int, double[]> tabelas = new System.Collections.Generic.Dictionary<int, double[]>();
    static double[] Tabela(int n) { lock (tabelas) { double[] t; if (!tabelas.TryGetValue(n, out t)) { t = new double[n]; for (int i = 0; i < n / 2; i++) { t[i * 2] = Math.Cos(-2 * Math.PI * i / n); t[i * 2 + 1] = Math.Sin(-2 * Math.PI * i / n); } tabelas[n] = t; } return t; } }
    public static void Vai(double[] re, double[] im)
    {
        int n = re.Length; var t = Tabela(n); for (int i = 1, j = 0; i < n; i++) { int b = n >> 1; for (; (j & b) != 0; b >>= 1) j ^= b; j ^= b; if (i < j) { double x = re[i]; re[i] = re[j]; re[j] = x; x = im[i]; im[i] = im[j]; im[j] = x; } }
        for (int len = 2; len <= n; len <<= 1) { int m = len >> 1, passo = n / len * 2; for (int i = 0; i < n; i += len) for (int j = 0, k = 0; j < m; j++, k += passo) { double c = t[k], s = t[k + 1], a = re[i + j + m], b = im[i + j + m], u = a * c - b * s, v = a * s + b * c; re[i + j + m] = re[i + j] - u; im[i + j + m] = im[i + j] - v; re[i + j] += u; im[i + j] += v; } }
    }
    public static void Volta(double[] re, double[] im) { int n = re.Length; for (int i = 0; i < n; i++) im[i] = -im[i]; Vai(re, im); for (int i = 0; i < n; i++) { re[i] /= n; im[i] = -im[i] / n; } }
}
