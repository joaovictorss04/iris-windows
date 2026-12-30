// "Faz um programa em Python que avisa o que vai acabar no estoque" (28/12/2026): ela combina o que vai testar, escreve os testes, escreve o programa,
// roda tudo e conserta o próprio erro até passar. Os testes são escritos ANTES do programa e por outra pergunta, para não ficarem com o mesmo erro.
// O código da IA nunca roda solto: antes, uma leitura do código barra o que não é conta e texto; depois, uma trava do próprio Python impede gravar, apagar, abrir programa ou usar a internet.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

public static class Programa
{
    // ---------- entender ----------
    static readonly Regex Pede = new Regex(@"^(?:(?:iris|por favor|agora|entao|e|voce pode|voce consegue|pode|consegue|quero que voce|preciso que voce|me) )*(?:faz|faca|fazer|cria|crie|criar|escreve|escreva|escrever|monta|monte|montar|desenvolve|desenvolva|programa|programe|gera|gere|quero|preciso de) (?:pra mim |para mim |me )?(?:um|uma|o) (?:programa|programinha|script|scriptzinho|codigo|funcao|automacao|robozinho)(?: simples| pequeno| rapido)?(?<py> (?:em|no|de|com) python)?(?<x> .+)$"), Roda = new Regex(@"^(?:(?:iris|agora|entao|e|pode) )*(?:roda|rode|rodar|executa|execute|testa) (?:o |esse |aquele |meu )?(?:programa|script|codigo)(?: (?:que (?:voce )?(?:fez|escreveu|criou)|em python|de novo|pra mim|ai|agora))*$");
    public static Acao Entende(string frase)
    {
        string f = Cerebro.Limpa(frase); if (Roda.IsMatch(f)) { if (Ultimo() == null) return null; return new Acao { Tipo = "programa-roda" }; } var m = Pede.Match(f); if (!m.Success || f.Length > 400) return null; string x = m.Groups["x"].Value.Trim(); if (!m.Groups["py"].Success && !Regex.IsMatch(x, @"^(?:de computador )?(?:que (?!passa|esta|eu (?:vi|ouvi|assisti))|(?:para|pra) (?:me )?\w+(?:ar|er|ir)\b)")) return null; /* “um programa para o fim de semana” é passeio, “programa de treino” é treino */
        if (Regex.IsMatch(x, @"\b(?:html|css|javascript|site|pagina|java|c#|c\+\+|rust|php|arduino)\b") && !m.Groups["py"].Success) return null; x = Regex.Replace(x, @"\b(?:em|no) python\b", " "); x = Regex.Replace(x, @"\s+", " ").Trim(); if (x.Split(' ').Length < 2) return null; string o = Regex.Match(frase, @"\b(?:que|para|pra|de)\b.*$", RegexOptions.IgnoreCase | RegexOptions.Singleline).Value; o = Regex.Replace(Regex.Replace(o, @"\b(?:em|no) python\b", " ", RegexOptions.IgnoreCase), @"\s+", " ").Trim().TrimEnd('.', '!'); return new Acao { Tipo = "programa", Alvo = o == "" ? x : o };
    }
    static string Casa() { string p = Path.Combine(Criar.Pasta(), "Programas"); Directory.CreateDirectory(p); return p; }
    static string ultimo; static string Ultimo() { if (ultimo != null && File.Exists(ultimo)) return ultimo; try { return new DirectoryInfo(Casa()).GetFiles("*.py").Where(x => !Regex.IsMatch(x.Name, "^(?:teste|rascunho)_")).OrderByDescending(x => x.LastWriteTime).Select(x => x.FullName).FirstOrDefault(); } catch (Exception) { return null; } }

    // ---------- o Python dele ----------
    public static string Python()
    {
        string dito = Environment.GetEnvironmentVariable("IRIS_PYTHON"); if (dito != null) return dito == "" ? null : dito; var l = new List<string>(); try { l.Add(Cerebro.Dados.Python); } catch (Exception) { } foreach (string raiz in new[] { Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\Python"), Environment.GetEnvironmentVariable("ProgramW6432") ?? "", @"C:\" }) try { if (raiz != "" && Directory.Exists(raiz)) l.AddRange(Directory.GetDirectories(raiz, "Python3*").OrderByDescending(d => Versao(d)).Select(d => Path.Combine(d, "python.exe"))); } catch (Exception) { } return l.FirstOrDefault(x => !string.IsNullOrEmpty(x) && File.Exists(x) && new FileInfo(x).Length > 0); // o python.exe vazio da loja do Windows só abre a loja
    }
    static int Versao(string d) { int n; return int.TryParse(Regex.Match(Path.GetFileName(d), @"\d+").Value, out n) ? n : 0; }

    // ---------- escrever, testar e consertar ----------
    const string SisPlano = "Você planeja um programa pequeno em Python. Responda SÓ com um JSON, sem explicação: {\"arquivo\":\"nome_curto.py\",\"funcao\":\"nome_da_funcao\",\"entrada\":\"o que a função recebe, com os nomes e os tipos\",\"saida\":\"o que a função devolve, com o tipo\",\"regras\":[\"regra 1\",\"regra 2\"],\"testes\":[\"nome curto do teste\"]}. " +
        "“arquivo”: nome em português, minúsculo, sem acento, com _ entre as palavras. “regras”: de 2 a 5 frases que não deixam dúvida, inclusive para os casos estranhos (lista vazia, zero, no limite). “testes”: exatamente 5 nomes de no máximo 4 palavras: o caso normal, o caso contrário, um valor zero ou ausente, a lista vazia e o limite exato.";
    const string SisTestes = "Você escreve testes em Python para um programa que outra pessoa vai escrever. Responda SÓ com o código, sem explicação e sem ```. Formato: primeira linha “from MODULO import FUNCAO”; depois exatamente uma função sem argumentos para cada teste pedido, na ordem, chamadas teste_1, teste_2…, e na primeira linha de cada uma o nome do teste entre três aspas. Dentro, monte a entrada, chame a função e confira com assert, usando números simples que dá para calcular de cabeça. Siga as regras ao pé da letra. Não confira texto impresso. Não use pytest, unittest, arquivos nem rede.";
    const string SisCodigo = "Você escreve programas pequenos e claros em Python 3. Responda SÓ com o código do arquivo, sem explicação e sem ```. Regras: 1) a função pedida existe com exatamente aquele nome, entrada e saída, e segue todas as regras, inclusive nos casos estranhos; 2) comentários curtos em português; 3) no fim, if __name__ == \"__main__\": main(), e main() mostra na tela um resultado fácil de ler, em português: se veio um arquivo CSV em sys.argv[1], lê dele; senão usa um exemplo pequeno que está no próprio código e avisa que é um exemplo; não use input(); 4) só pode importar csv, datetime, math, statistics, json, re, random, collections, itertools, functools, decimal, string, textwrap, calendar, dataclasses, typing, unicodedata, operator, argparse, time e sys (de sys, só argv e exit); 5) nunca grave nem apague arquivos, nunca use rede, outros programas, eval, exec nem nomes com __ (menos __name__).";
    public class Teste { public string Nome = "", Erro = "", Detalhe = ""; public bool Passou; }
    static string Pergunta(string sistema, string pedido, int max) { string erro; if (Forte.Tem) { string r = Forte.Pede(sistema, pedido, "medium", out erro); if (!string.IsNullOrEmpty(r)) return r; } return Ia.Texto(sistema, pedido, max); }
    public static Func<string, string, int, string> Pensa = Pergunta; // nas provas, outra coisa responde no lugar da IA
    static string Codigo(string s) { if (s == null) return null; s = Regex.Replace(s, "<think>.*?</think>", "", RegexOptions.Singleline); var b = Regex.Match(s, "```(?:python|py)?[^\\n]*\\n(.*?)```", RegexOptions.Singleline); return (b.Success ? b.Groups[1].Value : s.Replace("```", "")).Replace("\r", "").Trim() + "\n"; }

    public static string Faz(string pedido, Trabalho t)
    {
        t.Plano("Combinar o que testar", "Escrever o programa", "Testar"); t.Vai(0, "Pensando no que testar…"); string py = Python(); if (py == null) { t.Falhou(0); return "Não achei o Python neste computador, e sem ele eu não consigo testar o que escrevo. Instale pelo python.org e me peça de novo."; }
        Dictionary<string, object> p = null; for (int i = 0; i < 2 && p == null; i++) p = Json(Pensa(SisPlano, "Programa: " + pedido, 700)); t.Olha(); if (p == null) { t.Falhou(0); return "Não consegui: minha inteligência não respondeu direito. Tente de novo daqui a pouco."; }
        string arq = Regex.Replace(Cerebro.Limpa(S(p, "arquivo")).Replace(".py", "").Replace(' ', '_').Replace('-', '_'), @"[^a-z0-9_]", ""); if (!Regex.IsMatch(arq, "^[a-z]")) arq = "programa"; if (arq.Length > 40) arq = arq.Substring(0, 40).TrimEnd('_'); if (Modulos.Contains(arq)) arq = "meu_" + arq; string nomeTeste = arq; string fun = Regex.IsMatch(S(p, "funcao"), "^[a-z_][a-zA-Z0-9_]*$") ? S(p, "funcao") : arq; var nomes = Lst(p, "testes").Take(6).ToList(); if (nomes.Count < 3) nomes = new List<string> { "Caso normal", "Caso contrário", "Valor zero", "Lista vazia", "No limite" };
        string trato = "Programa: " + pedido + "\nArquivo: " + arq + ".py\nFunção: " + fun + "\nEntrada: " + S(p, "entrada") + "\nSaída: " + S(p, "saida") + "\nRegras:\n- " + string.Join("\n- ", Lst(p, "regras")), lista = string.Join("\n", nomes.Select((n, i) => (i + 1) + ". " + n)), pasta = Path.Combine(Path.GetTempPath(), "iris-programa-" + Guid.NewGuid().ToString("N").Substring(0, 8)); Directory.CreateDirectory(pasta);
        try
        {
            string testes = Codigo(Pensa(SisTestes, trato.Replace("MODULO", arq) + "\nMódulo: " + arq + "\n\nTestes, nesta ordem:\n" + lista, 1500)); t.Olha(); if (testes == null) { t.Falhou(0); return "Não consegui: minha inteligência não respondeu. Tente de novo daqui a pouco."; }
            t.Vai(1, "Escrevendo o programa " + arq + ".py…"); string cod = Codigo(Pensa(SisCodigo, trato, 2500)); List<Teste> r = null; int erros = 0, mudouTeste = 0; string antes = "";
            for (int vez = 0; vez < 5; vez++)
            {
                t.Olha(); if (cod == null) { t.Falhou(1); return "Não consegui: minha inteligência não respondeu. Tente de novo daqui a pouco."; } t.Vai(2, "Testando…"); r = Roda1(py, pasta, arq, cod, testes, nomes); t.Olha(); var ruins = r.Where(x => !x.Passou).ToList(); if (ruins.Count == 0) break; if (vez == 4) break; erros++;
                string dito = ruins[0].Erro; t.Diz("Erro meu: " + dito + ". Consertando…"); string qual = string.Join("|", ruins.Select(x => x.Nome)); bool teimoso = qual == antes; antes = qual; string falhas = string.Join("\n\n", ruins.Take(4).Select(x => "Teste “" + x.Nome + "”: " + x.Detalhe));
                if (teimoso && mudouTeste == 0 && ruins.All(x => x.Erro.StartsWith("a conta")) || ruins.All(x => x.Erro.StartsWith("o teste"))) { mudouTeste++; testes = Codigo(Pensa(SisTestes, trato + "\nMódulo: " + arq + "\n\nTestes, nesta ordem:\n" + lista + "\n\nA versão anterior dos testes era esta:\n" + testes + "\nEla deu estes problemas:\n" + falhas + "\nRefaça as contas de cada teste com calma, seguindo as regras, e escreva todos de novo.", 1500)) ?? testes; continue; } // a mesma conta não bate duas vezes: pode ser o teste que está errado
                cod = Codigo(Pensa(SisCodigo, trato + "\n\nA versão anterior deu erro. Código:\n" + cod + "\nProblemas:\n" + falhas + "\n\nCorrija o programa e escreva o arquivo inteiro de novo.", 2500)) ?? cod;
            }
            if (r.Any(x => x.Erro.StartsWith("usei uma coisa que não pode"))) { t.Falhou(2); return "Não consegui fazer de um jeito seguro: o programa queria mexer no computador (" + Regex.Match(r.First(x => x.Erro.StartsWith("usei")).Erro, @"\((.*)\)").Groups[1].Value + "), e eu só escrevo programa que faz conta e lê arquivo. Não salvei nada."; }
            if (r.Any(x => !x.Passou)) arq = "rascunho_" + arq; string fim = Path.Combine(Casa(), arq + ".py"); for (int i = 2; File.Exists(fim) && File.ReadAllText(fim) != cod; i++) fim = Path.Combine(Casa(), arq + "_" + i + ".py"); File.WriteAllText(fim, cod, new UTF8Encoding(false)); File.WriteAllText(Path.Combine(Casa(), "teste_" + Path.GetFileNameWithoutExtension(fim) + ".py"), testes.Replace("from " + nomeTeste + " import", "from " + Path.GetFileNameWithoutExtension(fim) + " import"), new UTF8Encoding(false)); t.Arquivo = fim; if (!arq.StartsWith("rascunho_")) ultimo = fim;
            int ok = r.Count(x => x.Passou); if (ok < r.Count) { t.Falhou(2); if (Equipe.PodeAbrir(t)) Mostra(fim); return "Não deu para confiar ainda: escrevi o programa, mas só passou em " + ok + " de " + r.Count + " testes. Falta: " + string.Join(", ", r.Where(x => !x.Passou).Select(x => x.Nome.ToLower() + " (" + x.Erro + ")")) + ". " + Criar.OndeFica(fim); }
            t.Diz("Pronto. Passou em tudo: " + ok + " de " + r.Count + "."); if (Equipe.PodeAbrir(t)) Mostra(fim); return "Pronto: " + Path.GetFileName(fim) + " passou em tudo, " + ok + " de " + r.Count + " testes (" + string.Join(", ", nomes.Select(n => n.ToLower())) + "). " + (erros == 0 ? "" : erros == 1 ? "Errei uma vez no caminho e consertei. " : "Errei " + erros + " vezes no caminho e consertei. ") + Criar.OndeFica(fim) + " Para usar, diga “roda o programa”.";
        }
        finally { try { Directory.Delete(pasta, true); } catch (Exception) { } }
    }
    static readonly HashSet<string> Modulos = new HashSet<string>("csv datetime math statistics json re random collections itertools functools decimal string textwrap calendar dataclasses typing unicodedata operator argparse time sys os prova test".Split(' '));
    static string S(Dictionary<string, object> d, string k) { object o; return d.TryGetValue(k, out o) && o != null ? (o is object[] ? string.Join("; ", ((object[])o).Select(Convert.ToString)) : o is Dictionary<string, object> ? new JavaScriptSerializer().Serialize(o) : Convert.ToString(o)).Trim() : ""; }
    static List<string> Lst(Dictionary<string, object> d, string k) { object o; return d.TryGetValue(k, out o) && o is object[] ? ((object[])o).Select(x => Convert.ToString(x).Trim()).Where(x => x != "").ToList() : new List<string>(); }
    static Dictionary<string, object> Json(string s) { var m = Regex.Match(s ?? "", @"\{.*\}", RegexOptions.Singleline); if (!m.Success) return null; try { return new JavaScriptSerializer().DeserializeObject(m.Value) as Dictionary<string, object>; } catch (Exception) { return null; } }

    // Roda os testes num Python fechado e devolve um por um. O último é o programa rodando do começo ao fim com o exemplo dele.
    static List<Teste> Roda1(string py, string pasta, string arq, string cod, string testes, List<string> nomes)
    {
        var u = new UTF8Encoding(false); File.WriteAllText(Path.Combine(pasta, arq + ".py"), cod, u); File.WriteAllText(Path.Combine(pasta, "os_testes.py"), testes, u); File.WriteAllText(Path.Combine(pasta, "prova_iris.py"), Prova, u); Func<string, List<Teste>> tudo = e => nomes.Select(n => new Teste { Nome = n, Erro = e, Detalhe = e }).ToList(); string fora, ruim = "";
        using (var p = new Process { StartInfo = new ProcessStartInfo(py, "-I -B -X utf8 \"" + Path.Combine(pasta, "prova_iris.py") + "\" " + arq) { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, RedirectStandardInput = true, CreateNoWindow = true, WorkingDirectory = pasta, StandardOutputEncoding = Encoding.UTF8, StandardErrorEncoding = Encoding.UTF8 } })
        {
            var sb = new StringBuilder(); p.OutputDataReceived += (o, e) => { if (e.Data != null && sb.Length < 400000) lock (sb) sb.AppendLine(e.Data); }; p.ErrorDataReceived += (o, e) => { if (e.Data != null && ruim.Length < 4000) ruim += e.Data + "\n"; }; p.Start(); p.BeginOutputReadLine(); p.BeginErrorReadLine(); p.StandardInput.Close(); if (!p.WaitForExit(25000)) { try { p.Kill(); } catch (Exception) { } return tudo("ficou rodando sem parar"); } p.WaitForExit(); lock (sb) fora = sb.ToString();
        }
        var m = Regex.Match(fora, @"@@IRIS@@(.*)"); if (!m.Success) return tudo("não rodou: " + (ruim.Trim() == "" ? "sem explicação" : ruim.Trim().Split('\n').Last())); var l = new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.DeserializeObject(m.Groups[1].Value) as object[]; var r = new List<Teste>();
        foreach (Dictionary<string, object> d in l) { int i = Convert.ToInt32(d["i"]); r.Add(new Teste { Nome = i >= 1 && i <= nomes.Count ? nomes[i - 1] : S(d, "nome"), Passou = (bool)d["ok"], Erro = Humano(S(d, "erro"), S(d, "msg")), Detalhe = S(d, "detalhe") }); } return r;
    }
    // O erro em português, do jeito que ela conta.
    public static string Humano(string tipo, string msg)
    {
        switch (tipo)
        {
            case "": return ""; case "ZeroDivisionError": return "divisão por zero"; case "AssertionError": return "a conta deu diferente"; case "IndexError": return "procurei um item que não existe na lista"; case "KeyError": return "procurei um dado que não veio"; case "TypeError": return "misturei tipos que não combinam"; case "ValueError": return "um valor veio num jeito que eu não esperava"; case "NameError": case "UnboundLocalError": return "usei um nome que não existe"; case "AttributeError": return "pedi uma coisa que o objeto não tem"; case "SyntaxError": case "IndentationError": case "TabError": return "erro de escrita no código"; case "RecursionError": return "o programa ficou chamando a si mesmo"; case "ImportError": case "ModuleNotFoundError": return "faltou a função combinada";
            case "Proibido": return "usei uma coisa que não pode (" + msg + ")"; case "Testes": return "o teste estava mal escrito"; case "Demorou": return "ficou rodando sem parar"; default: return "erro inesperado (" + tipo + ")";
        }
    }

    // ---------- mostrar e rodar ----------
    static void Mostra(string arq)
    {
        if (Environment.GetEnvironmentVariable("IRIS_CRIAR_NAO_ABRE") == "1") return; string code = new[] { Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Programs\Microsoft VS Code\Code.exe"), Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Microsoft VS Code\Code.exe") }.FirstOrDefault(File.Exists); // abrir um .py com dois cliques roda ele: aqui é só para ler
        try { Process.Start(new ProcessStartInfo(code ?? "notepad.exe", "\"" + arq + "\"") { UseShellExecute = false }); } catch (Exception) { }
    }
    public static void Abre(string arq) { Mostra(arq); }
    public static string RodaUltimo()
    {
        string a = Ultimo(), py = Python(); if (a == null) return "Ainda não fiz nenhum programa. Peça, por exemplo: “faz um programa em Python que avisa o que vai acabar no estoque”."; if (py == null) return "Não achei o Python neste computador."; if (Environment.GetEnvironmentVariable("IRIS_CRIAR_NAO_ABRE") == "1") return "PROVA roda " + Path.GetFileName(a);
        Process.Start(new ProcessStartInfo("cmd.exe", "/k chcp 65001 >nul & title " + Path.GetFileNameWithoutExtension(a) + " & \"" + py + "\" -X utf8 \"" + a + "\"") { UseShellExecute = true, WorkingDirectory = Path.GetDirectoryName(a) }); return "Rodando " + Path.GetFileName(a) + ".";
    }

    // Quem vigia: lê o código antes, trava o Python e roda teste por teste.
    const string Prova = @"import ast, io, json, sys, threading, time, traceback
PASTA = __file__.rsplit('prova_iris.py', 1)[0]
NOME = sys.argv[1]
PODE = set('csv datetime math statistics json re random collections itertools functools decimal fractions string textwrap calendar dataclasses typing unicodedata operator argparse time sys heapq bisect copy enum numbers locale'.split())
NAO = set('eval exec compile __import__ globals locals vars getattr setattr delattr breakpoint memoryview'.split())
class Proibido(Exception): pass
def le(arq, extra=()):
    with open(PASTA + arq, encoding='utf-8') as f: texto = f.read()
    arvore = ast.parse(texto, arq)
    for n in ast.walk(arvore):
        if isinstance(n, ast.Import):
            for a in n.names:
                if a.name.split('.')[0] not in PODE and a.name not in extra: raise Proibido('importar ' + a.name)
        elif isinstance(n, ast.ImportFrom):
            if n.level or (n.module or '').split('.')[0] not in PODE and n.module not in extra: raise Proibido('importar ' + str(n.module))
            if n.module == 'sys' and any(a.name not in ('argv', 'exit', 'stdout', 'stdin', 'stderr') for a in n.names): raise Proibido('sys')
        elif isinstance(n, ast.Name) and (n.id in NAO or n.id.startswith('__') and n.id != '__name__'): raise Proibido(n.id)
        elif isinstance(n, ast.Attribute):
            if n.attr.startswith('__'): raise Proibido(n.attr)
            if isinstance(n.value, ast.Name) and n.value.id == 'sys' and n.attr not in ('argv', 'exit', 'stdout', 'stdin', 'stderr', 'maxsize', 'float_info'): raise Proibido('sys.' + n.attr)
        elif isinstance(n, ast.Call) and isinstance(n.func, ast.Name) and n.func.id == 'input': raise Proibido('input')
    return arvore
def guarda(evento, args):
    if evento == 'open':
        modo = args[1] if len(args) > 1 else 'r'; bits = args[2] if len(args) > 2 and isinstance(args[2], int) else 0
        if isinstance(modo, str) and any(c in modo for c in 'wax+') or bits & 0x703: raise Proibido('gravar arquivo')
    elif evento.split('.')[0] in ('subprocess', 'socket', 'shutil', 'winreg', 'ctypes', 'webbrowser', 'ftplib', 'urllib', 'smtplib', 'tempfile', 'msvcrt', 'signal', 'pty', 'mmap') or evento in ('os.system', 'os.exec', 'os.spawn', 'os.posix_spawn', 'os.fork', 'os.forkpty', 'os.startfile', 'os.startfile/2', 'os.remove', 'os.rename', 'os.rmdir', 'os.mkdir', 'os.chmod', 'os.chown', 'os.link', 'os.symlink', 'os.truncate', 'os.utime', 'os.kill', 'os.putenv', 'os.unsetenv', 'os.listdir', 'os.scandir', 'glob.glob'):
        raise Proibido(evento)
def conta(e, arq):
    linhas = traceback.format_exception(type(e), e, e.__traceback__); quadro = [q for q in traceback.extract_tb(e.__traceback__) if q.filename.startswith(PASTA) and 'prova_iris' not in q.filename]
    onde = ''.join('\n  linha %d de %s: %s' % (q.lineno, q.filename[len(PASTA):], q.line) for q in quadro[-3:])
    return type(e).__name__, str(e)[:300], (type(e).__name__ + ': ' + str(e))[:400] + onde
def roda(f, limite):
    r = {}
    def dentro():
        try: f(); r['ok'] = True
        except SystemExit as e: r['ok'] = e.code in (None, 0); r['e'] = ('SystemExit', str(e.code), 'saiu com ' + str(e.code))
        except BaseException as e: r['e'] = conta(e, '')
    t = threading.Thread(target=dentro, daemon=True); t.start(); t.join(limite)
    if t.is_alive(): return False, ('Demorou', '', 'não terminou em %d segundos' % limite)
    return bool(r.get('ok')), r.get('e', ('', '', ''))
saida = []; tela = sys.stdout
def diz(i, nome, ok, e): saida.append({'i': i, 'nome': nome, 'ok': ok, 'erro': '' if ok else e[0], 'msg': '' if ok else e[1], 'detalhe': '' if ok else e[2]})
def fim():
    tela.write('\n@@IRIS@@' + json.dumps(saida, ensure_ascii=True) + '\n'); tela.flush()
    import os; os._exit(0)
sys.path.insert(0, PASTA)
arvores = {}
for i, (arq, extra) in enumerate(((NOME + '.py', ()), ('os_testes.py', (NOME,)))):
    try: arvores[arq] = le(arq, extra)
    except Exception as e:
        t = conta(e, arq); diz(0 if i == 0 else 1, 'Ler o código', False, t if i == 0 else ('Testes', t[1], 'os testes não puderam ser lidos: ' + t[2])); fim()
import csv, datetime, math, statistics, re, random, collections, itertools, functools, decimal, fractions, string, textwrap, calendar, dataclasses, typing, unicodedata, operator, argparse, heapq, bisect, copy, enum, numbers, locale
sys.stdout = io.StringIO()
sys.addaudithook(guarda)
casa = {}
def importa(): casa['m'] = __import__(NOME)
ok, e = roda(importa, 8)
if not ok: diz(0, 'Abrir o programa', False, e); fim()
def importa2(): casa['t'] = __import__('os_testes')
ok, e = roda(importa2, 8)
if not ok: diz(1, 'Abrir os testes', False, e if e[0] in ('ImportError', 'ModuleNotFoundError') else ('Testes', e[1], 'os testes não abriram: ' + e[2])); fim()
fs = [n for n in dir(casa['t']) if n.startswith('teste_')]
fs.sort(key=lambda n: int(''.join(c for c in n if c.isdigit()) or 0))
if not fs: diz(1, 'Testes', False, ('Testes', '', 'não há nenhuma função teste_1, teste_2…')); fim()
for k, n in enumerate(fs):
    f = getattr(casa['t'], n); ok, e = roda(f, 4); diz(k + 1, (f.__doc__ or n).strip(), ok, e)
if hasattr(casa['m'], 'main'):
    sys.argv = [NOME + '.py']; ok, e = roda(casa['m'].main, 6)
    if not ok: diz(0, 'Rodar do começo ao fim', False, e)
fim()
";
}
