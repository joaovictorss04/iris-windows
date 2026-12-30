// Provas da fala natural e da pesquisa (23/12/2026), com a IA de verdade e sem mexer em nada: as ações são só anotadas.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

public static class ProvaFala
{
    // Cada linha: [tela: o que aparece] fala 1 | fala 2 | fala 3. Saída: linha, o que aconteceu na última fala, tempo dela em ms.
    public static string Natural(IEnumerable<string> linhas, bool ia)
    {
        var sb = new StringBuilder();
        foreach (string linha in linhas.Where(x => x.Trim() != "" && !x.StartsWith("#")))
        {
            string l = linha.Split('\t')[0]; var tl = Regex.Match(l, @"^\[tela:([^\]]*)\]\s*"); Ia.TelaDeTeste = tl.Success ? tl.Groups[1].Value : ""; string saida = ""; long ms = 0; Acao ultima = null; string antes = null; Ia.Esquece();
            foreach (string fala0 in Regex.Split(l.Substring(tl.Length), @"\s\|\s"))
            {
                var w = Stopwatch.StartNew(); string fala = Ouvido.Algarismos(fala0.Trim()); bool largou; string j = antes == null ? null : Fio.Junta(antes, fala, 3); if (j != null && (Fio.EmAberto(antes) || Cerebro.Sabe(j))) fala = j; string f = Fio.Arruma(fala, out largou); if (largou) { saida = "DESISTIU"; ultima = null; antes = null; continue; }
                if (Fio.EmAberto(f) && (Fio.FaltaPalavra(f) || !Cerebro.Sabe(f)) && Fio.TemPedido(f)) { antes = f; saida = "ESPERA O RESTO"; continue; } antes = f;
                Acao a = ultima != null ? Assunto.Segue(f, ultima) ?? Iris.Seguimento(f, ultima) : null; if (a == null) a = Cerebro.Compreende(f);
                if (Cerebro.ParaOutraPessoa(f)) { saida = "QUIETA"; continue; } bool vai = Regex.IsMatch(a.Tipo, "^(?:desconhecido|nao-achei|precisa-claude)$");
                if (!vai) { saida = a.Tipo + "(" + a.Alvo + ")" + (a is Varios ? string.Join("+", ((Varios)a).Lista.Select(x => x.Tipo + "(" + x.Alvo + ")")) : "") + (a.Num != 0 ? "#" + a.Num : "") + (a.Pergunta != null ? " PERGUNTA" : ""); ultima = a; Ia.Registra(f, "Feito."); }
                else if (Cerebro.NaoEComigo(f, true)) saida = "QUIETA"; else if (!ia) saida = "IA";
                else { string feito = ""; Acao dela = null; string t = Ia.Conversa(f, x => { feito += (feito == "" ? "" : "+") + x.Tipo + "(" + x.Alvo + ")" + (x.Num != 0 ? "#" + x.Num : ""); dela = x; return Task.FromResult(x.Tipo == "investiga" ? "O melhor custo-benefício encontrado foi o modelo A, por R$ 1.800 [1]." : "Feito."); }, () => false, true).Result; saida = (feito == "" ? "" : "IA " + feito + " ") + "DISSE: " + t.Replace("\r", " ").Replace("\n", " ").Replace("\t", " "); if (dela != null) ultima = dela; }
                ms = w.ElapsedMilliseconds;
            }
            sb.AppendLine(l + "\t" + saida + "\t" + ms);
        }
        Ia.TelaDeTeste = null; return sb.ToString();
    }
    public static string Pesquisa(IEnumerable<string> perguntas)
    {
        var sb = new StringBuilder(); foreach (string p in perguntas.Where(x => x.Trim() != "")) { var r = Pesquisador.Responde(p, "", null, () => false); sb.AppendLine("== " + p + "\r\nbuscas: " + string.Join(" / ", r.Buscas) + "\r\npáginas lidas: " + r.Lidas + " de " + r.Fontes.Count + ", " + r.Ms + " ms" + (r.Falta != "" ? "\r\nPERGUNTOU: " + r.Falta : "") + "\r\n" + r.Texto + "\r\n" + string.Join("\r\n", r.Fontes.Select((x, i) => "  [" + (i + 1) + "] " + Pesquisador.Casa(x.Url) + " — " + x.Titulo)) + "\r\n"); } return sb.ToString();
    }
}
