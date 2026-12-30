// "Arruma a base de vendas e monta o painel no Power BI" (28/12/2026): o caminho inteiro, em quatro passos:
// acha a planilha, arruma os dados (Base.cs), monta o painel (PowerBi.cs) e confere o total por conta própria.
// Conferir é perguntar o total para o próprio Power BI e comparar com a soma que ela fez da planilha. Se não der para ler, ela diz que não deu.
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Automation;

public static partial class PowerBi
{
    static readonly CultureInfo Pt = CultureInfo.GetCultureInfo("pt-BR");
    // ---------- o pedido inteiro ----------
    public static string Faz(string alvo, Trabalho t)
    {
        bool painel = alvo.EndsWith("|p"); string busca = alvo.Split('|')[0]; if (painel) t.Plano("Achar a planilha", "Arrumar os dados", "Montar o painel", "Conferir o total|por minha conta"); else t.Plano("Achar a planilha", "Arrumar os dados", "Conferir o total|por minha conta");
        t.Vai(0, "Procurando a planilha…"); string porque, arq = Acha(busca, out porque); if (arq == null) { t.Falhou(0); return porque; } t.Olha();
        t.Vai(1, "Arrumando a planilha…"); var tab = Base.Le(arq); if (tab == null && Path.GetExtension(arq).ToLowerInvariant() == ".xls") { arq = Escritorio.DoExcelAntigo(arq); tab = arq == null ? null : Base.Le(arq); if (tab == null) { t.Falhou(1); return "Não consegui ler: “" + Path.GetFileName(arq ?? "esse arquivo") + "” é do Excel antigo (.xls). Salve como .xlsx e me peça de novo."; } }
        if (tab == null || tab.Linhas.Count == 0) { t.Falhou(1); return "Não consegui ler: “" + Path.GetFileName(arq) + "” está vazio ou não é uma tabela."; } t.Olha();
        var r = Base.Arruma(tab); var papel = Base.Papeis(r, busca.StartsWith("=") ? "" : busca); Aprende.Viu(arq); t.Olha(); string nome = Regex.Replace(tab.Nome, @"\s*\(arrumada\)(?: \(\d+\))?$", ""), limpa = Path.Combine(Criar.Pasta(), Cabe(nome) + " (arrumada).xlsx"); try { Base.Salva(r, limpa); } catch (IOException) { limpa = Criar.LivreEm(Cabe(nome) + " (arrumada)", ".xlsx"); Base.Salva(r, limpa); } // a de antes está aberta no Excel: salva outra
        t.Arquivo = limpa; string arrumei = r.Correcoes.Count == 0 ? "A base já estava certinha." : "Arrumei: " + Base.Conta(r.Correcoes.Count, "correção", "correções") + "."; t.Diz(arrumei); Pausa(t, 900); if (papel.Valor < 0) { Abre2(limpa, t); return arrumei + " Não achei uma coluna de valores para somar, então não dá para montar o painel. " + Criar.OndeFica(limpa); }
        double soma = Base.Soma(r, papel.Valor), relida = Base.Confere(limpa, tab.Colunas[papel.Valor]); bool bateu = Math.Abs(soma - relida) < .005; string total = r.Tipos[papel.Valor] == "dinheiro" ? Base.Dinheiro(soma) : soma.ToString("#,0.##", Pt); if (!bateu) { t.Falhou(painel ? 3 : 2); return "Parei: somei " + total + " e o arquivo salvo dá outro número. Não confie nessa versão; me peça de novo."; }
        string avisos = Fala(r); if (!painel) { t.Vai(2, "Conferindo o total…"); Abre2(limpa, t); return arrumei + " " + avisos + "O total é " + total + ", e conferi: bateu. A sua continua como estava. " + Criar.OndeFica(limpa); }

        t.Vai(2, "Montando o painel no Power BI…"); var p = Monta(r, papel, limpa, Path.Combine(Criar.Pasta(), "Painéis"), Cabe(nome)); t.Olha(); string fraco = MesFraco(r, papel);
        if (Programa() == null)
        {
            string pag = Path.Combine(p.Pasta, Cabe(nome) + ".html"); Relatorio.Salva(pag, Relatorio.Painel(r, papel, nome, bateu)); t.Arquivo = pag; t.Vai(3, "Conferindo o total…"); Abre2(pag, t);
            return arrumei + " " + avisos + "O Power BI Desktop não está instalado, então montei o painel numa página. Total: " + total + ". Conferi: bateu." + fraco + " O projeto do Power BI também ficou pronto na pasta, para quando você instalar.";
        }
        t.Arquivo = p.Arquivo; bool viu; string conf = AbreEConfere(p, total, t, out viu); if (viu && conf.StartsWith("O Power BI deu")) t.Diz("✓ Conferi: bateu"); else if (!viu) t.Falhou(3); return arrumei + " " + avisos + "Montei o painel no Power BI. " + conf + fraco;
    }
    static void Pausa(Trabalho t, int ms) { for (int i = 0; i < ms && !t.Parar; i += 100) Thread.Sleep(100); }
    static string Cabe(string n) { n = Regex.Replace(n, @"[\\/:*?""<>|]", " ").Trim().TrimEnd('.'); return n.Length > 40 ? n.Substring(0, 40).Trim() : n == "" ? "Base" : n; } // caminho comprido demais o Power BI não abre
    static void Abre2(string arq, Trabalho t) { t.Arquivo = arq; Criar.AbreEm(arq); }
    static string Fala(Base.Limpa r) { var l = new List<string>(); if (r.Calculados > 0) l.Add(Base.Conta(r.Calculados, "valor que faltava eu calculei", "valores que faltavam eu calculei")); if (r.DatasRuins > 0) l.Add(Base.Conta(r.DatasRuins, "data não existe e deixei em branco", "datas não existem e deixei em branco")); if (r.SemValor > 0) l.Add(Base.Conta(r.SemValor, "valor ficou em branco porque a base não diz quanto é", "valores ficaram em branco porque a base não diz quanto é")); return l.Count == 0 ? "" : char.ToUpper(l[0][0]) + string.Join("; ", l).Substring(1) + ". "; }
    static string MesFraco(Base.Limpa r, Base.Papel p) { var m = Relatorio.Meses(r, p); if (m.Count < 3) return ""; var x = m.OrderBy(k => k.Value).First(); return " O mês mais fraco foi " + x.Key.ToString(m.Select(k => k.Key.Year).Distinct().Count() > 1 ? "MMMM 'de' yyyy" : "MMMM", Pt) + ", com " + Relatorio.Valor(x.Value, r.Tipos[p.Valor] == "dinheiro" ? "R$" : "") + "."; }

    // ---------- achar a planilha ----------
    static string Acha(string busca, out string porque)
    {
        porque = null; if (busca.StartsWith("=")) { if (File.Exists(busca.Substring(1))) return busca.Substring(1); porque = "Não achei mais o arquivo."; return null; } string aberta = Escritorio.PlanilhaAberta(); if (busca == "*" || busca == "") { if (aberta != null) return aberta; if (busca == "*") { porque = "Não achei nenhuma planilha aberta no Excel. Abra a planilha, ou me diga o nome dela."; return null; } }
        var termos = busca.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).ToList(); if (aberta != null && termos.Count > 0 && termos.All(x => Cerebro.Limpa(Path.GetFileNameWithoutExtension(aberta)).Contains(x.TrimEnd('s')))) return aberta;
        var l = Mais.Arquivos(termos, "xlsx xlsm csv xls tsv").Where(f => !Regex.IsMatch(f.Name, @"\(arrumada\)|^~\$", RegexOptions.IgnoreCase) && f.Length > 20).ToList(); if (l.Count > 0) return l[0].FullName;
        porque = termos.Count == 0 ? "Qual planilha? Me diga um pedaço do nome, por exemplo “arruma a base de vendas”, ou abra ela no Excel." : "Não achei nenhuma planilha com “" + string.Join(" ", termos) + "” no nome, nas suas pastas. Abra ela no Excel e diga “arruma essa planilha”."; return null;
    }

    // ---------- o programa ----------
    public static string Programa()
    {
        string fingido = Environment.GetEnvironmentVariable("IRIS_POWERBI"); if (fingido != null) return fingido == "" ? null : fingido;
        foreach (string p in new[] { Environment.GetEnvironmentVariable("ProgramW6432"), Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), Environment.GetFolderPath(Environment.SpecialFolder.ProgramFilesX86) }) if (!string.IsNullOrEmpty(p)) { string e = Path.Combine(p, @"Microsoft Power BI Desktop\bin\PBIDesktop.exe"); if (File.Exists(e)) return e; }
        string loja = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), @"Microsoft\WindowsApps\PBIDesktopStore.exe"); if (File.Exists(loja)) return loja; return Processos().Count > 0 ? "aberto" : null;
    }
    static List<Process> Processos() { return Process.GetProcesses().Where(p => { try { return p.ProcessName.StartsWith("PBIDesktop", StringComparison.OrdinalIgnoreCase); } catch (Exception) { return false; } }).ToList(); }
    static Process Dono(string nome) { return Processos().FirstOrDefault(p => { try { return p.MainWindowHandle != IntPtr.Zero && p.MainWindowTitle.IndexOf(nome, StringComparison.OrdinalIgnoreCase) >= 0; } catch (Exception) { return false; } }); }

    static string AbreEConfere(Plano p, string total, Trabalho t, out bool viu)
    {
        viu = false; string manual = "Se ele pedir, clique em “Atualizar agora”. O total que tem que aparecer é " + total + "."; try { Process.Start(new ProcessStartInfo(p.Arquivo) { UseShellExecute = true }); }
        catch (Exception) { try { Process.Start(new ProcessStartInfo(Programa(), "\"" + p.Arquivo + "\"") { UseShellExecute = false }); } catch (Exception) { return "Não consegui abrir o Power BI sozinha. O projeto está em " + p.Arquivo + "."; } }
        var sw = Stopwatch.StartNew(); Process dono = null; while (dono == null && sw.Elapsed.TotalSeconds < 150) { t.Olha(); Thread.Sleep(1000); dono = Dono(p.Nome); if (sw.Elapsed.TotalSeconds > 15) t.Diz("Esperando o Power BI abrir…"); } if (dono == null) return "O Power BI demorou para abrir e eu não consegui conferir. " + manual;
        t.Vai(3, "Conferindo o total…"); double? v = null; bool mandei = false; int cliques = 0; sw.Restart(); double espera = 0;
        while (sw.Elapsed.TotalSeconds < 150)
        {
            t.Olha(); if (cliques < 4 && sw.Elapsed.TotalSeconds > espera) { if (Atualiza(dono.MainWindowHandle)) { cliques++; espera = sw.Elapsed.TotalSeconds + 25; } else espera = sw.Elapsed.TotalSeconds + 3; }
            Thread.Sleep(1500); v = NoModelo(p, !mandei && cliques == 0 && sw.Elapsed.TotalSeconds > 35, ref mandei); if (v != null) break;
        }
        if (v == null) v = NaTela(dono.MainWindowHandle, p); if (v == null) return "Abri, mas não consegui ler o total na tela dele para conferir. " + manual; viu = true;
        return Math.Abs(v.Value - p.Total) < .01 ? "O Power BI deu o mesmo total: " + total + ". Conferi: bateu." : "Atenção: a planilha soma " + total + " e o Power BI mostra " + (p.Dinheiro ? Base.Dinheiro(v.Value) : v.Value.ToString("#,0.##", Pt)) + ". Clique em “Atualizar” nele e me peça para conferir de novo.";
    }
    // O projeto abre sem os dados: o próprio Power BI mostra uma faixa com o botão “Atualizar agora”.
    static bool Atualiza(IntPtr h)
    {
        try
        {
            var raiz = AutomationElement.FromHandle(h); var l = raiz.FindAll(TreeScope.Descendants, new OrCondition(new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Button), new PropertyCondition(AutomationElement.ControlTypeProperty, ControlType.Hyperlink))).Cast<AutomationElement>().Select(e => { try { return new { e, n = Cerebro.Limpa(e.Current.Name), ok = e.Current.IsEnabled && !e.Current.IsOffscreen }; } catch (Exception) { return new { e, n = "", ok = false }; } }).Where(x => x.ok).ToList();
            var a = l.FirstOrDefault(x => Regex.IsMatch(x.n, @"^(?:atualizar agora|refresh now|aplicar alteracoes|apply changes)$")) ?? l.FirstOrDefault(x => Regex.IsMatch(x.n, @"^(?:atualizar|refresh)$")); if (a == null) return false; object pt; if (a.e.TryGetCurrentPattern(InvokePattern.Pattern, out pt)) { ((InvokePattern)pt).Invoke(); return true; }
        }
        catch (Exception) { } return false;
    }

    // ---------- perguntar o total para o próprio Power BI ----------
    // Enquanto está aberto, ele roda um motor de dados só nesta máquina. É por ali que o DAX Studio e outras ferramentas externas consultam.
    static double? NoModelo(Plano p, bool manda, ref bool mandei)
    {
        try
        {
            var asm = Biblioteca(); if (asm == null) return null; var tp = asm.GetType("Microsoft.AnalysisServices.AdomdClient.AdomdConnection"); if (tp == null) return null;
            foreach (int porta in Portas())
            {
                using (var c = (IDbConnection)Activator.CreateInstance(tp, "Data Source=localhost:" + porta + ";Connect Timeout=5"))
                {
                    try { c.Open(); } catch (Exception) { continue; } bool nosso = false; using (var k = c.CreateCommand()) { k.CommandText = "SELECT [QueryDefinition] FROM $SYSTEM.TMSCHEMA_PARTITIONS"; try { using (var r = k.ExecuteReader()) while (r.Read()) if (Convert.ToString(r[0]).IndexOf(p.Nome + " (arrumada", StringComparison.OrdinalIgnoreCase) >= 0) nosso = true; } catch (Exception) { } } if (!nosso) continue;
                    if (manda) { mandei = true; try { using (var k = c.CreateCommand()) { k.CommandText = "{\"refresh\":{\"type\":\"full\",\"objects\":[{\"database\":\"" + c.Database + "\"}]}}"; k.CommandTimeout = 90; k.ExecuteNonQuery(); } } catch (Exception) { } } // sem achar o botão, pede a atualização por aqui
                    using (var k = c.CreateCommand()) { k.CommandText = "EVALUATE ROW(\"v\", " + Dax(p.Medida) + ")"; k.CommandTimeout = 20; using (var r = k.ExecuteReader()) if (r.Read() && !r.IsDBNull(0)) return Convert.ToDouble(r[0], CultureInfo.InvariantCulture); }
                }
            }
        }
        catch (Exception) { } return null;
    }
    static Assembly biblioteca; static bool tentou;
    static Assembly Biblioteca()
    {
        if (biblioteca != null || tentou && Processos().Count == 0) return biblioteca; tentou = true; foreach (var p in Processos()) { string d; try { d = Path.GetDirectoryName(p.MainModule.FileName); } catch (Exception) { continue; } foreach (string n in new[] { "Microsoft.PowerBI.AdomdClient.dll", "Microsoft.AnalysisServices.AdomdClient.dll" }) { string a = Path.Combine(d, n); if (File.Exists(a)) try { return biblioteca = Assembly.LoadFrom(a); } catch (Exception) { } } } return null;
    }
    static List<int> Portas()
    {
        var ids = new HashSet<int>(Process.GetProcessesByName("msmdsrv").Select(p => p.Id)); if (ids.Count == 0) return new List<int>(); var r = new List<int>(); using (var p = Process.Start(new ProcessStartInfo("netstat.exe", "-ano -p tcp") { UseShellExecute = false, RedirectStandardOutput = true, CreateNoWindow = true })) { string s = p.StandardOutput.ReadToEnd(); p.WaitForExit(5000); foreach (Match m in Regex.Matches(s, @"127\.0\.0\.1:(\d+)\s+0\.0\.0\.0:0\s+\S+\s+(\d+)")) if (ids.Contains(int.Parse(m.Groups[2].Value))) r.Add(int.Parse(m.Groups[1].Value)); } return r.Distinct().ToList();
    }
    // Última tentativa: ler o número no cartão do painel, como a pessoa leria.
    static double? NaTela(IntPtr h, Plano p)
    {
        try { foreach (var m in Visao.Olha(false, h).Marcas) foreach (Match x in Regex.Matches(m.Nome + " " + m.Valor, @"\d{1,3}(?:\.\d{3})*,\d{2}|\d{1,3}(?:,\d{3})*\.\d{2}")) { string s = x.Value; double v; s = s[s.Length - 3] == ',' ? s.Replace(".", "").Replace(',', '.') : s.Replace(",", ""); if (double.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out v) && Math.Abs(v - p.Total) < .01) return v; } } catch (Exception) { } return null; // só aceita o número igual: outro número na tela pode ser de uma cidade
    }
}
