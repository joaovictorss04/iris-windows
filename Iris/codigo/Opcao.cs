// "Seleciona a opção A", "escolhe a segunda alternativa" (29/12/2026): as opções de uma pergunta aberta na janela da frente.
// Antes, "seleciona a primeira opção A…" virava "o primeiro resultado" e abria um vídeo no navegador que estava atrás.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public static class Opcao
{
    const string Ord = "primeir|segund|terceir|quart|quint|sext|setim|oitav|ultim"; static readonly string[] Ords = Ord.Split('|'), Contas = { "um", "dois", "tres", "quatro", "cinco", "seis", "sete", "oito" };
    static readonly Regex Pede = new Regex(@"^(?:(?:iris|oi|ei|ok|entao|agora|ai|e|por favor|pode|voce pode|eu quero que voce|quero que voce) )*(?:clica|clique|clicar|aperta|aperte|apertar|seleciona|selecione|selecionar|escolhe|escolha|escolher|marca|marque|marcar|abre|abra|pega|pegue|quero|eu quero|prefiro|vai|vou) (?:(?:ai|com|de|na|no|a|o|em|pra|para) )*" +
        "(?:(?<o>" + Ord + @")[ao] )?(?:opcao|alternativa|letra)(?: (?:numero )?(?<n>[1-8]|um|dois|tres|quatro|cinco|seis|sete|oito)(?= |$)| (?<l>[a-h])(?= |$))?(?: (?<t>.+))?$");
    // Alvo: "opção A", "opção nº 2", com o texto dela depois, se ele disse.
    public static Acao Entende(string frase)
    {
        var m = Pede.Match(Regex.Replace(Cerebro.Limpa(frase ?? ""), @"[,.!?]", " ").Replace("  ", " ").Trim()); if (!m.Success) return null;
        string l = m.Groups["l"].Value, t = m.Groups["t"].Value.Trim(), n = m.Groups["n"].Value; int k = 0; if (m.Groups["o"].Success) { k = Array.IndexOf(Ords, m.Groups["o"].Value) + 1; if (k == Ords.Length) k = -1; } else if (n != "" && !int.TryParse(n, out k)) k = Array.IndexOf(Contas, n) + 1;
        if (l == "" && k == 0 || Regex.IsMatch(t, @"\b(?:e|depois) (?:depois |entao )?(?:clica|aperta|abre|fecha|escreve|digita|manda|envia|seleciona|escolhe|marca|toca|volta|vai)\b")) return null; // "a opção de salvar" é um botão pelo nome; dois pedidos juntos são de outro lugar
        if (l == "" && Regex.IsMatch(t, @"\b(?:youtube|google|spotify|pagina|pesquisa|busca|menu)\b")) return null; t = Regex.Replace(t, @"^(?:(?:de|do|da|que|e|escrito|diz) )+(?=\S)", "");
        return new Acao { Tipo = "tela-clicar", Alvo = "opção " + (l != "" ? l.ToUpper() : "nº " + k) + (t != "" ? ": " + t : ""), Num = 1 };
    }

    static readonly Regex Letra = new Regex(@"^(?:(?<l>[A-H])(?:\s*[).:\-–]\s*(?=\S)| (?=\S)|(?=[A-ZÀ-Ú\d][^A-Z\s]))|(?<l>[a-h])\)\s*(?=\S)|(?<l>[A-H])$)");
    static string LetraDe(Marca m) { return Letra.Match((m.Nome ?? "").Trim()).Groups["l"].Value.ToUpper(); }
    static bool Solta(Marca m) { return m.Tipo == "texto" || m.Tipo == "imagem" || m.Tipo == "elemento"; }
    // A, B, C… uma embaixo da outra (ou lado a lado). Uma conversa chamada "A" na lista ao lado não tem um "B" perto dela.
    public static List<Marca> Grupo(IEnumerable<Marca> marcas)
    {
        var l = marcas.Where(m => m.Ativo && LetraDe(m) != "").ToList(); List<Marca> melhor = null;
        foreach (var a in l.Where(m => LetraDe(m) == "A"))
        {
            var g = new List<Marca> { a };
            for (char c = 'B'; c <= 'H'; c++)
            {
                var u = g[g.Count - 1]; string q = c.ToString();
                var p = l.Where(m => LetraDe(m) == q && Solta(m) == Solta(a) && (Math.Abs(m.R.X - u.R.X) <= 40 && m.Cy > u.Cy && m.R.Y - u.R.Bottom <= 160 || Math.Abs(m.Cy - u.Cy) <= 14 && m.Cx > u.Cx && m.R.X - u.R.Right <= 400)).OrderBy(m => Math.Abs(m.Cy - u.Cy) + Math.Abs(m.Cx - u.Cx)).FirstOrDefault(); if (p == null) break; g.Add(p);
            }
            if (g.Count > 1 && (melhor == null || Solta(melhor[0]) && !Solta(a) || Solta(melhor[0]) == Solta(a) && a.Cy > melhor[0].Cy)) melhor = g; // duas perguntas na tela: vale a de baixo, que é a mais nova
        }
        return melhor ?? new List<Marca>();
    }
    static int Bate(string texto, Marca m) { string n = " " + Regex.Replace(Cerebro.Limpa(Letra.Replace((m.Nome ?? "").Trim(), "")), @"[^\w]+", " ") + " "; return texto.Split(' ').Where(w => w.Length > 2).Distinct().Count(w => n.Contains(" " + w)); }

    // null: o pedido não é por opção. Lista vazia: é, mas não achei.
    public static List<Marca> Na(Olhar o, string alvo, out int posicao)
    {
        posicao = 0; var m = Regex.Match(Cerebro.Limpa(alvo ?? "").Replace(":", " "), @"^opcao (?:(?<l>[a-h])|n[ºo°]? ?(?<n>-?\d))(?: +(?<t>.+))?$"); if (!m.Success) return null;
        string l = m.Groups["l"].Value.ToUpper(), t = Regex.Replace(m.Groups["t"].Value, @"[^\w ]+", " ").Trim(); if (m.Groups["n"].Success) posicao = int.Parse(m.Groups["n"].Value);
        var g = Grupo(o.Marcas); Marca x = g.Count == 0 ? null : l != "" ? g.FirstOrDefault(k => LetraDe(k) == l) : posicao == -1 ? g[g.Count - 1] : posicao >= 1 && posicao <= g.Count ? g[posicao - 1] : null;
        if (x == null) { if (l == "" || g.Count > 0) return new List<Marca>(); var so = o.Marcas.Where(k => k.Ativo && !Solta(k) && LetraDe(k) == l).ToList(); if (so.Count > 1 && t != "") { int mais = so.Max(k => Bate(t, k)); if (mais > 0) so = so.Where(k => Bate(t, k) == mais).ToList(); } return so; }
        if (t != "") { var y = g.OrderByDescending(k => Bate(t, k)).First(); if (y != x && Bate(t, y) >= 2 && Bate(t, x) == 0) return new List<Marca> { x, y }; } // a letra diz uma e o texto diz outra: pergunta
        return new List<Marca> { x };
    }
}
