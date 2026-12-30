// Prova do e-mail (20/12/2026): roda tudo contra o servidor FALSO do teste (IRIS_EMAIL_TESTE=127.0.0.1:imap:smtp), nunca contra uma conta de verdade.
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

public static class ProvaEmail
{
    public static string Roda(string pasta)
    {
        var sb = new StringBuilder(); int ok = 0, falha = 0;
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("IRIS_EMAIL_TESTE")) || string.IsNullOrEmpty(Environment.GetEnvironmentVariable("IRIS_EMAIL_ARQ"))) return "Recusei: esta prova só roda com IRIS_EMAIL_TESTE e IRIS_EMAIL_ARQ apontando para o teste.";
        Action<string, bool, string> V = (nome, certo, mostra) => { if (certo) ok++; else falha++; sb.AppendLine((certo ? "OK    " : "FALHA ") + nome + (mostra != null ? "\n      → " + mostra.Replace("\n", "\n        ") : "")); };
        Func<Func<string>, Tuple<string, long>> T = f => { var w = Stopwatch.StartNew(); string r = f(); return Tuple.Create(r, w.ElapsedMilliseconds); };
        try
        {
            string arq = Environment.GetEnvironmentVariable("IRIS_EMAIL_ARQ"); if (File.Exists(arq)) File.Delete(arq);
            var r = T(() => Correio.Salva("joao.teste@gmail.com", "errada123")); V("senha errada é recusada e nada é guardado (" + r.Item2 + " ms)", r.Item1.StartsWith("!") && !File.Exists(arq), r.Item1);
            r = T(() => Correio.Salva("joao.teste@gmail.com", "abcd efgh ijkl mnop")); V("conecta com a senha de app em 4 grupos (" + r.Item2 + " ms)", !r.Item1.StartsWith("!") && File.Exists(arq), r.Item1);
            byte[] cofre = File.ReadAllBytes(arq); string cru = Encoding.GetEncoding(28591).GetString(cofre) + Encoding.Unicode.GetString(cofre);
            V("a senha não fica legível no arquivo (" + cofre.Length + " bytes trancados)", !cru.Contains("abcdefghijklmnop") && !cru.Contains("joao.teste"), null);

            r = T(() => Correio.Novos()); V("“tenho e-mail novo?” (" + r.Item2 + " ms)", r.Item1.Contains("3 e-mails não lidos") && r.Item1.Contains("Rodrigo Alves") && r.Item1.Contains("Promoção de Natal"), r.Item1);
            var r2 = T(() => Correio.Novos()); sb.AppendLine("      (de novo, com a conexão aberta: " + r2.Item2 + " ms)");
            int n = Regex.Matches(r.Item1, @"\n\d\. ").Count; string ultimo = r.Item1.Split('\n').FirstOrDefault(l => l.Contains("Rodrigo")) ?? ""; string num = Regex.Match(ultimo, @"^\d").Value;
            r = T(() => Correio.Le(num)); V("“lê o " + num + "º”: acentos, quoted-printable, sem a parte citada (" + r.Item2 + " ms)", r.Item1.Contains("A reunião de amanhã às 10h continua de pé? Preciso da planilha de custos antes.") && !r.Item1.Contains("texto antigo") && r.Item1.Contains("Assunto: Reunião de amanhã"), r.Item1);
            r = T(() => Correio.Novos()); V("ler marca como lido (agora 2 não lidos)", r.Item1.Contains("2 e-mails não lidos"), null);
            r = T(() => Correio.Le("Agência")); V("“lê o e-mail da Agência”: latin-1, anexo ignorado (" + r.Item2 + " ms)", r.Item1.Contains("orçamento da viagem para Recife") && !r.Item1.Contains("JVBER"), r.Item1);
            r = T(() => Correio.Le("Loja")); V("e-mail só em HTML vira texto, sem o estilo (" + r.Item2 + " ms)", r.Item1.Contains("Promoção de Natal") && r.Item1.Contains("50% de desconto") && !r.Item1.Contains("color:red") && !r.Item1.Contains("<p>"), r.Item1);
            r = T(() => Correio.Busca("viagem")); V("“procura e-mail sobre viagem” (" + r.Item2 + " ms)", r.Item1.Contains("Orçamento da viagem"), r.Item1);

            r = T(() => Correio.Le("Rodrigo")); var wr = Stopwatch.StartNew(); string sonda = Environment.GetEnvironmentVariable("IRIS_SEM_IA") == "1" ? "sem IA" : (Ia.Texto("Responda só com a palavra ok.", "teste", 5) ?? "(nulo)"); sb.AppendLine("      IA de teste: " + sonda + " em " + wr.ElapsedMilliseconds + " ms"); wr.Restart();
            var resp = Correio.Resposta("", "dizendo que a reunião continua e que mando a planilha hoje"); sb.AppendLine("      rascunho escrito em " + wr.ElapsedMilliseconds + " ms");
            V("rascunho da resposta: para quem, assunto “Re:” e texto (" + r.Item2 + " ms para achar)", resp.Erro == null && resp.Para == "rodrigo@empresa.com" && resp.Assunto.StartsWith("Re: ") && resp.Texto.Length > 10, resp.Erro ?? ("Para: " + resp.Para + " | Assunto: " + resp.Assunto + "\n" + resp.Texto));
            r = T(() => Correio.Envia(resp)); string env = Directory.GetFiles(pasta, "enviado-*.eml").OrderBy(f => f).Select(f => File.ReadAllText(f)).LastOrDefault() ?? "";
            V("envio da resposta, ligada ao e-mail original (" + r.Item2 + " ms)", r.Item1.StartsWith("Enviado") && Regex.IsMatch(env, @"In-Reply-To: <\d+@falso>", RegexOptions.IgnoreCase) && env.Contains("rodrigo@empresa.com"), r.Item1);
            var novo = Correio.Novo("Rodrigo", "", "perguntando se ele recebeu a planilha");
            V("“manda um e-mail pro Rodrigo”: acha o endereço pelos e-mails antigos", novo.Erro == null && novo.Para == "rodrigo@empresa.com", novo.Erro ?? ("Para: " + novo.Nome + " <" + novo.Para + "> | Assunto: " + novo.Assunto + "\n" + novo.Texto));
            var ruim = new Correio.Rascunho { Para = "rodrigo", Texto = "x" }; V("não envia para endereço inválido", Correio.Envia(ruim).StartsWith("Não enviei"), null);

            r = T(() => Correio.Arquiva()); V("“arquiva esse e-mail” (" + r.Item2 + " ms)", r.Item1.StartsWith("Arquivei"), r.Item1);
            r = T(() => Correio.Le("Loja")); r = T(() => Correio.Lixeira()); V("lixeira (depois do “sim”) (" + r.Item2 + " ms)", r.Item1.StartsWith("Mandei"), r.Item1);
            r = T(() => Correio.Lido("todos")); V("“marca todos como lidos”", r.Item1.StartsWith("Marquei 1") || r.Item1.StartsWith("Já estava"), r.Item1);
            r = T(() => Correio.Novos()); V("caixa conferida no fim", r.Item1.StartsWith("Nenhum"), r.Item1);

            Correio.OlhaAgora(); File.WriteAllText(Path.Combine(pasta, "chegando", "a-importante.eml"), "From: Chefe <chefe@empresa.com>\r\nTo: joao.teste@gmail.com\r\nSubject: Urgente: contrato\r\nDate: " + DateTime.UtcNow.ToString("r").Replace("GMT", "-0000") + "\r\nMessage-ID: <c1@falso>\r\n\r\nPreciso do contrato assinado hoje.\r\n");
            File.WriteAllText(Path.Combine(pasta, "chegando", "b-propaganda.eml"), "From: Loja <ofertas@loja.com>\r\nTo: joao.teste@gmail.com\r\nSubject: Cupom\r\nDate: " + DateTime.UtcNow.ToString("r").Replace("GMT", "-0000") + "\r\nMessage-ID: <c2@falso>\r\n\r\nCupom.\r\n");
            var w = Stopwatch.StartNew(); Correio.OlhaAgora(); string av = Correio.Novidade(); string av2 = Correio.Novidade();
            V("aviso quando chega e-mail importante, e só dele (" + w.ElapsedMilliseconds + " ms)", av != null && av.Contains("Chefe") && av.Contains("Urgente: contrato") && av2 == null, av);
            Correio.OlhaAgora(); V("não avisa o mesmo e-mail duas vezes", Correio.Novidade() == null, null);

            r = T(() => Correio.Resume()); V("“resume meus e-mails” (" + r.Item2 + " ms)", r.Item1.Length > 40 && !r.Item1.StartsWith("Deu um erro"), r.Item1);
            r = T(() => Correio.Esquece()); V("“desconecta meu e-mail” apaga a senha guardada", !File.Exists(arq) && !Correio.Conectado, null);
            V("sem conectar, pede para conectar", Correio.Novos().Contains("conecta meu e-mail"), null);
        }
        catch (Exception e) { falha++; sb.AppendLine("ERRO: " + e); }
        try { Motor.Encerra(); } catch (Exception) { }
        return "Prova do e-mail: " + ok + " OK, " + falha + " falhas\n\n" + sb;
    }
}
