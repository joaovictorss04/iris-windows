using System; using System.IO; using System.Linq; using System.Text; using System.Text.RegularExpressions;
public static class P {
  static void Sentido(string ent, string sai) {
    File.WriteAllLines(sai, File.ReadAllLines(ent, Encoding.UTF8).Select(f => { try { var lp = Regex.Match(f, @"^\[(\w+)\] (.+)$"); Tradutor.Fingido = lp.Success && lp.Groups[1].Value.StartsWith("legenda") ? lp.Groups[1].Value : null; Lugar.Prova = lp.Success && Tradutor.Fingido == null ? lp.Groups[1].Value : "nenhum"; Acao a = Cerebro.Compreende(Ouvido.Algarismos(lp.Success ? lp.Groups[2].Value : f)); return f + "\t" + a.Tipo + "\t" + a.Alvo + "\t" + a.Num + "\t" + (a.Pergunta ?? ""); } catch (Exception e) { while (e.InnerException != null) e = e.InnerException; return f + "\tERRO " + e.GetType().Name + " " + e.Message.Split((char)10)[0] + (Environment.GetEnvironmentVariable("PILHA") != null ? e.StackTrace : ""); } }), new UTF8Encoding(false));
  }
  public static int Main(string[] a) { Environment.SetEnvironmentVariable("IRIS_SEM_IA", "1"); Cerebro.Carrega(AppDomain.CurrentDomain.BaseDirectory); for (int i = 0; i + 1 < a.Length; i += 2) Sentido(a[i], a[i + 1]); return 0; }
}
