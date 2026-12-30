import sys, io, sqlite3, os
d, s = sys.argv[1], sys.argv[2]
def le(n): return io.open(d + '/codigo/' + n, encoding='utf-8-sig', newline='').read().replace('\r\n', '\n')
def grava(n, t, e='utf-8'): io.open(d + '/codigo/' + n, 'w', encoding=e, newline='\r\n').write(t)
def troca(t, a, b, n=1):
    q = t.count(a)
    if q != n: raise SystemExit('%dx em vez de %dx: %s' % (q, n, a[:90]))
    return t.replace(a, b)
c = le('Cerebro.cs')
c = troca(c, 'public string AguaDia { get; set; }', 'public bool PodeVerYoutube { get; set; } public string AguaDia { get; set; }')
c = troca(c, '''        if (Regex.IsMatch(f, @"^(limpa|limpe''', '''        if (!Regex.IsMatch(f, @"^(pesquis|procur|busc|anot)") && (Regex.IsMatch(f, @"\\b(recomend\\w*|indica|indique|sugere|sugira|escolh\\w+|mostra|mostre|separa|separe|da|de)\\b.*\\bvideos?\\b") || Regex.IsMatch(f, @"^(o )?que (eu )?(posso )?(assisto|assistir|ver no youtube)\\b")))
        {
            m = Regex.Match(f, @"\\b(\\d|um|dois|tres|quatro)\\b videos?"); string q = m.Groups[1].Value; int n = q == "um" ? 1 : q == "dois" ? 2 : q == "quatro" ? 4 : q.Length == 1 && char.IsDigit(q[0]) ? int.Parse(q) : 3;
            return A("videos", "", Math.Max(1, Math.Min(4, n)), Dados.PodeVerYoutube ? null : "Posso ver seu histórico do YouTube no Chrome?");
        }
        if (Regex.IsMatch(f, @"^((como (esta|ta|vai) )?(o )?meu dia|(me da |faz )?(o |um )?resumo( do (meu )?dia)?|bom dia|boa tarde|boa noite)$")) return A("resumo");
        if (Regex.IsMatch(f, @"^(limpa|limpe''')
c = troca(c, '''            case "agua": Bebe''', '''            case "resumo": return Resumo();
            case "agua": Bebe''')
c = troca(c, '    static IEnumerable<Process> Janelas', '''    static string Resumo()
    {
        var p = new List<string>(); if (!string.IsNullOrEmpty(Dados.Cidade)) { try { if ((DateTime.Now - Tempo.Quando).TotalMinutes > 15 || !Tempo.Tem) Tempo.Atualiza(); } catch (Exception) { } if (Tempo.Tem) p.Add(Tempo.Graus + "° e " + Tempo.Ceu.ToLower() + ", máxima de " + Tempo.Max + "°, chuva " + Tempo.Chuva + "%"); }
        var t = Dados.Tarefas.Where(x => !x.Feita).ToList(); p.Add(t.Count == 0 ? "nenhuma tarefa" : t.Count == 1 ? "1 tarefa: " + t[0].Texto : t.Count + " tarefas, a primeira é " + t[0].Texto);
        p.Add((Agua / 1000.0).ToString("0.0", new CultureInfo("pt-BR")) + " L de água"); string r = string.Join(". ", p.Select(x => char.ToUpper(x[0]) + x.Substring(1))) + "."; return r;
    }

    static IEnumerable<Process> Janelas''')
grava('Cerebro.cs', c)
j = le('Janela.cs')
j = troca(j, "        <StackPanel x:Name='sugestoes'", "        <UniformGrid x:Name='videos' Rows='1' Margin='0,12,0,0' Visibility='Collapsed'/>\n        <StackPanel x:Name='sugestoes'")
j = troca(j, 'Width = 960; Height = 480;', 'Width = 960; Height = 600;'); j = troca(j, 'Math.Min(450, ', 'Math.Min(580, ')
j = troca(j, 'readonly StackPanel semana, prat;', 'readonly StackPanel semana, prat; readonly System.Windows.Controls.Primitives.UniformGrid videos;')
j = troca(j, 'prat = N<StackPanel>("prat");', 'prat = N<StackPanel>("prat"); videos = N<System.Windows.Controls.Primitives.UniformGrid>("videos");')
j = troca(j, 'campo.Text = ""; Fala(null); }', 'campo.Text = ""; Fala(null); videos.Children.Clear(); videos.Visibility = Visibility.Collapsed; }')
j = troca(j, '    void Envia() {', '''    public void PoeVideos(List<Video> l)
    {
        videos.Children.Clear(); videos.Visibility = V(l.Count > 0);
        foreach (Video v in l)
        {
            string id = v.Id; var p = new StackPanel { Margin = new Thickness(0, 0, 12, 0), Cursor = Cursors.Hand, Background = Brushes.Transparent, ToolTip = v.Titulo }; Brush q = new SolidColorBrush(Color.FromRgb(45, 35, 24));
            if (v.Foto != null) try { var b = new BitmapImage(); b.BeginInit(); b.CacheOption = BitmapCacheOption.OnLoad; b.StreamSource = new MemoryStream(v.Foto); b.EndInit(); b.Freeze(); q = new ImageBrush(b) { Stretch = Stretch.UniformToFill }; } catch (Exception) { }
            p.Children.Add(new Border { Height = 118, CornerRadius = new CornerRadius(10), Background = q }); p.Children.Add(new TextBlock { Text = v.Titulo, FontWeight = FontWeights.SemiBold, TextWrapping = TextWrapping.Wrap, MaxHeight = 38, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(2, 8, 2, 0) }); p.Children.Add(new TextBlock { Text = v.Canal, Foreground = ocre, FontSize = 13, TextTrimming = TextTrimming.CharacterEllipsis, Margin = new Thickness(2, 2, 2, 0) });
            p.MouseLeftButtonUp += delegate { Process.Start(new ProcessStartInfo("https://www.youtube.com/watch?v=" + id) { UseShellExecute = true }); Muda("repouso"); }; videos.Children.Add(p);
        }
    }
    void Envia() {''')
j = troca(j, '            else if (a.Tipo == "descanso")', '''            else if (a.Tipo == "videos")
            {
                if (!Cerebro.Dados.PodeVerYoutube) { Cerebro.Dados.PodeVerYoutube = true; Cerebro.Salva(); } // só chega aqui depois do "Pode"
                Muda("aviso", "Procurando vídeos para você."); var l = await Task.Run(() => Youtube.Recomenda(a.Num));
                if (l.Count == 0) r = Youtube.Motivo; else { Muda("aberta"); PoeVideos(l); Fala("Vídeos novos dos canais que você assiste."); Desenha(); return; }
            }
            else if (a.Tipo == "descanso")''')
j = troca(j, 'a.Tipo == "precisa-claude" || a.Tipo == "tarefa";', 'a.Tipo == "precisa-claude" || a.Tipo == "tarefa" || a.Tipo == "resumo" || a.Tipo == "tempo";')
j = troca(j, 'l.Add("Escolhe uma playlist para trabalhar");', 'l.Add("Recomenda vídeos"); l.Add("Resumo do dia");')
j = troca(j, 'new RenderTargetBitmap(1920, 960,', 'new RenderTargetBitmap(1920, 1200,'); j = troca(j, 'new Rect(0, 0, 960, 480)', 'new Rect(0, 0, 960, 600)', 3)
j = troca(j, '            var ds = new Descanso(g);', '            if (Environment.GetEnvironmentVariable("GOTA_HISTORICO_TESTE") != null) { g.PoeVideos(Youtube.Recomenda(3)); g.Fala("Vídeos novos dos canais que você assiste."); f("10-videos"); }\n            var ds = new Descanso(g);')
grava('Janela.cs', j)
m = le('montar.ps1'); m = troca(m, '"$fw\\System.Core.dll",', '"$fw\\System.Core.dll", "$fw\\System.Xml.dll", "$fw\\System.Xml.Linq.dll",'); m = troca(m, '"$PSScriptRoot\\Janela.cs"', '"$PSScriptRoot\\Youtube.cs" "$PSScriptRoot\\Janela.cs"'); grava('montar.ps1', m, 'utf-8-sig')
# histórico inventado, com vídeos públicos conhecidos e uma página que não pode aparecer
h = s + '/Historico de teste'
if os.path.exists(h): os.remove(h)
k = sqlite3.connect(h); k.execute('create table urls(id integer primary key,url text,title text,visit_count int,typed_count int,last_visit_time int,hidden int)')
for i, u in enumerate(['https://banco.exemplo/conta', 'https://www.youtube.com/watch?v=aircAruvnKk&t=3s', 'https://www.youtube.com/watch?v=WUvTyaaNkzM', 'https://www.youtube.com/watch?v=dQw4w9WgXcQ', 'https://www.youtube.com/watch?v=kJQP7kiw5Fk', 'https://www.youtube.com/shorts/abcdefghijk']): k.execute('insert into urls(url,title,visit_count,typed_count,last_visit_time,hidden) values(?,?,1,0,?,0)', (u, 't', 1000 - i))
k.commit(); k.close(); print('ok')
