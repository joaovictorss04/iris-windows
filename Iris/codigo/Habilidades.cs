// As habilidades ficam em habilidades.json: dá para acrescentar ou mudar sem mexer no programa.
// O arquivo só escolhe entre ações que a Íris já conhece; ele não consegue mandar rodar um comando qualquer.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

public class Habilidade { public string id { get; set; } public string grupo { get; set; } public string oque { get; set; } public string faz { get; set; } public string alvo { get; set; } public int num { get; set; } public List<string> diz { get; set; } }

public static class Habilidades
{
    static readonly HashSet<string> Conhecidas = new HashSet<string>("email-conectar|email-desconectar|email-avisos|email-novos|email-ler|email-resumo|email-procura|email-responder|email-lido|email-arquivar|email-apagar|dividir|sessao-on|tarefa|tarefa-status|lousa|video|tela-ver|tela-mostra|tela-clicar|tela-arrastar|tela-digitar|painel|painel-fecha|galaxia|galaxia-auto-on|galaxia-auto-off|estudar|cursos|blender|pular-auto-on|pular-auto-off|whatsapp-conversa|app|site|config|pasta|fala|ajuda|tempo|hora|data|resumo|janelas|videos|descanso|agua|print|bloquear|pausar|tocar|proxima|anterior|mudo|volume|volume-passo|foco|foco-fim|spotify|internet|rede|ip|computador|disco|limpeza|lixeira|lixeira-ver|organizar|organizar-desfaz|mesa|minimizar|maximizar|esquerda|direita|fechar-atual|fechar-tudo|desligar|reiniciar|suspender|sair|desligar-cancela|lembretes|prateleira-limpa|clicar|pular-anuncio|spotify-top|canal-nao|canal-gosto|canal-esquece|canal-lista|site-sem-app|seguir-off|seguir-on|memoria-guarda|memoria-lista|memoria-esquece|memoria-apaga|memoria-conversas|memoria-procura|memoria-off|memoria-on|tempo-papo|nav|youtube-busca|previsao|achar|escrever|mensagem|email|brilho|wifi-on|wifi-off|reuniao-on|reuniao-off".Split('|'));
    // O que é sério pergunta sempre, mesmo que o arquivo não diga nada. Isso não dá para desligar pelo JSON.
    static readonly Dictionary<string, string> Serio = new Dictionary<string, string> { { "limpeza", "?" }, { "lixeira", "?" }, { "organizar", "?" }, { "fechar-tudo", "?" }, { "desligar", "?" }, { "reiniciar", "?" }, { "sair", "?" }, { "suspender", "Suspender o computador?" } };
    static List<Habilidade> todas; static List<KeyValuePair<HashSet<string>, Habilidade>> indice; static Dictionary<string, double> peso; static readonly object trava = new object();
    static readonly HashSet<string> Enche = new HashSet<string>("a|o|as|os|um|uma|de|da|do|das|dos|em|no|na|nos|nas|pra|para|pro|por|favor|me|mim|eu|meu|minha|meus|minhas|que|e|eh|voce|pode|poderia|consegue|quero|queria|preciso|ai|aqui|la|iris|oi|ei|agora|ta|esta|to|estou|so|gente|entao|olha|bem|ja|da|se|com|ver|nossa|ali".Split('|'));
    static readonly Dictionary<string, string> Raiz = Junta("abre|abra|abrir|entra|entre|entrar|acessa|acesse|acessar|vai|va|ir=abre", "mostra|mostre|mostrar|exibe|veja=mostra", "limpa|limpe|limpar|limpada|limpeza|faxina=limpa", "organiza|organize|organizar|arruma|arrume|arrumar|arrumada|organizada|ajeita=organiza", "esvazia|esvazie|esvaziar=esvazia", "desliga|desligue|desligar=desliga", "reinicia|reinicie|reiniciar=reinicia", "minimiza|minimize|minimizar=minimiza", "maximiza|maximize|maximizar=maximiza", "fecha|feche|fechar=fecha", "muda|mude|mudar|troca|troque|trocar|altera|alterar=muda", "configura|configurar|configuracao|configuracoes|ajuste|ajustes=configura", "mede|meca|medir|testa|teste|testar=mede", "rapida|rapido=rapida", "lenta|lento|devagar=lenta", "computador|pc|maquina|micro=computador", "verifica|verifique|verificar|checa|checar|confere|conferir|analisa=confere", "conexao|conectado|conectada|rede=rede", "conta|conte|contar=conta");
    static Dictionary<string, string> Junta(params string[] l) { var d = new Dictionary<string, string>(); foreach (string x in l) { var p = x.Split('='); foreach (string y in p[0].Split('|')) d[y] = p[1]; } return d; }

    public static List<Habilidade> Todas
    {
        get
        {
            lock (trava)
            {
                if (todas != null) return todas; var l = new List<Habilidade>(); indice = new List<KeyValuePair<HashSet<string>, Habilidade>>(); peso = new Dictionary<string, double>(); string f = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "habilidades.json");
                try { if (File.Exists(f)) l = new JavaScriptSerializer { MaxJsonLength = 20000000 }.Deserialize<List<Habilidade>>(File.ReadAllText(f, Encoding.UTF8)).Where(h => h != null && h.id != null && h.diz != null && Serve(h)).ToList(); } catch (Exception) { l = new List<Habilidade>(); }
                foreach (var h in l) foreach (string x in h.diz) { var p = Palavras(x); if (p.Count == 0) continue; indice.Add(new KeyValuePair<HashSet<string>, Habilidade>(p, h)); foreach (string w in p) { double n; peso.TryGetValue(w, out n); peso[w] = n + 1; } }
                foreach (string w in peso.Keys.ToList()) peso[w] = Math.Log(1 + indice.Count / peso[w]); return todas = l;
            }
        }
    }
    static bool Serve(Habilidade h) { if (!Conhecidas.Contains(h.faz)) return false; if (h.faz == "config") return Regex.IsMatch(h.alvo ?? "", "^ms-settings:[a-z0-9-]*$"); if (h.faz == "site") return Regex.IsMatch(h.alvo ?? "", @"^[a-z0-9.-]+\.[a-z]{2,}(/[\w./?=&%-]*)?$"); if (h.faz == "app" || h.faz == "fala") return !string.IsNullOrEmpty(h.alvo); return true; }
    static HashSet<string> Palavras(string s) { var r = new HashSet<string>(); foreach (string p in Cerebro.Limpa(s).Split(' ')) { if (p == "" || Enche.Contains(p)) continue; string q; r.Add(Raiz.TryGetValue(p, out q) ? q : p.Length > 4 && p.EndsWith("s") ? p.Substring(0, p.Length - 1) : p); } if (r.Count == 0 && Cerebro.Limpa(s) != "") r.Add("=" + Cerebro.Limpa(s)); return r; }
    static double P(string w) { double v; return peso.TryGetValue(w, out v) ? v : 6; }

    static Acao Vira(Habilidade h) { string q; Serio.TryGetValue(h.faz, out q); if (h.faz == "videos" && !Cerebro.Dados.PodeVerYoutube) q = "Posso ver seu histórico do YouTube no Chrome?"; return new Acao { Tipo = h.faz, Alvo = h.alvo ?? "", Num = h.num, Pergunta = q }; }
    public static Acao PorId(string id) { var h = Todas.FirstOrDefault(x => x.id == id); return h == null ? null : Vira(h); }
    // Igual: as mesmas palavras que importam, em qualquer ordem. Parecida: quase todas, pesando mais as raras, e sem empate.
    public static Acao Igual(string frase) { var l = Todas; var f = Palavras(frase); if (f.Count == 0) return null; foreach (var i in indice) if (i.Key.SetEquals(f)) return Vira(i.Value); return null; }
    public static Acao Parecida(string frase)
    {
        var l = Todas; var f = Palavras(frase); if (f.Count < 2) return null; double meu = f.Sum(x => P(x)), um = 0, dois = 0; Habilidade qual = null;
        foreach (var i in indice) { double c = i.Key.Where(f.Contains).Sum(x => P(x)); if (c == 0 || f.Contains("nao") != i.Key.Contains("nao")) continue; double n = 2 * c / (meu + i.Key.Sum(x => P(x))); if (n > um) { if (qual != null && qual != i.Value) dois = um; um = n; qual = i.Value; } else if (n > dois && i.Value != qual) dois = n; }
        return um >= .8 && um - dois >= .06 ? Vira(qual) : null;
    }
    public static string Cardapio() { return string.Join("; ", Todas.Where(h => h.grupo != "Conversa" && h.faz != "site" && h.faz != "tempo" && h.faz != "resumo").Select(h => h.id)); }
    public static string Resumo() { return "Sei fazer " + Todas.Count + " coisas: mostrar e fechar janelas, abrir programas e sites, medir a internet, limpar o computador, organizar pastas, lembrar do que você agenda, cuidar do som e da música, sugerir vídeos. É só falar do seu jeito."; }
}

// O caderno das frases novas: o que a lista fixa não conhecia e o que aconteceu depois. Serve para virar habilidade.
// Só texto, só neste PC, em frases-novas.txt ao lado do programa. Áudio nunca vai para o disco.
public static class Caderno
{
    static readonly object trava = new object();
    public static string Arquivo { get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "frases-novas.txt"); } }
    public static void Anota(string frase, string oque)
    {
        if (Vida.Privado || Environment.GetEnvironmentVariable("IRIS_SEM_CADERNO") == "1" || string.IsNullOrWhiteSpace(frase)) return;
        try { lock (trava) File.AppendAllText(Arquivo, DateTime.Now.ToString("dd/MM/yyyy HH:mm") + " | " + Linha(frase) + " | " + Linha(oque) + "\r\n", new UTF8Encoding(false)); } catch (Exception) { }
    }
    static string Linha(string s) { s = Regex.Replace(s ?? "", @"[\r\n|]+", " ").Trim(); return s.Length > 300 ? s.Substring(0, 300) + "…" : s; }
}
