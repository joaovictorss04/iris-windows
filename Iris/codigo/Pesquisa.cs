// Pesquisa com links (DuckDuckGo, grátis), IA forte opcional (Claude Opus 5.5 pela API da Anthropic) e modelagem no Blender. 20/12/2026.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.Script.Serialization;

public class Achado { public string Titulo = "", Url = "", Trecho = ""; }

public static class Busca
{
    // Resultados da busca, sem anúncios. Só manda o assunto pedido para o DuckDuckGo; nada do computador.
    public static List<Achado> Procura(string q, int n)
    {
        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
        var w = (HttpWebRequest)WebRequest.Create("https://html.duckduckgo.com/html/"); w.Method = "POST"; w.UserAgent = "Mozilla/5.0"; w.ContentType = "application/x-www-form-urlencoded"; w.Timeout = 12000;
        byte[] b = Encoding.UTF8.GetBytes("q=" + Uri.EscapeDataString(q) + "&kl=br-pt"); using (var s = w.GetRequestStream()) s.Write(b, 0, b.Length);
        string h; using (var r = w.GetResponse()) using (var s = new StreamReader(r.GetResponseStream(), Encoding.UTF8)) h = s.ReadToEnd();
        var l = new List<Achado>(); var vistos = new HashSet<string>();
        string[] partes = h.Split(new[] { "class=\"result__a\"" }, StringSplitOptions.None);
        for (int i = 1; i < partes.Length && l.Count < n; i++)
        {
            string p = partes[i]; var u = Regex.Match(p, "href=\"([^\"]+)\""); var t = Regex.Match(p, ">(.*?)</a>", RegexOptions.Singleline); if (!u.Success || !t.Success) continue;
            string url = WebUtility.HtmlDecode(u.Groups[1].Value); var ud = Regex.Match(url, "[?&]uddg=([^&]+)"); if (ud.Success) url = Uri.UnescapeDataString(ud.Groups[1].Value);
            if (!url.StartsWith("http") || url.Contains("duckduckgo.com/y.js") || url.Contains("bing.com/aclick") || vistos.Contains(url)) continue; vistos.Add(url);
            var sn = Regex.Match(p, "class=\"result__snippet\"[^>]*>(.*?)</a>", RegexOptions.Singleline);
            l.Add(new Achado { Url = url, Titulo = Limpa(t.Groups[1].Value), Trecho = sn.Success ? Limpa(sn.Groups[1].Value) : "" });
        }
        return l;
    }
    static string Limpa(string s) { return Regex.Replace(WebUtility.HtmlDecode(Regex.Replace(s, "<.*?>", "")), @"\s+", " ").Trim(); }

    // Resumo curto feito pela IA do próprio PC, só com os trechos achados.
    public static string Resume(string assunto, List<Achado> l, bool cursos)
    {
        var sb = new StringBuilder(); for (int i = 0; i < l.Count; i++) sb.AppendLine((i + 1) + ". " + l[i].Titulo + " — " + l[i].Trecho);
        string sis = cursos
            ? "Você é a Íris. Com base só nos resultados de busca abaixo, diga em até 3 frases curtas, em português do Brasil, quais cursos parecem bons e por quê (gratuito, duração, quem oferece, se aparecer). Não invente nada que não esteja nos trechos. Sem listas, sem formatação."
            : "Você é a Íris. Com base só nos trechos de busca abaixo, explique o assunto em até 3 frases curtas e simples, em português do Brasil, como para alguém que vai começar a estudar. Não invente nada que não esteja nos trechos. Sem listas, sem formatação.";
        string r = Ia.Texto(sis, "Assunto: " + assunto + "\n\nResultados:\n" + sb, 350);
        if (string.IsNullOrWhiteSpace(r)) return null;
        r = Regex.Replace(r.Replace("**", ""), @"\s+", " ").Trim(); return r.Length > 520 ? r.Substring(0, 520).TrimEnd() + "…" : r;
    }
}

// IA forte opcional: usa o Claude Opus 5.5 quando a pessoa deixou uma chave da API da Anthropic (variável ANTHROPIC_API_KEY)
// ou entrou com "ant auth login". Sem isso, tudo fica na IA gratuita do próprio PC.
public static class Forte
{
    const string Modelo = "claude-opus-5-5";
    static string Chave()
    {
        string k = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY"); if (string.IsNullOrEmpty(k)) k = Environment.GetEnvironmentVariable("ANTHROPIC_API_KEY", EnvironmentVariableTarget.User);
        return string.IsNullOrEmpty(k) ? null : k.Trim();
    }
    static string tokenAnt; static DateTime tokenQuando;
    static string TokenAnt() // token curto do "ant auth login"; nunca é gravado nem mostrado
    {
        if (tokenAnt != null && (DateTime.Now - tokenQuando).TotalMinutes < 20) return tokenAnt;
        try
        {
            var p = Process.Start(new ProcessStartInfo("ant", "auth print-credentials --access-token") { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true });
            string t = p.StandardOutput.ReadToEnd().Trim(); p.WaitForExit(8000);
            if (p.ExitCode == 0 && t.Length > 20 && !t.Contains(" ")) { tokenAnt = t; tokenQuando = DateTime.Now; return t; }
        }
        catch (Exception) { }
        return null;
    }
    static bool? tem; static DateTime temQuando;
    public static bool Tem { get { if (tem == null || (DateTime.Now - temQuando).TotalMinutes > 5) { tem = Chave() != null || TokenAnt() != null; temQuando = DateTime.Now; } return tem.Value; } }

    // Uma pergunta só, sem ferramentas. Devolve o texto, ou null se não deu (sem chave, recusa, erro).
    public static string Pede(string sistema, string pedido, string esforco, out string erro)
    {
        erro = null; string k = Chave(), t = k == null ? TokenAnt() : null; if (k == null && t == null) { erro = "sem chave"; return null; }
        ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
        var corpo = new Dictionary<string, object> {
            { "model", Modelo }, { "max_tokens", 16000 }, { "system", sistema },
            { "messages", new object[] { new Dictionary<string, object> { { "role", "user" }, { "content", pedido } } } },
            { "output_config", new Dictionary<string, object> { { "effort", esforco } } },
            { "fallbacks", "default" } };
        var q = (HttpWebRequest)WebRequest.Create("https://api.anthropic.com/v1/messages"); q.Method = "POST"; q.ContentType = "application/json"; q.Timeout = 600000; q.ReadWriteTimeout = 600000;
        q.Headers["anthropic-version"] = "2023-06-01"; q.Headers["anthropic-beta"] = "server-side-fallback-2026-07-01";
        if (k != null) q.Headers["x-api-key"] = k; else q.Headers["Authorization"] = "Bearer " + t;
        byte[] b = Encoding.UTF8.GetBytes(new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.Serialize(corpo)); using (var s = q.GetRequestStream()) s.Write(b, 0, b.Length);
        try
        {
            string txt; using (var r = q.GetResponse()) using (var s = new StreamReader(r.GetResponseStream(), Encoding.UTF8)) txt = s.ReadToEnd();
            var d = (Dictionary<string, object>)new JavaScriptSerializer { MaxJsonLength = int.MaxValue }.DeserializeObject(txt);
            object sr; d.TryGetValue("stop_reason", out sr); if ("refusal".Equals(sr)) { erro = "o Claude recusou esse pedido"; return null; }
            var sb = new StringBuilder();
            foreach (Dictionary<string, object> c in (object[])d["content"]) { object ty, tx; if (c.TryGetValue("type", out ty) && "text".Equals(ty) && c.TryGetValue("text", out tx)) sb.Append(tx); }
            return sb.ToString();
        }
        catch (WebException e)
        {
            var h = e.Response as HttpWebResponse; if (h == null) { erro = "sem conexão com a Anthropic"; return null; }
            int c = (int)h.StatusCode; erro = c == 401 ? "a chave da Anthropic não vale mais" : c == 429 ? "limite de uso da Anthropic, tenta daqui a pouco" : c == 400 && new StreamReader(h.GetResponseStream()).ReadToEnd().Contains("credit") ? "acabaram os créditos da Anthropic" : "a Anthropic respondeu erro " + c;
            if (c == 401) tokenAnt = null; return null;
        }
    }
}

public static class Blender
{
    public static string Exe()
    {
        var l = new List<string>();
        foreach (string raiz in new[] { Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), "Blender Foundation"), @"C:\Program Files (x86)\Steam\steamapps\common\Blender" })
            try { if (Directory.Exists(raiz)) { l.AddRange(Directory.GetFiles(raiz, "blender.exe")); foreach (string d in Directory.GetDirectories(raiz)) l.AddRange(Directory.GetFiles(d, "blender.exe")); } } catch (Exception) { }
        return l.OrderByDescending(x => x).FirstOrDefault();
    }

    const string Regras = "Você escreve scripts Python para o Blender 5.2 (módulo bpy). Responda SÓ com o código Python, sem explicação e sem ```. Regras: " +
        "1) Comece limpando a cena: bpy.ops.object.select_all(action='SELECT'); bpy.ops.object.delete(). " +
        "2) Monte o modelo com primitivas (bpy.ops.mesh.primitive_cube_add, primitive_uv_sphere_add, primitive_cylinder_add, primitive_cone_add, primitive_torus_add), usando location, rotation (em radianos, use math.radians) e scale; dê nomes claros às peças (obj.name). Pode usar modificadores (Bevel, Subdivision, Mirror) e bmesh para formas melhores. " +
        "3) Cores: mat = bpy.data.materials.new(nome); mat.diffuse_color = (r, g, b, 1); e se mat.node_tree existir, pegue o nó 'Principled BSDF' e ponha a mesma cor em inputs['Base Color'].default_value. Aplique com obj.data.materials.append(mat). " +
        "4) Junte as peças: crie um Empty com o nome do modelo e ponha-o como parent das peças. 5) Adicione uma câmera apontando para o modelo e uma luz Sun. " +
        "6) Só importe bpy, bmesh, math, mathutils e random. Nunca leia nem grave arquivos, nunca use os, sys, subprocess, open, eval, exec, rede ou __import__. " +
        "7) Use medidas realistas em metros e proporções certas do objeto real.";
    static readonly Regex Proibido = new Regex(@"\b(os|sys|subprocess|shutil|socket|urllib|requests|ctypes|pathlib|importlib|pickle|webbrowser)\b|\bopen\s*\(|\beval\s*\(|\bexec\s*\(|__import__|\bcompile\s*\(|\bimport\s+(?!(bpy|bmesh|math|mathutils|random)\b)|\bfrom\s+(?!(bpy|bmesh|math|mathutils|random)\b)\w");

    // Gera o script (Claude se tiver chave, senão a IA do PC), confere num Blender escondido e, se rodou sem erro, abre o Blender com o modelo.
    public static string Faz(string exe, string oque, bool forte, Action<string> diz, bool abre = true)
    {
        string pasta = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Iris", "blender"); Directory.CreateDirectory(pasta);
        string arq = Path.Combine(pasta, "modelo-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".py"), erro = null;
        for (int vez = 0; vez < 3; vez++)
        {
            string pedido = "Modele: " + oque + (erro == null ? "" : "\n\nA versão anterior deu este erro no Blender; corrija:\n" + erro);
            string e2 = null, cod = forte ? Forte.Pede(Regras, pedido, "high", out e2) : Ia.Texto(Regras, pedido, 3500);
            if (cod == null) { if (forte && e2 != null && vez == 0) { forte = false; diz("O Claude não respondeu (" + e2 + "). Tentando com a minha IA…"); continue; } return "Não consegui escrever o modelo" + (e2 != null ? ": " + e2 : ".") ; }
            var bloco = Regex.Match(cod, "```(?:python)?\\s*\\n(.*?)```", RegexOptions.Singleline); if (bloco.Success) cod = bloco.Groups[1].Value;
            cod = Regex.Replace(cod, "<think>.*?</think>", "", RegexOptions.Singleline).Trim();
            if (Proibido.IsMatch(cod)) { erro = "o script usou algo proibido (" + Proibido.Match(cod).Value + "); use só bpy, bmesh, math, mathutils e random"; continue; }
            File.WriteAllText(arq, cod, new UTF8Encoding(false)); diz("Conferindo o modelo no Blender…");
            var p = Process.Start(new ProcessStartInfo(exe, "-b --factory-startup --python-exit-code 1 --python \"" + arq + "\"") { UseShellExecute = false, RedirectStandardOutput = true, RedirectStandardError = true, CreateNoWindow = true });
            var saida = p.StandardError.ReadToEndAsync(); string fora = p.StandardOutput.ReadToEnd();
            if (!p.WaitForExit(120000)) { try { p.Kill(); } catch (Exception) { } erro = "o script demorou demais"; continue; }
            if (p.ExitCode == 0) { if (abre) Process.Start(exe, "--python \"" + arq + "\""); return "Abri o Blender com o modelo de " + oque + (forte ? " (feito com o Claude)." : ".") + " Se quiser, me peça ajustes."; }
            var linhas = (fora + "\n" + saida.Result).Split('\n').Where(x => Regex.IsMatch(x, "Error|Traceback|line \\d+", RegexOptions.IgnoreCase)).ToList(); erro = string.Join("\n", linhas.Skip(Math.Max(0, linhas.Count - 8)));
            diz("Deu um erro no modelo; corrigindo (" + (vez + 2) + "ª tentativa)…");
        }
        return "Não consegui montar o modelo sem erro. O último script ficou em " + arq + ".";
    }
}
