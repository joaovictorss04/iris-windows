// Figma e desenhos (22/12/2026): "cria um novo projeto no Figma de um dinossauro", "coloca um quadrado vermelho", "desenha três estrelas".
// O desenho é vetor de verdade (SVG), colado na tela do Figma: dá para mudar cor e tamanho depois. O que ele tinha copiado volta para a área de transferência.
// Só desenha o que ela sabe; se não souber, diz. Não publica, não compartilha e não apaga nada.
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows.Automation;

public static class Desenho
{
    const RegexOptions I = RegexOptions.IgnoreCase;
    // {c} = a cor pedida (ou a do próprio desenho), {d} = a mesma, mais escura. Cada um cabe em 400 x 400.
    class Forma { public string Nome, Diz, Cor, Svg; public bool Fem; }
    static readonly Forma[] Formas = {
        F("quadrado", "quadrados?|caixa quadrada", "#4F7CFF", "<rect x='50' y='50' width='300' height='300' fill='{c}'/>"),
        F("retângulo", "retangulos?|barra", "#4F7CFF", "<rect x='20' y='100' width='360' height='200' fill='{c}'/>"),
        F("círculo", "circulos?|bola|bolas|bolinhas?|redondo", "#FF6B5E", "<circle cx='200' cy='200' r='150' fill='{c}'/>"),
        F("oval", "oval|ovais|elipses?", "#FF6B5E", "<ellipse cx='200' cy='200' rx='185' ry='115' fill='{c}'/>"),
        F("triângulo", "triangulos?", "#FFB020", "<path d='M200 50 L360 340 L40 340 Z' fill='{c}'/>"),
        F("losango", "losangos?", "#9B6BFF", "<path d='M200 30 L350 200 L200 370 L50 200 Z' fill='{c}'/>"),
        F("hexágono", "hexagonos?", "#2BB8A3", "<path d='M115 53 L285 53 L370 200 L285 347 L115 347 L30 200 Z' fill='{c}'/>"),
        F("linha", "linhas?|risco|traco", "#222222", "<path d='M30 200 L370 200' stroke='{c}' stroke-width='6' stroke-linecap='round' fill='none'/>", true),
        F("seta", "setas?|flechas?", "#222222", "<path d='M30 200 L350 200 M260 110 L350 200 L260 290' stroke='{c}' stroke-width='24' stroke-linecap='round' stroke-linejoin='round' fill='none'/>", true),
        F("estrela", "estrelas?", "#FFC53D", "<path d='M200 30 L250 145 L375 157 L281 240 L309 362 L200 298 L91 362 L119 240 L25 157 L150 145 Z' fill='{c}'/>", true),
        F("coração", "coracao|coracoes|coracaozinho", "#F0415C", "<path d='M200 355 C70 260 30 195 30 135 C30 80 72 45 118 45 C155 45 184 66 200 98 C216 66 245 45 282 45 C328 45 370 80 370 135 C370 195 330 260 200 355 Z' fill='{c}'/>"),
        F("botão", "botao|botoes", "#4F7CFF", "<rect x='40' y='145' width='320' height='110' rx='55' fill='{c}'/><text x='200' y='215' font-family='Inter, Arial' font-size='44' font-weight='600' text-anchor='middle' fill='#FFFFFF'>Botão</text>"),
        F("sol", "sol|sois", "#FFC53D", "<g stroke='{c}' stroke-width='20' stroke-linecap='round'><path d='M200 25 V70 M200 330 V375 M25 200 H70 M330 200 H375 M76 76 L108 108 M292 292 L324 324 M324 76 L292 108 M108 292 L76 324'/></g><circle cx='200' cy='200' r='92' fill='{c}'/>"),
        F("lua", "lua|luas", "#F3D98B", "<path d='M255 45 A160 160 0 1 0 355 270 A130 130 0 1 1 255 45 Z' fill='{c}'/>", true),
        F("nuvem", "nuvem|nuvens", "#B9D7F5", "<path d='M110 300 A65 65 0 0 1 105 170 A95 95 0 0 1 285 140 A82 82 0 0 1 300 300 Z' fill='{c}'/>", true),
        F("árvore", "arvores?|arvorezinha", "#3FA65A", "<rect x='178' y='240' width='44' height='130' rx='8' fill='#8A5A36'/><circle cx='200' cy='115' r='85' fill='{c}'/><circle cx='130' cy='185' r='72' fill='{d}'/><circle cx='270' cy='185' r='72' fill='{c}'/><circle cx='200' cy='205' r='70' fill='{c}'/>", true),
        F("flor", "flor|flores|florzinha", "#F2719A", "<path d='M200 230 V375' stroke='#3FA65A' stroke-width='14' stroke-linecap='round'/><path d='M200 330 C240 285 285 290 300 300 C280 340 235 350 200 330 Z' fill='#3FA65A'/><g fill='{c}'><circle cx='200' cy='75' r='48'/><circle cx='271' cy='127' r='48'/><circle cx='244' cy='210' r='48'/><circle cx='156' cy='210' r='48'/><circle cx='129' cy='127' r='48'/></g><circle cx='200' cy='150' r='42' fill='#FFC53D'/>", true),
        F("casa", "casas?|casinha", "#F4C27A", "<rect x='75' y='185' width='250' height='175' fill='{c}'/><path d='M200 45 L365 195 L35 195 Z' fill='#C8503C'/><rect x='172' y='255' width='62' height='105' rx='4' fill='#7A4A2B'/><circle cx='221' cy='310' r='5' fill='#FFC53D'/><rect x='98' y='220' width='52' height='52' fill='#BFE3F7'/><rect x='256' y='220' width='52' height='52' fill='#BFE3F7'/>", true),
        F("carro", "carros?|carrinho", "#E5484D", "<path d='M25 265 V215 C25 195 40 185 62 182 L98 178 L140 122 C146 114 154 110 165 110 H255 C266 110 275 114 282 122 L325 180 L352 186 C368 190 377 200 377 217 V265 Z' fill='{c}'/><path d='M125 178 L158 134 H198 V178 Z M212 134 H254 L290 178 H212 Z' fill='#CFE8F7'/><circle cx='110' cy='268' r='42' fill='#2B2B2B'/><circle cx='110' cy='268' r='18' fill='#D0D0D0'/><circle cx='295' cy='268' r='42' fill='#2B2B2B'/><circle cx='295' cy='268' r='18' fill='#D0D0D0'/><circle cx='362' cy='215' r='9' fill='#FFE08A'/>"),
        F("rosto feliz", "rosto feliz|rosto|carinha feliz|carinha|smile|emoji|sorriso", "#FFD23F", "<circle cx='200' cy='200' r='165' fill='{c}'/><ellipse cx='145' cy='160' rx='16' ry='25' fill='#3A2A10'/><ellipse cx='255' cy='160' rx='16' ry='25' fill='#3A2A10'/><path d='M115 235 C145 310 255 310 285 235' stroke='#3A2A10' stroke-width='16' stroke-linecap='round' fill='none'/>"),
        F("boneco", "bonecos?|bonequinho|pessoa|homem|pessoinha", "#4F7CFF", "<rect x='150' y='262' width='42' height='112' rx='20' fill='#2F3A56'/><rect x='208' y='262' width='42' height='112' rx='20' fill='#2F3A56'/><path d='M150 165 L92 245' stroke='#F1C6A0' stroke-width='30' stroke-linecap='round'/><path d='M250 165 L308 245' stroke='#F1C6A0' stroke-width='30' stroke-linecap='round'/><rect x='138' y='138' width='124' height='150' rx='34' fill='{c}'/><circle cx='200' cy='80' r='56' fill='#F1C6A0'/><path d='M145 74 C145 18 255 18 255 74 C225 52 175 52 145 74 Z' fill='#5A3A22'/><circle cx='182' cy='86' r='6' fill='#2B2B2B'/><circle cx='218' cy='86' r='6' fill='#2B2B2B'/><path d='M182 106 Q200 120 218 106' stroke='#2B2B2B' stroke-width='5' stroke-linecap='round' fill='none'/>"),
        F("gato", "gatos?|gatinho|gata", "#F2A65A", "<path d='M300 330 C375 320 375 230 340 215' stroke='{c}' stroke-width='26' stroke-linecap='round' fill='none'/><ellipse cx='200' cy='300' rx='105' ry='80' fill='{c}'/><path d='M98 140 L92 40 L165 88 Z M302 140 L308 40 L235 88 Z' fill='{c}'/><path d='M112 105 L108 66 L140 88 Z M288 105 L292 66 L260 88 Z' fill='#F7C6C0'/><ellipse cx='200' cy='158' rx='110' ry='92' fill='{c}'/><ellipse cx='160' cy='150' rx='13' ry='19' fill='#2B2B2B'/><ellipse cx='240' cy='150' rx='13' ry='19' fill='#2B2B2B'/><path d='M188 182 H212 L200 196 Z' fill='#D9626A'/><path d='M200 196 Q184 216 168 204 M200 196 Q216 216 232 204' stroke='#2B2B2B' stroke-width='5' stroke-linecap='round' fill='none'/><path d='M60 170 L125 182 M60 205 L125 197 M340 170 L275 182 M340 205 L275 197' stroke='#2B2B2B' stroke-width='4' stroke-linecap='round'/><ellipse cx='155' cy='368' rx='34' ry='17' fill='{d}'/><ellipse cx='245' cy='368' rx='34' ry='17' fill='{d}'/>"),
        F("cachorro", "cachorros?|cachorrinho|cao|dog", "#C58B55", "<path d='M302 300 C350 290 365 250 352 222' stroke='{c}' stroke-width='26' stroke-linecap='round' fill='none'/><ellipse cx='200' cy='300' rx='106' ry='80' fill='{c}'/><ellipse cx='200' cy='150' rx='105' ry='95' fill='{c}'/><path d='M108 85 C50 80 40 190 78 222 C112 225 122 150 125 95 Z M292 85 C350 80 360 190 322 222 C288 225 278 150 275 95 Z' fill='{d}'/><ellipse cx='200' cy='195' rx='58' ry='44' fill='#F6E3CC'/><circle cx='160' cy='138' r='14' fill='#2B2B2B'/><circle cx='240' cy='138' r='14' fill='#2B2B2B'/><ellipse cx='200' cy='174' rx='21' ry='15' fill='#2B2B2B'/><path d='M200 189 V206 M172 206 Q186 220 200 206 Q214 220 228 206' stroke='#2B2B2B' stroke-width='5' stroke-linecap='round' fill='none'/><path d='M188 214 H212 V232 A12 12 0 0 1 188 232 Z' fill='#EE7680'/><ellipse cx='155' cy='368' rx='36' ry='17' fill='{d}'/><ellipse cx='245' cy='368' rx='36' ry='17' fill='{d}'/>"),
        F("peixe", "peixes?|peixinho", "#FF8A3D", "<path d='M275 200 L375 120 C355 175 355 225 375 280 Z' fill='{d}'/><path d='M150 115 C180 60 235 70 245 125 Z' fill='{d}'/><ellipse cx='165' cy='200' rx='140' ry='92' fill='{c}'/><path d='M190 185 C230 195 230 235 185 240 Z' fill='{d}'/><circle cx='95' cy='178' r='22' fill='#FFFFFF'/><circle cx='90' cy='178' r='11' fill='#2B2B2B'/><path d='M45 228 Q70 244 92 230' stroke='#2B2B2B' stroke-width='6' stroke-linecap='round' fill='none'/>"),
        F("foguete", "foguetes?|foguetinho", "#E5484D", "<path d='M170 300 Q200 400 230 300 Z' fill='#FFB020'/><path d='M130 200 L70 300 L140 290 Z M270 200 L330 300 L260 290 Z' fill='{c}'/><path d='M200 20 C275 90 285 200 255 300 H145 C115 200 125 90 200 20 Z' fill='#EEF1F6'/><path d='M200 20 C228 46 247 78 257 112 H143 C153 78 172 46 200 20 Z' fill='{c}'/><circle cx='200' cy='175' r='34' fill='{d}'/><circle cx='200' cy='175' r='23' fill='#9AD4F5'/>"),
        F("robô", "robos?|robozinho", "#8FA3BF", "<path d='M200 30 V75' stroke='{d}' stroke-width='10'/><circle cx='200' cy='28' r='15' fill='#E5484D'/><rect x='100' y='70' width='200' height='130' rx='28' fill='{c}'/><rect x='122' y='98' width='156' height='66' rx='22' fill='#22304A'/><circle cx='165' cy='131' r='15' fill='#6BE4FF'/><circle cx='235' cy='131' r='15' fill='#6BE4FF'/><rect x='62' y='222' width='34' height='100' rx='17' fill='{d}'/><rect x='304' y='222' width='34' height='100' rx='17' fill='{d}'/><rect x='112' y='212' width='176' height='115' rx='22' fill='{c}'/><circle cx='200' cy='268' r='22' fill='#FFC53D'/><rect x='138' y='330' width='42' height='48' rx='12' fill='{d}'/><rect x='220' y='330' width='42' height='48' rx='12' fill='{d}'/>"),
        F("montanha", "montanhas?", "#6E86A6", "<path d='M10 350 L145 110 L235 270 L275 200 L390 350 Z' fill='{c}'/><path d='M145 110 L105 181 L130 200 L150 178 L168 203 L190 190 Z' fill='#FFFFFF'/><path d='M235 270 L275 200 L390 350 H190 Z' fill='{d}'/>", true),
        F("dinossauro", "dinossauros?|dinossauro|dinossaurinho|dino|dinos|t-?rex|tiranossauro", "#5DB65A", "<path d='M205 285 C120 300 60 270 12 210 C60 235 110 225 150 190 Z' fill='{c}'/><path d='M118 214 L104 182 L142 192 Z M152 186 L146 148 L182 164 Z M190 152 L190 112 L222 134 Z M216 112 L224 74 L250 100 Z' fill='{d}'/><path d='M150 190 C185 150 205 135 215 100 C222 55 260 35 310 38 C358 40 385 62 385 92 C385 118 365 130 330 132 L288 134 C292 160 296 180 292 215 C288 268 255 305 205 305 C160 305 128 240 150 190 Z' fill='{c}'/><path d='M282 160 C290 210 280 262 238 288 C224 250 240 190 282 160 Z' fill='#E3F2B8'/><path d='M168 270 C160 310 165 335 160 355 H212 C216 330 228 312 226 280 Z' fill='{d}'/><path d='M218 282 C218 320 224 338 222 355 H272 C274 330 262 300 262 268 Z' fill='{c}'/><path d='M284 188 C304 190 314 198 326 192 M286 208 C304 212 312 220 324 216' stroke='{d}' stroke-width='13' stroke-linecap='round' fill='none'/><circle cx='288' cy='74' r='14' fill='#FFFFFF'/><circle cx='292' cy='74' r='7' fill='#1E1E1E'/><circle cx='366' cy='72' r='4' fill='#1E1E1E'/><path d='M306 108 H374' stroke='#1E1E1E' stroke-width='5' stroke-linecap='round'/><path d='M318 108 L324 119 L330 108 Z M338 108 L344 119 L350 108 Z M356 108 L361 118 L366 108 Z' fill='#FFFFFF'/><path d='M162 355 h10 M182 355 h10 M226 355 h10 M246 355 h10' stroke='#FFFFFF' stroke-width='6' stroke-linecap='round'/>") };
    static Forma F(string n, string diz, string cor, string svg, bool fem = false) { return new Forma { Nome = n, Diz = diz, Cor = cor, Svg = svg, Fem = fem }; }
    static readonly Dictionary<string, string> Cores = new Dictionary<string, string> { { "vermelh[oa]s?", "#E5484D" }, { "azul(?: escuro)?|azuis", "#2F6BFF" }, { "azul claro", "#7CC4FF" }, { "verdes?", "#3FA65A" }, { "amarel[oa]s?", "#FFD23F" }, { "pret[oa]s?", "#1E1E1E" }, { "branc[oa]s?", "#FFFFFF" }, { "rosas?|cor de rosa", "#F2719A" }, { "rox[oa]s?|lilas", "#8E5BE8" }, { "laranjas?|cor de laranja", "#FF8A3D" }, { "cinzas?", "#9AA0A8" }, { "marrons?|marrom", "#8A5A36" }, { "dourad[oa]s?", "#D9A520" } };
    static readonly string[] Numeros = { "", "um|uma|1|o|a|esse|essa", "dois|duas|2", "tres|3", "quatro|4", "cinco|5", "seis|6", "sete|7", "oito|8", "nove|9", "dez|10" };
    const string Tamanhos = "grande|grandes|grandao|enorme|gigante|pequen[oa]s?|pequenininh[oa]|pequeninh[oa]|medi[oa]s?";

    public class Pedido { public string Diz, Svg, Nome; }
    // "três círculos vermelhos grandes" → o desenho. Só aceita se entender todas as palavras; "coloca uma música" não é desenho.
    public static Pedido Le(string d, bool semArtigo = false)
    {
        string f = " " + Regex.Replace(Cerebro.Limpa(d), @"[,.;!?""“”]", " ") + " "; f = Regex.Replace(f, @" (?:o desenho de|desenho de|a figura de|figura de|uma figura de|uma forma de|forma de|um desenho de|por favor|pra mim|para mim|ai|aqui|bem|bonit[oa]|simples|na cor|da cor|de cor|cor|todo|toda|na tela|no meio|no centro) (?=\S|$)", " "); f = Regex.Replace(f, @"\s+", " ").Trim();
        var tx = Regex.Match(f, @"^(?:um |uma )?(?:texto|titulo|frase|palavra)(?: (?:escrito|dizendo|com|que diz|assim))* (?<t>.+)$");
        if (tx.Success && Regex.IsMatch(f, @"^(?:um |uma )?(?:texto|titulo|frase|palavra) (?:escrito|dizendo|que diz)\b"))
        {
            string t = Cerebro.Original(d, tx.Groups["t"].Value).Trim(' ', '.', '"'); if (t.Length > 120) return null; t = char.ToUpper(t[0]) + t.Substring(1);
            return new Pedido { Nome = "texto", Diz = "o texto “" + t + "”", Svg = "<svg xmlns='http://www.w3.org/2000/svg' width='" + (60 + t.Length * 38) + "' height='100'><text x='10' y='70' font-family='Inter, Arial' font-size='64' font-weight='700' fill='#1E1E1E'>" + System.Security.SecurityElement.Escape(t) + "</text></svg>" };
        }
        int n = 0; for (int i = 1; i < Numeros.Length && n == 0; i++) { var q = Regex.Match(f, "^(?:" + Numeros[i] + ") "); if (q.Success) { n = i; f = f.Substring(q.Length); } }
        if (n == 0) { if (!semArtigo) return null; n = 1; }
        double z = 1; f = Regex.Replace(" " + f + " ", " (?:" + Tamanhos + ")(?= )", m => { z = Regex.IsMatch(m.Value, "peq") ? .4 : Regex.IsMatch(m.Value, "medi") ? 1 : 1.8; return ""; }).Trim();
        string cor = null; foreach (var c in Cores.OrderByDescending(x => x.Key.Length)) { var q = Regex.Match(f, @"(?: de)? (?:" + c.Key + ")$"); if (q.Success && cor == null) { cor = c.Value; f = f.Substring(0, q.Index).Trim(); } }
        var a = Formas.FirstOrDefault(x => Regex.IsMatch(f, "^(?:" + x.Diz + ")$")); if (a == null) return null;
        string p = cor ?? a.Cor, corpo = a.Svg.Replace("{c}", p).Replace("{d}", Escura(p)); if (cor == "#FFFFFF") corpo = corpo.Replace("fill='#FFFFFF'/>", "fill='#FFFFFF' stroke='#1E1E1E' stroke-width='3'/>");
        int col = Math.Min(n, 5), lin = (n + 4) / 5; var sb = new StringBuilder(); sb.Append("<svg xmlns='http://www.w3.org/2000/svg' width='" + (int)((col * 440 - 40) * z) + "' height='" + (int)((lin * 440 - 40) * z) + "' viewBox='0 0 " + (col * 440 - 40) + " " + (lin * 440 - 40) + "'>");
        for (int i = 0; i < n; i++) sb.Append(n == 1 ? corpo : "<g transform='translate(" + i % 5 * 440 + " " + i / 5 * 440 + ")'>" + corpo + "</g>"); sb.Append("</svg>");
        return new Pedido { Nome = a.Nome, Diz = n == 1 ? (a.Fem ? "a " : "o ") + a.Nome : n + " desenhos de " + a.Nome, Svg = sb.ToString() };
    }
    static string Escura(string c) { var k = ColorTranslator.FromHtml(c); return ColorTranslator.ToHtml(Color.FromArgb((int)(k.R * .74), (int)(k.G * .74), (int)(k.B * .74))); }
    public static IEnumerable<string> Nomes { get { return Formas.Select(x => x.Nome); } }

    // ---------- o pedido ----------
    const string Faz1 = @"(?:cri(?:a|e|ar)|faz|faça|faca|fazer|abr(?:e|a|ir)|começ(?:a|ar)|comeca|inici(?:a|ar)|mont(?:a|e|ar)|gera)", Poe = @"(?:coloc(?:a|ar)|coloque|desenh(?:a|e|ar)|cri(?:a|e|ar)|faz|faça|faca|fazer|adicion(?:a|e|ar)|bot(?:a|e|ar)|põe|poe|insere|insira)";
    const string Arquivo = @"(?:projeto|projetinho|arquivo|design|documento|prot[óo]tipo)";
    public static bool Figma(string titulo) { return Regex.IsMatch(titulo ?? "", @"(?:^|[-–—|] )Figma\b"); }
    static bool Aberto(string titulo) { return Regex.IsMatch(titulo ?? "", @"^(?!Figma\b).+ [-–—|] Figma\b") && !Regex.IsMatch(titulo, @"^(?:Recents?|Recentes|Drafts|Rascunhos|Home|Log ?in|Sign|Entrar|All projects|Trash)\b", I); }
    static Aberta Janela(bool desenho) { return Telas.Lista().FirstOrDefault(x => desenho ? Aberto(x.Titulo) : Figma(x.Titulo)); }
    static bool NaFrente(Func<Aberta, bool> serve) { var j = Telas.Lista().FirstOrDefault(x => !x.Minimizada); return j != null && serve(j); }
    
    public static Acao Entende(string frase)
    {
        string f = Regex.Replace((frase ?? "").Trim(), @"^(?:(?:íris|iris|ei|oi|ok|por favor|pode|você pode|voce pode|você consegue|(?:eu )?(?:quero|queria) que você|(?:eu )?quero|agora|então|abre o figma e|entra no figma e|vai no figma e)[\s,]+)+", "", I).TrimEnd('.', '!', '?', ' ');
        bool disse = Regex.IsMatch(frase ?? "", @"\bfigma\b", I); if (f.Length > 200 || Regex.IsMatch(Cerebro.Limpa(f), @"\b(?:blender|3d|excel|word|planilha|github|vs ?code|spotify|youtube|canva)\b")) return null;
        string s = Regex.Replace(f, @"\s*,?\s*\b(?:(?:l[áa] )?(?:no|do|pelo|usando o|dentro do|para o|pro) (?:meu )?figma)\b(?: (?:a[íi]|agora))?", " ", I); s = Regex.Replace(s, @"\s+", " ").Trim();
        // projeto novo: "cria um novo projeto no Figma (de um dinossauro)", "novo design no Figma", "abre um arquivo novo no Figma e coloca um quadrado"
        var m = Regex.Match(s, "^(?:" + Faz1 + @" )?(?:(?:um|uma|outro|mais um) )?(?:(?<n>nov[oa]) )?" + Arquivo + @"(?: (?<n2>nov[oa]|em branco|vazio|do zero))?(?:(?: (?:de|do|da|com|sobre|para|pra|chamad[oa])|,? e(?: (?:depois|a[íi]|nele))?(?: " + Poe + @")|,? " + Poe + @") (?<x>.+))?$", I);
        if (m.Success && (Regex.IsMatch(s, "^" + Faz1 + @"\b", I) || m.Groups["n"].Success) && (!Regex.IsMatch(s, "^abr", I) || m.Groups["n"].Success || m.Groups["n2"].Success) && (disse || (m.Groups["n"].Success || m.Groups["n2"].Success) && NaFrente(x => Figma(x.Titulo))))
            return new Acao { Tipo = "figma-novo", Alvo = m.Groups["x"].Value.Trim() };
        // "abre o primeiro projeto", "seleciona o projeto mais recente", "seleciona o projeto com o nome Untitled"
        var pj = Regex.Match(Cerebro.Limpa(s), @"^(?:selecion[ae]|abre|abra|abrir|clica|entra|escolhe) (?:no |em |o |na )*(?:(?<o>primeiro|segundo|terceiro|quarto|quinto|ultimo) (?:projeto|arquivo)|(?:projeto|arquivo) (?<r>mais recente|recente|mais novo)|(?:projeto|arquivo) (?:com (?:o )?nome(?: de)?|chamado|que se chama) (?<x>.+))$");
        if (pj.Success && (disse || NaFrente(x => Figma(x.Titulo)))) return new Acao { Tipo = "figma-abre", Alvo = pj.Groups["x"].Success ? Cerebro.Original(s, pj.Groups["x"].Value) : "", Num = pj.Groups["o"].Success ? new[] { "ultimo", "primeiro", "segundo", "terceiro", "quarto", "quinto" }.ToList().IndexOf(pj.Groups["o"].Value) : 1 };
        // desenhar
        var d = Regex.Match(s, "^(?:me )?" + Poe + @"(?: (?:a[íi]|pra mim|para mim))? (?<x>.+)$", I); if (!d.Success) return null; string que = d.Groups["x"].Value.Trim(); var p = Le(que);
        if (p == null)
        {
            var q = Regex.Match(Cerebro.Limpa(que), @"^(?:um|uma|o desenho de um|o desenho de uma|um desenho de|um desenho de um|um desenho de uma) (?<o>[\p{L}\- ]{3,40})$"); if (!q.Success || !(disse || Regex.IsMatch(s, "^(?:me )?desenh", I) && NaFrente(x => Aberto(x.Titulo)))) return null;
            return new Acao { Tipo = "fala", Alvo = "Ainda não sei desenhar " + Cerebro.Original(que, q.Groups["o"].Value) + ". Já sei: " + string.Join(", ", Formas.Skip(9).Select(x => x.Nome)) + ", as formas simples e texto." };
        }
        if (!disse && Regex.IsMatch(s, @"^(?:coloc|bot|p[õo]e|coloque)", I) && Regex.IsMatch(p.Nome, "^(?:linha|barra|texto|botão)$") && !NaFrente(x => Aberto(x.Titulo))) return null;
        if (!disse && Array.IndexOf(Formas.Take(12).Select(x => x.Nome).ToArray(), p.Nome) < 0 && NaFrente(x => x.Titulo.Contains("Blender"))) return new Acao { Tipo = "blender", Alvo = Regex.Replace(que, @"^(?:um|uma) ", "", I) };
        if (Visao.SoJanela != IntPtr.Zero || Janela(true) != null) return new Acao { Tipo = "desenhar", Alvo = que };
        return new Acao { Tipo = "figma-novo", Alvo = que, Pergunta = "Abro um projeto novo no Figma e desenho " + que + "?" };
    }

    // ---------- fazer ----------
    public static Action<string> Diz = s => { }; public static volatile int Vez;
    public static string Faz(Acao a)
    {
        int vez = Vez; string r = a.Tipo == "figma-novo" ? Novo(a.Alvo, vez) : a.Tipo == "figma-abre" ? Abre(a.Alvo, a.Num) : Desenha(a.Alvo); return vez == Vez ? r : "";
    }
    static string Novo(string que, int vez)
    {
        var p = que == "" ? null : Le(que, true); var antes = Telas.Lista().ToDictionary(x => x.H, x => x.Titulo); string c = Cerebro.Chrome; Diz("Abrindo um projeto novo no Figma…");
        if (c != null) Process.Start(new ProcessStartInfo(c, "https://figma.new") { UseShellExecute = false }); else Process.Start("https://figma.new");
        // o arquivo novo nasce como "Untitled – Figma" (ou "Sem título"); a janela tem de ter mudado, para não confundir com um que já estava aberto
        Aberta j = null; bool mudou = false, entrar = false;
        for (int i = 0; i < 80 && j == null; i++)
        {
            Thread.Sleep(350); if (vez != Vez) return ""; var l = Telas.Lista(); string v; var topo = l.FirstOrDefault(x => !x.Minimizada && x.Programa.Contains("Chrome")) ?? l.FirstOrDefault(x => !x.Minimizada); if (topo == null) continue;
            if (!antes.TryGetValue(topo.H, out v) || v != topo.Titulo) mudou = true; if (Regex.IsMatch(topo.Titulo, @"\b(?:Log ?in|Sign ?(?:in|up)|Entrar|Iniciar sess[ãa]o|Cadastr)", I) && topo.Titulo.Contains("Figma")) { entrar = true; if (i > 12) break; }
            if ((mudou || i > 25) && Regex.IsMatch(topo.Titulo, @"^(?:Untitled|Sem t[íi]tulo|Sem nome)\b.*\bFigma\b", I)) j = topo;
        }
        if (j == null) return entrar ? "O Figma pediu para você entrar na sua conta. Entra e me pede de novo." : "Abri o Figma, mas não vi o projeto novo aparecer. Dá uma olhada se ele pediu para entrar na conta.";
        if (que == "") return "Criei um projeto novo no Figma."; if (p == null) return "Criei o projeto novo no Figma, mas ainda não sei desenhar “" + que + "”.";
        Diz("Desenhando " + p.Diz + "…"); Thread.Sleep(2500); string r = "";
        for (int i = 0; i < 4; i++) { if (vez != Vez) return ""; r = Cola(j.H, p); if (r == "") return "Criei o projeto no Figma e desenhei " + p.Diz + "."; if (r != Nada) break; Thread.Sleep(2000); } // a tela do Figma ainda pode estar carregando
        return "Criei o projeto no Figma, mas não consegui desenhar: " + r;
    }
    static string Desenha(string que)
    {
        var p = Le(que, true); if (p == null) return "Ainda não sei desenhar “" + que + "”."; IntPtr h = Visao.SoJanela;
        if (h == IntPtr.Zero) { var j = Janela(true); if (j == null) return "Não achei um projeto do Figma aberto. Diga “cria um projeto no Figma”."; h = j.H; }
        string r = Cola(h, p); return r == "" ? "Desenhei " + p.Diz + " no Figma." : "Não consegui desenhar: " + r;
    }
    const string Nada = "colei, mas nada mudou na tela do Figma.";
    // Cola o vetor no meio da tela do Figma e confere, pela imagem, que algo apareceu.
    static string Cola(IntPtr h, Pedido p)
    {
        using (new Visao.Fisico())
        {
            if (!Maos.Frente(h)) return "não consegui trazer o Figma para a frente."; Thread.Sleep(200);
            for (int i = 0; i < 2; i++) { bool campo = false; try { var f = AutomationElement.FocusedElement; campo = f != null && f.Current.ControlType == ControlType.Edit && f.Current.BoundingRectangle.Width > 40; } catch (Exception) { } if (!campo) break; Maos.Atalho("esc"); Thread.Sleep(150); } // escrevendo num texto ou na barra: sai antes, para não colar código ali
            var j = Visao.Ret(h); var meio = new Rectangle(j.X + j.Width / 4, j.Y + j.Height / 6, j.Width / 2, j.Height * 2 / 3); byte[] antes = Visao.Digital(meio), dentro = Miolo(h); object velho = null; string erro = null;
            NaSta(() => { try { velho = Guarda(); var d = new System.Windows.DataObject(); d.SetData(System.Windows.DataFormats.UnicodeText, p.Svg); d.SetData("ExcludeClipboardContentFromMonitorProcessing", new MemoryStream(new byte[4])); System.Windows.Clipboard.SetDataObject(d, true); } catch (Exception e) { erro = "a área de transferência estava ocupada (" + e.GetType().Name + ")."; } });
            if (erro != null) return erro; if (Visao.Frente() != h) { Devolve(velho); return "a janela mudou."; }
            Maos.Atalho("ctrl+v"); bool viu = false; for (int i = 0; i < 20 && !viu; i++) { Thread.Sleep(150); viu = Visao.Diferenca(dentro, Miolo(h)) > .0015 || Visao.Diferenca(antes, Visao.Digital(meio)) > .0015; } Thread.Sleep(250); Devolve(velho); return viu ? "" : Nada;
        }
    }
    // O meio da janela visto por dentro: vale mesmo com outra coisa por cima dela.
    static byte[] Miolo(IntPtr h)
    {
        Rectangle r; const int L = 96, A = 60; using (var b = Leitor.Janela(h, out r)) using (var q = new Bitmap(L, A)) { using (var g = Graphics.FromImage(q)) { g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear; g.DrawImage(b, new Rectangle(0, 0, L, A), new Rectangle(r.Width / 5, r.Height / 6, r.Width * 3 / 5, r.Height * 2 / 3), GraphicsUnit.Pixel); }
            var v = new byte[L * A]; for (int y = 0; y < A; y++) for (int x = 0; x < L; x++) { var c = q.GetPixel(x, y); v[y * L + x] = (byte)((c.R * 3 + c.G * 6 + c.B) / 10); } return v; }
    }
    static void NaSta(Action a) { var t = new Thread(() => a()); t.SetApartmentState(ApartmentState.STA); t.Start(); t.Join(4000); }
    static object Guarda()
    {
        var o = System.Windows.Clipboard.GetDataObject(); if (o == null) return null; var n = new System.Windows.DataObject(); bool tem = false;
        foreach (string f in new[] { System.Windows.DataFormats.UnicodeText, System.Windows.DataFormats.Html, System.Windows.DataFormats.Rtf, System.Windows.DataFormats.FileDrop, System.Windows.DataFormats.Bitmap }) try { if (o.GetDataPresent(f)) { var v = o.GetData(f); if (v != null) { n.SetData(f, v); tem = true; } } } catch (Exception) { }
        return tem ? n : null;
    }
    static void Devolve(object v) { NaSta(() => { try { if (v != null) System.Windows.Clipboard.SetDataObject(v, true); else System.Windows.Clipboard.Clear(); } catch (Exception) { } }); }

    // Na página de projetos do Figma: cada cartão tem o nome e embaixo "Editado há…". Lê isso da imagem da janela.
    static string Abre(string nome, int n)
    {
        using (new Visao.Fisico())
        {
            IntPtr h = Visao.SoJanela; if (h == IntPtr.Zero) { var j = Janela(false); if (j == null) return "Não achei o Figma aberto."; h = j.H; } if (!Maos.Frente(h)) return "Não consegui trazer o Figma para a frente."; Thread.Sleep(150); Marca m = null;
            if (nome != "") m = Leitor.Acha(h, nome);
            else { var l = Cartoes(h); if (l.Count > 0) m = n == 0 ? l[l.Count - 1] : n <= l.Count ? l[n - 1] : null; }
            if (m == null) return nome != "" ? "Não achei o projeto “" + nome + "” na tela do Figma." : "Não consegui ver os projetos na tela do Figma. Deixa aberta a página dos seus arquivos.";
            string antes = Titulo(h); Maos.Clica(m.Cx, m.Cy, "esquerdo", 2); for (int i = 0; i < 40; i++) { Thread.Sleep(250); string t = Titulo(h); if (t != antes) return "Abri o projeto no Figma."; }
            return "Cliquei no projeto, mas ele não abriu.";
        }
    }
    public static List<Marca> Cartoes(IntPtr h)
    {
        Rectangle r; var l = new List<Marca>(); using (var b = Leitor.Janela(h, out r)) for (int modo = 0; modo < 2 && l.Count == 0; modo++) foreach (var x in Leitor.Le(b, new Rectangle(0, 0, r.Width, r.Height), modo == 0 ? 2 : 1.5, modo))
            for (int i = 0; i < x.Count; i++) if (Regex.IsMatch(x[i].T, "^(?:Edited|Editado|Editada)$", I)) l.Add(new Marca { Nome = "projeto", Tipo = "texto", R = new Rectangle(r.X + x[i].R.X, r.Y + x[i].R.Y - Math.Min(110, x[i].R.Y - 10), Math.Max(60, x[i].R.Width), 20) });
        return l.OrderBy(m => m.R.Y / 40).ThenBy(m => m.R.X).ToList();
    }
    static string Titulo(IntPtr h) { var a = Telas.Lista().FirstOrDefault(x => x.H == h); return a == null ? "" : a.Titulo; }
}
