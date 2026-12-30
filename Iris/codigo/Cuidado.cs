// Cuidado (23/12/2026): a Íris saiu de uma conta do Chrome sozinha. A lista antiga só conhecia “sair da conta” escrito por extenso.
// Agora todo clique, tecla e texto passa por aqui, venha da tarefa sozinha, da voz ou da IA. O que é grave só acontece com o “sim” da pessoa:
// contas, instalar e desinstalar, segurança do computador, comandos no terminal, e tudo em e-mail que não seja abrir e ler. Sem resposta, não faz.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Automation;

public static class Cuidado
{
    const string Conta = "conta|isso mexe numa conta sua", Entra = "conta|isso usa uma conta sua para entrar", Programa = "programa|isso instala, atualiza ou remove um programa", Seguranca = "seguranca|isso mexe na segurança ou nos ajustes do computador", Apaga = "apagar|isso pode apagar algo de vez", Comando = "comando|isso roda um comando no computador", LinkEmail = "email|é um link que veio num e-mail", Anexo = "email|é um arquivo que veio num e-mail", NoEmail = "email|em e-mail eu só abro e leio sem perguntar";

    static readonly Regex SaiInocente = new Regex(@"^sair (?:d[ao] )?(?:tela cheia|tela inteira|modo|visualizacao|apresentacao|mini ?player|picture|edicao|zoom|video|pesquisa|busca|selecao)\b");
    static readonly Regex DeConta = new Regex(@"^(?:sair|saia|sair e .+|sair d[aeo] .+|log ?out|log ?off|sign ?out(?: .+)?|desconectar(?:-se)?(?: .+)?|disconnect(?: .+)?|desvincular(?: .+)?|desassociar .+|encerrar (?:a |minha )?(?:sessao|sessoes|conta).*|terminar (?:a )?sessao|finalizar (?:a )?sessao)$|\b(?:sair d[ae] (?:sua |minha |todas as |uma |esta )?contas?|(?:remover|excluir|apagar|deletar|encerrar|desativar|cancelar|esquecer|trocar(?: de)?|mudar(?: de)?|alternar|adicionar|vincular|criar) (?:a |o |uma |um |outra |outro |minha |meu |sua |seu |esta |este |essa |esse |de )*(?:contas?|perfil|perfis|assinatura|inscricao|usuario)|usar outra conta|(?:remove|delete|switch|add|close|deactivate|forget|use another) (?:this |your |an |another )?(?:accounts?|profile|user)|(?:desativar|pausar|parar) (?:a )?sincronizacao|turn off sync|(?:alterar|mudar|trocar|redefinir|change|reset) (?:a |minha |sua |your )?(?:senha|password)|cancel subscription|unsubscribe|sign out|log out)\b");
    static readonly Regex DeEntrar = new Regex(@"\b(?:(?:entrar|continuar|fazer login|cadastrar|inscrever|login|sign ?in|sign ?up|log ?in|continue) (?:-se )?(?:com|usando|como|with|using|as) .+)"), EntrarSo = new Regex(@"^(?:entrar|login|log ?in|sign ?in|fazer login|acessar conta|acessar minha conta|iniciar sessao)$"), PediuEntrar = new Regex(@"\b(?:entr(?:a|e|ar|o)|log(?:a|ar|in)|logue|acess\w+|conta|sessao)\b");
    static readonly Regex DePrograma = new Regex(@"\b(?:(?:re|des)?instal(?:ar|e|a)|(?:un|re)?install|usar no chrome|adicionar (?:a |uma )?extensao|remover (?:do chrome|d[oe] edge|extensao|aplicativo|programa|app)|add (?:to chrome|extension)|remove (?:from chrome|extension|app)|executar assim mesmo|run anyway|manter mesmo assim|keep anyway|atualizar (?:agora|e reiniciar|e desligar|o windows|driver\w*)|update now|update and restart|reiniciar agora|restart now)\b");
    static readonly Regex DeSeguranca = new Regex(@"\b(?:redefinir (?:este pc|o pc|configurac\w+|o windows|tudo)|restaurar (?:o sistema|padro\w+|configurac\w+ (?:originais|de fabrica|padrao))|reset (?:this pc|settings)|formatar|factory reset|limpar (?:dados|historico|tudo|navegacao)|clear (?:browsing )?data|(?:desativar|desligar|desabilitar|pausar|turn off|disable) (?:a |o |as |os )?(?:proteca\w*|firewall|antivirus|seguranca|verificacao|bloquei\w+|smartscreen|windows defender|defender|controle de conta\w*|autenticac\w+|atualizacoes)|(?:adicionar|incluir) (?:uma )?exclusao|permitir no dispositivo|allow on device|(?:prosseguir|continuar|ir) (?:mesmo assim|para .+ \(?nao seguro)|proceed anyway|executar como administrador|run as administrator|conceder (?:acesso|permiss\w+)|confiar (?:neste|em)|modo de desenvolvedor)\b");
    static readonly Regex Generico = new Regex(@"^(?:ok|sim|yes|continuar|continue|avancar|next|proximo|seguinte|confirmar|confirm|concluir|prosseguir|proceed|aceitar|eu aceito|aceito|i agree|accept|aplicar|apply|finalizar|finish|entendi|feito|done|permitir|allow|remover|remove|excluir|delete|sim .{1,25}|yes .{1,25}|executar|run)$");
    static readonly Regex TextoConta = new Regex(@"\b(?:sair (?:d[aeo]s? )(?:sua |esta |todas as |uma |minha )?(?:contas?|chrome|perfil|google|sessao)|desconectad[oa]s?|desconectar|encerrar (?:a |sua )?(?:sessao|conta)|(?:remover|excluir|encerrar|desativar) (?:a |esta |essa |sua |uma |o |este )*(?:conta|perfil)|sign(?:ed)? out|log(?:ged)? out|(?:remove|delete) (?:this |your )?(?:account|profile)|desativar a sincronizacao)\b");
    static readonly Regex TextoPrograma = new Regex(@"\b(?:(?:des)?instalar|(?:des)?instalacao|instalador|(?:un)?install(?:er|ation)?|setup|fazer alteracoes (?:neste|no seu|em seu) (?:dispositivo|computador)|adicionar .{1,40} ao chrome)\b"), TextoApaga = new Regex(@"\b(?:permanentemente|definitivamente|permanently|(?:sera|serao|ser) (?:excluid|apagad|removid|perdid)\w+|nao (?:pode|podera|podem) ser desfeit\w+|cannot be undone|deseja (?:mesmo |realmente )?(?:excluir|apagar|remover))\b"), TextoSeguranca = new Regex(@"\b(?:firewall|antivirus|controle de conta de usuario|user account control|protecao em tempo real|redefinir (?:este pc|configurac\w+)|formatar)\b");
    static readonly Regex Instalador = new Regex(@"\b(?:instala(?:cao|dor|r|ndo)|desinstala\w*|assistente (?:de|para) \w+|setup|installer|install|uninstall\w*|controle de conta de usuario|user account control)\b"), JanelaSegura = new Regex(@"^(?:seguranca do windows|windows security|firewall|editor do registro|registry editor|controle de conta)");
    static readonly Regex Email = new Regex(@"\b(?:gmail|outlook|hotmail|caixa de entrada|inbox|yahoo mail|proton ?mail|thunderbird|roundcube|zimbra|webmail)\b|^(?:e-?mail|mail)\b"), NaoEmail = new Regex(@"\b(?:youtube|pesquisa google|google search|documentos google|planilhas google)\b");
    static readonly Regex DoCorreio = new Regex(@"^https?://(?:mail\.google\.com|(?:[a-z0-9-]+\.)*outlook\.(?:live\.com|office\.com|office365\.com|com)|mail\.yahoo\.com|mail\.proton\.me)(?:[/?#:]|$)", RegexOptions.IgnoreCase), Arquivo = new Regex(@"\.(?:exe|msi|bat|cmd|ps1|vbs|js|jar|scr|com|lnk|reg|hta|iso|img|apk|zip|rar|7z|pdf|docx?|docm|xlsx?|xlsm|pptx?|html?|txt|csv|png|jpe?g)\b", RegexOptions.IgnoreCase);
    static readonly Regex Le = new Regex(@"^(?:voltar|back|avancar|atualizar|recarregar|refresh|reload|minimizar|maximizar|restaurar|fechar|close|nova guia|caixa de entrada|inbox|principal|primary|promocoes|promotions|social|atualizacoes|updates|foruns|forums|com estrela|starred|adiados|snoozed|importantes?|enviad[oa]s|sent|rascunhos|drafts|todos os e-?mails|all mail|spam|lixo eletronico|lixeira|trash|marcadores|categorias|pastas|folders|destaques|outros|focused|other|pesquis\w+|search|buscar|mais antig\w+|mais recent\w+|older|newer|proxim[oa]|anterior|next|previous|mostrar \w+|exibir (?:mensagem|conteudo|detalhes|tudo)|show \w+|expandir\b|recolher\b|expand\b|collapse\b|menu principal|main menu|mais|more|menos|less|rolar|zoom|ampliar|reduzir)\b.{0,40}$");

    static string L(string s) { return Regex.Replace(Cerebro.Limpa(s ?? ""), @"\s+", " ").Trim(); }
    public static bool EhEmail(string janela) { string j = L(janela); return Email.IsMatch(j) && !NaoEmail.IsMatch(j); }

    // "" = pode. Senão "tipo|por quê". perto = o que está escrito em volta do botão (só para OK, Sim, Continuar…); pedido = o que a pessoa mandou fazer.
    public static string Motivo(string nome, string tipo, string url, string janela, string perto, string pedido)
    {
        string n = L(nome), j = L(janela), p = L(perto), t = tipo ?? ""; int palavras = n == "" ? 0 : n.Split(' ').Length; bool escreve = t == "campo de texto" || t == "caixa de escolha" || t == "documento";
        if (EhEmail(janela)) { string e = DeEmail(n, nome ?? "", t, url ?? ""); if (e != "") return e; if (!t.StartsWith("botão") && !t.Contains("menu")) return ""; } // assunto de mensagem não é botão
        if (escreve || n == "" || t == "video") return ""; bool curto = palavras <= 7 && n.Length <= 80; if (!curto && t != "botão" && !t.Contains("menu")) return ""; // título de notícia ou de vídeo não é botão
        if (!SaiInocente.IsMatch(n) && DeConta.IsMatch(n)) return Conta; if (DeEntrar.IsMatch(n) && t != "texto") return Entra; if (EntrarSo.IsMatch(n) && !PediuEntrar.IsMatch(L(pedido))) return Entra;
        if (DePrograma.IsMatch(n)) return Programa; if (DeSeguranca.IsMatch(n)) return Seguranca; if ((t == "caixa de marcar" || t == "botão") && JanelaSegura.IsMatch(j) && !Regex.IsMatch(n, "^(?:voltar|fechar|minimizar|maximizar|restaurar|abrir navegacao|back|close|menu)")) return Seguranca;
        if (Regex.IsMatch(n, @"^(?:obter|get|comprar)$") && Regex.IsMatch(j, @"\bmicrosoft store\b")) return Programa;
        if (Generico.IsMatch(n)) { if (Instalador.IsMatch(j)) return Programa; if (TextoConta.IsMatch(p) || TextoConta.IsMatch(j)) return Conta; if (TextoPrograma.IsMatch(p)) return Programa; if (TextoSeguranca.IsMatch(p) || TextoSeguranca.IsMatch(j)) return Seguranca; if (TextoApaga.IsMatch(p)) return Apaga; }
        return "";
    }
    // Em e-mail: abrir, ler, procurar e trocar de pasta. O resto (link, anexo, responder, enviar, apagar, imagem) pergunta.
    static string DeEmail(string n, string cru, string t, string url)
    {
        if (Regex.IsMatch(url, "^(?:https?|mailto|ftp|file|data|javascript|ms-[a-z-]+):", RegexOptions.IgnoreCase) && !DoCorreio.IsMatch(url)) return LinkEmail; if (t == "campo de texto" || t == "caixa de escolha" || t.StartsWith("aba") || t == "barra de rolagem") return "";
        bool lista = Regex.IsMatch(t, "^(?:item|célula|elemento)"); // a linha da mensagem na caixa de entrada: abrir pode
        if (Regex.IsMatch(n, @"\b(?:anexos?|attachments?|baixar|download|salvar no drive|add to drive)\b") && !lista || Arquivo.IsMatch(cru) && !lista) return Anexo; if (Le.IsMatch(n)) return "";
        if (t == "imagem") return LinkEmail; if (t.StartsWith("botão") || t.Contains("menu") || t == "caixa de marcar" || t == "opção") return NoEmail; if (Regex.IsMatch(n, @"^(?:enviar|send|responder|reply|encaminhar|forward|escrever|compose|excluir|delete|arquivar|archive|cancelar inscricao|unsubscribe)\b")) return NoEmail; return "";
    }
    public static string Perto(Olhar o, Marca m)
    {
        if (o == null) return ""; bool aviso = o.AvisoDe != "" || o.R.Width < 900 && o.R.Height < 640; var c = m == null || aviso ? o.R : new System.Drawing.Rectangle(m.R.X - 420, m.R.Y - 320, m.R.Width + 840, m.R.Height + 380);
        return o.Titulo + " . " + string.Join(" . ", o.Marcas.Where(x => x != m && x.Nome != "" && c.IntersectsWith(x.R) && !x.Tipo.StartsWith("aba")).Take(60).Select(x => x.Nome.Length > 300 ? x.Nome.Substring(0, 300) : x.Nome));
    }
    public static string Tecla(string combo, string foco, string tipoFoco, string url, string janela, string perto, string pedido)
    {
        string k = (combo ?? "").ToLowerInvariant().Replace(" ", ""); bool campo = tipoFoco == "campo de texto" || tipoFoco == "caixa de escolha";
        if (Regex.IsMatch(k, @"^ctrl\+shift\+(?:delete|del)$")) return Seguranca; if (Regex.IsMatch(k, @"(^|\+)shift\+(?:delete|del)$")) return Apaga; if (k == "ctrl+shift+q") return Conta;
        if (EhEmail(janela)) { if (Regex.IsMatch(k, @"^(?:ctrl|win)\+(?:enter|return)$")) return NoEmail; if (!campo && Regex.IsMatch(k, @"^(?:shift\+)?(?:[acdefilmprstvxyz0-9#!+=\-\[\]{}]|delete|del|backspace)$")) return NoEmail; }
        if (Regex.IsMatch(k, "^(?:enter|return|espaco|space)$") && !campo && tipoFoco != "documento") return Motivo(foco, tipoFoco, url, janela, perto, pedido); return "";
    }
    static bool Terminal(string classe, string programa, string janela, string foco)
    {
        return Regex.IsMatch(classe ?? "", "^(?:ConsoleWindowClass|CASCADIA_HOSTING_WINDOW_CLASS|RegEdit_RegEdit)$") || Regex.IsMatch(programa ?? "", @"^(?:powershell|pwsh|cmd|windowsterminal|openconsole|regedit|wsl|bash|mintty)$", RegexOptions.IgnoreCase) || (classe == "#32770" && Regex.IsMatch(L(janela), "^(?:executar|run)$")) || Regex.IsMatch(L(foco), @"^terminal\b|\bterminal \d");
    }
    public static string Texto(string classe, string programa, string janela, string foco) { return Terminal(classe, programa, janela, foco) ? Comando : ""; }

    // ---------- a licença ----------
    static readonly Dictionary<string, DateTime> livres = new Dictionary<string, DateTime>(); public static volatile bool Agora; // está esperando um sim para algo grave: só vale um sim claro
    static string Chave(string motivo, string nome) { return motivo.Split('|')[0] + "|" + L(nome); }
    public static void Libera(string motivo, string nome) { lock (livres) livres[Chave(motivo, nome)] = DateTime.Now.AddSeconds(15); }
    static bool Livre(string motivo, string nome) { lock (livres) { DateTime d; string k = Chave(motivo, nome); if (!livres.TryGetValue(k, out d)) return false; livres.Remove(k); return d > DateTime.Now; } } // vale uma vez
    public static readonly Regex SimClaro = new Regex(@"^(?:iris )?(?:(?:sim|pode|autorizo|confirmo|autorizado|pode sim|sim pode|pode ir|pode fazer)(?: (?:clicar|entrar|sair|instalar|desinstalar|abrir|enviar|baixar|apagar|remover|rodar|atualizar))?)(?: iris)?$");
    public static string Frase(string motivo, string nome, string verbo) { return "Posso " + verbo + (string.IsNullOrEmpty(nome) ? "" : " “" + (nome.Length > 70 ? nome.Substring(0, 69) + "…" : nome) + "”") + "? Cuidado: " + motivo.Split('|')[1] + "."; }
    public static bool Pede(string motivo, string nome, string verbo)
    {
        var app = System.Windows.Application.Current; if (app != null && app.Dispatcher.CheckAccess()) return false; // na linha da tela não dá para esperar a resposta: não faz
        bool sim = false; Agora = true; try { sim = Agente.Licenca(Frase(motivo, nome, verbo)); } catch (Exception) { } finally { Agora = false; } Diario((sim ? "autorizado: " : "NÃO autorizado: ") + motivo.Split('|')[0]); return sim;
    }

    // Prova: cada linha é o que se espera (“-” = pode sem perguntar), nome, tipo, endereço, janela, texto em volta, pedido. Com tipo “tecla:enter” prova a tecla.
    public static string Prova(string arquivo)
    {
        var sb = new StringBuilder(); int bom = 0, mau = 0;
        foreach (string ln in File.ReadAllLines(arquivo, Encoding.UTF8).Where(x => x.Contains("\t")))
        {
            var p = (ln + "\t\t\t\t\t\t").Split('\t'); string r = p[2].StartsWith("tecla:") ? Tecla(p[2].Substring(6), p[1], p[3] == "" ? "botão" : p[3], "", p[4], p[5], p[6]) : p[2] == "escreve" ? Texto("", p[3], p[4], p[1]) : Motivo(p[1], p[2], p[3], p[4], p[5], p[6]); string q = r == "" ? "-" : r.Split('|')[0];
            if (q == p[0]) bom++; else { mau++; sb.AppendLine("ERRO\tesperava " + p[0] + ", deu " + q + "\t" + ln); }
        }
        foreach (var x in new[] { "sim|s", "pode|s", "sim, pode|s", "pode clicar|s", "autorizo|s", "iris, pode|s", "ok|n", "isso|n", "beleza|n", "claro|n", "sim eu acho que sim|n", "pode ser|n", "não|n", "fecha|n" }) { bool d = SimClaro.IsMatch(Regex.Replace(Cerebro.Limpa(x.Split('|')[0]), "[,.!]", "")); if (d == x.EndsWith("s")) bom++; else { mau++; sb.AppendLine("ERRO\tsim claro: " + x); } }
        Libera(Conta, "Sair"); bool um = Livre(Conta, "Sair"), dois = Livre(Conta, "Sair"); if (um && !dois) bom++; else { mau++; sb.AppendLine("ERRO\ta licença vale uma vez só"); }
        Func<string, bool> guardaQ = x => SemTexto(x, "Gmail").Contains("segredo"); if (!guardaQ("digitar “segredo” [3] campo de texto “Nome”") && !SemTexto("digitar “segredo” [3] campo", "Bloco").Contains("segredo")) bom++; else { mau++; sb.AppendLine("ERRO\tdiário guardou o texto digitado"); }
        return "TOTAL: " + bom + " certas, " + mau + " erradas\r\n" + sb;
    }

    // ---------- a última porta: logo antes de o mouse ou o teclado mexerem, pelo que está mesmo ali ----------
    public const string Negado = "Não fiz: isso precisa do seu sim";
    static string TituloDe(IntPtr h) { var s = new StringBuilder(400); GetWindowText(h, s, 400); return s.ToString(); }
    static string ClasseDe(IntPtr h) { var s = new StringBuilder(200); GetClassName(h, s, 200); return s.ToString(); }
    static string ProgramaDe(IntPtr h) { try { uint p; GetWindowThreadProcessId(h, out p); return System.Diagnostics.Process.GetProcessById((int)p).ProcessName; } catch (Exception) { return ""; } }
    static bool Minha(IntPtr h) { uint p; GetWindowThreadProcessId(h, out p); return p == (uint)System.Diagnostics.Process.GetCurrentProcess().Id; }
    static string UrlDe(AutomationElement e, ref string nome, ref string tipo)
    {
        for (int i = 0; e != null && i < 5; i++)
        {
            var c = e.Current; if (c.ControlType == ControlType.Hyperlink) { object v; string u = e.TryGetCurrentPattern(ValuePattern.Pattern, out v) ? ((ValuePattern)v).Current.Value ?? "" : ""; if (nome == "") nome = c.Name ?? ""; if (u != "") return u; }
            if (c.ControlType == ControlType.Button || c.ControlType == ControlType.MenuItem || c.ControlType == ControlType.SplitButton) { if (i > 0 || nome == "") { nome = c.Name ?? ""; tipo = "botão"; } return ""; }
            if (c.ControlType == ControlType.Document || c.ControlType == ControlType.Window) return ""; e = TreeWalker.ControlViewWalker.GetParent(e);
        }
        return "";
    }
    public static bool Clique(string nome, string tipo, AutomationElement e, IntPtr janela)
    {
        if (janela == IntPtr.Zero) janela = GetForegroundWindow(); if (Minha(janela)) return true; string titulo = TituloDe(janela), n = nome ?? "", t = tipo ?? "", url = ""; bool viu = e != null; try { url = UrlDe(e, ref n, ref t); } catch (Exception) { viu = false; }
        string m = Motivo(n, t, url, titulo, "", ""); if (m == "" && n != (nome ?? "")) m = Motivo(nome, tipo, url, titulo, "", ""); if (m == Entra && !DeEntrar.IsMatch(L(n))) m = ""; /* “Entrar” sozinho já foi conferido lá em cima, com o pedido */ if (m == "" && !viu && EhEmail(titulo)) m = LinkEmail;
        if (m == "" || Livre(m, nome) || Livre(m, n)) return true; return Pede(m, n, "clicar em");
    }
    public static bool Ponto(int x, int y)
    {
        IntPtr w = GetAncestor(WindowFromPoint(new PONTO { X = x, Y = y }), 2); if (w == IntPtr.Zero || Minha(w)) return true; AutomationElement e = null; string nome = "", tipo = "botão";
        try { e = AutomationElement.FromPoint(new System.Windows.Point(x, y)); var c = e.Current; nome = c.Name ?? ""; if (c.ControlType == ControlType.Edit) tipo = "campo de texto"; else if (c.ControlType == ControlType.Document) tipo = "documento"; else if (c.ControlType == ControlType.Text) tipo = "texto"; else if (c.ControlType == ControlType.Image) tipo = "imagem"; else if (c.ControlType != ControlType.Button) tipo = "elemento"; } catch (Exception) { }
        return Clique(nome, tipo, e, w);
    }
    public static bool Aperta(string combo)
    {
        string k = (combo ?? "").ToLowerInvariant().Replace(" ", ""); IntPtr h = GetForegroundWindow(); if (h == IntPtr.Zero || Minha(h)) return true; string titulo = TituloDe(h); bool mail = EhEmail(titulo); if (!mail && !Regex.IsMatch(k, "^(?:enter|return|espaco|space)$") && Tecla(k, "", "", "", titulo, "", "") == "") return true;
        string nome = "", tipo = "", url = ""; try { var f = AutomationElement.FocusedElement; if (f != null) { var c = f.Current; nome = c.Name ?? ""; tipo = c.ControlType == ControlType.Edit ? "campo de texto" : c.ControlType == ControlType.ComboBox ? "caixa de escolha" : c.ControlType == ControlType.Document ? "documento" : c.ControlType == ControlType.Button ? "botão" : c.ControlType == ControlType.Hyperlink ? "link" : "elemento"; url = UrlDe(f, ref nome, ref tipo); } } catch (Exception) { }
        string m = Regex.IsMatch(k, @"(^|\+)(?:enter|return)$") ? Texto(ClasseDe(h), ProgramaDe(h), titulo, nome) : ""; if (m == "") m = Tecla(k, nome, tipo, url, titulo, "", ""); if (m == Entra && !DeEntrar.IsMatch(L(nome))) m = ""; if (m == "" || Livre(m, nome) || Livre(m, k)) return true; return Pede(m, nome != "" && Regex.IsMatch(k, "^(?:enter|return|espaco|space)$") ? nome : combo, "apertar");
    }
    public static bool Escreve(string texto)
    {
        IntPtr h = GetForegroundWindow(); if (h == IntPtr.Zero || Minha(h) || string.IsNullOrEmpty(texto)) return true; string foco = ""; try { var f = AutomationElement.FocusedElement; if (f != null) foco = f.Current.Name ?? ""; } catch (Exception) { }
        string m = Texto(ClasseDe(h), ProgramaDe(h), TituloDe(h), foco); return m == "" || Livre(m, texto) || Pede(m, texto, "escrever no terminal");
    }

    // ---------- diário: o que a tarefa sozinha clicou, para dar para saber depois. Sem o texto digitado, sem e-mail e nada em janela anônima ----------
    static readonly object trava = new object();
    public static string SemTexto(string linha, string janela) { string s = Regex.Replace(linha ?? "", "digitar “[^”]*”", "digitar (texto não guardado)"); s = Regex.Replace(s, "agora vale “[^”]*”", "mudou de valor"); return EhEmail(janela) ? Regex.Replace(s, "“[^”]*”", "“…”") : s; }
    public static void Diario(string linha)
    {
        if (Vida.Privado || Environment.GetEnvironmentVariable("IRIS_SEM_CADERNO") == "1") return;
        try { lock (trava) { string a = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "o-que-fiz.txt"); if (File.Exists(a) && new FileInfo(a).Length > 300000) { var l = File.ReadAllLines(a, Encoding.UTF8); File.WriteAllLines(a, l.Skip(l.Length / 2), Encoding.UTF8); } File.AppendAllText(a, DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss") + " | " + linha.Replace('\n', ' ').Replace('\r', ' ') + Environment.NewLine, Encoding.UTF8); } } catch (Exception) { }
    }

    struct PONTO { public int X, Y; }
    [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow(); [DllImport("user32.dll")] static extern IntPtr WindowFromPoint(PONTO p); [DllImport("user32.dll")] static extern IntPtr GetAncestor(IntPtr h, uint f);
    [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr h, out uint p); [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetWindowText(IntPtr h, StringBuilder s, int n); [DllImport("user32.dll", CharSet = CharSet.Unicode)] static extern int GetClassName(IntPtr h, StringBuilder s, int n);
}
