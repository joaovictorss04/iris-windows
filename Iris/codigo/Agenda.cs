// Lembretes com data. "Tenho que entregar o projeto até segunda, meia-noite" vira um único aviso no dia.
// "Me avisa em 10 minutos" e "me lembra amanhã às 9 de ligar" avisam na hora pedida.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;

public class Lembrete { public string Texto { get; set; } public string Quando { get; set; } public string Avisa { get; set; } public bool Prazo { get; set; } public bool TemHora { get; set; } public bool NaHora { get; set; } public bool Avisado { get; set; } public bool PorEmail { get; set; } public string Repete { get; set; } }

public static class Agenda
{
    const RegexOptions I = RegexOptions.IgnoreCase; const string F = "yyyy-MM-ddTHH:mm:ss"; static readonly CultureInfo pt = new CultureInfo("pt-BR"); public static Func<DateTime> Agora = () => DateTime.Now;
    static readonly string[] Semana = { "domingo", "segunda", "terca", "quarta", "quinta", "sexta", "sabado" }, Meses = { "janeiro", "fevereiro", "marco", "abril", "maio", "junho", "julho", "agosto", "setembro", "outubro", "novembro", "dezembro" };
    static readonly Dictionary<string, int> Numero = new Dictionary<string, int> { { "um", 1 }, { "uma", 1 }, { "dois", 2 }, { "duas", 2 }, { "tres", 3 }, { "quatro", 4 }, { "cinco", 5 }, { "seis", 6 }, { "sete", 7 }, { "oito", 8 }, { "nove", 9 }, { "dez", 10 }, { "onze", 11 }, { "doze", 12 }, { "quinze", 15 }, { "vinte", 20 }, { "trinta", 30 }, { "quarenta", 40 }, { "meia", 0 } };
    const string N = @"\d{1,3}|uma?|dois|duas|tr[êe]s|quatro|cinco|seis|sete|oito|nove|dez|onze|doze|quinze|vinte|trinta|quarenta";
    static readonly Regex Dura = new Regex(@"\b(?:daqui (?:a |h[áa] )?|em |dentro de |de |por )?(?<n>" + N + @"|meia)\s+(?<u>segundos?|minutos?|horas?|dias?|semanas?)\b(?<m> e meia)?", I);
    static readonly Regex Dia = new Regex(@"(?:,?\s*\b(?:at[ée]|para|pra|na|no|nest[ea]|ness[ea]|em)\s+(?:a |o )?)?\b(?:(?<rel>depois de amanh[ãa]|amanh[ãa]|hoje)(?!\w)|(?:pr[óo]xim[oa] )?(?<sem>segunda|ter[çc]a|quarta|quinta|sexta|s[áa]bado|domingo)(?:[- ]feira)?(?<vem> que vem)?\b|dia (?<d>\d{1,2})\b(?:\s+(?:de |do )?(?<mes>janeiro|fevereiro|mar[çc]o|abril|maio|junho|julho|agosto|setembro|outubro|novembro|dezembro|\d{1,2}\b))?|(?<d>\d{1,2})/(?<mes>\d{1,2})\b)", I);
    static readonly Regex Hora = new Regex(@"(?:,?\s*\b(?:e |at[ée] )?(?:[àa]s?|ao|pelas|l[áa] pelas|at[ée])?\s*)?(?:(?<mn>\bmeia[- ]noite)|(?<md>\bmeio[- ]dia)(?<meia> e meia)?|\b(?<h>\d{1,2})(?:(?::|\s?h)(?<min>\d{2})\b|\s?h\b|\s+horas?\b)(?: e (?:(?<meia>meia)|(?<min>\d{1,2})(?: minutos)?)\b)?|(?<=\b(?:[àa]s|pelas|for|der|forem|derem|chegar|bater)\s+)(?<h>\d{1,2})\b(?: e (?:(?<meia>meia)|(?<min>\d{1,2}))\b)?|(?<=\b(?:pra|para|at[ée])\s+(?:as\s+)?)(?<h>\d{1,2})\b(?: e (?:(?<meia>meia)|(?<min>\d{1,2}))\b)?(?=\s+(?:da|de)\s+(?:manh[ãa]|tarde|noite|madrugada)))(?:\s+(?:da|de)\s+(?<p>manh[ãa]|tarde|noite|madrugada))?", I);
    // 20/12/2026: "manda um alerta", "notificação", "deixa marcado" também pedem lembrete. "Tenho" só vale como "tenho que/de", "preciso" ou "tenho prova/reunião…" ("não sei se eu tenho nem…" não é lembrete).
    static readonly Regex Pede = new Regex(@"\b(lembr\w*|avisa|avise|avisar|alarme|alerta|alertas|alertar|alerte|notifica\w*|desperta\w*|acorda|acorde|agenda|agende|agendar|marca|marque|marcar|marcad[oa]|anotad[oa]|agendad[oa]|salva|salve|guarda|guarde|anota|anote|cron[ôo]metro)\b", I),
        Tenho = new Regex(@"\b(tenho|vou ter|tem) (que|de) \w|\bpreciso\b|\btenho (uma |um )?(prova|reuni[ãa]o|consulta|aula|dentista|m[ée]dico|entrevista|compromisso|viagem|voo|jogo|treino|exame|apresenta[çc][ãa]o|evento|festa|anivers[áa]rio|encontro|visita|curso|palestra|plant[ãa]o|entrega|prazo)\b", I),
        Pontual = new Regex(@"\b(lembr\w*|avisa|avise|avisar|alarme|alerta|alertas|alertar|alerte|notifica\w*|desperta\w*|acorda|acorde)\b", I);

    public static Acao Entende(string frase)
    {
        string f = frase.Trim(), l = Cerebro.Limpa(f); Match m;
        if (Regex.IsMatch(l, @"^(iris )?(me )?((o que|quais|qual|que|mostra|mostre|ver|lista|liste|tem|tenho)\b.*\b(lembretes?|agendad[oa]s?|compromissos?|prazos?|alarmes?|minha agenda)\b.*|(os )?meus (lembretes|compromissos|prazos)|o que (que )?(eu )?tenho (hoje|amanha|essa semana|pra hoje|para hoje)|tenho alguma coisa (hoje|amanha))$")) return new Acao { Tipo = "lembretes", Alvo = "" };
        if ((m = Regex.Match(l, @"^(iris )?(cancela|cancele|apaga|apague|remove|remova|tira|tire|exclui|exclua|esquece|esqueca) (o |os |a |as |meu |meus |todos os )?(lembrete|alarme|compromisso|aviso|prazo)s?\b ?(de |do |da |dos |das |sobre |para |pra )?(.*)$")).Success) return new Acao { Tipo = "lembrete-tira", Alvo = l.Contains("todos os") ? "*" : m.Groups[6].Value, Pergunta = l.Contains("todos os") ? "Apagar todos os lembretes?" : null };
        bool pede = Pede.IsMatch(f); if (!pede && !Tenho.IsMatch(f) || Regex.IsMatch(l, @"^(iris )?(pesquis|procur|busc|abr|toca|o que|quanto|como|qual|quem|sera)")) return null;
        int palavras = l.Split(' ').Length; if (!pede && palavras > 20 || palavras > 30 && !Jeito.ComecaComoPedido(l)) return null; // conversa comprida que só cita uma hora não é lembrete
        DateTime agora = Agora(), q; string resto = f; bool temHora = false, naHora = false, prazo = Regex.IsMatch(f, @"\bat[ée]\b|\bprazo\b|[úu]ltimo dia|\bentreg\w+", I);
        Match du = Dura.Match(f), di = Dia.Match(f), ho = Hora.Match(f);
        if (du.Success && pede && !di.Success && !(ho.Success && ho.Groups["h"].Success && ho.Index <= du.Index && Regex.IsMatch(du.Value, "hora", I) && Regex.IsMatch(ho.Value, @"\b[àa]s\b", I)))
        {
            string u = du.Groups["u"].Value.ToLower(); double n = Num(du.Groups["n"].Value), s = u.StartsWith("seg") ? 1 : u.StartsWith("min") ? 60 : u.StartsWith("hor") ? 3600 : u.StartsWith("dia") ? 86400 : 604800; if (du.Groups["n"].Value.ToLower() == "meia") n = .5; if (du.Groups["m"].Success) n += .5; if (n <= 0) return null;
            q = agora.AddSeconds(n * s); naHora = s < 86400; temHora = naHora; resto = resto.Remove(du.Index, du.Length); if (!naHora) q = q.Date;
        }
        else
        {
            if (!di.Success && !ho.Success) return null; DateTime d = agora.Date; bool mesmoDia = false;
            if (di.Success)
            {
                string r = Cerebro.Limpa(di.Groups["rel"].Value), s = Cerebro.Limpa(di.Groups["sem"].Value); int mes;
                if (r != "") d = d.AddDays(r == "hoje" ? 0 : r == "amanha" ? 1 : 2);
                else if (s != "") { int k = (Array.IndexOf(Semana, s) - (int)d.DayOfWeek + 7) % 7; mesmoDia = k == 0; if (k == 0 && (di.Groups["vem"].Success || Regex.IsMatch(di.Value, "pr[óo]xim", I))) { k = 7; mesmoDia = false; } d = d.AddDays(k); }
                else
                {
                    int dia = int.Parse(di.Groups["d"].Value); string ms = Cerebro.Limpa(di.Groups["mes"].Value); if (ms == "") { mes = d.Month; if (dia < d.Day) mes++; } else if (!int.TryParse(ms, out mes)) mes = Array.IndexOf(Meses, ms) + 1; int ano = d.Year; if (mes > 12 && ms == "") { mes = 1; ano++; }
                    if (mes < 1 || mes > 12 || dia < 1 || dia > DateTime.DaysInMonth(ano, mes)) return null; var x = new DateTime(ano, mes, dia); if (x < d) { if (dia > DateTime.DaysInMonth(ano + 1, mes)) return null; x = new DateTime(ano + 1, mes, dia); } d = x;
                }
            }
            q = d; string per = "";
            if (ho.Success)
            {
                temHora = true; per = Cerebro.Limpa(ho.Groups["p"].Value); if (ho.Groups["mn"].Success) q = d.AddMinutes(23 * 60 + 59);
                else
                {
                    int hh = ho.Groups["md"].Success ? 12 : int.Parse(ho.Groups["h"].Value), mm = ho.Groups["meia"].Success ? 30 : ho.Groups["min"].Success ? int.Parse(ho.Groups["min"].Value) : 0; if (hh > 24 || mm > 59) return null; if (hh == 24) { hh = 23; mm = 59; }
                    if (hh < 12 && (per == "tarde" || per == "noite" || per == "" && hh >= 1 && hh <= 6)) hh += 12; q = d.AddHours(hh).AddMinutes(mm); if (per == "" && q <= agora && d == agora.Date && hh < 12 && q.AddHours(12) > agora) q = q.AddHours(12);
                }
                if (q <= agora) { if (!di.Success) q = q.AddDays(1); else if (mesmoDia) q = q.AddDays(7); else if (Cerebro.Limpa(di.Groups["rel"].Value) == "hoje") return new Acao { Tipo = "fala", Alvo = "Esse horário de hoje já passou. Me diz outro?" }; }
                naHora = !prazo && Pontual.IsMatch(f);
            }
            foreach (var x in new[] { di, ho }.Where(x => x.Success).OrderByDescending(x => x.Index)) if (x.Index + x.Length <= resto.Length) resto = resto.Remove(x.Index, x.Length).Insert(x.Index, " ");
        }
        DateTime a; if (naHora) a = q; else { a = q.Date.AddHours(8); if (a <= agora) a = temHora ? (q.AddMinutes(-30) > agora ? q.AddMinutes(-30) : agora.AddMinutes(1)) : agora.Hour < 19 ? agora.AddHours(2) : agora.AddMinutes(15); }
        return new Acao { Tipo = "lembrete", Alvo = Essencia(resto), Lembrete = new Lembrete { Quando = q.ToString(F), Avisa = a.ToString(F), Prazo = prazo, TemHora = temHora, NaHora = naHora } };
    }
    static double Num(string s) { int n; if (int.TryParse(s, out n)) return n; return Numero.TryGetValue(Cerebro.Limpa(s), out n) ? n : 0; }

    // Sobra só o que é para lembrar: sem "me lembra que eu tenho que", sem "salva na memória" e sem as sobras da data.
    static string Essencia(string s)
    {
        // "deixa marcado aí na sua memória que…", "você manda um alerta pra mim aqui", "quando for/der…" (a hora já saiu)
        s = Regex.Replace(s, @"[,;.]?\s*\b(deixa|deixe)( isso)? (marcad[oa]|anotad[oa]|salv[oa]|guardad[oa]|agendad[oa]|registrad[oa])( isso| a[íi])*(( na| em| no)( sua| minha| tua| seu| meu)? (mem[óo]ria|agenda|lista( de tarefas)?|calend[áa]rio))?( pra mim| para mim)?", " ", I);
        s = Regex.Replace(s, @"[,;.]?\s*\b(e )?(voc[êe] )?(me )?(manda|mande|envia|envie|d[áa]|dispara|solta|toca|toque)( um| uma| o| a)? (alerta|aviso|lembrete|notifica\w*|alarme|toque|sinal)( pra mim| para mim)?( aqui| a[íi])?", " ", I);
        s = Regex.Replace(s, @"\bquando (for|der|chegar|forem|derem|bater|chegarem)\b", " ", I);
        s = Regex.Replace(s, @"[,;.]?\s*\b(e |a[íi] )?(ent[ãa]o )?(salva|salve|guarda|guarde|coloca|coloque|anota|adiciona|bota|p[õo]e)( isso| a[íi])*( na| em)( sua| minha| tua)? (mem[óo]ria|agenda|lista( de tarefas)?)( e)?( pra mim| para mim)?", " ", I); s = Regex.Replace(s, @"[,;.]?\s*\b(e )?me (lembra|lembre|avisa|avise)( disso| no dia| quando chegar( o dia| a hora)?| antes)*\s*[.!]*\s*$", "", I);
        for (int i = 0; i < 4; i++) { s = s.Trim(' ', ',', '.', ';', ':', '!', '?', '-'); s = Regex.Replace(s, @"^((oi|ei|olha|ô|o|ent[ãa]o|[ií]ris|por favor|voc[êe] pode|pode|eu quero que voc[êe]|quero que voc[êe]|eu quero|quero|queria|p[õo]e|coloca|cria|crie|faz|bota)\b[\s,]*)+", "", I); s = Regex.Replace(s, @"^(me )?(lembra|lembre|lembrar|lembrete|avisa|avise|avisar|agenda|agende|agendar|marca|marque|marcar|salva|salve|guarda|guarde|anota|anote|acorda|acorde|desperta|despertador|alarme|cron[ôo]metro|um lembrete|um alarme|um aviso|uma?)(-me)?\b\s*", "", I); s = Regex.Replace(s, @"^(a[íi] |que |de |para |pra |do |da |me |disso )+(?=\S)", "", I); s = Regex.Replace(s, @"^(a[íi]|que|de|para|pra|mim|me|disso)$", "", I); s = Regex.Replace(s, @"^(eu )?(tenho|preciso|vou ter)( que| de)?\s+", "", I); }
        s = Regex.Replace(s, @"\s+(at[ée]|para|pra|[àa]s?|na|no|em|de|e|dia)$", "", I); s = Regex.Replace(s, @"\s+([,.])", "$1"); s = Regex.Replace(s, @"\s+", " ").Trim(' ', ',', '.', ';'); return s.Length > 1 && char.IsUpper(s[0]) && char.IsLower(s[1]) && Verbo(s) ? char.ToLower(s[0]) + s.Substring(1) : s;
    }
    static bool Verbo(string s) { return Regex.IsMatch(s, @"^\w+(ar|er|ir|or)\b", I); }

    static List<Lembrete> L { get { return Cerebro.Dados.Lembretes ?? (Cerebro.Dados.Lembretes = new List<Lembrete>()); } }
    static DateTime D(string s) { DateTime d; return DateTime.TryParseExact(s, F, CultureInfo.InvariantCulture, DateTimeStyles.None, out d) ? d : DateTime.MaxValue; }
    static string Hm(DateTime d) { return d.Hour == 23 && d.Minute == 59 ? "meia-noite" : d.ToString(d.Minute == 0 ? "H'h'" : "H'h'mm"); }
    static string NoDia(DateTime d) { int k = (d.Date - Agora().Date).Days; return k == 0 ? "hoje" : k == 1 ? "amanhã" : k < 7 ? d.ToString("dddd", pt).Replace("-feira", "") + ", dia " + d.Day : "dia " + d.ToString("d 'de' MMMM", pt); }
    internal static string Nome { get { if (Cerebro.Dados != null && !string.IsNullOrEmpty(Cerebro.Dados.NomeDele)) return Cerebro.Dados.NomeDele; string n = (Environment.UserName ?? "").Split(' ', '.')[0]; return n == "" ? "Olha" : char.ToUpper(n[0]) + n.Substring(1); } }

    static DateTime Passa(DateTime d, string r) { if (r == "semana") return d.AddDays(7); if (r == "mes") return d.AddMonths(1); d = d.AddDays(1); while (r == "uteis" && (d.DayOfWeek == DayOfWeek.Saturday || d.DayOfWeek == DayOfWeek.Sunday)) d = d.AddDays(1); return d; }
    public static string NoDia(string q)
    {
        DateTime h = Agora().Date, de = h, ate; if (q == "amanha") de = h.AddDays(1); else if (q == "depois de amanha") de = h.AddDays(2); else if (q == "fim de semana") de = h.DayOfWeek == DayOfWeek.Sunday ? h : h.AddDays(((int)DayOfWeek.Saturday - (int)h.DayOfWeek + 7) % 7); else if (q != "semana") { int k = (Array.IndexOf(Semana, q) - (int)h.DayOfWeek + 7) % 7; de = h.AddDays(k == 0 ? 7 : k); } ate = q == "semana" ? h.AddDays(7) : q == "fim de semana" && de.DayOfWeek == DayOfWeek.Saturday ? de.AddDays(2) : de.AddDays(1);
        var l = Vale.Where(x => D(x.Quando) >= de && D(x.Quando) < ate && x.Texto != "").ToList(); string dia = q == "semana" ? "nesta semana" : q == "fim de semana" ? "no fim de semana" : NoDia(de); if (l.Count == 0) return "Você não tem nada marcado " + (q == "semana" || q == "fim de semana" || dia == "amanhã" || dia == "hoje" ? dia : "para " + dia) + "."; return char.ToUpper(dia[0]) + dia.Substring(1) + " você tem: " + string.Join("; ", l.Take(8).Select(x => (ate > de.AddDays(1) ? NoDia(D(x.Quando)) + ", " : "") + x.Texto + (x.TemHora ? " às " + Hm(D(x.Quando)) : ""))) + ".";
    }
    public static string Adia(string alvo)
    {
        var p = alvo.Split('|'); DateTime g = Agora(); var l = L.Where(x => D(x.Quando) > g.AddMinutes(-90)).OrderBy(x => Math.Abs((D(x.Quando) - g).TotalMinutes)).ToList(); if (p[0] != "") l = l.Where(x => Cerebro.Limpa(p[0]).Split(' ').Where(w => w.Length > 2).All(w => Cerebro.Limpa(x.Texto).Contains(w))).ToList(); if (l.Count == 0) return "Não achei esse lembrete."; var a = l[0]; int s; DateTime q;
        string quando = Regex.Replace(p[1], "^(?:mais|daqui a|o|a) ", ""); if (Tocador.Segundos(quando, out s)) q = (D(a.Quando) > g && !p[1].StartsWith("daqui") ? D(a.Quando) : g).AddSeconds(s); else { var n = Entende("me avisa " + (Regex.IsMatch(p[1], @"^\d") ? "às " : "") + p[1]); if (n == null || n.Lembrete == null) return "Não entendi para quando."; q = D(n.Lembrete.Quando); if (!n.Lembrete.TemHora) q = q.Date + D(a.Quando).TimeOfDay; } if (a.Avisado) { a = new Lembrete { Texto = a.Texto, TemHora = true, Prazo = a.Prazo }; L.Add(a); } a.Quando = q.ToString(F); a.Avisa = a.Quando; a.NaHora = true; a.TemHora = true; a.Avisado = false; Cerebro.Salva(); return "Adiado: " + (a.Texto == "" ? "aviso" : a.Texto) + " " + NoDia(q) + " às " + Hm(q) + ".";
    }
    public static string Guarda(Acao a)
    {
        if (!string.IsNullOrEmpty(a.Lembrete.Repete)) { a.Lembrete.Texto = a.Alvo; if (a.Lembrete.Repete == "uteis") { DateTime u = D(a.Lembrete.Quando); if (u.DayOfWeek == DayOfWeek.Saturday || u.DayOfWeek == DayOfWeek.Sunday) { a.Lembrete.Quando = Passa(u, "uteis").ToString(F); a.Lembrete.Avisa = a.Lembrete.Quando; } } L.Add(a.Lembrete); Cerebro.Salva(); DateTime z = D(a.Lembrete.Quando); return "Combinado: " + (a.Lembrete.Repete == "dia" ? "todo dia" : a.Lembrete.Repete == "uteis" ? "de segunda a sexta" : a.Lembrete.Repete == "mes" ? "todo mês, dia " + z.Day + "," : (z.DayOfWeek == DayOfWeek.Saturday || z.DayOfWeek == DayOfWeek.Sunday ? "todo " : "toda ") + z.ToString("dddd", pt).Replace("-feira", "")) + " às " + Hm(z) + (a.Alvo == "" ? "" : ": " + a.Alvo) + ". Começa " + NoDia(z) + "."; }
        a.Lembrete.Texto = a.Alvo; L.Add(a.Lembrete); Cerebro.Salva(); DateTime q = D(a.Lembrete.Quando), v = D(a.Lembrete.Avisa); if (a.Lembrete.NaHora && (v - Agora()).TotalSeconds < 100) return "Combinado, aviso às " + v.ToString("HH:mm:ss") + ".";
        string t = a.Alvo == "" ? "" : ": " + a.Alvo; return a.Lembrete.NaHora ? "Combinado, aviso " + NoDia(v) + " às " + Hm(v) + t + "." : v.Date == Agora().Date ? "Guardei. Aviso às " + Hm(v) + t + "." : "Guardei. Aviso " + NoDia(v) + t + (a.Lembrete.TemHora ? (a.Lembrete.Prazo ? ", até " : ", às ") + Hm(q) : "") + ".";
    }
    static IEnumerable<Lembrete> Vale { get { return L.Where(x => !x.Avisado || D(x.Quando) > Agora()).OrderBy(x => D(x.Quando)); } }
    // ---------- para a aba Lembretes do painel ----------
    public static DateTime Data(string s) { return D(s); }
    public static List<Lembrete> Proximos() { return Vale.ToList(); }
    public static void Apaga(Lembrete x) { L.Remove(x); Cerebro.Salva(); }
    public static void Adia(Lembrete x, int minutos)
    {
        DateTime g = Agora(), q = D(x.Quando); if (q < g) q = minutos >= 1440 ? g.Date.Add(q.TimeOfDay) : g; q = q.AddMinutes(minutos); x.TemHora = x.TemHora || minutos < 1440; x.Quando = q.ToString(F);
        DateTime a = x.NaHora || minutos < 1440 ? q : q.Date.AddHours(8); if (a <= g) a = x.TemHora && q > g ? q : g.AddMinutes(1); x.Avisa = a.ToString(F); x.NaHora = x.NaHora || minutos < 1440; x.Avisado = false; Cerebro.Salva();
    }
    // Texto digitado na aba: "ligar para o médico amanhã às 9". Com "!" na frente, falta alguma coisa.
    public static string Novo(string t)
    {
        t = (t ?? "").Trim(); Acao a = Entende(Regex.IsMatch(Cerebro.Limpa(t), @"^(me )?(lembr|avis|agend|marc)") ? t : "me lembra de " + t); if (a == null || a.Tipo == "lembretes" || a.Tipo == "lembrete-tira") return "!Quando? Escolha um horário abaixo ou escreva junto, como “amanhã às 9”.";
        if (a.Tipo != "lembrete") return "!" + a.Alvo; if (a.Alvo == "") return "!Lembrar de quê?"; return Guarda(a);
    }
    public static string SemData(string t) { t = (t ?? "").Trim(); if (t == "") return ""; Acao a = Entende("me lembra de " + t); return a != null && a.Tipo == "lembrete" ? a.Alvo : t; }
    public static string Lista() { var l = Vale.ToList(); if (l.Count == 0) return "Você não tem nada agendado."; return string.Join(" • ", l.Take(5).Select(x => { string s = NoDia(D(x.Quando)); return char.ToUpper(s[0]) + s.Substring(1) + (x.TemHora ? (x.Prazo ? " até " : " às ") + Hm(D(x.Quando)) : "") + ": " + (x.Texto == "" ? "aviso" : x.Texto); })) + (l.Count > 5 ? " • e mais " + (l.Count - 5) : "") + "."; }
    public static string Hoje() { var l = Vale.Where(x => D(x.Quando).Date == Agora().Date && x.Texto != "").ToList(); return l.Count == 0 ? null : "hoje: " + string.Join(", ", l.Select(x => x.Texto).Distinct()); }
    public static string Tira(string alvo)
    {
        var l = Vale.ToList(); if (l.Count == 0) return "Você não tem nada agendado."; if (alvo == "alarme") { l = l.Where(x => x.Texto == "" || Regex.IsMatch(Cerebro.Limpa(x.Texto), "^(?:acordar|alarme|despertador|levantar)")).ToList(); if (l.Count == 0) return "Você não tem alarme marcado."; alvo = ""; } var fica = alvo == "*" ? l : alvo == "" ? l : l.Where(x => { var p = Cerebro.Limpa(alvo).Split(' ').Where(w => w.Length > 2).ToList(); string t = " " + Cerebro.Limpa(x.Texto) + " "; return p.Count > 0 && p.All(w => t.Contains(" " + w + " ")); }).ToList();
        if (fica.Count == 0) return "Não achei esse lembrete."; if (fica.Count > 1 && alvo != "*") return "Tem " + fica.Count + ". Diga qual: " + string.Join(", ", fica.Take(3).Select(x => x.Texto == "" ? "aviso das " + Hm(D(x.Quando)) : x.Texto)) + "."; foreach (var x in fica) L.Remove(x); Cerebro.Salva(); return alvo == "*" ? "Apaguei todos os lembretes." : "Lembrete cancelado" + (fica[0].Texto == "" ? "." : ": " + fica[0].Texto + ".");
    }

    // O próximo aviso vencido. Cada lembrete avisa uma vez só; se o computador estava desligado, avisa quando ele volta.
    public static string Vencido()
    {
        if (Cerebro.Dados.Lembretes == null) return null; DateTime g = Agora(); var x = L.Where(y => !y.Avisado && D(y.Avisa) <= g).OrderBy(y => D(y.Avisa)).FirstOrDefault(); if (x == null) return null; x.Avisado = true; if (!string.IsNullOrEmpty(x.Repete)) { DateTime pq = D(x.Quando); do pq = Passa(pq, x.Repete); while (pq <= g); L.Add(new Lembrete { Texto = x.Texto, Quando = pq.ToString(F), Avisa = pq.ToString(F), TemHora = x.TemHora, NaHora = true, Repete = x.Repete }); } L.RemoveAll(y => y.Avisado && D(y.Quando) < g.AddDays(-2)); Cerebro.Salva();
        DateTime q = D(x.Quando); bool v = Verbo(x.Texto); string t = x.Texto;
        if (q < g.AddMinutes(-5) && (x.TemHora || q.Date < g.Date)) return Nome + ", " + (x.Prazo ? "o prazo era " : "isso era ") + (q.Date == g.Date ? "às " + Hm(q) : q.Date == g.Date.AddDays(-1) ? "ontem" : "dia " + q.Day) + (t == "" ? "." : ": " + t + ".");
        if (x.NaHora) return t == "" ? "Opa, " + Nome + ", deu a hora que você pediu!" : v ? "Opa, " + Nome + ", hora de " + t + "!" : "Opa, " + Nome + ", está na hora: " + t + "!";
        if (x.Prazo) return Nome + ", hoje é o último dia" + (t == "" ? "" : v ? " para " + t : ": " + t) + (x.TemHora ? ", até " + Hm(q) : "") + "."; return Nome + (v ? ", hoje é dia de " : ", hoje tem ") + (t == "" ? "um compromisso" : t) + (x.TemHora ? ", às " + Hm(q) : "") + ".";
    }
}
