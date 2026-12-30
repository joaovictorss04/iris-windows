// Planilha com várias abas e fórmulas escritas à mão (23/12/2026). Quem usa: Planos.cs. O visual é o mesmo das outras planilhas dela (Criar.cs).
using System; using System.Collections.Generic; using System.Globalization; using System.IO; using System.IO.Packaging; using System.Linq; using System.Text; using System.Text.RegularExpressions;
public static partial class Criar
{
    public class Folha
    {
        public string Nome, Lista; public double[] Larguras = new double[0]; public int Congela; public Dictionary<int, double> Altura = new Dictionary<int, double>(); public SortedDictionary<int, SortedDictionary<int, string>> L = new SortedDictionary<int, SortedDictionary<int, string>>();
        void Poe(string c, string xml) { var m = Regex.Match(c, @"^([A-Z])(\d+)$"); int l = int.Parse(m.Groups[2].Value); if (!L.ContainsKey(l)) L[l] = new SortedDictionary<int, string>(); L[l][m.Groups[1].Value[0]] = xml; }
        public void Texto(string c, string t, int s) { Poe(c, t == "" ? "<c r=\"" + c + "\" s=\"" + s + "\"/>" : "<c r=\"" + c + "\" t=\"inlineStr\" s=\"" + s + "\"><is><t xml:space=\"preserve\">" + X(t) + "</t></is></c>"); }
        public void Numero(string c, double v, int s) { Poe(c, "<c r=\"" + c + "\" s=\"" + s + "\"><v>" + v.ToString("R", Inv) + "</v></c>"); }
        public void Formula(string c, string f, int s) { Poe(c, "<c r=\"" + c + "\" s=\"" + s + "\"><f>" + X(f) + "</f></c>"); }
    }
    public static string LivreEm(string nome, string ext) { return Livre(nome, ext); } public static void AbreEm(string arq) { Abre(arq); } public static string OndeFica(string arq) { return Onde(arq); }
    public static void EscreveLivro(string arquivo, string titulo, List<Folha> folhas)
    {
        const string ns = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", rel = "http://schemas.openxmlformats.org/officeDocument/2006/relationships", tipo = "application/vnd.openxmlformats-officedocument.spreadsheetml."; if (File.Exists(arquivo)) File.Delete(arquivo);
        using (var pk = Package.Open(arquivo, FileMode.Create))
        {
            var uL = new Uri("/xl/workbook.xml", UriKind.Relative); var pl = pk.CreatePart(uL, tipo + "sheet.main+xml", CompressionOption.Normal); var abas = new StringBuilder();
            for (int i = 0; i < folhas.Count; i++)
            {
                var f = folhas[i]; var x = new StringBuilder("<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><worksheet xmlns=\"" + ns + "\"><sheetPr><pageSetUpPr fitToPage=\"1\"/></sheetPr><sheetViews><sheetView" + (i == 0 ? " tabSelected=\"1\"" : "") + " showGridLines=\"0\" workbookViewId=\"0\">" + (f.Congela > 0 ? "<pane ySplit=\"" + f.Congela + "\" topLeftCell=\"A" + (f.Congela + 1) + "\" activePane=\"bottomLeft\" state=\"frozen\"/>" : "") + "</sheetView></sheetViews><sheetFormatPr defaultRowHeight=\"17\" customHeight=\"1\"/><cols>");
                for (int k = 0; k < f.Larguras.Length; k++) x.Append("<col min=\"" + (k + 1) + "\" max=\"" + (k + 1) + "\" width=\"" + f.Larguras[k].ToString(Inv) + "\" customWidth=\"1\"/>"); x.Append("</cols><sheetData>");
                foreach (var l in f.L) { double al; x.Append("<row r=\"" + l.Key + "\"" + (f.Altura.TryGetValue(l.Key, out al) ? " ht=\"" + al.ToString(Inv) + "\" customHeight=\"1\"" : "") + ">").Append(string.Concat(l.Value.Values)).Append("</row>"); } x.Append("</sheetData>");
                if (f.Lista != null) x.Append("<dataValidations count=\"1\"><dataValidation type=\"list\" allowBlank=\"0\" showErrorMessage=\"1\" sqref=\"" + f.Lista + "\"><formula1>\"fixa,diminui\"</formula1></dataValidation></dataValidations>");
                x.Append("<pageMargins left=\"0.5\" right=\"0.5\" top=\"0.6\" bottom=\"0.6\" header=\"0.3\" footer=\"0.3\"/><pageSetup paperSize=\"9\" orientation=\"" + (i == 0 ? "landscape" : "portrait") + "\" fitToHeight=\"0\"/></worksheet>");
                var u = new Uri("/xl/worksheets/sheet" + (i + 1) + ".xml", UriKind.Relative); Grava(pk.CreatePart(u, tipo + "worksheet+xml", CompressionOption.Normal), x.ToString()); pl.CreateRelationship(new Uri("worksheets/sheet" + (i + 1) + ".xml", UriKind.Relative), TargetMode.Internal, rel + "/worksheet", "rId" + (i + 1)); abas.Append("<sheet name=\"" + X(f.Nome) + "\" sheetId=\"" + (i + 1) + "\" r:id=\"rId" + (i + 1) + "\"/>");
            }
            Grava(pl, "<?xml version=\"1.0\" encoding=\"UTF-8\" standalone=\"yes\"?><workbook xmlns=\"" + ns + "\" xmlns:r=\"" + rel + "\"><bookViews><workbookView/></bookViews><sheets>" + abas + "</sheets><calcPr calcId=\"191029\" fullCalcOnLoad=\"1\"/></workbook>");
            Grava(pk.CreatePart(new Uri("/xl/styles.xml", UriKind.Relative), tipo + "styles+xml", CompressionOption.Normal), Estilos); pl.CreateRelationship(new Uri("styles.xml", UriKind.Relative), TargetMode.Internal, rel + "/styles", "rId" + (folhas.Count + 1)); pk.CreateRelationship(uL, TargetMode.Internal, rel + "/officeDocument", "rId1"); pk.PackageProperties.Title = titulo; pk.PackageProperties.Creator = "Íris"; pk.PackageProperties.Created = DateTime.Now;
        }
    }
}
