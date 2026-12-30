// Várias coisas ao mesmo tempo (28/12/2026): os pedidos demorados (planilha, painel, pesquisa, programa, relatório) viram trabalhos que andam sozinhos.
// Pedir outra coisa no meio não para o que já estava andando. Cada trabalho diz em que passo está e avisa quando termina.
// Aqui fica só a lista de trabalhos e o entendimento da fala; o cartão na tela é o EquipeTela.cs.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

public class Passo { public string Texto = "", Nota = ""; public int Estado; } // 0 falta, 1 fazendo, 2 pronto, 3 não deu
public class Trabalho
{
    public int N, Estado = 1; // 1 fazendo, 2 pronto, 3 não deu, 4 parei
    public string Nome = "", Pedido = "", Agora = "", Resultado = "", Arquivo = "", Aviso = ""; public Acao A; public List<Passo> Passos = new List<Passo>(); public volatile bool Parar; public DateTime Comecou = DateTime.Now, Acabou; public object Links; public bool Entregue; public Task<string> Fim;
    // "Conferir o total|por minha conta": o que vem depois da barra é a etiqueta do passo.
    public void Plano(params string[] p) { lock (Passos) { Passos.Clear(); foreach (string x in p) { var k = x.Split('|'); Passos.Add(new Passo { Texto = k[0], Nota = k.Length > 1 ? k[1] : "" }); } } Equipe.Mexeu(); }
    public void Vai(int i, string agora = null) { lock (Passos) for (int k = 0; k < Passos.Count; k++) { if (k < i && Passos[k].Estado < 2) Passos[k].Estado = 2; else if (k == i) Passos[k].Estado = 1; else if (k > i) Passos[k].Estado = 0; } if (agora != null) Agora = agora; Equipe.Mexeu(); }
    public void Junta(string passo) { lock (Passos) Passos.Add(new Passo { Texto = passo }); Equipe.Mexeu(); }
    public void Falhou(int i) { lock (Passos) if (i >= 0 && i < Passos.Count) Passos[i].Estado = 3; Equipe.Mexeu(); }
    public void Diz(string x) { Agora = x; Equipe.Mexeu(); }
    public void Olha() { if (Parar) throw new OperationCanceledException(); }
    public List<Passo> Copia() { lock (Passos) return Passos.Select(p => new Passo { Texto = p.Texto, Nota = p.Nota, Estado = p.Estado }).ToList(); }
}

public static class Equipe
{
    static readonly List<Trabalho> lista = new List<Trabalho>(); static int conta; public static Action Mudou = delegate { }; public static Action<Trabalho> Acabou = delegate { };
    public static volatile Trabalho Frente; // o que a barrinha está mostrando: o último pedido dele, enquanto ele não pede outra coisa
    [ThreadStatic] public static Trabalho Meu; // o trabalho desta linha de execução: quem cria arquivo guarda o caminho nele em vez de abrir por cima do que a pessoa está fazendo
    // Só abre na cara dele se ele ainda está esperando este trabalho, e só este.
    public static bool PodeAbrir(Trabalho t) { lock (lista) return t == null || !lista.Contains(t) || Frente == t && lista.Count(x => x.Estado == 1) <= 1; }
    public static void Mexeu() { try { Mudou(); } catch (Exception) { } }
    public static List<Trabalho> Todos() { lock (lista) return lista.ToList(); }
    public static List<Trabalho> Andando() { lock (lista) return lista.Where(t => t.Estado == 1).ToList(); }
    // Que nome o trabalho tem no cartão; null = é pedido rápido, não precisa disso.
    public static string Nome(Acao a)
    {
        if (a == null) return null; switch (a.Tipo) { case "base": return a.Alvo.EndsWith("|p") ? "Painel" : "Planilha"; case "planilha": return "Planilha"; case "investiga": case "garimpo": case "estudar": case "cursos": return "Pesquisa"; case "programa": return "Código"; case "mundo": return "Relatório"; case "documento": return "Documento"; case "apresentacao": return "Slides"; default: return null; }
    }
    public static bool Serve(Acao a) { return Nome(a) != null; }
    public static Trabalho Comeca(Acao a, string pedido, string agora, Func<Trabalho, string> faz, bool naFrente = false)
    {
        var t = new Trabalho { Nome = Nome(a) ?? "Tarefa", Pedido = pedido ?? "", A = a, Agora = agora ?? "" }; lock (lista) { t.N = ++conta; lista.RemoveAll(x => x.Estado != 1 && (DateTime.Now - x.Acabou).TotalHours > 3); int igual = lista.Count(x => x.Estado == 1 && Regex.Replace(x.Nome, @" \d+$", "") == t.Nome); if (igual > 0) t.Nome += " " + (igual + 1); lista.Add(t); } if (naFrente) Frente = t;
        t.Fim = Task.Factory.StartNew(() =>
        {
            Meu = t; string r; int e = 2; try { r = faz(t) ?? ""; if (t.Parar) { e = 4; r = "Parei: " + t.Nome.ToLower() + "."; } else if (Regex.IsMatch(r, @"^(?:Não (?:consegui|achei|deu)|Preciso |Qual |Erro)")) e = 3; }
            catch (OperationCanceledException) { e = 4; r = "Parei: " + t.Nome.ToLower() + "."; }
            catch (Exception x) { while (x.InnerException != null) x = x.InnerException; e = 3; r = x is System.Net.WebException ? "Não consegui: estou sem internet, ou o site não respondeu." : "Não consegui: " + x.Message; }
            finally { Meu = null; }
            lock (t.Passos) foreach (var p in t.Passos) if (e == 2 && p.Estado < 2) p.Estado = 2; else if (e != 2 && p.Estado == 1) p.Estado = 3; t.Resultado = r; t.Acabou = DateTime.Now; t.Estado = e; Mexeu(); try { Acabou(t); } catch (Exception) { } return r;
        }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default); Mexeu(); return t;
    }
    // O que ela mostra na barrinha.
    public static string Frase() { var l = Andando(); return l.Count == 0 ? "Tudo pronto." : l.Count == 1 ? l[0].Agora : "Fazendo " + l.Count + " coisas…"; }
    static string Lista(IEnumerable<string> n) { var l = n.ToList(); return l.Count < 2 ? string.Concat(l) : string.Join(", ", l.Take(l.Count - 1)) + " e " + l.Last(); }
    public static string Situacao()
    {
        var a = Andando(); var p = Todos().Where(t => t.Estado == 2 && (DateTime.Now - t.Acabou).TotalMinutes < 15).ToList(); if (a.Count == 0) return p.Count == 0 ? "Não estou fazendo nada agora." : "Já terminei: " + Lista(p.Select(t => t.Nome.ToLower())) + ".";
        string r = a.Count == 1 ? "Estou em uma coisa só. " + a[0].Nome + ": " + a[0].Agora : "Estou fazendo " + a.Count + " coisas. " + string.Join(" ", a.Select(t => t.Nome + ": " + (t.Agora.Length > 60 ? t.Agora.Substring(0, 58) + "…" : t.Agora))); return p.Count == 0 ? r : r + " Já terminei: " + Lista(p.Select(t => t.Nome.ToLower())) + ".";
    }

    // ---------- falar sobre os trabalhos ----------
    const string Coisa = @"(?<q>pesquisa|painel|planilha|base|programa|codigo|relatorio|documento|slides|apresentacao)";
    static readonly Regex Como = new Regex(@"^(?:(?:e|iris|entao|ei) )*(?:o que (?:e que )?(?:voce )?(?:ta|esta) fazendo(?: agora)?|como (?:ta|esta|tao|estao|vao|anda|andam|vai)(?: indo)?(?: (?:a|o|as|os) (?:coisas|tarefas|trabalhos|pesquisa|painel|planilha|programa|codigo|relatorio|documento|slides))|falta muito|quanto falta|ja (?:terminou|acabou|ficou pronto|ta pronto|esta pronto)|terminou|acabou|ficou pronto|ta pronto)$"),
        Para = new Regex(@"^(?:(?:iris|nao|pode) )*(?:para|pare|parar|cancela|cancele|cancelar|interrompe|esquece|desiste d[aeo]) (?:(?<t>tudo|todas|todos|as tarefas|os trabalhos|tudo isso)|(?:de fazer |com )?(?:a |o |essa |esse )?" + Coisa + @")(?: agora| ai| por favor)?$"), So = new Regex(@"^(?:(?:iris|nao|pode) )*(?:para|pare|parar|cancela|cancele|cancelar|interrompe|chega|esquece)(?: isso| agora| ai| por favor)*$"),
        Mostra = new Regex(@"^(?:(?:iris|entao|agora|e) )*(?:me )?(?:mostra|mostre|abre|abra|cade|ve|deixa eu ver|quero ver|le)(?: pra mim)? (?:(?:o resultado|a resposta|o que (?:voce )?(?:achou|fez|descobriu|encontrou))(?: (?:d[ao]|n[ao]) " + Coisa + @")?|(?:a |o )" + Coisa + @"(?: (?:que (?:voce )?(?:fez|montou|escreveu|criou|achou)|pronta|pronto))?)$");
    static Trabalho Qual(string q, IEnumerable<Trabalho> l) { q = q == "base" ? "planilha" : q == "apresentacao" ? "slides" : q == "programa" ? "codigo" : q; return l.Reverse().FirstOrDefault(t => q == "" || Cerebro.Limpa(t.Nome).StartsWith(q) || q == "planilha" && t.A != null && t.A.Tipo == "base"); }
    // "como|", "para|3" (0 = todos), "mostra|3"; "" = não é sobre os trabalhos. naFrente: o pedido dele ainda está sendo feito na barrinha.
    public static string Entende(string frase, bool naFrente)
    {
        var a = Andando(); var prontos = Todos().Where(t => t.Estado == 2 && t.Resultado != "").ToList(); if (a.Count == 0 && prontos.Count == 0) return ""; string f = Regex.Replace(Cerebro.Limpa(frase ?? ""), @"^(?:(?:ei|oi) )?iris ", ""); Match m;
        if (a.Count > 0 && Como.IsMatch(f)) return "como|"; if (a.Count > 0 && (m = Para.Match(f)).Success) { if (m.Groups["t"].Success) return "para|0"; var t = Qual(m.Groups["q"].Value, a); return t == null ? "" : "para|" + t.N; } if (a.Count > 0 && naFrente && So.IsMatch(f)) return "para|" + a.Last().N;
        if ((m = Mostra.Match(f)).Success) { var t = Qual(m.Groups["q"].Value, prontos); if (t != null && (DateTime.Now - t.Acabou).TotalHours < 2) return "mostra|" + t.N; } return "";
    }
    public static string Manda(string o)
    {
        int n; int.TryParse(o.Split('|')[1], out n); if (o.StartsWith("como")) return Situacao(); var l = Todos().Where(t => t.Estado == 1 && (n == 0 || t.N == n)).ToList(); foreach (var t in l) { t.Parar = true; t.Diz("Parando…"); } return l.Count == 0 ? "Não tinha nada para parar." : "Parei: " + Lista(l.Select(t => t.Nome.ToLower())) + ".";
    }

    // Pedido rápido feito no meio dos demorados (“coloca um vídeo pra mim”): entra no cartão junto com os outros, só para ele ver que foi feito.
    public static Trabalho Rapido(Acao a, string pedido)
    {
        if (a == null || a is Varios || Serve(a) || Andando().Count == 0) return null; string n = Regex.IsMatch(a.Tipo, "^(?:youtube|video-abre$|video-escolhe$|videos$)") ? "Vídeo" : Regex.IsMatch(a.Tipo, "^(?:spotify|gosto-toca$)") ? "Música" : a.Tipo == "blender" ? "Modelo 3D" : a.Tipo == "desenhar" ? "Desenho" : a.Tipo == "achar" ? "Arquivo" : null; if (n == null) return null;
        var t = new Trabalho { Nome = n, Pedido = pedido ?? "", A = a, Agora = "", Entregue = true }; lock (lista) { t.N = ++conta; lista.Add(t); } Mexeu(); return t;
    }
    public static void Feito(Trabalho t, string r) { if (t == null) return; t.Resultado = r ?? ""; t.Acabou = DateTime.Now; t.Estado = Comando.Falhou(r) ? 3 : 2; Mexeu(); }

    // ---------- vários pedidos demorados numa frase só ----------
    static readonly Regex Avisa = new Regex(@"\s*,?\s*(?:(?:e|depois|aí)\s+)?(?:me\s+)?(?:avis\w+|cham\w+|fal\w+)(?:\s+(?:pra mim|comigo))?\s+quando\s+(?:voc[êe]\s+)?(?:terminar|acabar|ficar pront[oa]|estiver pront[oa]|tiver pront[oa])\W*$", RegexOptions.IgnoreCase); [ThreadStatic] static bool separando;
    // O começo de tudo: vários demorados na mesma frase, ou um só. null = não é trabalho demorado, segue o caminho normal.
    public static Acao Entendido(string frase)
    {
        if (string.IsNullOrWhiteSpace(frase)) return null; string f = Avisa.Replace(frase, "").Trim(); if (!separando && f.Length < 600 && Corte.IsMatch(f))
        {
            separando = true; try { var l = Separa(f, x => Cerebro.Pedido(x)); if (l != null) { var v = new Varios { Tipo = "varios", Juntos = true, Textos = l, Lista = l.Select(x => Cerebro.Pedido(x)).ToList() }; v.Alvo = l.Count + " juntos: " + string.Join(" + ", l); return v; } } finally { separando = false; }
        }
        return Base.Entende(f) ?? Programa.Entende(f) ?? Mundo.Entende(f);
    }
    static readonly Regex Corte = new Regex(@"\s*(?:[,;.]\s*(?:e\s+)?|\s+e\s+|\s+(?:enquanto isso|ao mesmo tempo|também|tambem)\s+)(?:(?:também|tambem|depois|aí|enquanto isso|ao mesmo tempo)\s*,?\s*)?(?=(?:me\s+)?(?:arrum|limp|organiz|mont|pesquis|procur|investig|descobr|faz\b|faça|faca|cri[ae]|escrev|compar|prepar|projet|gera|gere)\w*)", RegexOptions.IgnoreCase), Preso = new Regex(@"\b(?:isso|disso|nisso|dela|dele|o resultado|o que (?:voce )?(?:achar|achou|encontrar)|ess[ea] (?:pesquisa|texto|resultado))\b");
    public static List<string> Separa(string frase, Func<string, Acao> entende)
    {
        var p = new List<string>(); int de = 0; foreach (Match c in Corte.Matches(frase ?? "")) { if (c.Index <= de) continue; p.Add(frase.Substring(de, c.Index - de).Trim()); de = c.Index + c.Length; } p.Add((frase ?? "").Substring(de).Trim()); if (p.Count < 2 || p.Count > 8) return null;
        var r = new List<string>(); foreach (string x in p) { Acao a = entende(x), junto = r.Count == 0 ? null : entende(r[r.Count - 1] + " e " + x); if (r.Count > 0 && junto != null && junto.Tipo == "base" && (a == null || a.Tipo == "base" || !Serve(a))) { r[r.Count - 1] += " e " + x; continue; } if (!Serve(a) || Preso.IsMatch(Cerebro.Limpa(x))) return null; r.Add(x); }
        return r.Count < 2 ? null : r;
    }
}
