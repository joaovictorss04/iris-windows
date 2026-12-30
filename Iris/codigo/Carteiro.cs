// O carteiro (22/12/2026): a Íris trabalhando sozinha durante o dia. Manda para o PRÓPRIO e-mail dele um resumo de manhã, no começo da tarde e à noite.
//  - só envia para o endereço que ele conectou; o destinatário nunca vem de frase, de e-mail recebido nem da IA;
//  - o texto é montado por regras, com o que já está no computador: lembretes, tarefas, tempo e quem escreveu (nome e assunto, nunca o texto do e-mail);
//  - à tarde e à noite só manda se houver algo para contar; e cada horário vai uma vez só.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

public static class Carteiro
{
    public static readonly string[] Padrao = { "08:00", "13:00", "19:00" };
    static readonly CultureInfo pt = new CultureInfo("pt-BR"); static readonly object trava = new object(); static int falhas; static DateTime tentaDepois;
    static List<string> Horas { get { var l = Cerebro.Dados.HorasDoResumo; return l != null && l.Count > 0 ? l.OrderBy(x => x).ToList() : Padrao.ToList(); } }

    // ---------- pedidos ----------
    const string EM = @"(?:e-mails?|emails?|e mails?|gmail)", Assunto = @"(?:resum\w+|atualizac\w+|novidades|tarefas|lembretes|compromissos|avisos|relatorios?|o que (?:eu )?tenho (?:pra|para) (?:fazer|hoje))";
    public static Acao Entende(string frase)
    {
        string f = Regex.Replace(Cerebro.Limpa(frase), @"^(?:(?:iris|oi|ei|por favor|agora|entao|voce|pode|poderia|consegue|eu|quero que|gostaria que|queria que) )+", ""); Match m;
        bool fala = Regex.IsMatch(f, @"\b" + EM + @"\b") || Regex.IsMatch(f, @"\bresumos?\b"); if (!fala || f.Split(' ').Length > 32) return null;
        if (Regex.IsMatch(f, @"^(?:para|pare|parar|chega|cancela|cancele|desativa|desative|desliga|nao (?:quero|precisa))\b.*\b(?:mandar|enviar|receber|de|os|o|mais)\b.*\b(?:" + EM + @"|resumos?)\b") && Regex.IsMatch(f, @"\b(?:me mandar|me enviar|receber|resumos?|diarios?|durante o dia|todo dia|todos os dias|de atualizac\w+)\b") && !Regex.IsMatch(f, @"\bavis\w+")) return new Acao { Tipo = "email-diario", Alvo = "off" };
        if (Regex.IsMatch(f, @"^(?:que horas|quando|qual (?:o )?horario|em que horario)\b.*\b(?:manda|envia|mandar|enviar|recebo|chega|chegam|d[oe]s?)\b.*\b(?:resumos?|meus e-mails|os e-mails|e-mails? (?:pra|para) mim)\b")) return new Acao { Tipo = "email-diario", Alvo = "quando" };
        if ((m = Regex.Match(f, @"\b(?:resumos?|" + EM + @")\b.*?\b(?:para|pras?|as|pros?|nos horarios(?: de)?|a partir das)\s+(?<h>(?:as |a )?\d{1,2}(?:(?:h|:)\d{2}|h)?(?: horas?)?(?:(?:\s*,\s*|\s+e\s+|\s+)(?:as |a )?\d{1,2}(?:(?:h|:)\d{2}|h)?(?: horas?)?)*)$")).Success && Regex.IsMatch(f, @"^(?:mud\w+|troc\w+|coloc\w+|alter\w+|quero|me mand\w+|mand\w+|me envi\w+|envi\w+|deix\w+|receber)\b") && Regex.IsMatch(f, @"\b(?:resumos?|os (?:meus )?e-mails|e-mails do dia)\b") && !Regex.IsMatch(f, @"\b(?:lembr\w+|reuniao|falando|dizendo|avisando|que)\b"))
        {
            var hs = Regex.Matches(m.Groups["h"].Value, @"(\d{1,2})(?:(?:h|:)(\d{2}))?").Cast<Match>().Select(x => new { H = int.Parse(x.Groups[1].Value), M = x.Groups[2].Success ? int.Parse(x.Groups[2].Value) : 0 }).Where(x => x.H < 24 && x.M < 60).Select(x => x.H.ToString("00") + ":" + x.M.ToString("00")).Distinct().OrderBy(x => x).Take(6).ToList();
            if (hs.Count > 0) return new Acao { Tipo = "email-diario", Alvo = "horas " + string.Join(",", hs) };
        }
        bool manda = Regex.IsMatch(f, @"^(?:(?:quero|gostaria|queria|preciso) (?:de )?receber|(?:volta|comeca|comece) a (?:me )?(?:mandar|enviar)|me (?:mand\w+|envi\w+)|(?:mand\w+|envi\w+))\b"), proMim = Regex.IsMatch(f, @"\bme\b|\b(?:pra|para) mim\b|\bmeu (?:proprio )?" + EM + @"\b|receber\b");
        if (!manda || !proMim) return null; bool sempre = Regex.IsMatch(f, @"\b(?:durante o dia|ao longo do dia|todo dia|todos os dias|diariamente|diari[oa]s?|sempre|toda manha|todas as manhas|de manha|a noite|volta a|comeca a|comece a)\b"), assunto = Regex.IsMatch(f, @"\b" + Assunto + @"\b"), email = Regex.IsMatch(f, @"\b" + EM + @"\b");
        if (sempre && email) return new Acao { Tipo = "email-diario", Alvo = "on" }; if (sempre && assunto) return new Acao { Tipo = "email-diario", Alvo = "on" };
        if (email && assunto && !Regex.IsMatch(f, @"\bresum\w+ (?:d?os|d?e|d?as) (?:meus? )?" + EM)) return new Acao { Tipo = "email-diario", Alvo = "agora" };
        return null;
    }
    static string Fala(string hhmm) { int h = int.Parse(hhmm.Substring(0, 2)), m = int.Parse(hhmm.Substring(3)); return h + "h" + (m == 0 ? "" : m.ToString("00")); }
    public static string Horarios() { var l = Horas.Select(Fala).ToList(); return l.Count == 1 ? l[0] : string.Join(", ", l.Take(l.Count - 1)) + " e " + l.Last(); }
    public static string Faz(string alvo)
    {
        if (alvo == "off") { Cerebro.Dados.SemResumoPorEmail = true; Cerebro.Salva(); return "Combinado: não mando mais os resumos por e-mail. Para voltar, diga “me manda e-mails durante o dia”."; }
        string falta = Correio.Conectado ? "" : " Só falta conectar seu e-mail: diga “conecta meu e-mail”.";
        if (alvo == "quando") return Cerebro.Dados.SemResumoPorEmail ? "Hoje eu não estou mandando resumos. Diga “me manda e-mails durante o dia” para ligar." : "Mando às " + Horarios() + ", com o computador ligado." + falta;
        if (alvo.StartsWith("horas ")) { Cerebro.Dados.HorasDoResumo = alvo.Substring(6).Split(',').ToList(); Cerebro.Dados.SemResumoPorEmail = false; Pula(Agenda.Agora()); return "Combinado: mando os resumos às " + Horarios() + "." + falta; }
        if (alvo == "on") { Cerebro.Dados.SemResumoPorEmail = false; Pula(Agenda.Agora()); return "Combinado: mando para o seu e-mail às " + Horarios() + " o que importa do dia: lembretes, tarefas e e-mails importantes." + falta; }
        if (!Correio.Conectado) return "Para eu mandar, primeiro conecte seu e-mail: diga “conecta meu e-mail”.";
        var r = Monta(DateTime.Now, true); string e = Correio.Envia(r); return e.StartsWith("Enviado") ? "Mandei o resumo para o seu e-mail." : e;
    }

    // ---------- a hora de mandar ----------
    // Prova: um dia simulado, com servidor de e-mail falso (IRIS_EMAIL_TESTE). Só numa cópia da pasta.
    public static string Prova(string pasta)
    {
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("IRIS_EMAIL_TESTE")) || string.IsNullOrEmpty(Environment.GetEnvironmentVariable("IRIS_EMAIL_ARQ"))) return "Recusei: só roda com o servidor de teste.";
        var sb = new StringBuilder(); Action<string, bool> V = (n, ok) => sb.AppendLine((ok ? "OK    " : "FALHA ") + n); Func<string[]> env = () => System.IO.Directory.GetFiles(pasta, "enviado-*.eml"); foreach (string x in env()) System.IO.File.Delete(x);
        var D = Cerebro.Dados; D.Lembretes = new List<Lembrete>(); D.Tarefas = new List<Tarefa>(); D.UltimoResumo = null; D.HorasDoResumo = null; D.SemResumoPorEmail = false; DateTime dia = DateTime.Today, t = dia; Agenda.Agora = () => t; Action<int, int> hora = (hh, mm) => t = dia.AddHours(hh).AddMinutes(mm); Func<DateTime, string> F = x => x.ToString("yyyy-MM-ddTHH:mm:ss");
        V("sem e-mail conectado, não faz nada", Trabalha(dia.AddHours(8), false) == null); string c = Correio.Salva("joao.teste@gmail.com", "abcd efgh ijkl mnop"); V("conectou e avisou dos horários", !c.StartsWith("!") && c.Contains("8h, 13h e 19h")); D.UltimoResumo = null;
        D.Tarefas.Add(new Tarefa { Texto = "Terminar o site" }); D.Tarefas.Add(new Tarefa { Texto = "Já feita", Feita = true }); D.Lembretes.Add(new Lembrete { Texto = "dentista", Quando = F(dia.AddHours(15)), Avisa = F(dia.AddHours(15)), TemHora = true, NaHora = true }); D.Lembretes.Add(new Lembrete { Texto = "entregar o projeto", Quando = F(dia.AddDays(1).AddHours(18)), Avisa = F(dia.AddDays(1).AddHours(8)), TemHora = true, Prazo = true });
        hora(7, 59); V("7h59: ainda não", Trabalha(t, false) == null); hora(8, 0); string r = Trabalha(t, false); V("8h: mandou (" + r + ")", r != null && r.Contains("enviado") && env().Length == 1); hora(8, 5); V("8h05: não repete", Trabalha(t, false) == null && env().Length == 1);
        var m = Compoe(t, false, Correio.ImportantesSemLer(dia.AddDays(-1), 6)); sb.AppendLine("----\nPara: " + m.Para + "\nAssunto: " + m.Assunto + "\n" + m.Texto + "\n----"); V("de manhã: compromisso, tarefa aberta e quem escreveu; sem a tarefa feita", m.Texto.Contains("15:00 dentista") && m.Texto.Contains("Terminar o site") && !m.Texto.Contains("Já feita") && m.Texto.Contains("Rodrigo")); V("nunca leva o texto do e-mail", !m.Texto.Contains("planilha")); V("vai só para o próprio endereço", m.Para == "joao.teste@gmail.com" && env().All(x => System.IO.File.ReadAllText(x).Contains("RCPT") || System.IO.File.ReadAllText(x).Contains("joao.teste@gmail.com")));
        hora(12, 0); V("12h: nada (o das 8h já foi)", Trabalha(t, false) == null); hora(13, 1); r = Trabalha(t, false); V("13h: mandou (" + r + ")", r != null && r.Contains("enviado"));
        hora(15, 3); r = Trabalha(t, true); V("15h03, ele longe: lembrete vai por e-mail (" + r + ")", r != null && r.Contains("lembrete")); V("e uma vez só", Trabalha(t, true) == null); V("o aviso na tela continua esperando ele voltar", (Agenda.Vencido() ?? "").Contains("dentista"));
        hora(19, 30); r = Trabalha(t, false); V("19h30: mandou o da noite (" + r + ")", r != null && r.Contains("enviado")); m = Compoe(t, false, new List<Carta>()); sb.AppendLine("----\nAssunto: " + m.Assunto + "\n" + m.Texto + "\n----"); V("à noite: amanhã e o que ficou aberto", m.Texto.Contains("AMANHÃ") && m.Texto.Contains("entregar o projeto") && m.Texto.Contains("FICOU EM ABERTO")); V("3 resumos e 1 lembrete no total", env().Length == 4);
        D.Lembretes.Clear(); D.Tarefas.Clear(); V("tarde sem novidade: não manda", Compoe(dia.AddHours(13), false, new List<Carta>()) == null); V("mas se ele pedir, manda", Compoe(dia.AddHours(13), true, new List<Carta>()) != null);
        D.UltimoResumo = null; hora(12, 30); V("ligou o computador tarde demais: não manda o da manhã", Vez(t) == null); hora(10, 0); V("ligou às 10h: ainda manda", Vez(t) != null); V("desligar", Faz("off").StartsWith("Combinado") && Vez(t) == null && Trabalha(t, true) == null);
        V("mudar horários", Faz("horas 09:00,14:00").Contains("9h e 14h")); V("ligar não dispara na hora", Faz("on").StartsWith("Combinado") && Vez(t) == null); int antes = env().Length; r = Faz("agora"); V("“me manda um resumo por e-mail” (" + r + ")", r.StartsWith("Mandei") && env().Length == antes + 1);
        Correio.Esquece(); V("sem conta: pede para conectar", Faz("agora").Contains("conecta")); return "OK " + Regex.Matches(sb.ToString(), "(?m)^OK").Count + ", FALHA " + Regex.Matches(sb.ToString(), "(?m)^FALHA").Count + "\n" + sb;
    }
    static string Chave(DateTime dia, string hora) { return dia.ToString("yyyy-MM-dd") + " " + hora; }
    // Qual horário está valendo agora e ainda não foi. O computador ligou atrasado: ainda manda, até 3 horas depois.
    public static string Vez(DateTime agora)
    {
        if (Cerebro.Dados.SemResumoPorEmail) return null; string h = Horas.LastOrDefault(x => agora.Date + TimeSpan.Parse(x) <= agora); if (h == null || agora - (agora.Date + TimeSpan.Parse(h)) > TimeSpan.FromHours(3)) return null;
        string k = Chave(agora, h); return k == Cerebro.Dados.UltimoResumo ? null : k;
    }
    // Acabou de ligar os e-mails: começa no próximo horário, sem disparar um atrasado na mesma hora.
    public static void Pula(DateTime agora) { string k = Vez(agora); if (k != null) Cerebro.Dados.UltimoResumo = k; Cerebro.Salva(); }
    // Chamado de tempos em tempos, fora da tela. Devolve o que anotar, ou null se não era hora.
    public static string Trabalha(DateTime agora, bool longe)
    {
        lock (trava)
        {
            if (!Correio.Conectado) return null; string av = longe ? Atrasado(agora) : null; if (av != null) return av;
            string k = Vez(agora); if (k == null || agora < tentaDepois) return null; var r = Monta(agora, false);
            if (r == null) { Cerebro.Dados.UltimoResumo = k; Cerebro.Salva(); return "resumo das " + k.Substring(11) + ": nada de novo, não mandei"; }
            string e = Correio.Envia(r); bool ok = e.StartsWith("Enviado"); if (ok || ++falhas >= 3) { Cerebro.Dados.UltimoResumo = k; falhas = 0; Cerebro.Salva(); } else tentaDepois = agora.AddMinutes(10); // sem internet: tenta mais duas vezes
            return "resumo das " + k.Substring(11) + ": " + (ok ? "enviado" : "não saiu");
        }
    }
    // Lembrete com hora marcada que venceu com ele longe do computador: vai por e-mail, para chegar no celular. O aviso na tela continua quando ele voltar.
    static string Atrasado(DateTime agora)
    {
        if (Cerebro.Dados.SemResumoPorEmail) return null; var x = Agenda.Proximos().FirstOrDefault(y => y.NaHora && !y.Avisado && !y.PorEmail && Agenda.Data(y.Avisa) <= agora.AddMinutes(-1) && Agenda.Data(y.Avisa) > agora.AddHours(-3)); if (x == null) return null;
        x.PorEmail = true; Cerebro.Salva(); string t = x.Texto == "" ? "o aviso que você pediu" : x.Texto; return "lembrete por e-mail: " + (Correio.Envia(new Correio.Rascunho { Para = Correio.Endereco, Assunto = "Lembrete: " + t, Texto = "Era para " + Agenda.Data(x.Quando).ToString("HH:mm") + ": " + t + ".\n\nVocê estava longe do computador, então avisei por aqui.\n\nÍris" }).StartsWith("Enviado") ? "enviado" : "não saiu");
    }

    // ---------- o que vai escrito ----------
    static Correio.Rascunho Monta(DateTime agora, bool pediu)
    {
        List<Carta> c; try { c = Correio.ImportantesSemLer(agora.Date.AddDays(agora.Hour < 12 ? -1 : 0), 6); } catch (Exception) { c = null; }
        try { if (!string.IsNullOrEmpty(Cerebro.Dados.Cidade) && (agora - Tempo.Quando).TotalMinutes > 30) Tempo.Atualiza(); } catch (Exception) { }
        return Compoe(agora, pediu, c);
    }
    static string Linha(Lembrete x) { DateTime q = Agenda.Data(x.Quando); return "  • " + (x.TemHora ? q.ToString("HH:mm") + " " : "") + (x.Texto == "" ? "(aviso sem nome)" : x.Texto) + (x.Prazo ? " (último dia)" : ""); }
    static void Parte(StringBuilder sb, string titulo, IEnumerable<string> l) { var v = l.ToList(); if (v.Count == 0) return; sb.Append(titulo + "\n" + string.Join("\n", v) + "\n\n"); }
    // cartas = null: não deu para ler a caixa. Devolve null quando não há nada que valha um e-mail.
    public static Correio.Rascunho Compoe(DateTime agora, bool pediu, List<Carta> cartas)
    {
        bool manha = agora.Hour >= 5 && agora.Hour < 12, noite = agora.Hour >= 18 || agora.Hour < 5; var lem = Agenda.Proximos().Where(x => Agenda.Data(x.Quando) != DateTime.MaxValue).ToList(); var sb = new StringBuilder();
        var hoje = lem.Where(x => Agenda.Data(x.Quando).Date == agora.Date && (!x.TemHora || Agenda.Data(x.Quando) >= agora)).ToList(); var amanha = lem.Where(x => Agenda.Data(x.Quando).Date == agora.Date.AddDays(1)).ToList(); var depois = lem.Where(x => Agenda.Data(x.Quando).Date > agora.Date.AddDays(1) && Agenda.Data(x.Quando).Date <= agora.Date.AddDays(7)).Take(5).ToList();
        var tar = (Cerebro.Dados.Tarefas ?? new List<Tarefa>()).Where(x => !x.Feita).ToList(); cartas = cartas ?? new List<Carta>();
        if (!pediu && !manha && hoje.Count == 0 && cartas.Count == 0 && !(noite && (amanha.Count > 0 || tar.Count > 0))) return null;
        sb.Append((manha ? "Bom dia" : noite ? "Boa noite" : "Boa tarde") + ", " + Agenda.Nome + "!\n\n");
        Parte(sb, manha ? "HOJE" : "AINDA HOJE", hoje.Select(Linha)); if (!manha || hoje.Count == 0) Parte(sb, "AMANHÃ", amanha.Select(Linha));
        Parte(sb, noite ? "FICOU EM ABERTO" : "TAREFAS", tar.Take(8).Select(x => "  • " + x.Texto).Concat(tar.Count > 8 ? new[] { "  • e mais " + (tar.Count - 8) } : new string[0]));
        Parte(sb, "E-MAILS IMPORTANTES SEM LER", cartas.Select(x => "  • " + x.Curto()));
        if (manha || noite || pediu) Parte(sb, "NOS PRÓXIMOS DIAS", depois.Select(x => { DateTime q = Agenda.Data(x.Quando); return "  • " + q.ToString("dddd", pt) + ", " + q.ToString("dd/MM") + (x.TemHora ? " às " + q.ToString("HH:mm") : "") + ": " + x.Texto; }));
        if (hoje.Count == 0 && amanha.Count == 0 && tar.Count == 0 && cartas.Count == 0) sb.Append("Nada marcado e nada pendente. Dia livre para o que você quiser.\n\n");
        if (!noite && Tempo.Tem && agora - Tempo.Quando < TimeSpan.FromHours(3)) sb.Append("TEMPO\n  " + Tempo.Ceu + ", de " + Tempo.Min + " a " + Tempo.Max + " graus, " + Tempo.Chuva + "% de chance de chuva." + (Tempo.Chuva >= 60 ? " Leve guarda-chuva." : "") + "\n\n");
        sb.Append("Íris\n\n(Para parar, me diga “para de me mandar resumos”.)");
        int n = hoje.Count + tar.Count + cartas.Count; return new Correio.Rascunho { Para = Correio.Endereco, Assunto = (manha ? "Seu dia, " : noite ? "Fechando o dia, " : "Sua tarde, ") + agora.ToString("dddd, d 'de' MMMM", pt) + (n > 0 ? " (" + n + (n == 1 ? " item)" : " itens)") : ""), Texto = sb.ToString() };
    }
}
