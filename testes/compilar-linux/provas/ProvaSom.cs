// Ouvir por cima do som do computador (SemEco.cs, Microfone.cs): uma sala de mentira, com duas caixas, eco, distorção e relógios diferentes. Não precisa do Whisper nem de arquivo de fora.
// O "vídeo" é um acorde com batida e outras falas de testes/voz por cima; a voz dele é uma fala de testes/voz.
using System; using System.IO; using System.Linq; using System.Reflection; using System.Threading; using System.Collections.Generic; using System.Globalization;
static class P
{
    static int certas, erradas; static void Ok(string o, bool c, string extra = "") { Console.WriteLine((c ? "ok   " : "FALHOU ") + o + (extra == "" ? "" : "  → " + extra)); if (c) certas++; else erradas++; }
    static double[] Le(string p) { var b = File.ReadAllBytes(p); int i = 12; while (System.Text.Encoding.ASCII.GetString(b, i, 4) != "data") i += 8 + BitConverter.ToInt32(b, i + 4); var s = new double[Math.Min(BitConverter.ToInt32(b, i + 4), b.Length - i - 8) / 2]; for (int k = 0; k < s.Length; k++) s[k] = BitConverter.ToInt16(b, i + 8 + k * 2) / 32768.0; return s; }
    static void Grava(string p, double[][] x) { int n = x[0].Length, c = x.Length; using (var w = new BinaryWriter(File.Create(p))) { w.Write(System.Text.Encoding.ASCII.GetBytes("RIFF")); w.Write(36 + n * c * 2); w.Write(System.Text.Encoding.ASCII.GetBytes("WAVEfmt ")); w.Write(16); w.Write((short)1); w.Write((short)c); w.Write(16000); w.Write(32000 * c); w.Write((short)(c * 2)); w.Write((short)16); w.Write(System.Text.Encoding.ASCII.GetBytes("data")); w.Write(n * c * 2); for (int i = 0; i < n; i++) foreach (var y in x) w.Write((short)Math.Max(-32768, Math.Min(32767, y[i] * 32768))); } }
    static double Db(double[] x, double a, double b) { double s = 0; int i0 = (int)(a * 16000), i1 = Math.Min(x.Length, (int)(b * 16000)); for (int i = i0; i < i1; i++) s += x[i] * x[i]; return 10 * Math.Log10(s / Math.Max(1, i1 - i0) + 1e-12); }
    static double[] Menos(double[] a, double[] b) { return a.Select((v, i) => v - b[i]).ToArray(); }
    static Random acaso = new Random(7); const int T = 16000;
    // o que o PC toca: esquerda e direita
    static double[][] Video(int n, string voz, double de = 0, double ate = 1e9)
    {
        var l = new double[n]; var r = new double[n]; var falas = new[] { "f2", "f5", "fala-anota", "f6", "fala-janelas" }.SelectMany(f => Le(Path.Combine(voz, f + ".wav"))).ToArray(); double[] nota = { 220, 277.2, 329.6, 440, 196, 246.9, 293.7, 392 };
        for (int i = 0; i < n; i++) { double t = i / (double)T; if (t < de || t > ate) continue; int c = (int)(t / 2) % 2 * 4; double a = 0, b = 0; for (int k = 0; k < 4; k++) for (int h = 1; h < 6; h++) { double v = Math.Sin(2 * Math.PI * nota[c + k] * h * t + .3 * Math.Sin(30 * t)) / h; a += v * (k % 2 == 0 ? 1 : .4); b += v * (k % 2 == 0 ? .4 : 1); } double bt = Math.Exp(-(t * 2 % 1) * 14) * (acaso.NextDouble() - .5), f = falas[i % falas.Length] * .9; l[i] = .02 * a + .25 * bt + f * .6; r[i] = .02 * b + .2 * bt + f * .6; }
        return new[] { l, r };
    }
    static double[] Sala(double[] x, double atraso, int semente, double direto) { var g = new Random(semente); int n = 3600, d = (int)(atraso * T); var h = new double[n]; for (int i = 32; i < n; i++) h[i] = (g.NextDouble() - .5) * .09 * Math.Exp(-6.9 * i / 4480.0); h[0] = direto; var o = new double[x.Length]; for (int k = 0; k < n; k++) { double c = h[k]; if (c == 0) continue; for (int i = d + k; i < x.Length; i++) o[i] += c * x[i - d - k]; } return o; }
    static double[] Relogio(double[] x, double ppm) { var o = new double[x.Length]; for (int i = 0; i < o.Length; i++) { double p = i * (1 + ppm * 1e-6); int b = (int)p; double q = p - b; if (b < 1 || b + 2 >= x.Length) continue; double y0 = x[b - 1], y1 = x[b], y2 = x[b + 1], y3 = x[b + 2]; o[i] = y1 + .5 * q * (y2 - y0 + q * (2 * y0 - 5 * y1 + 4 * y2 - y3 + q * (3 * (y1 - y2) + y3 - y0))); } return o; }
    static double[] Limpa(double[] mic, double[][] pc, Func<int, int> atrasoDoPedaco = null)
    {
        var t = new TiraEco(); int n = mic.Length; var o = new List<float>(); var volume = new float[160];
        for (int i = 0; i + 800 <= n; i += 800) { for (int q = 0; q < 5; q++) { var a = new float[160]; var b = new float[160]; bool som = false; for (int j = 0; j < 160; j++) { double l = pc[0][i + q * 160 + j], r = pc[1][i + q * 160 + j]; som |= l != 0 || r != 0; a[j] = (float)((l + r) / 2); b[j] = (float)((l - r) / 2); } if (som) t.Toca(a, b, 160, i + q * 160 + (atrasoDoPedaco == null ? 0 : atrasoDoPedaco(i))); else t.Quieto(i + q * 160 + 160); } o.AddRange(t.Passa(mic.Skip(i).Take(800).Select(x => (float)x).ToArray(), 800)); }
        int at = TiraEco.W - TiraEco.H; var s = new double[n]; for (int i = 0; i + at < o.Count && i < n; i++) s[i] = o[i + at]; return s;
    }
    static double[] Fala(int n, double onde, string arq, double volume) { var v = Le(arq); var o = new double[n]; for (int i = 0; i < v.Length && (int)(onde * T) + i < n; i++) o[(int)(onde * T) + i] = v[i] * volume; return o; }
    static double[] Mais(params double[][] x) { var o = new double[x[0].Length]; foreach (var y in x) for (int i = 0; i < o.Length; i++) o[i] += y[i]; return o; }

    public static int Main(string[] a)
    {
        Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture; string voz = a.Length > 1 ? a[1] : Environment.GetEnvironmentVariable("IRIS_VOZES"); string pasta = a[0]; Func<double, string> F = x => x.ToString("0.0");
        // 1. trocar a taxa sem chiado
        foreach (int taxa in new[] { 44100, 48000, 96000 }) { var x = Enumerable.Range(0, taxa).Select(i => (float)Math.Sin(2 * Math.PI * 1000 * i / taxa)).ToArray(); var re = new Reamostra(); var o = new List<float>(); for (int i = 0; i < taxa; i += 441) o.AddRange(re.Passa(x.Skip(i).Take(441).ToArray(), taxa)); double c = 0, s = 0, e = 0; int m = o.Count - 2000; for (int i = 1000; i < 1000 + m; i++) { c += o[i] * Math.Cos(2 * Math.PI * i / 16); s += o[i] * Math.Sin(2 * Math.PI * i / 16); } c *= 2.0 / m; s *= 2.0 / m; for (int i = 1000; i < 1000 + m; i++) { double d = o[i] - c * Math.Cos(2 * Math.PI * i / 16) - s * Math.Sin(2 * Math.PI * i / 16); e += d * d; } double sinal = 10 * Math.Log10((c * c + s * s) / 2 / (e / m)); Ok(taxa + " para 16000", sinal > 50 && Math.Abs(o.Count - 16000) < 40, F(sinal) + " dB limpo, " + o.Count + " amostras"); }

        // 2. a voz por cima do vídeo, em várias salas
        int n = 26 * T; var pc = Video(n, voz); var fala = Fala(n, 16, Path.Combine(voz, "f3.wav"), .25); int num = 0;
        foreach (var c in new[] { new { Nome = "caixa perto, mesmo relógio", Atraso = .04, Ppm = 0.0 }, new { Nome = "microfone USB (relógio 45 ppm diferente)", Atraso = .09, Ppm = 45.0 }, new { Nome = "caixa Bluetooth (0,25 s de atraso)", Atraso = .25, Ppm = -70.0 } })
        {
            TiraEco.Ppm = 0; var alto = new[] { pc[0].Select(v => Math.Tanh(v * 1.4) / 1.4).ToArray(), pc[1].Select(v => Math.Tanh(v * 1.4) / 1.4).ToArray() }; var eco = Relogio(Mais(Sala(alto[0], c.Atraso, 3 + num, .5), Sala(alto[1], c.Atraso + .0004, 13 + num, .4)), c.Ppm); num++;
            var mic = Mais(eco, fala); var s = Limpa(mic, pc); double so = Db(mic, 10, 15) - Db(s, 10, 15), sobra = Db(Menos(s, fala), 16.2, 18.6), antes = Db(eco, 16.2, 18.6);
            Ok(c.Nome + ": tira o vídeo", so > 15, F(so) + " dB"); Ok(c.Nome + ": a voz fica", antes - sobra > 5 && Math.Abs(Db(s, 16.2, 18.6) - Db(fala, 16.2, 18.6)) < 3, "voz sobre a sobra: de " + F(Db(fala, 16.2, 18.6) - antes) + " para " + F(Db(fala, 16.2, 18.6) - sobra) + " dB"); if (c.Ppm != 0) Ok(c.Nome + ": achou o relógio", Math.Abs(TiraEco.Ppm * 1e6 - c.Ppm) < 12, F(TiraEco.Ppm * 1e6) + " ppm");
        }
        // 3. fone de ouvido: nada do vídeo chega ao microfone, e a voz não pode ser mexida
        TiraEco.Ppm = 0; { var ruido = Enumerable.Range(0, n).Select(i => (acaso.NextDouble() - .5) * .002).ToArray(); var mic = Mais(fala, ruido); var s = Limpa(mic, pc); Ok("fone de ouvido: a voz passa igual", Db(Menos(s, mic), 16, 18.7) < Db(mic, 16, 18.7) - 14, "diferença " + F(Db(Menos(s, mic), 16, 18.7) - Db(mic, 16, 18.7)) + " dB"); }
        // 4. pausou o vídeo por 9 s e voltou, com a hora do Windows tremendo
        { TiraEco.Ppm = 0; var p1 = Video(n, voz, 0, 9); var p2 = Video(n, voz, 18); var p = new[] { Mais(p1[0], p2[0]), Mais(p1[1], p2[1]) }; var eco = Mais(Sala(p[0], .08, 5, .5), Sala(p[1], .0805, 6, .4)); var g = new Random(3); var s = Limpa(eco, p, i => g.Next(-60, 60)); double q = Db(eco, 21, 25) - Db(s, 21, 25); Ok("pausou e voltou: continua tirando", q > 15, F(q) + " dB"); }
        // 5. microfone de verdade do programa: cru sem som, limpo com som, sem pular nem repetir pedaço
        {
            TiraEco.Ppm = 0; int k = 12 * T; var p = Video(k, voz, 3, 7); var v = Mais(Fala(k, 1, Path.Combine(voz, "f4.wav"), .4), Fala(k, 9, Path.Combine(voz, "f4.wav"), .4)); var mic = Mais(v, Sala(p[0], .05, 8, .4), Sala(p[1], .05, 9, .4)); Grava(Path.Combine(pasta, "x-mic.wav"), new[] { mic }); Grava(Path.Combine(pasta, "x-pc.wav"), p);
            typeof(Microfone).GetField("Teste").SetValue(null, Path.Combine(pasta, "x")); var c = new Captura(null); string e = c.Abre(); Thread.Sleep(11700); var o = c.Bytes(); c.Fecha(); var s = Enumerable.Range(0, o.Length / 2).Select(i => BitConverter.ToInt16(o, i * 2) / 32768.0).ToArray(); int fim = Math.Min(s.Length, k); var dif = new double[fim]; for (int i = 0; i < fim; i++) dif[i] = s[i] - mic[i];
            Ok("abre e entrega tudo", e == null && s.Length > 11.2 * T && s.Length < 12 * T, F(s.Length / (double)T) + " s"); Ok("sem som tocando: igual ao microfone", Db(dif, .5, 2.9) < -85); Ok("depois do som: volta igual, no lugar certo", Db(dif, 9, 11) < -85, F(Db(dif, 9, 11)) + " dB");
        }
        // 6. chamou pelo nome? (com a dica, sem a dica): o que o Whisper devolveu nas provas com música
        Ok("nome: a mesma história", new[] { "Íris, que horas são?|E lhes, que horas são?", "Íris, abre o YouTube.|eles abram o YouTube.", "Ei Íris, pausa a música.|e eles pausam a música.", "Íris, abaixa o volume.|E eles, abaixo o volume.", "Abre o YouTube, Íris.|Abre o YouTube, eles.", "Íris, abre o YouTube.|Iris, abriu-lhe o túnel.", "Íris.|Iris.", "Íris.|EZ!", "Íris.|E isso.", "Íris.|E é isso." }.All(x => NomeComSom.Chamou(x.Split('|')[0], x.Split('|')[1])));
        string pior = new[] { "Íris, abre o YouTube. Ei Íris.|", "Íris.|", "Íris, abre o YouTube.|", "Ei Íris, que horas são?|O que é isso, meu amor?", "Íris Íris Íris Íris|Mãe, mãe, mãe", "Íris, que horas são?|Eu vou sair mais cedo", "Eu gosto da Íris.|Eu gosto da Íris.", "Pausa a música.|Pausa a música.", "Íris.|Hoje eu não vou sair de casa" }.FirstOrDefault(x => NomeComSom.Chamou(x.Split('|')[0], x.Split('|')[1])); Ok("nome: inventado em cima de música não vale", pior == null, pior ?? "");
        Ok("letra de música não é pedido", Cerebro.NaoEComigo("Pai, Pai, Pai, Pai") && Cerebro.NaoEComigo("lá lá lá lá") && !Cerebro.NaoEComigo("pausa a música"));
        Console.WriteLine(certas + " certas, " + erradas + " erradas"); Environment.Exit(erradas); return erradas;
    }
}
