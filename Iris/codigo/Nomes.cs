// Nomes mal ouvidos (21/12/2026): "abre o Cloud", "o espotifai", "o git rabe". O Whisper escreve nome em inglês do jeito que soa.
// Aqui cada nome conhecido (programas do PC, sites da lista, projetos) vira uma "chave de som" e o que foi ouvido é comparado com elas.
// Bem parecido e sem empate: é ele. Mais ou menos parecido: a Íris pergunta "você quis dizer X?". Longe disso: não inventa.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public class Palpite { public string Nome; public double Nota; public bool Certo; }

public static class Nomes
{
    class Conhecido { public string Nome, Chave; }
    // Como estes nomes costumam sair na fala (e na escrita do Whisper). Só valem para o que existe: programa instalado ou site conhecido.
    static readonly string[] Falas = {
        "claude=cloud|clode|claudio|claud|clau de|clawd|klaud|clald|clouds|clodi|clou de|cloud ai",
        "chatgpt=chat gepete|chat ge pe te|chat de pt|chat jpt|chat g p t|xate gpt|chat gpt|chat pt|chat gbt|chati gpt|gpt|chat gepetê",
        "whatsapp=zap zap|zapzap|zap|uats|uatis ap|uotis ap|whats|uotsap|uatizapi|wats ap|o ats",
        "youtube=iu tubi|iutube|you tubi|iotube|yu tube|u tube", "spotify=programa de musica|aplicativo de musica|app de musica|espotifai|spot fai|esportifai|spotifai|esporte fai|spot fy",
        "discord=discordia|discorde|disco de|discor", "github=git rabe|guitarrabe|guit rab|git hab|guiti hub|git hub|gitirabe|giti rabi", "notion=notixon|noution|nouxon|noxon|noxion",
        "instagram=insta|instagran|insta gran|instagrama", "google chrome=navegador|meu navegador|navegador da internet|chrome|crome|cromo|cromi|croume|google cromo", "visual studio code=editor de codigo|editor de codigos|programa de codigo|vs code|ve esse code|vs coude|visual estudio|visual estudio code|ve esse coude|visual code",
        "photoshop=foto xop|fotoxop|foto shop", "excel=exel|eczel|excell|ecel", "word=uord|wordi|uordi|orde", "powerpoint=pauer point|power poit|pauer poin", "blender=bleinder|blinder|blende|blendi",
        "figma=figuima|figima|fig ma", "supabase=supa beise|super base|supa base", "netflix=nete flix|netiflix|neti flix", "tiktok=tique toque|tic toc|tik tok|tique tok", "steam=estim|istim|estime|stim|stin",
        "gmail=gemeio|jimeio|g meio|gimeil|ji meio|gi mail|jimail", "telegram=telegrama", "capcut=cape cut|cap cat|quep cut|capicut", "obsidian=obicidian|obsidiana|obsidia|ob sidian", "google drive=draive|drive|google draive",
        "blender=programa de 3d|programa de desenhar em 3d|programa de modelar", "canva=camva|canvas", "linkedin=linque din|linkidin|linkedim|link din", "facebook=feice buque|feicebuque|face|feisbuk", "twitch=tuitch|tuiti|tuite", "gemini=jemini|gemine|gemeni", "vercel=versel|ver cel",
        "bloco de notas=bloco de nota|blogo de notas|bloco notas", "calculadora=calculador|a calculadora", "gerenciador de tarefas=gerenciador de tarefa|task manager", "power bi=pauer bi ai|power bi ai|pauer bi",
        "microsoft edge=edge|edgi|edji", "microsoft teams=teams|tims|times", "google agenda=agenda do google", "perplexity=perplex|perplexiti", "hugging face=hugin feice|hug feice" };

    static List<Conhecido> lista; static object deApps; static readonly object trava = new object();
    static List<Conhecido> Lista()
    {
        lock (trava)
        {
            if (lista != null && ReferenceEquals(deApps, Cerebro.Apps)) return lista;
            var l = new List<Conhecido>(); var visto = new HashSet<string>(); var apps = Cerebro.Apps;
            Action<string, string> poe = (nome, fala) => { string k = Chave(fala); if (k.Length >= 3 && visto.Add(nome + "|" + k)) l.Add(new Conhecido { Nome = nome, Chave = k }); };
            var nomes = new HashSet<string>(Antecipacao.Conhecidos.Concat(Cerebro.NomesDaWeb));
            foreach (string n in nomes) poe(n, n);
            foreach (App a in apps)
            {
                if (a.Norm.Length > 34) continue; poe(a.Norm, a.Norm);
                string curto = Regex.Replace(a.Norm, @"^(google|microsoft|adobe|windows) | (\d[\d. ]*|desktop|para windows|app)$", "").Trim(); if (curto.Length >= 4 && curto != a.Norm) poe(a.Norm, curto);
            }
            foreach (string f in Falas)
            {
                var p = f.Split('='); if (!nomes.Contains(p[0]) && Cerebro.AchaApp(p[0]) == null) continue; // não está no PC nem tem site
                foreach (string x in p[1].Split('|')) poe(p[0], x); poe(p[0], p[0]);
            }
            lista = l; deApps = apps; return l;
        }
    }

    // ---------- a chave de som ----------
    public static string Chave(string s)
    {
        string k = Regex.Replace(Cerebro.Limpa(s), @"[^a-z0-9 ]", " "); k = Regex.Replace(k, @"\s+", " ").Trim();
        k = Regex.Replace(k, @"\bes(?=[pqtcmnlf])", "s").Replace(" ", "");
        foreach (var r in Trocas) k = Regex.Replace(k, r[0], r[1]);
        k = Regex.Replace(k, @"([a-z])\1+", "$1"); if (k.Length > 3) k = Regex.Replace(k, @"(?<=[^aeiou])[ei]$", "");
        return Regex.Replace(k, "n$", "m");
    }
    static readonly string[][] Trocas = { new[] { "chr", "kr" }, new[] { "ph", "f" }, new[] { "th", "t" }, new[] { "sch|sh|ch", "x" }, new[] { "ck", "k" }, new[] { "[qg]u(?=[ei])", "k" }, new[] { "q", "k" }, new[] { "c(?=[eiy])", "s" }, new[] { "c", "k" },
        new[] { "g(?=[eiy])", "j" }, new[] { "y", "i" }, new[] { "w", "u" }, new[] { "z", "s" }, new[] { "h", "" }, new[] { "ee|ea", "i" }, new[] { "oo", "u" }, new[] { "ou|au|al(?=[^aeiou]|$)", "o" }, new[] { "ei", "e" }, new[] { "ai", "i" } };

    static bool Vogal(char c) { return "aeiou".IndexOf(c) >= 0; }
    static readonly string[] Pares = { "bp", "dt", "gk", "fv", "sx", "jx", "mn", "lr", "gj", "sj" };
    static double Troca(char a, char b) { return a == b ? 0 : Vogal(a) && Vogal(b) ? .4 : Vogal(a) || Vogal(b) ? 1 : Pares.Any(p => p.IndexOf(a) >= 0 && p.IndexOf(b) >= 0) ? .4 : 1; }
    static double Falta(char c) { return Vogal(c) ? .5 : 1; }
    public static double Parecido(string a, string b)
    {
        if (a == b) return 1; var d = new double[a.Length + 1, b.Length + 1];
        for (int i = 1; i <= a.Length; i++) d[i, 0] = d[i - 1, 0] + Falta(a[i - 1]); for (int j = 1; j <= b.Length; j++) d[0, j] = d[0, j - 1] + Falta(b[j - 1]);
        for (int i = 1; i <= a.Length; i++) for (int j = 1; j <= b.Length; j++) d[i, j] = Math.Min(d[i - 1, j - 1] + Troca(a[i - 1], b[j - 1]), Math.Min(d[i - 1, j] + Falta(a[i - 1]), d[i, j - 1] + Falta(b[j - 1])));
        return 1 - d[a.Length, b.Length] / Math.Max(a.Length, b.Length);
    }

    // Palavras de verdade do português que não podem virar programa por parecerem ("abre a porta" não é nada do PC).
    static readonly HashSet<string> Comuns = new HashSet<string>("porta|portao|janela|janelas|geladeira|boca|olho|olhos|cortina|torneira|garrafa|gaveta|mala|caixa|livro|caderno|carro|casa|quarto|sala|cozinha|banheiro|luz|mao|loja|conta|tampa|lata|pote|armario|chuveiro|guarda chuva|champanhe|cerveja|vinho|presente|carta|envelope|cadeado|cofre|microfone|video|musica|tela|aba|pagina|site|programa|aplicativo|arquivo|pasta|documento|planilha|foto|imagem|jogo|coisa|negocio|isso|aquilo|tudo|nada|ele|ela|outro|outra|computador|pc|voz|som|foco|tempo|hora|agua|video dele|mensagem|conversa|grupo|contato|historico|menu|opcao|botao|link|texto|codigo|projeto|curso|aula".Split('|'));

    public static Palpite Melhor(string falado)
    {
        string f = Regex.Replace(Cerebro.Limpa(falado), @"^((o|a|os|as|meu|minha|no|na|programa|aplicativo|app|site)( do| da| de)? )+", "").Trim();
        if (f.Length < 3 || Comuns.Contains(f) || f.Split(' ').Length > 5) return null; string k = Chave(f); if (k.Length < 3) return null;
        Conhecido um = null; double n1 = 0, n2 = 0;
        foreach (var c in Lista())
        {
            double tam = Math.Max(c.Chave.Length, k.Length); if (Math.Abs(c.Chave.Length - k.Length) > tam * .4) continue;
            double n = Parecido(k, c.Chave); if (n < .6) continue;
            if (um != null && Mesmo(c.Nome, um.Nome)) { if (n > n1) { n1 = n; um = c; } continue; }
            if (n > n1) { n2 = n1; n1 = n; um = c; } else if (n > n2) n2 = n;
        }
        if (um == null) return null; int t = Math.Min(k.Length, um.Chave.Length);
        double minimo = t <= 3 ? 1 : t == 4 ? .87 : .8; bool certo = n1 >= minimo && n1 - n2 >= (n1 == 1 ? .001 : .06);
        return certo || t >= 5 && n1 >= .7 && n1 - n2 >= .03 ? new Palpite { Nome = um.Nome, Nota = n1, Certo = certo } : null;
    }
    static bool Mesmo(string a, string b) { return a == b || (" " + a + " ").Contains(" " + b + " ") || (" " + b + " ").Contains(" " + a + " "); }

    // O pedido de abrir que corresponde ao que foi ouvido; null se não é nada conhecido. "certo" = pode fazer sem perguntar.
    public static Acao Abre(string falado, out bool certo)
    {
        certo = true; string x = Cerebro.Limpa(falado); if (x == "") return null;
        x = Regex.Replace(x, @"^((o|a|os|as|meu|minha|programa|aplicativo|app|site) )+", ""); if (x == "" || Comuns.Contains(x)) return null;
        Acao a = Direto(x); if (a != null) return a;
        var p = Melhor(x); if (p == null) return null; certo = p.Certo; return Direto(p.Nome);
    }
    static Acao Direto(string x)
    {
        Acao a = Cerebro.Entende("abre " + x); if (Serve(a)) return a;
        a = Habilidades.Igual("abre o " + x); if (Serve(a) && (a.Tipo != "app" || Cerebro.AchaApp(Cerebro.Limpa(a.Alvo)) != null)) return a;
        string w = Cerebro.NaWeb(x); return w == null ? null : new Acao { Tipo = "site-sem-app", Alvo = w + "|" + Cerebro.Nome(x) };
    }
    static bool Serve(Acao a) { return a != null && a.Pergunta == null && (a.Tipo == "app" || a.Tipo == "site" || a.Tipo == "projeto" || a.Tipo == "pasta"); }
    // Nome bonito para mostrar e para guardar no pedido.
    public static string Bonito(Acao a, string falado)
    {
        if (a.Tipo == "app" || a.Tipo == "projeto") return a.Alvo; if (a.Tipo == "site-sem-app") return a.Alvo.Split('|').Last();
        if (a.Tipo == "site") { var h = Habilidades.Todas.FirstOrDefault(t => t.faz == "site" && t.alvo == a.Alvo); return h != null ? Regex.Replace(h.id, "^site ", "") : a.Alvo; }
        return a.Alvo == "" ? falado : a.Alvo;
    }
}
