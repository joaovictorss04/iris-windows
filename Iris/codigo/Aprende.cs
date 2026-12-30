// Aprende com o uso (28/12/2026): aprende → guarda → usa → cria. Tudo em aprendido.json, ao lado do programa, só neste computador.
// 1) O que a IA resolveu duas vezes do mesmo jeito, ela passa a fazer direto, sem pensar de novo.
// 2) De dois pedidos parecidos (“me arruma um som do Djavan”, “me arruma um som da Marisa Monte”) ela cria o molde e já entende o terceiro.
// 3) Se ele deixar (“pode se adiantar”), ela oferece o que ele costuma pedir naquela hora e deixa arrumada a base que mudou. Começa desligado, e ela só oferece: quem decide é ele.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

public class Licao { public string Frase { get; set; } public string Tipo { get; set; } public string Alvo { get; set; } public int Num { get; set; } public int Vezes { get; set; } public bool Direto { get; set; } }
public class Molde { public string Texto { get; set; } public string Tipo { get; set; } public int Num { get; set; } public List<string> Exemplos { get; set; } public bool Direto { get; set; } }
public class Costume { public string Frase { get; set; } public string Tipo { get; set; } public string Alvo { get; set; } public int Num { get; set; } public List<string> Quando { get; set; } public string Ofereci { get; set; } public int Ofertas { get; set; } public int Sims { get; set; } }
public class BaseVista { public string Arquivo { get; set; } public string Mudou { get; set; } }
public class Aprendido { public List<Licao> Licoes { get; set; } public List<Molde> Moldes { get; set; } public List<Costume> Costumes { get; set; } public List<BaseVista> Bases { get; set; } }

public static class Aprende
{
    static readonly object trava = new object(); static Aprendido d; static string ultimaFrase = ""; static DateTime usei; const string F = "yyyy-MM-dd HH:mm";
    // Só o que dá para fazer de novo sem susto. Mensagem, e-mail, apagar, fechar, escrever e clicar nunca viram atalho.
    static readonly Regex Seguro = new Regex("^(?:app|site|site-sem-app|pasta|projeto|spotify|spotify-top|gosto-toca|youtube-busca|video-escolhe|pesquisar|volume|volume-passo|brilho|tempo|tempo-em|previsao|painel|janelas|foco|planilha|documento|apresentacao|programa|base|mundo|resumo|tocar|pausar|proxima|anterior|descanso|galaxia|lembretes)$"),
        ComNome = new Regex("^(?:app|spotify|youtube-busca|pesquisar|tempo-em|planilha|documento|apresentacao)$"), // o alvo é um nome que muda de um pedido para o outro
        Solto = new Regex(@"\b(?:iss[oa]|isto|ess[ea]s?|est[ea]s?|aquel[ea]s?|aquilo|dess[ea]s?|dest[ea]s?|ness[ea]s?|nest[ea]s?|el[ea]s?|del[ea]s?|nel[ea]s?|mesm[oa]|outr[oa]s?|de novo|aqui|ali|ai|la|hoje|agora|amanha|ontem|tambem|mais um)\b"); // depende da conversa: não dá para repetir depois
    static string Arquivo { get { return Path.Combine(Gostos.Pasta ?? AppDomain.CurrentDomain.BaseDirectory, "aprendido.json"); } }
    static Aprendido D { get { lock (trava) { if (d != null) return d; try { if (File.Exists(Arquivo)) d = new JavaScriptSerializer { MaxJsonLength = 20000000 }.Deserialize<Aprendido>(File.ReadAllText(Arquivo, Encoding.UTF8)); } catch (Exception) { try { File.Copy(Arquivo, Arquivo + ".com-erro", true); } catch (Exception) { } } if (d == null) d = new Aprendido(); d.Licoes = d.Licoes ?? new List<Licao>(); d.Moldes = d.Moldes ?? new List<Molde>(); d.Costumes = d.Costumes ?? new List<Costume>(); d.Bases = d.Bases ?? new List<BaseVista>(); return d; } } }
    static void Salva() { if (Environment.GetEnvironmentVariable("IRIS_SEM_MEMORIA") == "1") return; try { lock (trava) File.WriteAllText(Arquivo, new JavaScriptSerializer { MaxJsonLength = 20000000 }.Serialize(D), new UTF8Encoding(false)); } catch (Exception) { } }
    public static void Recarrega() { lock (trava) d = null; } // provas
    static bool Pode(Acao a) { return Gostos.Aprendendo && a != null && a.Pergunta == null && a.Lembrete == null && !a.EsperaNome && !(a is Varios) && Seguro.IsMatch(a.Tipo ?? ""); }
    static string Chave(string frase) { return Regex.Replace(Cerebro.Limpa(frase ?? ""), @"^(?:(?:ei|oi|iris|por favor|entao|e|olha) )+|(?: por favor| iris)+$", ""); }
    static bool Igual(Acao a, string tipo, string alvo, int num) { return a.Tipo == tipo && Cerebro.Limpa(a.Alvo) == Cerebro.Limpa(alvo) && a.Num == num; }

    // ---------- o que a IA resolveu ----------
    // Chamado depois que a IA fez uma coisa só e deu certo. Devolve o que dizer quando acabou de aprender; "" = ainda não.
    public static string Repara(string frase, Acao a, string resposta)
    {
        if (!Pode(a) || Comando.Falhou(resposta)) return ""; string k = Chave(frase); int n = k.Split(' ').Length; if (n < 2 || n > 14 || Solto.IsMatch(k)) return ""; string r = "";
        lock (trava)
        {
            var l = D.Licoes.FirstOrDefault(x => x.Frase == k); if (l == null) { D.Licoes.Add(new Licao { Frase = k, Tipo = a.Tipo, Alvo = a.Alvo, Num = a.Num, Vezes = 1 }); if (D.Licoes.Count > 500) D.Licoes.Remove(D.Licoes.FirstOrDefault(x => !x.Direto) ?? D.Licoes[0]); }
            else if (!Igual(a, l.Tipo, l.Alvo, l.Num)) { l.Tipo = a.Tipo; l.Alvo = a.Alvo; l.Num = a.Num; l.Vezes = 1; l.Direto = false; } // mudou de ideia: começa de novo
            else { l.Vezes++; if (l.Vezes >= 2 && !l.Direto) { l.Direto = true; r = "Aprendi: da próxima vez faço direto."; } }
            string alvo = Cerebro.Limpa(a.Alvo); var m = alvo.Length >= 2 && ComNome.IsMatch(a.Tipo) ? Regex.Match(k, @"^(?<a>.*?)\s?\b(?:(?:d[aoe]s?|[oa]|um|uma|n[oa]) )?" + Regex.Escape(alvo) + @"\b\s?(?<b>.*)$") : Match.Empty;
            if (m.Success && (m.Groups["a"].Value + " " + m.Groups["b"].Value).Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Length >= 2) // “abre {x}” sozinho é largo demais
            {
                string t = (m.Groups["a"].Value + " {x} " + m.Groups["b"].Value).Trim(); var mo = D.Moldes.FirstOrDefault(x => x.Texto == t); if (mo == null) D.Moldes.Add(new Molde { Texto = t, Tipo = a.Tipo, Num = a.Num, Exemplos = new List<string> { alvo } }); else if (mo.Tipo != a.Tipo || mo.Num != a.Num) { mo.Tipo = a.Tipo; mo.Num = a.Num; mo.Exemplos = new List<string> { alvo }; mo.Direto = false; } else if (!mo.Exemplos.Contains(alvo)) { mo.Exemplos.Add(alvo); if (!mo.Direto) { mo.Direto = true; r = "Aprendi o jeito: “" + t.Replace("{x}", "…") + "”. Agora faço direto, com qualquer nome."; } }
            }
            Salva();
        }
        return r;
    }
    // Já aprendeu esta frase, ou uma do mesmo jeito? null = não.
    public static Acao Sabe(string frase)
    {
        if (Vida.Privado) return null; string k = Chave(frase); if (Solto.IsMatch(k)) return null; lock (trava)
        {
            var l = D.Licoes.FirstOrDefault(x => x.Direto && x.Frase == k); if (l != null) { ultimaFrase = k; usei = DateTime.Now; return new Acao { Tipo = l.Tipo, Alvo = l.Alvo, Num = l.Num }; }
            foreach (var mo in D.Moldes.Where(x => x.Direto).OrderByDescending(x => x.Texto.Length))
            {
                var p = mo.Texto.Split(new[] { "{x}" }, StringSplitOptions.None); var m = Regex.Match(k, "^" + Regex.Escape(p[0].Trim()) + (p[0].Trim() == "" ? "" : " ") + "(?:(?:d[aoe]s?|[oa]|um|uma|n[oa]) )?(?<x>.{2,50}?)" + (p[1].Trim() == "" ? "" : " " + Regex.Escape(p[1].Trim())) + "$"); if (!m.Success) continue; string x1 = m.Groups["x"].Value; if (x1.Split(' ').Length > 6 || Regex.IsMatch(x1, @"\b(?:e|depois|entao) (?:me )?(?:abr|toc|coloc|fech|mand|cri|faz|pesquis|procur|bot|poe)\w*")) continue; if (mo.Tipo == "app" && Cerebro.AchaApp(x1) == null) continue;
                ultimaFrase = "{" + mo.Texto; usei = DateTime.Now; return new Acao { Tipo = mo.Tipo, Alvo = ComoEleDisse(frase, x1), Num = mo.Num };
            }
        }
        return null;
    }
    // O nome com os acentos e as maiúsculas que ele disse.
    static string ComoEleDisse(string frase, string limpo) { var w = (frase ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries); int n = limpo.Split(' ').Length; for (int i = 0; i + n <= w.Length; i++) { string t = string.Join(" ", w.Skip(i).Take(n)); if (Cerebro.Limpa(t) == limpo) return t.Trim('.', ',', '!', '?', ';', ' ', '“', '”', '"'); } return limpo; }
    static readonly Regex Errei = new Regex(@"^(?:(?:iris|nao|ah|opa) )*(?:nao (?:era|foi|e) (?:isso|esse|essa)(?: que eu (?:queria|pedi|quis))?|(?:ta |esta |voce )?err(?:ado|ou)|nao pedi isso|nada a ver)$");
    // “Não era isso” logo depois de uma que ela aprendeu: desaprende. null = não era sobre isso.
    public static string Desfaz(string frase)
    {
        if (ultimaFrase == "" || (DateTime.Now - usei).TotalSeconds > 60 || !Errei.IsMatch(Cerebro.Limpa(frase))) return null; lock (trava) { if (ultimaFrase.StartsWith("{")) D.Moldes.RemoveAll(x => x.Texto == ultimaFrase.Substring(1)); else D.Licoes.RemoveAll(x => x.Frase == ultimaFrase); ultimaFrase = ""; Salva(); } return "Desaprendi. Me diga de novo o que você queria.";
    }

    // ---------- costumes ----------
    // Todo pedido simples que deu certo: anota a hora. Fica só o que é dos últimos 30 dias.
    public static void Costuma(string frase, Acao a, string resposta, DateTime agora)
    {
        if (!Pode(a) || Comando.Falhou(resposta) || Regex.IsMatch(a.Tipo, "^(?:volume|volume-passo|brilho|tocar|pausar|proxima|anterior|painel|janelas|lembretes|galaxia)$")) return; string k = Chave(frase); if (k == "" || Solto.IsMatch(k)) return; lock (trava)
        {
            var c = D.Costumes.FirstOrDefault(x => Igual(a, x.Tipo, x.Alvo, x.Num)); if (c == null) D.Costumes.Add(c = new Costume { Frase = k, Tipo = a.Tipo, Alvo = a.Alvo, Num = a.Num, Quando = new List<string>() }); DateTime o; if (Hora(c.Ofereci, out o) && (agora - o).TotalMinutes < 5) c.Sims++; c.Quando.Add(agora.ToString(F)); string corte = agora.AddDays(-30).ToString(F); foreach (var x in D.Costumes) x.Quando.RemoveAll(q => string.CompareOrdinal(q, corte) < 0); D.Costumes.RemoveAll(x => x.Quando.Count == 0); if (D.Costumes.Count > 400) D.Costumes.Remove(D.Costumes.OrderBy(x => x.Quando.Last(), StringComparer.Ordinal).First()); Salva();
        }
    }
    static bool Hora(string s, out DateTime h) { return DateTime.TryParseExact(s ?? "", F, CultureInfo.InvariantCulture, DateTimeStyles.None, out h); }
    // O que ele pediu em pelo menos 3 dias das últimas 2 semanas, perto desta hora, e hoje ainda não. Oferece uma vez por dia, e desiste se ele nunca aceita.
    public static Acao Sugere(DateTime agora)
    {
        if (!Cerebro.Dados.SeAdianta || !Gostos.Aprendendo) return null; lock (trava)
        {
            string hoje = agora.ToString("yyyy-MM-dd"); foreach (var c in D.Costumes.OrderByDescending(x => x.Quando.Count))
            {
                if ((c.Ofereci ?? "").StartsWith(hoje) || c.Ofertas >= 3 && c.Sims == 0 || c.Quando.Any(q => q.StartsWith(hoje))) continue; var dias = c.Quando.Select(q => { DateTime h; return Hora(q, out h) ? h : DateTime.MinValue; }).Where(h => (agora - h).TotalDays < 14 && Math.Abs((h.TimeOfDay - agora.TimeOfDay).TotalMinutes) <= 25).Select(h => h.Date).Distinct().ToList(); if (dias.Count < 3) continue;
                bool fds = agora.DayOfWeek == DayOfWeek.Saturday || agora.DayOfWeek == DayOfWeek.Sunday; if (fds && !dias.Any(h => h.DayOfWeek == DayOfWeek.Saturday || h.DayOfWeek == DayOfWeek.Sunday)) continue; // costume de dia de trabalho não vale no fim de semana
                c.Ofereci = agora.ToString(F); c.Ofertas++; Salva(); return new Acao { Tipo = c.Tipo, Alvo = c.Alvo, Num = c.Num, Pergunta = "Você costuma pedir “" + c.Frase + "” nessa hora. Quer que eu faça?" };
            }
        }
        return null;
    }
    // ---------- a base que mudou ----------
    public static void Viu(string arquivo) { if (arquivo.StartsWith(Path.GetTempPath(), StringComparison.OrdinalIgnoreCase) || !File.Exists(arquivo)) return; lock (trava) { D.Bases.RemoveAll(x => string.Equals(x.Arquivo, arquivo, StringComparison.OrdinalIgnoreCase)); D.Bases.Add(new BaseVista { Arquivo = arquivo, Mudou = File.GetLastWriteTimeUtc(arquivo).Ticks.ToString() }); while (D.Bases.Count > 20) D.Bases.RemoveAt(0); Salva(); } }
    // Uma base que ela já arrumou e que ele salvou de novo há mais de 2 minutos. null = nenhuma.
    public static string BaseMudou()
    {
        if (!Cerebro.Dados.SeAdianta) return null; List<BaseVista> l; lock (trava) l = D.Bases.ToList(); foreach (var b in l) try { if (!File.Exists(b.Arquivo)) continue; var m = File.GetLastWriteTimeUtc(b.Arquivo); if (m.Ticks <= long.Parse(b.Mudou) || (DateTime.UtcNow - m).TotalMinutes < 2) continue; lock (trava) { b.Mudou = m.Ticks.ToString(); Salva(); } return b.Arquivo; } catch (Exception) { } return null;
    }

    // ---------- falar sobre isso ----------
    public static Acao Entende(string frase)
    {
        string f = Chave(frase); if (f.Length > 120) return null; Func<string, string, Acao> A = (t, p) => new Acao { Tipo = t, Alvo = "", Pergunta = p };
        if (Regex.IsMatch(f, @"^(?:nao|para|pare|parar|chega)(?: de| precisa| quero que voce| mais)* (?:se adiant\w+|adiantar|(?:me )?oferec\w+ (?:antes|as coisas)|resolver antes)(?: mais| sozinha| a mim)*$")) return A("adianta-off", null);
        if (Regex.IsMatch(f, @"^(?:(?:voce )?pode(?: comecar a)?|quero que voce|comeca a|da pra(?: voce)?) (?:se adiant\w+|resolv\w+ (?:as coisas )?antes de eu pedir|me oferec\w+ antes(?: de eu pedir)?)(?: sozinha| pra mim)*$|^(?:se adiant[ae]|resolve (?:as coisas )?antes de eu pedir)$")) return A("adianta-on", null);
        if (Regex.IsMatch(f, @"^(?:me (?:mostra|conta|diz|fala) )?(?:o que|quais? coisas?) (?:e que )?(?:voce )?(?:ja )?aprendeu (?:sozinha|por conta(?: propria)?|com o (?:meu )?uso|usando|me vendo(?: usar)?)$")) return A("aprendido-lista", null);
        if (Regex.IsMatch(f, @"^(?:esquece|esqueca|apaga|apague|limpa)(?: tudo)? (?:o )?que (?:voce )?aprendeu (?:sozinha|por conta(?: propria)?|com o (?:meu )?uso|usando)$")) return A("aprendido-zera", "Posso esquecer o que aprendi sozinha? Seus gostos e lembranças ficam.");
        return null;
    }
    public static string Faz(Acao a)
    {
        switch (a.Tipo)
        {
            case "adianta-on": Cerebro.Dados.SeAdianta = true; Cerebro.Salva(); return "Combinado. Vou reparar no que você pede nos mesmos horários e oferecer antes, e deixar arrumada uma cópia da base que mudar. Só ofereço: quem decide é você. Para parar, diga “para de se adiantar”.";
            case "adianta-off": Cerebro.Dados.SeAdianta = false; Cerebro.Salva(); return "Combinado, espero você pedir.";
            case "aprendido-zera": lock (trava) { D.Licoes.Clear(); D.Moldes.Clear(); D.Costumes.Clear(); D.Bases.Clear(); ultimaFrase = ""; Salva(); } return "Pronto, esqueci o que aprendi sozinha.";
            default: return Conta();
        }
    }
    static string Conta()
    {
        List<string> l, m; int c; lock (trava) { l = D.Licoes.Where(x => x.Direto).Select(x => "“" + x.Frase + "”").Reverse().ToList(); m = D.Moldes.Where(x => x.Direto).Select(x => "“" + x.Texto.Replace("{x}", "…") + "”").Reverse().ToList(); c = D.Costumes.Count(x => x.Quando.Select(q => q.Substring(0, 10)).Distinct().Count() >= 3); }
        if (l.Count + m.Count + c == 0) return "Ainda nada. Quando eu resolver a mesma coisa duas vezes, passo a fazer direto."; var s = new List<string>(); if (l.Count > 0) s.Add("Faço direto " + (l.Count == 1 ? "uma frase sua: " : l.Count + " frases suas: ") + string.Join(", ", l.Take(5)) + (l.Count > 5 ? " e outras" : "") + "."); if (m.Count > 0) s.Add("Criei " + (m.Count == 1 ? "um jeito que serve" : m.Count + " jeitos que servem") + " para qualquer nome: " + string.Join(", ", m.Take(5)) + "."); if (c > 0) s.Add("Reparei em " + (c == 1 ? "uma coisa que você pede sempre" : c + " coisas que você pede sempre") + (Cerebro.Dados.SeAdianta ? "." : ". Se quiser que eu ofereça antes, diga “pode se adiantar”.")); return string.Join(" ", s);
    }
    public static int[] Contas() { lock (trava) return new[] { D.Licoes.Count(x => x.Direto), D.Moldes.Count(x => x.Direto), D.Costumes.Count }; } // para o mapa do cérebro
}
