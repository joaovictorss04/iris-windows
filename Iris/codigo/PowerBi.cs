// Painel no Power BI (28/12/2026): monta o projeto do Power BI Desktop (.pbip) a partir da base arrumada (Base.cs).
// É o formato aberto que a Microsoft documenta: pastas com arquivos JSON. Não baixa nada e não precisa de conta.
// Aqui só monta os arquivos; quem abre, manda atualizar e confere o total é o PowerBiTela.cs.
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

public static partial class PowerBi
{
    const string Esquema = "https://developer.microsoft.com/json-schemas/fabric/";
    static Dictionary<string, object> D(params object[] p) { var d = new Dictionary<string, object>(); for (int i = 0; i + 1 < p.Length; i += 2) d[(string)p[i]] = p[i + 1]; return d; }
    static object[] L(params object[] p) { return p; }
    static void Grava(string arq, object o) { Directory.CreateDirectory(Path.GetDirectoryName(arq)); File.WriteAllText(arq, Bonito(new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(o)), new UTF8Encoding(false)); } // sem BOM: o Power BI não abre com
    // Quebra em linhas, para quem quiser ler ou guardar no Git.
    static string Bonito(string j)
    {
        var b = new StringBuilder(); int n = 0; bool asp = false; for (int i = 0; i < j.Length; i++)
        {
            char c = j[i]; if (asp) { b.Append(c); if (c == '\\') b.Append(j[++i]); else if (c == '"') asp = false; continue; } if (c == '"') { asp = true; b.Append(c); continue; }
            if (c == '{' || c == '[') { if (i + 1 < j.Length && (j[i + 1] == '}' || j[i + 1] == ']')) { b.Append(c).Append(j[++i]); continue; } n++; b.Append(c).Append('\n').Append(' ', n * 2); } else if (c == '}' || c == ']') { n--; b.Append('\n').Append(' ', n * 2).Append(c); } else if (c == ',') b.Append(",\n").Append(' ', n * 2); else if (c == ':') b.Append(": "); else b.Append(c);
        }
        return b.ToString();
    }
    static string M(string s) { return "\"" + (s ?? "").Replace("\"", "\"\"") + "\""; } // texto na linguagem M
    static string Dax(string s) { return "[" + (s ?? "").Replace("]", "]]") + "]"; }

    public class Plano { public string Pasta, Arquivo, Nome, Medida, ColunaValor, ColunaMes, ColunaData, Titulo; public List<string> Grupos = new List<string>(); public bool Dinheiro; public double Total; }

    // Monta a pasta do projeto. "planilha" é a base arrumada, que o Power BI vai ler.
    public static Plano Monta(Base.Limpa r, Base.Papel papel, string planilha, string pasta, string nome)
    {
        if (papel.Valor < 0) return null; nome = Regex.Replace(nome, @"[\\/:*?""<>|]", " ").Trim(); var cols = r.T.Colunas; var usados = new HashSet<string>(cols, StringComparer.OrdinalIgnoreCase); Func<string, string> livre = n => { string q = n; for (int i = 2; !usados.Add(q); i++) q = n + " " + i; return q; };
        var p = new Plano { Pasta = Path.Combine(pasta, nome), Nome = nome, ColunaValor = cols[papel.Valor], Dinheiro = r.Tipos[papel.Valor] == "dinheiro", Total = Base.Soma(r, papel.Valor), Titulo = nome }; p.Medida = livre(p.Dinheiro ? "Total em reais" : "Total de " + cols[papel.Valor].ToLower()); p.Arquivo = Path.Combine(p.Pasta, nome + ".pbip");
        if (Directory.Exists(p.Pasta)) foreach (string d in new[] { nome + ".Report", nome + ".SemanticModel" }) if (Directory.Exists(Path.Combine(p.Pasta, d))) Directory.Delete(Path.Combine(p.Pasta, d), true); // só apaga o que ela mesma criou com este nome
        foreach (int g in papel.Grupos.Take(2)) p.Grupos.Add(cols[g]); string mes = null, ordem = null, porMes = null, cor = p.Grupos.Count > 0 ? livre("Cor da barra") : null; if (papel.Data >= 0) { mes = livre("Mês"); ordem = livre("Ordem do mês"); porMes = livre(p.Medida + " por mês"); p.ColunaMes = mes; p.ColunaData = cols[papel.Data]; }

        // ---------- o modelo: colunas, medidas e de onde vêm os dados ----------
        string tab = Base.NomeDaTabela, formato = p.Dinheiro ? "\"R$ \"#,0.00;-\"R$ \"#,0.00" : r.Tipos[papel.Valor] == "inteiro" ? "#,0" : "#,0.00"; var campos = new List<object>(); var tipos = new List<string>();
        for (int i = 0; i < cols.Count; i++)
        {
            string t = r.Tipos[i], dt = t == "data" || t == "datahora" ? "dateTime" : t == "dinheiro" ? "decimal" : t == "inteiro" ? "int64" : t == "numero" || t == "porcentagem" ? "double" : "string", mt = t == "data" ? "type date" : t == "datahora" ? "type datetime" : t == "dinheiro" ? "Currency.Type" : t == "inteiro" ? "Int64.Type" : t == "numero" || t == "porcentagem" ? "type number" : "type text";
            tipos.Add("{" + M(cols[i]) + ", " + mt + "}"); var c = D("name", cols[i], "dataType", dt, "sourceColumn", cols[i], "summarizeBy", dt == "string" || dt == "dateTime" || t == "porcentagem" ? "none" : "sum"); if (dt != "string") c["formatString"] = t == "data" ? "dd/MM/yyyy" : t == "datahora" ? "dd/MM/yyyy HH:mm" : t == "dinheiro" ? "\"R$ \"#,0.00;-\"R$ \"#,0.00" : t == "inteiro" ? "#,0" : t == "porcentagem" ? "0.0%" : "#,0.00"; campos.Add(c);
        }
        var m = new List<string> { "let", "    Fonte = Excel.Workbook(File.Contents(" + M(planilha) + "), null, true),", "    Dados = Fonte{[Item=" + M(tab) + ",Kind=\"Table\"]}[Data],", "    Tipos = Table.TransformColumnTypes(Dados, {" + string.Join(", ", tipos) + "})" }; string fim = "Tipos";
        if (mes != null)
        {
            bool varios = r.Linhas.Where(l => l[papel.Data] is DateTime).Select(l => ((DateTime)l[papel.Data]).Year).Distinct().Count() > 1; string dc = "[#" + M(cols[papel.Data]) + "]"; m[m.Count - 1] += ",";
            m.Add("    ComMes = Table.AddColumn(Tipos, " + M(mes) + ", each if " + dc + " = null then null else {\"jan\", \"fev\", \"mar\", \"abr\", \"mai\", \"jun\", \"jul\", \"ago\", \"set\", \"out\", \"nov\", \"dez\"}{Date.Month(" + dc + ") - 1}" + (varios ? " & \"/\" & Text.End(Text.From(Date.Year(" + dc + ")), 2)" : "") + ", type text),"); m.Add("    ComOrdem = Table.AddColumn(ComMes, " + M(ordem) + ", each if " + dc + " = null then null else Date.Year(" + dc + ") * 100 + Date.Month(" + dc + "), Int64.Type)"); fim = "ComOrdem";
            campos.Add(D("name", mes, "dataType", "string", "sourceColumn", mes, "sortByColumn", ordem, "summarizeBy", "none")); campos.Add(D("name", ordem, "dataType", "int64", "sourceColumn", ordem, "summarizeBy", "none", "formatString", "0", "isHidden", true));
        }
        m.Add("in"); m.Add("    " + fim); string t0 = "'" + tab + "'"; var medidas = new List<object> { D("name", p.Medida, "expression", "SUM(" + t0 + Dax(p.ColunaValor) + ")", "formatString", formato) };
        if (mes != null) medidas.Add(D("name", porMes, "expression", "CALCULATE(" + Dax(p.Medida) + ", NOT ISBLANK(" + t0 + Dax(cols[papel.Data]) + "))", "formatString", formato, "isHidden", true)); // venda sem data entra no total, mas não vira um mês em branco no gráfico
        for (int g = 0; g < p.Grupos.Count; g++) medidas.Add(D("name", g == 0 ? cor : cor + " " + (g + 1), "expression", "IF(RANKX(ALLSELECTED(" + t0 + Dax(p.Grupos[g]) + "), " + Dax(p.Medida) + ") = 1, \"" + Forte + "\", \"" + Fraca + "\")", "isHidden", true));
        string sm = Path.Combine(p.Pasta, nome + ".SemanticModel"), rp = Path.Combine(p.Pasta, nome + ".Report");
        Grava(Path.Combine(sm, "definition.pbism"), D("$schema", Esquema + "item/semanticModel/definitionProperties/1.0.0/schema.json", "version", "4.0", "settings", D()));
        Grava(Path.Combine(sm, "model.bim"), D("compatibilityLevel", 1600, "model", D("culture", "pt-BR", "sourceQueryCulture", "pt-BR", "defaultPowerBIDataSourceVersion", "powerBI_V3", "dataAccessOptions", D("legacyRedirects", true, "returnErrorValuesAsNull", true),
            "tables", L(D("name", tab, "columns", campos, "partitions", L(D("name", tab, "mode", "import", "source", D("type", "m", "expression", m))), "measures", medidas)), "annotations", L(D("name", "__PBI_TimeIntelligenceEnabled", "value", "0")))));

        // ---------- o relatório: uma página com o total, os grupos e os meses ----------
        Grava(Path.Combine(rp, "definition.pbir"), D("$schema", Esquema + "item/report/definitionProperties/2.0.0/schema.json", "version", "4.0", "datasetReference", D("byPath", D("path", "../" + nome + ".SemanticModel"))));
        string de = Path.Combine(rp, "definition"), pg = Path.Combine(de, "pages", "painel"); Grava(Path.Combine(de, "version.json"), D("$schema", Esquema + "item/report/definition/versionMetadata/1.0.0/schema.json", "version", "2.0.0")); Grava(Path.Combine(de, "report.json"), D("$schema", Esquema + "item/report/definition/report/2.0.0/schema.json", "themeCollection", D()));
        Grava(Path.Combine(de, "pages", "pages.json"), D("$schema", Esquema + "item/report/definition/pagesMetadata/1.0.0/schema.json", "pageOrder", L("painel"), "activePageName", "painel")); Grava(Path.Combine(pg, "page.json"), D("$schema", Esquema + "item/report/definition/page/2.0.0/schema.json", "name", "painel", "displayName", "Painel", "displayOption", "FitToPage", "height", 720, "width", 1280));
        int z = 0; Action<string, Dictionary<string, object>, int, int, int, int> visual = (n, v, x, y, w, h) => { Grava(Path.Combine(pg, "visuals", n, "visual.json"), D("$schema", Esquema + "item/report/definition/visualContainer/2.0.0/schema.json", "name", n, "position", D("x", x, "y", y, "z", z * 1000, "height", h, "width", w, "tabOrder", z * 1000), "visual", v)); z++; };
        visual("titulo", D("visualType", "textbox", "objects", D("general", L(D("properties", D("paragraphs", L(D("textRuns", L(D("value", nome, "textStyle", D("fontFamily", "Segoe UI Semibold", "fontSize", "20pt", "color", "#191919")))))))))), 32, 20, 1216, 56);
        visual("total", D("visualType", "card", "query", D("queryState", D("Values", Papel(Medida(tab, p.Medida), tab + "." + p.Medida, p.Medida))), "objects", D("labels", L(D("properties", D("fontSize", Lit("30D"), "labelDisplayUnits", Lit("1D"), "color", Cor("#191919")))), "categoryLabels", L(D("properties", D("show", Lit("true"), "fontSize", Lit("11D"), "color", Cor("#666666"))))), "visualContainerObjects", Moldura(null)), 32, 88, 400, 120);
        int alto = mes == null ? 480 : 260; for (int g = 0; g < p.Grupos.Count; g++) visual("grupo" + (g + 1), Barras(tab, p.Grupos[g], p.Medida, g == 0 ? cor : cor + " " + (g + 1)), g == 0 ? p.Grupos.Count > 1 ? 32 : 448 : 648, g == 0 && p.Grupos.Count == 1 ? 88 : 224, p.Grupos.Count > 1 ? 600 : 800, p.Grupos.Count == 1 ? alto + 136 : alto);
        if (mes != null) visual("meses", Linha(tab, mes, porMes, p.Medida), 32, p.Grupos.Count == 0 ? 224 : 500, 1216, p.Grupos.Count == 0 ? 460 : 200);
        Grava(p.Arquivo, D("$schema", Esquema + "pbip/pbipProperties/1.0.0/schema.json", "version", "1.0", "artifacts", L(D("report", D("path", nome + ".Report"))), "settings", D("enableAutoRecovery", true))); return p;
    }
    const string Forte = "#2370CD", Fraca = "#9DC8F7";
    static object Lit(string v) { return D("expr", D("Literal", D("Value", v))); }
    static object Cor(string hex) { return D("solid", D("color", Lit("'" + hex + "'"))); }
    static object Fonte(string tab) { return D("SourceRef", D("Entity", tab)); }
    static object Coluna(string tab, string c) { return D("Column", D("Expression", Fonte(tab), "Property", c)); }
    static object Medida(string tab, string c) { return D("Measure", D("Expression", Fonte(tab), "Property", c)); }
    static object Papel(object campo, string rf, string nome) { return D("projections", L(D("field", campo, "queryRef", rf, "nativeQueryRef", nome))); }
    static object Moldura(string titulo)
    {
        var d = D("background", L(D("properties", D("show", Lit("true"), "color", Cor("#FFFFFF"), "transparency", Lit("0D")))), "border", L(D("properties", D("show", Lit("true"), "color", Cor("#E3E3E3"), "radius", Lit("8D")))));
        d["title"] = titulo == null ? L(D("properties", D("show", Lit("false")))) : L(D("properties", D("show", Lit("true"), "text", Lit("'" + titulo.Replace("'", "''") + "'"), "fontSize", Lit("12D"), "bold", Lit("true"), "fontColor", Cor("#191919")))); return d;
    }
    static Dictionary<string, object> Barras(string tab, string grupo, string medida, string cor)
    {
        return D("visualType", "clusteredBarChart", "query", D("queryState", D("Category", Papel(Coluna(tab, grupo), tab + "." + grupo, grupo), "Y", Papel(Medida(tab, medida), tab + "." + medida, medida)), "sortDefinition", D("sort", L(D("field", Medida(tab, medida), "direction", "Descending")))),
            "objects", D("dataPoint", L(D("properties", D("fill", D("solid", D("color", D("expr", Medida(tab, cor))))), "selector", D("data", L(D("dataViewWildcard", D("matchingOption", 1)))))), "labels", L(D("properties", D("show", Lit("true"), "labelDisplayUnits", Lit("1D"), "color", Cor("#191919")))), "valueAxis", L(D("properties", D("show", Lit("false")))), "categoryAxis", L(D("properties", D("showAxisTitle", Lit("false"), "labelColor", Cor("#191919"))))), "visualContainerObjects", Moldura(medida + " por " + grupo.ToLower()), "drillFilterOtherVisuals", true);
    }
    static Dictionary<string, object> Linha(string tab, string mes, string medida, string nome)
    {
        return D("visualType", "lineChart", "query", D("queryState", D("Category", Papel(Coluna(tab, mes), tab + "." + mes, mes), "Y", Papel(Medida(tab, medida), tab + "." + medida, medida)), "sortDefinition", D("sort", L(D("field", Coluna(tab, mes), "direction", "Ascending")))),
            "objects", D("dataPoint", L(D("properties", D("defaultColor", Cor(Forte)))), "lineStyles", L(D("properties", D("strokeWidth", Lit("2L"), "showMarker", Lit("true"), "markerSize", Lit("8L")))), "categoryAxis", L(D("properties", D("showAxisTitle", Lit("false"), "labelColor", Cor("#666666")))), "valueAxis", L(D("properties", D("showAxisTitle", Lit("false"), "labelColor", Cor("#666666"), "gridlineColor", Cor("#E3E3E3"), "start", Lit("0D"))))), "visualContainerObjects", Moldura(nome + " mês a mês"), "drillFilterOtherVisuals", true);
    }
}
