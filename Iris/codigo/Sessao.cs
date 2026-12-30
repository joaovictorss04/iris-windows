// Sessão de voz e as novas mãos e olhos da Íris na janela (20/12/2026).
// Sessão de voz: depois de chamada (pelo nome ou Ctrl+Alt+G), ela continua ouvindo sem precisar do nome de novo, como numa conversa,
// e ouve sem buracos: a próxima escuta começa assim que a anterior entrega o texto, mesmo enquanto ela ainda está fazendo o pedido.
// Logo depois de chamada mostra "Ouvindo — fale sem dizer Íris"; depois de cada pedido volta ao normal e só acende quando ele fala de novo. Termina na hora com “encerra”, “tchau”, “pausa a escuta”, Ctrl+Alt+G, Esc duas vezes,
// ou depois de 2 minutos sem falar com ela. Fala para outro assistente (Skydive, ChatGPT, Alexa...) e fala de fundo (bem mais baixa que a dele) são ignoradas.
// Ações delicadas continuam pedindo "pode": a resposta pode ser falada.
using System;
using System.Diagnostics;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Threading;

public partial class Iris
{
    bool sessao; int sessaoN; DateTime sessaoUltima; long pedeEm; public static int SessaoSegundos = 120; static readonly int Calado = int.Parse(Environment.GetEnvironmentVariable("IRIS_TESTE_CALADO") ?? "120"); // depois disso sem pedido, só atende pedido claro
    static readonly Regex Termina = new Regex(@"^(encerra|encerrar|encerre|termina|terminar|finaliza)( a| essa)? (conversa|sessao|escuta)$|^(pode )?(parar|para) de (me )?ouvir$|^(pausa|pausar|pause) (a escuta|o microfone|de ouvir)$|^(desliga|fecha) o microfone$|^fica quieta$|^silencio$");

    // ---------- começo: chamado do Janela.Segue ----------
    async void Sessao()
    {
        if (sessao || Cerebro.Dados.SemConversaContinua || Reuniao) return; sessao = true; int meu = ++sessaoN; sessaoUltima = DateTime.Now; Chamado.Pausa(); Controle.Liga(); Voz.Anota("sessao: começou");
        string fim = null; int minha = -1; bool primeira = false; // a sessão começa depois do primeiro pedido: daí em diante ela fica normal e só acende "Ouvindo" quando ele fala
        try
        {
            while (sessao && meu == sessaoN)
            {
                if (telas != null || descanso != null || Reuniao) { fim = "outra tela"; break; }
                if (escutando) { await Task.Delay(120); continue; } // alguma outra escuta (a de "pode/não") está com o microfone
                int e = ++escutaN; minha = e; escutando = true; nuvem.Nivel = Ouvido.Nivel; nuvem.Liga(true); Ouvido.Parcial = t => Dispatcher.BeginInvoke(new Action(delegate { if (e != escutaN) return; OuviuParte(t); if (Livre && sessao && !Tradutor.Ligada && !string.IsNullOrWhiteSpace(t)) { Aparece(); Muda("ouvindo"); } MostraOuvido(t); }));
                if (Livre && (primeira || Agente.Ativo)) { Aparece(); Muda("ouvindo"); }
                MostraOuvido(Agente.Ativo ? "Ouvindo — diga “pausa”, “para” ou corrija" : "Ouvindo — fale sem dizer Íris");
                var o = await Ouvido.Escuta(); if (e == escutaN) { escutando = false; nuvem.Liga(false); }
                if (o.Silencio || string.IsNullOrWhiteSpace(o.Texto)) SoltaSeSegurou();
                if (!sessao || meu != sessaoN) break; if (e != escutaN) continue; // alguém pegou o microfone no meio
                if (o.Erro != null) { fim = "erro"; Muda("aviso", o.Erro); break; }
                if ((DateTime.Now - sessaoUltima).TotalSeconds > Paciencia() && !Agente.Ativo && !pensando && Modo != "pedido")
                {
                    fim = "inatividade"; if (Modo == "ouvindo") Muda("repouso"); break;
                }
                if (o.Silencio || string.IsNullOrWhiteSpace(o.Texto))
                {
                    if (Modo == "ouvindo" && !primeira && !Agente.Ativo) Muda("repouso");
                    continue;
                }
                var md = Ouvido.Ultima; string porque = Atalhos.EmAula ? null : Boca.Eco(o.Texto) ? "minha própria voz" : Voz.NaoEraComigo(o.Texto, md != null ? md.Pico : 0, o.Entendeu);
                Voz.Anota("escuta: " + (md != null ? md.Resumo() : "sem medida") + (porque != null ? " ignorada: " + porque : ""));
                if (porque != null) { SoltaSeSegurou(); if (Modo == "ouvindo" && !Agente.Ativo) Muda("repouso"); Ouviu(DateTime.Now.ToString("HH:mm:ss") + " [sessão: ignorei uma fala (" + porque + ")]"); continue; }
                if (!Atalhos.EmAula && Cerebro.ParaOutraPessoa(o.Texto))
                {
                    SoltaSeSegurou();
                    if (Modo == "ouvindo" && !Agente.Ativo) Muda("repouso");
                    continue;
                }
                if ((DateTime.Now - sessaoUltima).TotalSeconds > Calado && Modo != "pedido" && !Agente.Ativo && !PedidoClaro(o.Texto)) { if (Modo == "ouvindo") Muda("repouso"); continue; } // depois de 2 minutos calado, só atende pedido claro: não se mete em conversa dos outros
                primeira = false; string l = Cerebro.Limpa(o.Texto);
                string adeus = Papo.Despedida(o.Texto); if (adeus != null && !editorRotina.Ativo && rotina == null && Modo != "pedido") { fim = "despedida"; Muda("aviso", adeus); break; }
                if (Termina.IsMatch(l) || Encerra.IsMatch(l) && !(editorRotina.Ativo && l == "pronto"))
                {
                    fim = "pediu";
                    if (Modo == "pedido") Responde(false);
                    Muda("aviso", editorRotina.Ativo ? "Descartei o rascunho." : rotina != null ? "Cancelei os próximos passos." :
                        Regex.IsMatch(l, "pausa|silencio|quieta|microfone") ? "Pausei a escuta. Diga “Íris” para voltar." : "Combinado. Se precisar, é só me chamar.");
                    break;
                }
                if (Modo == "pedido") { bool? sn = RespostaPendente(o.Texto); if (sn != null) { sessaoUltima = DateTime.Now; Responde(sn.Value); } else if (RespostaLivre(o.Texto)) sessaoUltima = DateTime.Now; continue; }
                porVoz = true; quieta = false; Pede(o.Texto, o.Plano);
                if (!quieta) sessaoUltima = DateTime.Now;
            }
        }
        finally { if (meu == sessaoN) { ParaRotina(); sessao = false; bool deOutro = escutando && escutaN != minha; if (escutando && !deOutro) { escutando = false; nuvem.Liga(false); Ouvido.Para(); } if (!deOutro) Chamado.Retoma(); /* a tela das janelas já está ouvindo: não tira o microfone dela */ Controle.Desliga(); Voz.Anota("sessao: terminou (" + (fim ?? "parou") + ")"); } }
    }
    // Mexendo com som, música ou vídeo, ele volta a pedir depois de uma música inteira: espera 10 minutos. No resto, 4.
    double Paciencia() { return SessaoSegundos != 120 ? SessaoSegundos : tocando || ultimaAcao != null && Regex.IsMatch(ultimaAcao.Tipo, "^(volume|mudo|musica|video|spotify|tocar|pausar|proxima|anterior|brilho|youtube)") ? 600 : 240; }
    bool PedidoClaro(string frase)
    {
        if (Cerebro.ChamaPeloNome(frase) || Encerra.IsMatch(Cerebro.Limpa(frase))) return true; if (ultimaAcao != null && Assunto.Segue(frase, ultimaAcao) != null) return true; if (Cerebro.NaoEComigo(frase, true)) { Decisao.Nota(frase, DateTime.Now); return false; } if (Papo.Cumprimento(frase) != null) return true; Acao a = Cerebro.Pedido(frase); return !Regex.IsMatch(a.Tipo, "^(desconhecido|nao-achei|precisa-claude|nada|fala|tempo-papo|quieta)$");
    }
    public void EncerraSessao(string porque)
    {
        ParaRotina();
        if (!sessao) return; sessao = false; sessaoN++; if (escutando) { escutando = false; escutaN++; nuvem.Liga(false); Ouvido.Para(); }
        if (Modo == "pedido") Responde(false);
        Chamado.Retoma(); Controle.Desliga(); Voz.Anota("sessao: terminou (" + porque + ")"); if (Modo == "ouvindo") Muda("repouso");
    }

    // ---------- antes do entendimento normal: controle da tarefa e da lousa ----------
    bool Rota(string frase)
    {
        string l = Regex.Replace(Cerebro.Limpa(frase), @"^(iris|ei iris|oi iris)\s+", "");
        if (Lousa.Pecas.Count > 0) { var ed = Anotar.Edita(frase, Lousa.Pecas.Select(x => x.Nome), !Agente.Ativo && (ultimaAcao != null && ultimaAcao.Tipo == "anota" || Lousa.AlgumaDesenhando)); if (ed != null) { Executa(ed); return true; } }
        if (Agente.Ativo)
        {
            if (Modo == "pedido") return false; // um "pode"/"não" vai para a pergunta
            if (Conduz(frase)) return true; if (Conducao.PerguntaAParte(frase)) { SoltaSeSegurou(); return false; } // pergunta à parte: responde sem largar a tarefa
            Acao a = Cerebro.Compreende(frase);
            if (a.Tipo == "desconhecido" || a.Tipo == "nao-achei" || a.Tipo == "precisa-claude" || Regex.IsMatch(l, @"^(nao|na verdade|errado|ta errado|e o outro|e a outra|melhor|em vez disso|ao inves)\b"))
            { Agente.Corrige(frase); Muda("aviso", "Anotei: " + frase); pensando = true; return true; }
            SoltaSeSegurou();
        }
        else if (Agente.DaParaRetomar && Conduz(frase)) return true;
        if (Lousa.AlgumaDesenhando || Lousa.MarcasDaIris > 0) { string r = LousaComando(l, false); if (r != null) { if (r != "") Muda("aviso", r); return true; } }
        return false;
    }

    // ---------- as ações novas ----------
    Acao escolhaPedido;
    string escolhaLista, escolhaPosicao; System.Collections.Generic.List<string> escolhaNomes = new System.Collections.Generic.List<string>();
    DateTime escolhaAte;
    async Task<string> Novos(Acao a)
    {
        if (a.Tipo == "email" || a.Tipo.StartsWith("email-")) { string e = await NoEmail(a); if (e != null) return e; }
        switch (a.Tipo)
        {
            case "sessao-on": Sessao(); return "Pode falar à vontade: estou ouvindo sem precisar do nome. Diga “encerra” para terminar.";
            case "agente": { LigaAgente(); string r = Agente.Inicia(a.Alvo); if (r != "") return r; tarefaPorVoz = porVoz; AbreCartao(); pensando = true; Muda("aviso", "Começando: " + a.Alvo); return ""; }
            case "tarefa-status": return Agente.Situacao();
            case "lousa": return LousaComando(a.Alvo, true) ?? "";
            case "voz-dela": Cerebro.Dados.Fala = a.Alvo; Cerebro.Salva(); if (a.Alvo == "nunca") { Boca.Cala(); return "Fico só no texto."; } if (a.Alvo == "sempre") { Boca.Diz("Combinado. Agora eu respondo falando."); return "Combinado: respondo falando. Para voltar, diga “fica muda”."; } return "Falo só durante as tarefas.";
            case "anota": return await FazAnota(a);
            case "video": return await Task.Run(() => NoVideo(a));
            case "tela-ver": { pensando = true; Muda("aviso", "Olhando a tela…"); try { return await Task.Run(() => Agente.Descreve(a.Alvo)); } finally { pensando = false; } }
            case "tela-mostra":
                {
                    var o = await Task.Run(() => Visao.Olha()); string mq, mx = Icones.Essencia(a.Alvo, out mq); var m = Visao.Acha(o, a.Alvo) ?? Visao.Acha(o, mx) ?? Icones.PeloNome(o, mx, mq).FirstOrDefault(); int mv = vez; if (m == null && Ia.Acordada) m = await Task.Run(() => { try { return Icones.PelaImagem(o, mx, () => mv != vez); } catch (Exception) { return null; } }); if (mv != vez) return ""; if (m == null) return "Não achei “" + a.Alvo + "” na janela da frente.";
                    Lousa.Destaca(o.Janela, m.R, m.Nome, "rosa", 6); return "Está ali, marcado na tela.";
                }
            case "steam-biblioteca":
            case "tela-clicar":
                {
                    int pedido = vez;
                    string pos = escolhaPosicao, anterior = escolhaLista;
                    escolhaPosicao = null; escolhaPedido = null;
                    var o = await Task.Run(() => Visao.Olha());
                    if (pedido != vez) return "";
                    int qualOpcao = 0; var daPergunta = a.Tipo == "tela-clicar" ? Opcao.Na(o, a.Alvo, out qualOpcao) : null; // as opções de uma pergunta (Opcao.cs)
                    string motivo, alvo = Icones.Essencia(a.Alvo, out motivo), prog = Icones.Programa(motivo); bool icone = Icones.Conhece(alvo), vista = false;
                    if (prog != "" && Visao.SoJanela == IntPtr.Zero && !Cerebro.Limpa(o.Programa + " " + o.Titulo).Replace(" ", "").Contains(prog)) // “o microfone do Claude” com outra janela na frente: traz o Claude
                    {
                        var ja = Telas.Acha(Telas.Lista(), prog); if (ja.Count == 1) { Maos.Frente(ja[0].H); await Task.Delay(350); o = await Task.Run(() => Visao.Olha()); if (pedido != vez) return ""; }
                    }
                    var opcoes = Visao.Melhores(o, a.Alvo); if (alvo != Cerebro.Limpa(a.Alvo) && motivo != "") opcoes = Visao.Melhores(o, alvo); if (opcoes.Count == 0) opcoes = Visao.Melhores(o, alvo);
                    if (icone && a.Tipo == "tela-clicar") { var ic = Icones.PeloNome(o, alvo, motivo); if (ic.Count > 0) opcoes = ic; else opcoes.RemoveAll(x => x.Tipo == "texto" || Cerebro.Limpa(x.Nome).Split(' ').Length > 6); } // o desenho, e não um texto comprido que cita a palavra
                    if (a.Tipo == "steam-biblioteca")
                    {
                        if (!Regex.IsMatch(Cerebro.Limpa(o.Programa), @"^steam( client)?( webhelper|webhelper| web helper| bootstrapper)?(\.exe)?$")) return "Deixe a Steam na frente para eu abrir a biblioteca.";
                        opcoes = o.Marcas.Where(x => x.Ativo && Regex.IsMatch(Cerebro.Limpa(x.Nome), "^(biblioteca|library)$")).OrderBy(x => x.Cy).ThenBy(x => x.Cx).ToList();
                    }
                    if (daPergunta != null)
                    {
                        if (daPergunta.Count == 0) { IntPtr nav; string tn; if (qualOpcao != 0 && Clica.Navegador(out nav, out tn) && nav == o.Janela && Regex.IsMatch(tn, "YouTube|Pesquisa Google|Google Search")) return await Acontece(new Acao { Tipo = "clicar", Alvo = "resultado", Num = qualOpcao }); return "Não achei " + (qualOpcao == 0 ? "a " + a.Alvo.Split(':')[0] : "essa opção") + " na janela da frente (" + (o.Titulo.Length > 40 ? o.Titulo.Substring(0, 39) + "…" : o.Titulo) + ")."; }
                        opcoes = daPergunta;
                    }
                    if (opcoes.Count == 0 && a.Tipo == "tela-clicar") // o Windows não descreve esse controle: procura o que está escrito na imagem da janela
                    {
                        string escrito = Regex.Replace(Cerebro.Limpa(a.Alvo), @"^(?:(?:n?esse|n?aquele|n?este|o|no|que|onde|ta|esta|escrito|escrita|diz|botao|item|link) )+(?=\S)", ""); IntPtr yt;
                        if (Clica.YoutubeNaFrente(out yt) && Regex.IsMatch(Cerebro.Limpa(a.Alvo), @"\bescrit[oa]\b")) return await Acontece(new Acao { Tipo = "youtube-tela", Alvo = escrito, Num = Capa.Texto });
                        var lido = await Task.Run(() => Leitor.Acha(o.Janela, escrito)); if (pedido != vez) return ""; if (lido != null) opcoes.Add(lido);
                    }
                    if (opcoes.Count == 0 && a.Tipo == "tela-clicar" && Motor.TemIa) // último jeito: olhar os ícones um a um
                    {
                        pensando = true; Muda("aviso", "Procurando com os olhos…"); try { var oi = o; var pv = await Task.Run(() => { try { return Icones.PelaImagem(oi, alvo, () => pedido != vez); } catch (Exception) { return null; } }); if (pedido != vez) return ""; if (pv != null) { opcoes.Add(pv); vista = true; } } finally { if (pedido == vez) pensando = false; }
                    }
                    if (opcoes.Count == 0) return "Não achei “" + alvo + "” na janela da frente (" + (o.Titulo.Length > 40 ? o.Titulo.Substring(0, 39) + "…" : o.Titulo) + "). Ele está em outro programa?";
                    string lista = o.Janela + "|" + o.Titulo + "|" + string.Join("|", opcoes.Select(x => x.Nome + x.R));
                    if (pos != null && anterior != lista) return "A tela mudou. Pode dizer de novo onde clicar?";
                    var m = opcoes.Count == 1 ? opcoes[0] : Visao.Escolhe(opcoes, pos);
                    if (m == null)
                    {
                        escolhaLista = lista; escolhaPedido = a; escolhaNomes = opcoes.Select(x => x.Nome).Where(x => x != "").ToList(); escolhaAte = DateTime.Now.AddSeconds(30);
                        string quais = Icones.Opcoes(opcoes); return "Achei " + opcoes.Count + " opções" + quais + ". Qual delas? Pode dizer " + (quais != "" ? "o nome, " : "") + "“o segundo” ou “o da direita”.";
                    }
                    string gv = Cuidado.Motivo(m.Nome, m.Tipo, Regex.IsMatch(m.Tipo, "^link") ? m.Valor : "", o.Titulo, Cuidado.Perto(o, m), ""); if (gv != "") { string nq = m.Nome != "" ? m.Nome : alvo; Cuidado.Agora = true; bool dx; try { dx = await Pergunta(Cuidado.Frase(gv, nq, "clicar em")); } finally { Cuidado.Agora = false; } if (!dx) return "Não cliquei."; Cuidado.Libera(gv, m.Nome); }
                    string n = Cerebro.Limpa(m.Nome); if (gv == "" && (Regex.IsMatch(n, @"\b(enviar|excluir|apagar|deletar|remover|comprar|pagar|publicar|postar|desinstalar|sair da conta|logout|send|delete|trash|buy|pay|publish|post|uninstall|sign out|encerrar chamada|end call)\b") || icone && Icones.Delicado(alvo))) { a.Pergunta = "Posso clicar em “" + (m.Nome != "" ? m.Nome : alvo) + "”?"; bool sim = await Pergunta(a.Pergunta); if (!sim) return "Não cliquei."; }
                    if (pedido != vez || Visao.Frente() != o.Janela) return "A janela mudou. Não cliquei.";
                    Lousa.Destaca(o.Janela, m.R, "", "rosa", 1.2); string r = await Task.Run(() => Maos.ClicaMarca(m, o.Janela, a.Num == -1 ? "direito" : "esquerdo", a.Num == 2 ? 2 : 1)); return r != "" ? r : "Cliquei em “" + (m.Nome != "" && !vista ? m.Nome : alvo) + "”.";
                }
            case "tela-arrastar":
                {
                    var p = a.Alvo.Split('|'); var o = await Task.Run(() => Visao.Olha()); var de = Visao.Acha(o, p[0]); var para = p.Length > 1 ? Visao.Acha(o, p[1]) : null;
                    if (de == null || para == null) return "Não achei “" + (de == null ? p[0] : p[1]) + "” na janela da frente.";
                    await Task.Run(() => { Maos.Frente(o.Janela); Maos.Arrasta(de.Cx, de.Cy, para.Cx, para.Cy); }); return "Arrastei “" + de.Nome + "” para “" + para.Nome + "”.";
                }
            case "tela-digitar":
                {
                    var p = a.Alvo.Split('|'); var o = await Task.Run(() => Visao.Olha()); var m = p.Length > 1 && p[1] != "" ? Visao.Acha(o, p[1]) : null; if (p.Length > 1 && p[1] != "" && m == null) return "Não achei o campo “" + p[1] + "”.";
                    if (m != null && m.Senha) return "Isso é um campo de senha: aí eu não escrevo.";
                    return await Task.Run(() => { if (m != null) { Maos.ClicaMarca(m, o.Janela); System.Threading.Thread.Sleep(120); } else Maos.Frente(o.Janela); string r = Maos.Digita(p[0]); return r != "" ? r : "Escrevi."; });
                }
        }
        return null;
    }
    Task<bool> Pergunta(string q) { permissao = new TaskCompletionSource<bool>(); var p = permissao.Task; pergunta.Text = q; Muda("pedido"); return p; }

    static string NoVideo(Acao a)
    {
        switch (a.Alvo)
        {
            case "avanca": return Videos.Pula(Math.Max(5, a.Num)); case "volta": return Videos.Pula(-Math.Max(5, a.Num));
            case "mais-rapido": return Videos.Velocidade(0, 1); case "mais-devagar": return Videos.Velocidade(0, -1); case "velocidade": return Videos.Velocidade(a.Num / 100.0, 0);
            case "legenda-liga": return Videos.Legenda(true); case "legenda-desliga": return Videos.Legenda(false); case "curtir": return Videos.Curte(); case "inscrever": return Videos.Inscreve();
        }
        return "Não entendi o que fazer no vídeo.";
    }

    // ---------- a lousa ----------
    // abrir: comando veio de um pedido completo ("abre a lousa"); senão só tenta, e null = não era para a lousa.
    // "pega a caneta vermelha", "troca pra cor verde", "deixa mais grosso": o mesmo pedido, de outros jeitos.
    internal static string NaLousa(string l)
    {
        l = Regex.Replace(l, @"^(?:iris|agora|entao|por favor|ai) ", ""); l = Regex.Replace(l, @"^(?:pega|usa|usar|quero|me da|troca pr[oa]|troca para [oa]|muda pr[oa]|muda para [oa]|passa pr[oa]|coloca|bota|poe) (?:a |o |um |uma )?(?=(?:caneta|marcador|borracha|texto|cor)\b)", ""); l = Regex.Replace(l, @"^(?:muda|troca|deixa|coloca|bota|poe) (?:a |na )?(?:cor|caneta)(?: d[ao] \w+)? (?:pr[ao]|pra|para|em|na cor)? ?(?=vermelh|azul|verde|amarel|pret|branc|laranja|rox|rosa)", ""); l = Regex.Replace(l, @"^(?:deixa|coloca|bota|faz) (?:o traco |a caneta |a linha )?(?=mais (?:gross|fin))", ""); l = Regex.Replace(l, @"^(?:a )?(?:caneta|linha|traco) (?=mais (?:gross|fin))", "");
        l = Regex.Replace(l, @"^(?:apaga|limpa) (?:tudo d[ao] lousa|tudo que (?:eu )?desenhei|o que (?:eu )?desenhei|os (?:meus )?(?:desenhos|rabiscos))$", "limpa os desenhos"); return Regex.IsMatch(l, "^(?:para|parar|chega|cansei) de (?:desenhar|rabiscar)$") ? "sai do desenho" : l;
    }
    string LousaComando(string l, bool pedido)
    {
        l = NaLousa(Cerebro.Limpa(l ?? "")); var lo = Lousa.DoMouse(); Match m;
        if (l == "" || l == "abre") { lo.Modo(true); return "Lousa aberta: desenhe com o mouse. Diga “marcador amarelo”, “mais grosso”, “borracha”, “texto”, “seleciona”, “desfaz”, “limpa” ou “sai do desenho”."; }
        if (Regex.IsMatch(l, @"^(sai|sair|sai do desenho|para de desenhar|fecha a barra|esconde a barra)$")) { lo.Modo(false); return "Saí do modo desenho; os desenhos ficam até você pedir “limpa a tela”."; }
        if (Regex.IsMatch(l, @"^(fecha|fechar) (a )?lousa$|^fecha o desenho$")) { Lousa.FechaTodas(); return "Lousa fechada e limpa."; }
        if (Regex.IsMatch(l, @"^(limpa|limpar|apaga|apagar)( a tela| tudo| os desenhos| as marcas| a lousa)$|^limpa$")) { Lousa.LimpaTudo(); return "Limpei os desenhos."; }
        if (Regex.IsMatch(l, @"^(desfaz|desfazer|volta|apaga o ultimo( traco)?)$")) { lo.Desfaz(); return ""; }
        if ((m = Regex.Match(l, @"^(escreve|escrever|poe|coloca) (na tela|na lousa)[: ]+(?<t>.+)$")).Success) { lo.TextoNoMouse(Ouvido.Algarismos(m.Groups["t"].Value)); return ""; }
        if ((m = Regex.Match(l, @"^(?<f>caneta|marcador|borracha|texto|seleciona|selecionar|mover|move)?( (?:de )?cor)?( (?<c>vermelh[oa]|azul|verde|amarel[oa]|pret[oa]|branc[oa]|laranja|rox[oa]|rosa))?$")).Success && (m.Groups["f"].Success || m.Groups["c"].Success))
        {
            if (!lo.Desenhando) lo.Modo(true);
            if (m.Groups["f"].Success) { string f = m.Groups["f"].Value; lo.Usa(f.StartsWith("sele") || f.StartsWith("mov") ? "selecionar" : f); } if (m.Groups["c"].Success) lo.Cor(m.Groups["c"].Value); return "";
        }
        if (Regex.IsMatch(l, @"^(mais grosso|mais grossa|aumenta( a)? (grossura|espessura)|traco grosso|mais forte)$")) { lo.Grossura(1); return ""; }
        if (Regex.IsMatch(l, @"^(mais fino|mais fina|diminui( a)? (grossura|espessura)|traco fino)$")) { lo.Grossura(-1); return ""; }
        return pedido ? "Não entendi o que fazer na lousa." : null;
    }

    // ---------- ligar o agente à janela ----------
    bool agenteLigado;
    void LigaAgente()
    {
        if (agenteLigado) return; agenteLigado = true;
        Agente.Avisa = t => Dispatcher.BeginInvoke(new Action(delegate { if (Modo == "pedido") return; pensando = Agente.Ativo; Muda("aviso", t); if (Agente.Estado == Agente.Fase.Pausado && (Agente.Motivo == "pergunta" || Agente.Motivo == "entrega")) Falar(t, true); }));
        Agente.Permite = q => { Task<bool> p = null; Dispatcher.Invoke(new Action(delegate { p = Pergunta(q); Falar(q, true); })); return p.Result; };
        Agente.Mostra = (h, r, t) => Dispatcher.BeginInvoke(new Action(delegate { Lousa.Destaca(h, r, t, "rosa", 1.4); }));
        Agente.Anota = (o, m, t) => Dispatcher.BeginInvoke(new Action(delegate { var im = Percepcao.Importantes(o); Lousa.Poe(new Peca { Tipo = "circulo", Alvo = m.R, E = m.E, Janela = o.Janela }, im); if (!string.IsNullOrEmpty(t)) Lousa.Poe(new Peca { Tipo = "caixa", Texto = t, Alvo = m.R, E = m.E, Janela = o.Janela }, im); }));
        Agente.Terminou = t => Dispatcher.BeginInvoke(new Action(delegate { pensando = false; Lousa.TiraDaIris(); Lembra(t); Muda("aviso", t); if (Agente.Estado != Agente.Fase.Cancelado) Falar(t, true); }));
    }
    void LigaVoz()
    {
        LigaAgente(); // quem pergunta “posso?” já fica ligado desde o começo
        Controle.EscEsc = () => Dispatcher.BeginInvoke(new Action(delegate { bool algo = Agente.Ativo || sessao; Agente.Para(); EncerraSessao("Esc duas vezes"); if (Lousa.AlgumaDesenhando) Lousa.DoMouse().Modo(false); if (algo) Muda("aviso", "Parei tudo."); }));
        // medido: com o ouvido desligado a primeira escuta esperava ~7 s o Whisper carregar. Ele fica carregado enquanto a escuta do nome estiver ligada.
        Motor.ManterOuvido = Chamado.Ligado && Motor.TemOuvido; if (Motor.ManterOuvido) Task.Run(() => { var w = Stopwatch.StartNew(); bool ok = Motor.AcordaOuvido(); Voz.Anota("ouvido: carregado ao abrir em " + w.ElapsedMilliseconds + " ms (" + ok + ")"); });
    }
}
