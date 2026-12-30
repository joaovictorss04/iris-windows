// Word, Excel e PowerPoint por dentro (22/12/2026): em português os atalhos deles são outros (Ctrl+S sublinha, Ctrl+N deixa em negrito), então ela fala
// direto com o programa aberto, sem adivinhar tecla. Só mexe no documento que está aberto na frente; apagar pergunta antes (Lugar.cs).
using System;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

public static class Escritorio
{
    public static object Prova; // nas provas: o programa de teste, nunca o que ele estiver usando
    static Action<dynamic> volta; static string voltaDiz; // no Excel, o que ela muda não entra no “desfazer” do programa: ela mesma guarda o que tinha antes
    static dynamic App(string id) { if (Prova != null) return Prova; return Marshal.GetActiveObject(id == "word" ? "Word.Application" : id == "excel" ? "Excel.Application" : "PowerPoint.Application"); }
    static bool Meu(string id) { return id == "word" || id == "excel" || id == "powerpoint"; }
    // O texto do que está aberto; null = não é um deles (lê pela janela).
    public static string Texto(string id)
    {
        if (!Meu(id)) return null; string r = null; try { Vida.NaSta(() =>
        {
            dynamic a = App(id); if (id == "word") { string s = ""; try { if ((int)a.Selection.End - (int)a.Selection.Start > 15) s = (string)a.Selection.Text; } catch (Exception) { } r = s != "" ? "\u0002" + s : (string)a.ActiveDocument.Content.Text; }
            else if (id == "excel") { dynamic u = a.ActiveSheet.UsedRange; int L = Math.Min((int)u.Rows.Count, 200), C = Math.Min((int)u.Columns.Count, 20); var sb = new StringBuilder("Planilha “" + (string)a.ActiveSheet.Name + "”, " + (int)u.Rows.Count + " linhas. Célula escolhida: " + (string)a.ActiveCell.Address(false, false) + " = " + (string)a.ActiveCell.Text + "\n"); object v = u.Value2; var m = v as object[,]; if (m == null) sb.Append(Convert.ToString(v)); else for (int i = 1; i <= L; i++) sb.AppendLine(string.Join(" | ", Enumerable.Range(1, C).Select(c => Convert.ToString(m[i, c])))); r = sb.ToString(); }
            else { var sb = new StringBuilder(); dynamic p = a.ActivePresentation; int n = (int)p.Slides.Count, at = Atual(a); sb.AppendLine("Apresentação com " + n + " slides. Slide na tela: " + at); for (int i = 1; i <= n; i++) { sb.AppendLine("Slide " + i + ":"); foreach (dynamic s in p.Slides[i].Shapes) try { if ((int)s.HasTextFrame != 0) sb.AppendLine((string)s.TextFrame.TextRange.Text); } catch (Exception) { } } r = sb.ToString(); }
        }); } catch (Exception) { return null; } return r;
    }
    // O arquivo da planilha que está aberta. Se ela tem mudança sem salvar (ou mora na nuvem), devolve uma cópia de agora, na pasta temporária: a dele fica como está.
    public static string PlanilhaAberta()
    {
        string r = null; try { Vida.NaSta(() =>
        {
            dynamic a = App("excel"), w = a.ActiveWorkbook; if (w == null) return; string cheio = (string)w.FullName, nome = (string)w.Name; if ((bool)w.Saved && File.Exists(cheio)) { r = cheio; return; }
            string d = Path.Combine(Path.GetTempPath(), "iris-planilha"); Directory.CreateDirectory(d); if (Path.GetExtension(nome) == "") nome += ".xlsx"; string c = Path.Combine(d, nome); if (File.Exists(c)) File.Delete(c); w.SaveCopyAs(c); r = c;
        }); } catch (Exception) { return null; } return r != null && File.Exists(r) ? r : null;
    }
    // .xls de antigamente: o próprio Excel converte uma cópia. null = não tem Excel aqui.
    public static string DoExcelAntigo(string arquivo)
    {
        string r = null; try { Vida.NaSta(() =>
        {
            var t = Type.GetTypeFromProgID("Excel.Application"); if (t == null) return; dynamic a = Activator.CreateInstance(t); try { a.DisplayAlerts = false; dynamic w = a.Workbooks.Open(arquivo, 0, true); string c = Path.Combine(Path.GetTempPath(), Path.GetFileNameWithoutExtension(arquivo) + ".xlsx"); if (File.Exists(c)) File.Delete(c); w.SaveAs(c, 51); w.Close(false); r = c; } finally { a.Quit(); Marshal.FinalReleaseComObject(a); }
        }); } catch (Exception) { return null; } return r;
    }
    static int Atual(dynamic a) { try { return (int)a.SlideShowWindows[1].View.CurrentShowPosition; } catch (Exception) { } try { return (int)a.ActiveWindow.View.Slide.SlideIndex; } catch (Exception) { return 1; } }

    public static string Faz(string id, string q, string x)
    {
        if (Lugar.Prova != null && Prova == null) return "PROVA " + id + " " + q + (x == "" ? "" : " " + x); string nome = id == "word" ? "Word" : id == "excel" ? "Excel" : "PowerPoint", r = ""; var p = q.Split(' '); string arg = p.Length > 1 ? p[1] : "";
        try { Vida.NaSta(() => { dynamic a = App(id); r = id == "word" ? Word(a, p, arg, x) : id == "excel" ? Excel(a, p, arg, x) : Slides(a, p, arg, x); }); }
        catch (Exception e) { return Regex.IsMatch(e.Message, "0x800401E3|indispon|unavailable", RegexOptions.IgnoreCase) ? "Não consegui falar com o " + nome + ". Clique dentro do documento e me peça de novo." : Regex.IsMatch(e.Message, "rejeitad|reject|ocupad|busy", RegexOptions.IgnoreCase) ? "O " + nome + " está ocupado. Se você estiver editando uma célula ou com uma janelinha aberta, feche e me peça de novo." : "O " + nome + " não deixou fazer isso agora."; } return r;
    }
    static string Livre(string pasta, string nome, string ext) { nome = Regex.Replace(Path.GetFileNameWithoutExtension(nome), "[\\\\/:*?\"<>|]", " ").Trim(); if (pasta == "" || pasta.StartsWith("http")) pasta = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments); string c = Path.Combine(pasta, nome + ext); for (int i = 2; File.Exists(c); i++) c = Path.Combine(pasta, nome + " (" + i + ")" + ext); return c; }
    static string Fonte(string x) { string c = Cerebro.Limpa(x); return c.StartsWith("times") ? "Times New Roman" : c.StartsWith("comic") ? "Comic Sans MS" : c.StartsWith("courier") ? "Courier New" : c == "segoe ui" ? "Segoe UI" : c == "century gothic" ? "Century Gothic" : char.ToUpper(c[0]) + c.Substring(1); }
    static string Salva(dynamic a, dynamic d) { if ((string)d.Path == "") { string r = Janelas.Teclas("f12"); return r.StartsWith("Não") ? r : "Esse ainda não tem nome. Abri o Salvar como: escolha o nome e a pasta."; } d.Save(); return "Salvei “" + (string)d.Name + "”."; }
    static readonly string[] Cores = { "vermelh", "azul", "verde", "amarel", "pret", "branc", "laranja", "rox", "rosa", "cinza" }; static readonly int[] Rgb = { 0x2020D0, 0xC06010, 0x408A20, 0x00C8F0, 0x000000, 0xFFFFFF, 0x1A7AF0, 0x9A3A7A, 0x9A50E8, 0x808080 }; // vermelho por último, como o Office guarda
    static int Cor(string c) { int i = Array.FindIndex(Cores, k => c.StartsWith(k)); return i < 0 ? 0 : Rgb[i]; }

    static string Word(dynamic a, string[] p, string arg, string x)
    {
        if ((int)a.Documents.Count == 0 && p[0] != "novo") return "Não tem documento aberto no Word."; dynamic s = p[0] == "novo" ? null : a.Selection, d = p[0] == "novo" ? null : a.ActiveDocument; bool vazia = s != null && (int)s.End == (int)s.Start; string so = vazia ? " Vale para o que você escrever agora." : "";
        switch (p[0])
        {
            case "salva": return Salva(a, d); case "desfaz": return (bool)d.Undo(1) ? "Desfiz no Word." : "Não tem nada para desfazer."; case "refaz": return (bool)d.Redo(1) ? "Refiz." : "Não tem nada para refazer."; case "novo": a.Documents.Add(); return "Documento novo."; case "tudo": s.WholeStory(); return "Selecionei tudo.";
            case "pdf": { string c = Livre((string)d.Path, (string)d.Name, ".pdf"); d.ExportAsFixedFormat(c, 17); return File.Exists(c) ? "Salvei em PDF: “" + Path.GetFileName(c) + "”, na pasta " + Path.GetFileName(Path.GetDirectoryName(c)) + "." : "O PDF não apareceu na pasta."; }
            case "negrito": { bool liga = (int)s.Font.Bold != -1; s.Font.Bold = liga ? 1 : 0; return (liga ? "Em negrito." : "Tirei o negrito.") + so; } case "italico": { bool liga = (int)s.Font.Italic != -1; s.Font.Italic = liga ? 1 : 0; return (liga ? "Em itálico." : "Tirei o itálico.") + so; } case "sublinha": { bool liga = (int)s.Font.Underline != 1; s.Font.Underline = liga ? 1 : 0; return (liga ? "Sublinhado." : "Tirei o sublinhado.") + so; }
            case "alinha": s.ParagraphFormat.Alignment = arg == "centro" ? 1 : arg == "direita" ? 2 : arg == "justo" ? 3 : 0; return arg == "centro" ? "Centralizei." : arg == "justo" ? "Justifiquei." : "Alinhei à " + arg + ".";
            case "fonte": { float n; if (float.TryParse(arg, out n)) s.Font.Size = n; else if (arg == "maior") s.Font.Grow(); else s.Font.Shrink(); float z = (float)s.Font.Size; return (z > 0 && z < 2000 ? "Letra tamanho " + z.ToString("0.#") + "." : arg == "maior" ? "Aumentei a letra." : "Diminuí a letra.") + so; }
            case "cor": s.Font.Color = Cor(arg); return "Mudei a cor." + so; case "pagina-nova": s.InsertBreak(7); return "Página nova."; case "titulo-estilo": s.Style = -2; return "Virou título."; case "lista": s.Range.ListFormat.ApplyBulletDefault(); return "Virou lista.";
            case "apaga": { if (vazia) { s.Expand(3); } string t = ((string)s.Text ?? "").Trim(); if (t == "" ) return "Não tem texto aqui para apagar."; s.Delete(); return "Apaguei “" + (t.Length > 60 ? t.Substring(0, 59) + "…" : t) + "”. Se não era isso, diga “desfaz”."; } case "apaga-tudo": d.Content.Delete(); return "Apaguei o texto. Se não era isso, diga “desfaz”."; case "escreve": s.TypeText(x.Replace("\r", "").Replace("\n", "\v").Replace("\v\v", "\r").Replace("\v", "\r")); return "Escrevi no Word. Se não gostou, diga “desfaz”."; case "onde": return "Você está na página " + (int)s.Information(3) + " de " + (int)d.ComputeStatistics(2) + "."; case "fonte-nome": s.Font.Name = Fonte(x); return "Fonte " + Fonte(x) + "." + so; case "salva-nome": { string c = Livre((string)d.Path, x, ".docx"); d.SaveAs2(c, 16); return "Salvei como “" + Path.GetFileName(c) + "”, na pasta " + Path.GetFileName(Path.GetDirectoryName(c)) + "."; }
            case "conta": { int w = (int)d.ComputeStatistics(0), g = (int)d.ComputeStatistics(2); return "Tem " + w + (w == 1 ? " palavra" : " palavras") + ", em " + g + (g == 1 ? " página." : " páginas."); }
            case "pagina": { int tot = (int)d.ComputeStatistics(2), at = (int)s.Information(3), n = arg == "+" ? at + 1 : arg == "-" ? at - 1 : int.Parse(arg); if (n < 1) return "Você já está na primeira página."; if (n > tot) return arg == "+" ? "Essa já é a última página." : "O documento só tem " + tot + (tot == 1 ? " página." : " páginas."); s.GoTo(1, 1, n); try { a.ActiveWindow.ScrollIntoView(s.Range, true); } catch (Exception) { } return "Página " + n + " de " + tot + "."; }
            case "comeco": s.HomeKey(6); return "No começo do documento."; case "fim": s.EndKey(6); return "No fim do documento.";
            case "procura": { dynamic f = s.Find; f.ClearFormatting(); f.Text = x; f.Forward = true; f.Wrap = 1; f.MatchCase = false; return (bool)f.Execute() ? "Achei “" + x + "”." : "Não tem “" + x + "” nesse documento."; }
            case "troca": { var t = x.Split('|'); if (t[0].Length > 200 || t[1].Length > 200) return "Essa frase é longa demais para eu trocar."; string tudo = (string)d.Content.Text; int n = Regex.Matches(tudo, @"(?<!\w)" + Regex.Escape(t[0]) + @"(?!\w)", RegexOptions.IgnoreCase).Count; if (n == 0) return "Não tem “" + t[0] + "” nesse documento."; dynamic f = d.Content.Find; f.ClearFormatting(); f.Replacement.ClearFormatting(); f.Execute(t[0].Replace("^", "^^"), false, !t[0].Contains(" "), false, false, false, true, 0, false, t[1].Replace("^", "^^"), 2); int sobrou = Regex.Matches((string)d.Content.Text, @"(?<!\w)" + Regex.Escape(t[0]) + @"(?!\w)", RegexOptions.IgnoreCase).Count; return sobrou >= n && !t[1].ToLower().Contains(t[0].ToLower()) ? "O Word não trocou." : "Troquei “" + t[0] + "” por “" + t[1] + "”, " + n + (n == 1 ? " vez" : " vezes") + ". Se não era isso, diga “desfaz”."; }
            case "tabela": { int l = Math.Max(1, Math.Min(50, int.Parse(arg))), c = Math.Max(1, Math.Min(20, int.Parse(p[2]))); s.Collapse(0); dynamic t = d.Tables.Add(s.Range, l, c); t.Borders.Enable = 1; return "Tabela de " + l + " linhas e " + c + " colunas."; }
        }
        return "Isso eu ainda não sei fazer no Word.";
    }

    // Guarda só o endereço: cada pedido fala com o Excel numa conversa nova, e o objeto da conversa anterior não vale mais.
    static dynamic Em(dynamic a, string aba, string onde) { return a.ActiveWorkbook.Sheets[aba].Range(onde); }
    static void Guarda(dynamic a, dynamic faixa, string diz) { object f = faixa.Formula; string s = (string)a.ActiveSheet.Name, e = (string)faixa.Address(false, false); volta = x => { Em(x, s, e).Formula = f; }; voltaDiz = diz; }
    static void Desfazer(object ap, Action<dynamic> como) { dynamic a = ap; string s = (string)a.ActiveSheet.Name, e = (string)a.Selection.Address(false, false); volta = x => { como(Em(x, s, e)); }; voltaDiz = "Voltei como estava."; }
    static bool Soma(dynamic c) { return Regex.IsMatch(Convert.ToString(c.Formula), @"^=SUM\(", RegexOptions.IgnoreCase); }
    // A tabela em volta da célula escolhida, sem a linha do total (senão ela iria parar no meio quando ordenasse).
    static dynamic Tabela(dynamic a) { dynamic f = a.ActiveCell.CurrentRegion; int L = (int)f.Rows.Count, C = (int)f.Columns.Count; for (int c = 1; c <= C && L > 2; c++) if (Soma(f.Cells[L, c])) return f.Resize(L - 1, C); return f; }
    // A coluna de números em volta da célula escolhida (ou só o que ele selecionou).
    static dynamic Coluna(dynamic a, out string onde)
    {
        dynamic s = a.Selection, sh = a.ActiveSheet; if ((int)s.Cells.Count > 1 && (int)s.Rows.Count < 1000000) { onde = (string)s.Address(false, false); return s; } int c = (int)a.ActiveCell.Column, ul = (int)sh.Cells[(int)sh.Rows.Count, c].End(-4162).Row; if (ul > 1 && Soma(sh.Cells[ul, c])) ul--; onde = Regex.Replace((string)sh.Cells[1, c].Address(false, false), @"\d", ""); dynamic f = sh.Range(sh.Cells[1, c], sh.Cells[ul, c]);
        dynamic cab = sh.Cells[1, c].Value2; onde = cab is string && cab != "" ? "“" + cab + "”" : "coluna " + onde; return f;
    }
    static string N(double v) { return v.ToString(Math.Abs(v % 1) < 1e-9 ? "#,##0" : "#,##0.##", new System.Globalization.CultureInfo("pt-BR")); }
    static string Excel(dynamic a, string[] p, string arg, string x)
    {
        if ((int)a.Workbooks.Count == 0 && p[0] != "novo") return "Não tem planilha aberta no Excel."; string on; dynamic sh = p[0] == "novo" ? null : a.ActiveSheet, wf = a.WorksheetFunction; string moeda = "R$ #,##0.00";
        if (p[0] != "desfaz" && !Regex.IsMatch(p[0], "^(?:salva|media|maior|menor|celula|procura|tudo)$")) { volta = null; }
        switch (p[0])
        {
            case "salva": return Salva(a, a.ActiveWorkbook); case "novo": a.Workbooks.Add(); return "Planilha nova."; case "tudo": sh.UsedRange.Select(); return "Selecionei tudo.";
            case "desfaz": if (volta != null) { var v = volta; volta = null; v(a); return voltaDiz; } try { a.CommandBars.ExecuteMso("Undo"); return "Desfiz no Excel."; } catch (Exception) { return "Não tem nada para desfazer."; } case "refaz": try { a.CommandBars.ExecuteMso("Redo"); return "Refiz."; } catch (Exception) { return "Não tem nada para refazer."; }
            case "pdf": { string c = Livre((string)a.ActiveWorkbook.Path, (string)a.ActiveWorkbook.Name, ".pdf"); sh.ExportAsFixedFormat(0, c); return File.Exists(c) ? "Salvei em PDF: “" + Path.GetFileName(c) + "”, na pasta " + Path.GetFileName(Path.GetDirectoryName(c)) + "." : "O PDF não apareceu na pasta."; }
            case "negrito": { dynamic s = a.Selection; object b = s.Font.Bold; bool era = b is bool && (bool)b; s.Font.Bold = !era; Desfazer((object)a, k => { k.Font.Bold = era; }); return era ? "Tirei o negrito." : "Em negrito."; } case "italico": { dynamic s = a.Selection; object b = s.Font.Italic; bool era = b is bool && (bool)b; s.Font.Italic = !era; Desfazer((object)a, k => { k.Font.Italic = era; }); return era ? "Tirei o itálico." : "Em itálico."; } case "sublinha": { dynamic s = a.Selection; object b = s.Font.Underline; bool era = Convert.ToString(b) == "2"; s.Font.Underline = era ? -4142 : 2; Desfazer((object)a, k => { k.Font.Underline = era ? 2 : -4142; }); return era ? "Tirei o sublinhado." : "Sublinhado."; }
            case "alinha": { dynamic s = a.Selection; object era = s.HorizontalAlignment; s.HorizontalAlignment = arg == "centro" ? -4108 : arg == "direita" ? -4152 : -4131; if (!(era is DBNull)) Desfazer((object)a, k => { k.HorizontalAlignment = era; }); return arg == "centro" ? "Centralizei." : "Alinhei à " + arg + "."; }
            case "fonte": { dynamic s = a.Selection; object z = s.Font.Size; double n, t = z is double ? (double)z : 11; if (!double.TryParse(arg, out n)) n = Math.Max(6, t + (arg == "maior" ? 2 : -2)); s.Font.Size = n; if (z is double) Desfazer((object)a, k => { k.Font.Size = t; }); return "Letra tamanho " + n.ToString("0.#") + "."; } case "cor": { dynamic s = a.Selection; object era = s.Font.Color; s.Font.Color = Cor(arg); if (!(era is DBNull)) Desfazer((object)a, k => { k.Font.Color = era; }); return "Mudei a cor da letra."; }
            case "fundo": { dynamic s = a.Selection; object era = s.Interior.ColorIndex, eraC = s.Interior.Color; s.Interior.Color = Cor(arg); if (!(era is DBNull)) Desfazer((object)a, k => { if (Convert.ToInt32(era) == -4142) k.Interior.ColorIndex = -4142; else k.Interior.Color = eraC; }); return "Pintei."; }
            case "soma":
                {
                    dynamic f = Coluna(a, out on); if ((double)wf.Count(f) == 0) return "Não achei números em " + on + "."; double t = (double)wf.Sum(f); int c = (int)f.Column + (int)f.Columns.Count - 1; dynamic fim = sh.Cells[(int)f.Row + (int)f.Rows.Count, c]; if ((int)f.Columns.Count > 1) return "A soma de " + on + " é " + N(t) + ".";
                    if (Soma(fim)) return "A soma já está na " + (string)fim.Address(false, false) + ": " + (string)fim.Text + "."; if (Convert.ToString(fim.Formula) != "") return "A soma de " + on + " é " + N(t) + ". Não escrevi porque a célula de baixo já tem algo.";
                    Guarda(a, fim, "Tirei a soma."); fim.Formula = "=SUM(" + (string)f.Address(false, false) + ")"; fim.Select(); return "A soma de " + on + " é " + N(t) + ". Coloquei na " + (string)fim.Address(false, false) + ".";
                }
            case "total": { dynamic f = Coluna(a, out on); if ((double)wf.Count(f) == 0) return "Não achei números em " + on + "."; return "A soma de " + on + " é " + N((double)wf.Sum(f)) + "."; }
            case "fonte-nome": { dynamic s = a.Selection; object era = s.Font.Name; s.Font.Name = Fonte(x); if (era is string) Desfazer((object)a, k => { k.Font.Name = era; }); return "Fonte " + Fonte(x) + "."; } case "salva-nome": { string c = Livre((string)a.ActiveWorkbook.Path, x, ".xlsx"); a.ActiveWorkbook.SaveAs(c, 51); return "Salvei como “" + Path.GetFileName(c) + "”, na pasta " + Path.GetFileName(Path.GetDirectoryName(c)) + "."; }
            case "ordena-por": { dynamic f = Tabela(a); for (int c = 1; c <= (int)f.Columns.Count; c++) if (Cerebro.Limpa(Convert.ToString(f.Cells[1, c].Value2)).Contains(Cerebro.Limpa(x))) { string nm = Convert.ToString(f.Cells[1, c].Value2); f.Sort(f.Cells[1, c], 1, Type.Missing, Type.Missing, 1, Type.Missing, 1, 1); return "Ordenei por “" + nm + "”."; } return "Não achei a coluna “" + x + "” nessa tabela."; }
            case "media": { dynamic f = Coluna(a, out on); return (double)wf.Count(f) == 0 ? "Não achei números em " + on + "." : "A média de " + on + " é " + N((double)wf.Average(f)) + "."; } case "maior": { dynamic f = Coluna(a, out on); return (double)wf.Count(f) == 0 ? "Não achei números em " + on + "." : "O maior de " + on + " é " + N((double)wf.Max(f)) + "."; } case "menor": { dynamic f = Coluna(a, out on); return (double)wf.Count(f) == 0 ? "Não achei números em " + on + "." : "O menor de " + on + " é " + N((double)wf.Min(f)) + "."; }
            case "linha": { int l = (int)a.ActiveCell.Row; sh.Rows[l].Insert(); volta = x2 => { x2.ActiveSheet.Rows[l].Delete(); }; voltaDiz = "Tirei a linha nova."; return "Linha nova em cima da " + (l + 1) + "."; } case "coluna": { int c = (int)a.ActiveCell.Column; sh.Columns[c].Insert(); volta = x2 => { x2.ActiveSheet.Columns[c].Delete(); }; voltaDiz = "Tirei a coluna nova."; return "Coluna nova."; }
            case "linha-tira": { int l = (int)a.ActiveCell.Row; sh.Rows[l].Delete(); return "Apaguei a linha " + l + "."; } case "coluna-tira": a.ActiveCell.EntireColumn.Delete(); return "Apaguei a coluna.";
            case "moeda": case "porcento": { dynamic s = a.Selection; object era = s.NumberFormat; s.NumberFormat = p[0] == "moeda" ? moeda : "0%"; if (era is string) Desfazer((object)a, k => { k.NumberFormat = era; }); return p[0] == "moeda" ? "Em reais." : "Em porcentagem."; }
            case "ajusta": sh.UsedRange.Columns.AutoFit(); return "Ajustei a largura das colunas."; case "congela": { dynamic w = a.ActiveWindow; w.FreezePanes = false; w.ScrollRow = 1; w.SplitColumn = 0; w.SplitRow = 1; w.FreezePanes = true; return "A primeira linha agora fica parada."; }
            case "filtro": if ((bool)sh.AutoFilterMode) { sh.AutoFilterMode = false; return "Tirei os filtros."; } if ((int)a.ActiveCell.CurrentRegion.Cells.Count < 2) return "Clique dentro da tabela e me peça de novo."; a.ActiveCell.CurrentRegion.AutoFilter(); return "Coloquei filtro nas colunas.";
            case "grafico": { dynamic f = (int)a.Selection.Cells.Count > 1 ? a.Selection : Tabela(a); if ((double)wf.Count(f) == 0) return "Não achei números para o gráfico. Clique na tabela e me peça de novo."; dynamic g = sh.Shapes.AddChart2(201, 51, (double)f.Left + (double)f.Width + 20, (double)f.Top + 10); g.Chart.SetSourceData(f); string gn = (string)g.Name; volta = x2 => { x2.ActiveSheet.Shapes[gn].Delete(); }; voltaDiz = "Tirei o gráfico."; return "Fiz o gráfico com " + (string)f.Address(false, false) + "."; }
            case "ordena": { dynamic f = Tabela(a); if ((int)f.Rows.Count < 3) return "Não achei uma tabela aqui. Clique dentro dela e me peça de novo."; f.Sort(a.ActiveCell, arg == "-" ? 2 : 1, Type.Missing, Type.Missing, 1, Type.Missing, 1, 0); return arg == "-" ? "Ordenei do maior para o menor." : "Ordenei em ordem crescente."; }
            case "celula": { if (arg == "") { string t = (string)a.ActiveCell.Text, fo = Convert.ToString(a.ActiveCell.Formula); return (string)a.ActiveCell.Address(false, false) + ": " + (t == "" ? "vazia" : t) + (fo.StartsWith("=") ? ", feita com a conta " + (string)a.ActiveCell.FormulaLocal : "") + "."; } dynamic c = sh.Range(arg); c.Select(); if (x == "") return "Na " + arg + ": " + ((string)c.Text == "" ? "vazia" : (string)c.Text) + "."; volta = null; string antes = (string)c.Text; Guarda(a, c, "Voltei a " + arg + " como estava."); if (x.StartsWith("=")) x = "'" + x; c.FormulaLocal = x; return "Coloquei " + (string)c.Text + " na " + arg + (antes == "" ? "" : ", no lugar de “" + antes + "”") + "."; }
            case "aba": { int i = (int)sh.Index + (arg == "+" ? 1 : -1), n = (int)a.ActiveWorkbook.Sheets.Count; if (i < 1 || i > n) return arg == "+" ? "Essa já é a última aba." : "Essa já é a primeira aba."; a.ActiveWorkbook.Sheets[i].Activate(); return "Aba “" + (string)a.ActiveSheet.Name + "”."; } case "aba-nova": a.ActiveWorkbook.Sheets.Add(Type.Missing, a.ActiveWorkbook.Sheets[(int)a.ActiveWorkbook.Sheets.Count]); return "Criei a aba “" + (string)a.ActiveSheet.Name + "”.";
            case "procura": { dynamic f = sh.Cells.Find(x, a.ActiveCell, -4163, 2); if (f == null) return "Não tem “" + x + "” nessa planilha."; f.Select(); return "Achei na " + (string)f.Address(false, false) + ": " + (string)f.Text + "."; }
        }
        return "Isso eu ainda não sei fazer no Excel.";
    }

    static string Slides(dynamic a, string[] p, string arg, string x)
    {
        if ((int)a.Presentations.Count == 0 && p[0] != "novo") return "Não tem apresentação aberta no PowerPoint."; if (p[0] == "novo") { a.Presentations.Add(); return "Apresentação nova."; } dynamic d = a.ActivePresentation; int tot = (int)d.Slides.Count, at = tot == 0 ? 0 : Atual(a); bool show = (int)a.SlideShowWindows.Count > 0; if (tot == 0 && !Regex.IsMatch(p[0], "^(?:slide-novo|salva|conta|desfaz)$")) return "Essa apresentação ainda não tem slides. Diga “novo slide”.";
        switch (p[0])
        {
            case "salva": return Salva(a, d); case "desfaz": try { a.CommandBars.ExecuteMso("Undo"); return "Desfiz no PowerPoint."; } catch (Exception) { return "Não tem nada para desfazer."; } case "refaz": try { a.CommandBars.ExecuteMso("Redo"); return "Refiz."; } catch (Exception) { return "Não tem nada para refazer."; }
            case "pdf": { string c = Livre((string)d.Path, (string)d.Name, ".pdf"); d.SaveCopyAs(c, 32); return File.Exists(c) ? "Salvei em PDF: “" + Path.GetFileName(c) + "”, na pasta " + Path.GetFileName(Path.GetDirectoryName(c)) + "." : "O PDF não apareceu na pasta."; }
            case "salva-nome": { string c = Livre((string)d.Path, x, ".pptx"); d.SaveAs(c, 24); return "Salvei como “" + Path.GetFileName(c) + "”, na pasta " + Path.GetFileName(Path.GetDirectoryName(c)) + "."; }
            case "slide": { if (arg == "9999") arg = tot.ToString(); if (show) { dynamic v = a.SlideShowWindows[1].View; if (arg == "+") v.Next(); else if (arg == "-") v.Previous(); else v.GotoSlide(Math.Min(tot, Math.Max(1, int.Parse(arg)))); return "Slide " + Atual(a) + "."; } int n = arg == "+" ? at + 1 : arg == "-" ? at - 1 : int.Parse(arg); if (n < 1) return "Esse já é o primeiro slide."; if (n > tot) return arg == "+" ? "Esse já é o último slide." : "Só tem " + tot + " slides."; a.ActiveWindow.View.GotoSlide(n); return "Slide " + n + " de " + tot + "."; }
            case "apresenta": d.SlideShowSettings.Run(); return "Apresentação na tela. Diga “próximo” para passar."; case "apresenta-sai": if (!show) return "A apresentação não está rodando."; a.SlideShowWindows[1].View.Exit(); return "Saí da apresentação.";
            case "slide-novo": { dynamic lay = tot > 0 ? d.Slides[at].CustomLayout : d.SlideMaster.CustomLayouts[1]; if (tot > 0 && at == 1) try { lay = d.SlideMaster.CustomLayouts[2]; } catch (Exception) { } d.Slides.AddSlide(at + 1, lay); a.ActiveWindow.View.GotoSlide(at + 1); return "Slide novo, o " + (at + 1) + "."; }
            case "slide-copia": d.Slides[at].Duplicate(); a.ActiveWindow.View.GotoSlide(at + 1); return "Dupliquei o slide " + at + "."; case "slide-tira": d.Slides[at].Delete(); return "Apaguei o slide " + at + ". Se não era isso, diga “desfaz”."; case "conta": return "Você está no slide " + at + " de " + tot + ".";
            case "titulo": { dynamic sl = d.Slides[at], t = null; try { if ((int)sl.Shapes.HasTitle != 0) t = sl.Shapes.Title; else t = sl.Shapes.AddTitle(); } catch (Exception) { return "Esse slide não tem lugar para título."; } t.TextFrame.TextRange.Text = char.ToUpper(x[0]) + x.Substring(1); return "Título do slide " + at + ": “" + (string)t.TextFrame.TextRange.Text + "”."; } case "tudo": d.Slides[at].Shapes.SelectAll(); return "Selecionei tudo deste slide.";
        }
        dynamic f = null; try { dynamic s = a.ActiveWindow.Selection; int tp = (int)s.Type; if (tp == 3) f = s.TextRange; else if (tp == 2) f = s.ShapeRange.TextFrame.TextRange; } catch (Exception) { } if (f == null) return "Selecione o texto no slide e me peça de novo.";
        switch (p[0])
        {
            case "negrito": { bool l = (int)f.Font.Bold != -1; f.Font.Bold = l ? -1 : 0; return l ? "Em negrito." : "Tirei o negrito."; } case "italico": { bool l = (int)f.Font.Italic != -1; f.Font.Italic = l ? -1 : 0; return l ? "Em itálico." : "Tirei o itálico."; } case "sublinha": { bool l = (int)f.Font.Underline != -1; f.Font.Underline = l ? -1 : 0; return l ? "Sublinhado." : "Tirei o sublinhado."; }
            case "fonte-nome": f.Font.Name = Fonte(x); return "Fonte " + Fonte(x) + ".";
            case "alinha": f.ParagraphFormat.Alignment = arg == "centro" ? 2 : arg == "direita" ? 3 : 1; return arg == "centro" ? "Centralizei." : "Alinhei à " + arg + "."; case "fonte": { float n, z = (float)f.Font.Size; if (!float.TryParse(arg, out n)) n = Math.Max(6, (z > 0 ? z : 18) + (arg == "maior" ? 4 : -4)); f.Font.Size = n; return "Letra tamanho " + n.ToString("0.#") + "."; } case "cor": f.Font.Color.RGB = Cor(arg); return "Mudei a cor.";
        }
        return "Isso eu ainda não sei fazer no PowerPoint.";
    }
}
