// "Não envia ainda", "sem salvar", "não marque os termos" (22/12/2026): o que a pessoa disse para NÃO fazer é trava do programa, não sugestão para a IA.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public static class Proibido
{
    // verbo dito → nome dos botões que fazem aquilo
    static readonly string[][] Familias = {
        new[] { "enviar", @"envi|mand(?!at)|remet|submet", @"\b(?:envi|mand(?!at)|remet|submet|submit|send)" }, new[] { "salvar", @"salv|grav", @"\b(?:salv|grav|save)" },
        new[] { "apagar", @"apag|exclu|delet|remov", @"\b(?:apag|exclu|delet|remov|lixeira|trash)" }, new[] { "comprar", @"compr|pag(?:a|u|o)|finaliz", @"\b(?:compr|pag(?:a|u)|finaliz|buy|pay|checkout)" },
        new[] { "publicar", @"publi(?:c|qu)|post(?:a|e)", @"\b(?:public|publish|posta|postar|post\b|tweet)" }, new[] { "fechar", @"fech", @"\b(?:fech|close)" }, new[] { "confirmar", @"confirm", @"\b(?:confirm)" }, new[] { "assinar", @"assin", @"\b(?:assin|subscribe|sign)" } };
    const string Nao = @"\b(?:nao|nem|nunca|jamais|sem)\s+(?:(?:e|eh|precisa|quero que|e para|e pra|me|se|o|a|os|as|voce|ainda|ja|pode|deve|vai)\s+)*";
    public static List<string> Le(string dito)
    {
        string f = Cerebro.Limpa(dito); var r = new List<string>();
        foreach (var x in Familias) foreach (Match m in Regex.Matches(f, Nao + "(?:" + x[1] + @")\w*"))
            { if (Regex.IsMatch(f.Substring(m.Index + m.Length), @"^(?:\s+\w+){0,2}\s+(?:sem (?:me )?(?:pergunt|avis|pedir|confirm)|antes (?:de|que))")) continue; r.Add(x[0]); break; } // "não envia sem me perguntar": ela já pergunta
        var mm = Regex.Match(f, Nao + @"(?:marc|marqu|aceit)\w*((?:\s+\w+){1,4})"); if (mm.Success) foreach (string p in mm.Groups[1].Value.Split(' ').Where(p => p.Length >= 5)) r.Add("marcar:" + p.Substring(0, 5));
        return r.Distinct().ToList();
    }
    // Uma correção no meio pode liberar ("agora pode enviar") ou proibir mais.
    public static List<string> Atualiza(List<string> atuais, string dito)
    {
        var novos = Le(dito); string f = Cerebro.Limpa(dito);
        return atuais.Where(a => { var x = Familias.FirstOrDefault(y => y[0] == a); return x == null || !Regex.IsMatch(f, @"\b(?:" + x[1] + @")\w*"); }).Concat(novos).Distinct().ToList();
    }
    // Vazio = pode. Senão, o que a pessoa pediu para não fazer.
    public static string Clique(List<string> lista, string nome, string tipo, bool marcado)
    {
        string n = Cerebro.Limpa(nome ?? "");
        foreach (string p in lista)
        {
            if (p.StartsWith("marcar:")) { if (tipo == "caixa de marcar" && !marcado && n.Contains(p.Substring(7))) return "marcar “" + nome + "”"; continue; }
            if (tipo != "campo de texto" && tipo != "caixa de escolha" && tipo != "texto" && Regex.IsMatch(n, Familias.First(y => y[0] == p)[2])) return p;
        }
        return "";
    }
    public static string Tecla(List<string> lista, string k, string foco)
    {
        string f = Cerebro.Limpa(foco ?? ""); bool enter = Regex.IsMatch(k, @"(^|\+)(enter|return)$") && !Regex.IsMatch(f, @"caixa de escolha|endereco|pesquis|busca|procur|search|address|\bitem\b");
        if (Regex.IsMatch(k, @"^(enter|return|espaco|space)$") && (foco ?? "").StartsWith("botão")) { string b = Clique(lista, foco.Substring(5), "botão", false); if (b != "") return b; }
        if (enter && lista.Contains("enviar")) return "enviar"; if (enter && lista.Contains("publicar")) return "publicar"; if (enter && lista.Contains("comprar")) return "comprar"; if (enter && lista.Contains("confirmar")) return "confirmar";
        if (k == "ctrl+s" && lista.Contains("salvar")) return "salvar"; if (Regex.IsMatch(k, @"(^|\+)(delete|del)$") && lista.Contains("apagar")) return "apagar"; if ((k == "alt+f4" || k == "ctrl+w") && lista.Contains("fechar")) return "fechar";
        return "";
    }
}
