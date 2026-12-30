using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;

// Não há cor de tema no fundo. A própria área de trabalho aparece por
// transparência. Amostras mais claras recebem um pouco mais de sombra.
internal static class FundoMesa
{
    public static readonly Brush Padrao = new SolidColorBrush(Color.FromArgb(122,0,0,0));
    public static Brush Sobre(System.Windows.Media.Imaging.BitmapSource foto)
    {
        if (foto==null) return Padrao;
        var visual=new DrawingVisual();
        using(var dc=visual.RenderOpen()) dc.DrawImage(foto,new Rect(0,0,20,10));
        var mini=new System.Windows.Media.Imaging.RenderTargetBitmap(20,10,96,96,PixelFormats.Pbgra32);
        mini.Render(visual);
        var pixels=new byte[20*10*4]; mini.CopyPixels(pixels,80,0);
        int[] luz=new int[200];
        for (int i=0;i<luz.Length;i++)
            luz[i]=(54*pixels[4*i+2]+183*pixels[4*i+1]+19*pixels[4*i])/256;
        Array.Sort(luz);
        // Usa o quartil superior para evitar que um ponto isolado escureça tudo.
        int brilho=luz[150];
        if (brilho<42) return new SolidColorBrush(Color.FromArgb(22,255,255,255));
        double opacidade=Math.Max(.26,Math.Min(.66,1-87.0/brilho));
        return new SolidColorBrush(Color.FromArgb((byte)Math.Round(opacidade*255),0,0,0));
    }
}

public partial class Iris
{
    Widgets mesaIris;
    void AlternaWidgets()
    {
        if (mesaIris != null) { FechaWidgets(); return; }
        if (Environment.GetEnvironmentVariable("IRIS_SEM_WIDGETS") == "1" || Environment.GetEnvironmentVariable("IRIS_OUVIDO_TESTE") != null) return;
        mesaIris = new Widgets();
        mesaIris.Inicia(this);
    }
    void FechaWidgets() { if (mesaIris != null) mesaIris.Fecha(); mesaIris = null; }

    // Janelas independentes no fundo, sem ocupar a faixa central nem interceptar cliques fora dos cartões.
    public class Widgets
    {
        readonly DispatcherTimer timer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
        readonly List<Window> janelas = new List<Window>();
        string papelAtual;
        readonly Dictionary<string,TextBlock> textos = new Dictionary<string,TextBlock>();
        readonly Border[] dias = new Border[7];
        readonly Polyline[] linhas = new Polyline[3];
        readonly Ellipse[] pontos = new Ellipse[3];
        readonly Queue<int>[] historico = { new Queue<int>(),new Queue<int>(),new Queue<int>() };
        readonly Path[] aneis = new Path[4];
        readonly Border album = new Border(), progresso = new Border();
        static readonly string[] cores = { "#C39EFF", "#FAF2FF", "#FFB566", "#74CBFF" };
        static Brush Cor(string s) { return (Brush)new BrushConverter().ConvertFromString(s); }
        static void Poe(Canvas c, FrameworkElement e, double x, double y)
        {
            Canvas.SetLeft(e,x); Canvas.SetTop(e,y); c.Children.Add(e);
        }
        TextBlock Texto(Canvas c, string id, double x, double y, double largura, double tamanho, string valor = "", bool centro = false)
        {
            var t = new TextBlock { Text = valor, Foreground = Brushes.White, FontSize = tamanho, Width = largura,
                FontFamily = new FontFamily("Segoe UI Variable Text, Segoe UI"), TextTrimming = TextTrimming.CharacterEllipsis,
                TextAlignment = centro ? TextAlignment.Center : TextAlignment.Left };
            if (id != "") textos[id] = t;
            Poe(c,t,x,y); return t;
        }
        static Canvas Cartao(Canvas pai, double x,double y,double w,double h)
        {
            var c = new Canvas();
            Poe(pai,new Border { Width=w,Height=h,CornerRadius=new CornerRadius(19),Background=FundoMesa.Padrao,Child=c },x,y);
            return c;
        }
        void Icone(Canvas c,string id,double x,double y,string s,double tam)
        {
            var t=Texto(c,id,x,y,tam+10,tam,s,true); t.FontFamily=new FontFamily("Segoe Fluent Icons, Segoe MDL2 Assets");
        }
        public Canvas Esquerda(Action<string> tocar)
        {
            var e=new Canvas { Width=556,Height=182 };
            var c=Cartao(e,0,15,288,123);
            album.Width=54; album.Height=54; album.CornerRadius=new CornerRadius(11); album.Background=Cor("#24FFFFFF"); Poe(c,album,15,15);
            Icone(c,"nota",26,31,"\uE8D6",21);
            Texto(c,"fonte",81,12,186,10,"M Í D I A").Opacity=.75;
            Texto(c,"faixa",81,29,190,15,"Nada tocando").FontWeight=FontWeights.SemiBold;
            Texto(c,"autor",81,51,190,12,"Abra o Spotify").Opacity=.78;
            Poe(c,new Border {Width=158,Height=4,CornerRadius=new CornerRadius(2),Background=Cor("#40FFFFFF")},15,94);
            progresso.Height=4; progresso.Background=Brushes.White; progresso.CornerRadius=new CornerRadius(2); Poe(c,progresso,15,94);
            for(int i=0;i<3;i++)
            {
                int k=i;
                Icone(c,"som"+i,183+i*30,88,new[]{"\uE892","\uE768","\uE893"}[i],15);
                var alvo=new Border { Width=30,Height=40,Background=Brushes.Transparent,Cursor=Cursors.Hand,ToolTip=new[]{"Anterior","Reproduzir ou pausar","Próxima"}[i] };
                alvo.MouseLeftButtonUp+=delegate { tocar(k==0?"anterior":k==2?"proxima":"alternar"); }; Poe(c,alvo,180+i*30,76);
            }
            var dia=Texto(e,"semana",318,7,235,51); dia.FontFamily=new FontFamily("Segoe UI Light"); dia.Effect=new System.Windows.Media.Effects.DropShadowEffect { BlurRadius=8,ShadowDepth=1,Opacity=.4 }; dia.LineHeight=51; dia.LineStackingStrategy=LineStackingStrategy.BlockLineHeight;
            Texto(e,"data",320,121,230,15); Texto(e,"hora",320,143,230,15);
            return e;
        }
        public Canvas Direita()
        {
            var d=new Canvas { Width=612,Height=270 };
            var uso=Cartao(d,0,0,304,132);
            for(int i=0;i<3;i++)
            {
                int y=17+i*27;
                Brush cor=Cor(new[]{"#FFF8FC", "#CCA3FF", "#FFBE75"}[i]);
                linhas[i]=new Polyline { Stroke=cor, StrokeThickness=2.1, StrokeLineJoin=PenLineJoin.Round };
                pontos[i]=new Ellipse { Width=5,Height=5,Fill=cor };
                Poe(uso,linhas[i],14,17);
                Poe(uso,pontos[i],0,0);
                Poe(uso,new Ellipse { Width=6,Height=6,Fill=cor },211,y+8);
                Texto(uso,"uso"+i,219,y,45,15,"—").TextAlignment=TextAlignment.Right;
                Texto(uso,"",271,y+4,31,10,new[]{"CPU","RAM","GPU"}[i]).Opacity=.77;
            }
            Texto(uso,"rede",16,103,220,11,"↓ —     ↑ —"); Texto(uso,"ligado",229,103,60,11).TextAlignment=TextAlignment.Right;
            var med=Cartao(d,0,151,304,119);
            for(int i=0;i<4;i++)
            {
                int x=14+i*73;
                Poe(med,new Ellipse {Width=42,Height=42,Stroke=Cor("#36FFFFFF"),StrokeThickness=4},x+7,17);
                aneis[i]=new Path { Stroke=Cor(cores[i]),StrokeThickness=4,StrokeStartLineCap=PenLineCap.Round,StrokeEndLineCap=PenLineCap.Round };
                Poe(med,aneis[i],x+7,17);
                Icone(med,"",x+15,30,new[]{"\uE964","\uE839","\uEDA2","\uE767"}[i],16);
                Texto(med,"med"+i,x-4,66,64,13,"—",true).FontWeight=FontWeights.SemiBold;
                Texto(med,"",x-5,87,66,11,new[]{"Memória","Ping","Disco","Volume"}[i],true).Opacity=.82;
            }
            var cal=Cartao(d,332,0,280,132);
            Texto(cal,"dia",14,4,64,43).FontWeight=FontWeights.Bold;
            Texto(cal,"mes",79,17,74,13).FontWeight=FontWeights.SemiBold;
            Texto(cal,"relogio",199,23,64,14).TextAlignment=TextAlignment.Right;
            for(int i=0;i<7;i++)
            {
                int x=13+36*i; dias[i]=new Border {Width=34,Height=48,CornerRadius=new CornerRadius(10),Background=Cor("#2FFFFFFF")};
                Poe(cal,dias[i],x,69); Texto(cal,"",x,73,34,10,"DSTQQSS"[i].ToString(),true).Opacity=.8;
                Texto(cal,"d"+i,x,90,34,14,"",true);
            }
            var clima=Cartao(d,332,151,280,88);
            Icone(clima,"icone",12,29,"\uE753",28);
            Texto(clima,"graus",58,13,79,39,"—").FontFamily=new FontFamily("Segoe UI Light");
            Texto(clima,"cidade",130,14,139,14).FontWeight=FontWeights.SemiBold;
            Texto(clima,"ceu",130,36,138,11); Texto(clima,"max",130,54,138,11).Opacity=.8;
            return d;
        }
        [DllImport("user32.dll")] static extern bool SetWindowPos(IntPtr h,IntPtr depois,int x,int y,int w,int a,uint flags);
        void Abre(Canvas c, bool direita)
        {
            double w=SystemParameters.PrimaryScreenWidth,h=SystemParameters.PrimaryScreenHeight;
            double escala=Math.Min(1.1,Math.Min(w/1800,h/860));
            var j=new Window { WindowStyle=WindowStyle.None,AllowsTransparency=true,Background=Brushes.Transparent,
                ResizeMode=ResizeMode.NoResize,ShowActivated=false,ShowInTaskbar=false,Title="Widgets da Íris",
                Width=c.Width*escala,Height=c.Height*escala, Content=new Viewbox {Child=c} };
            j.Left=direita?w-j.Width-16:16; j.Top=h*.73-j.Height;
            janelas.Add(j); j.Show(); SetWindowPos(new WindowInteropHelper(j).Handle,new IntPtr(1),0,0,0,0,19);
            AtualizaFundos(c,j.Left,j.Top,escala);
        }
        public static void AtualizaFundos(Canvas c,double x,double y,double escala)
        {
            foreach (var b in c.Children.OfType<Border>())
            {
                var area=new Rect(x+Canvas.GetLeft(b)*escala,y+Canvas.GetTop(b)*escala,b.Width*escala,b.Height*escala);
                b.Background=Doca.FundoDesktop(area);
            }
        }
        public void Inicia(Iris dona)
        {
            papelAtual=Doca.ChavePapel();
            Abre(Esquerda(x=>dona.Musica(x=="alternar"?(dona.tocando?"pausar":"tocar"):x)),false); Abre(Direita(),true);
            timer.Tick+=delegate { Atualiza(dona); }; timer.Start(); Atualiza(dona);
        }
        public void Fecha() { timer.Stop(); foreach(var j in janelas)j.Close(); janelas.Clear(); }
        public void Calendario(DateTime n)
        {
            string s=n.ToString("dddd",ptBR); textos["semana"].Text=(char.ToUpper(s[0],ptBR)+s.Substring(1)).Replace("-","-\n");
            textos["data"].Text=n.ToString("d 'de' MMMM 'de' yyyy",ptBR);
            textos["hora"].Text=textos["relogio"].Text=n.ToString("HH:mm");
            textos["dia"].Text=n.ToString("dd");
            textos["mes"].Text=n.ToString("ddd\nMMM",ptBR).Replace(".","").ToUpperInvariant();
            for(int i=0;i<7;i++){dias[i].Visibility=V(i==(int)n.DayOfWeek); textos["d"+i].Text=n.AddDays(i-(int)n.DayOfWeek).Day.ToString();}
        }
        bool ocupado; int volta;
        async void Atualiza(Iris dona)
        {
            Calendario(DateTime.Now);
            textos["faixa"].Text=dona.faixa.Text; textos["autor"].Text=dona.artista.Text;
            textos["som1"].Text=dona.tocando?"\uE769":"\uE768";
            progresso.Width=158*dona.Andamento; album.Background=dona.temMusica ? dona.CapaAtual : Cor("#24FFFFFF");
            textos["nota"].Visibility=V(!dona.temMusica || dona.CapaAtual==semCapa);
            textos["icone"].Text=dona.tempoI.Text; textos["graus"].Text=dona.tempoG.Text; textos["cidade"].Text=dona.tempoL.Text;
            textos["ceu"].Text=dona.tempoC.Text; textos["max"].Text=Tempo.Tem?Tempo.Max+"° / "+Tempo.Min+"°":"";
            if(ocupado || volta++%4!=0)return;
            ocupado=true;
            try
            {
                string chave=Doca.ChavePapel();
                if (papelAtual!=chave)
                {
                    papelAtual=chave;
                    foreach(var j in janelas)
                    {
                        var c=(Canvas)((Viewbox)j.Content).Child;
                        AtualizaFundos(c,j.Left,j.Top,j.Width/c.Width);
                    }
                }
                var m=await Task.Run(()=>Medidas.Agora());
                int volume=-1; try {volume=(int)Math.Round(Som.Volume*100);}catch{}
                var rede=await Task.Run(()=>Rede());
                Indicadores(m.Cpu,m.Mem,m.Disco,volume,rede, gpu);
            }
            catch(Exception ex){Debug.WriteLine(ex.Message);}
            finally {ocupado=false;}
        }
        long recebido,enviado; DateTime medido; int gpu=-1, ciclos;
        string velocidade="↓ —     ↑ —";
        static string Taxa(double v) {return v>=1048576?(v/1048576).ToString("0.0")+" MB/s":(v/1024).ToString("0")+" KB/s";}
        int Rede()
        {
            int ping=-1;
            try
            {
                var interfaces=NetworkInterface.GetAllNetworkInterfaces().Where(n=>n.OperationalStatus==OperationalStatus.Up && n.NetworkInterfaceType!=NetworkInterfaceType.Loopback).ToList();
                var stats=interfaces.Select(n=>n.GetIPv4Statistics()).ToList();
                long r=stats.Sum(x=>x.BytesReceived),e=stats.Sum(x=>x.BytesSent); DateTime agora=DateTime.UtcNow;
                double sec=(agora-medido).TotalSeconds;
                if(medido!=default(DateTime) && sec>0) velocidade="↓ "+Taxa(Math.Max(0,r-recebido)/sec)+"    ↑ "+Taxa(Math.Max(0,e-enviado)/sec);
                recebido=r;enviado=e;medido=agora;
                var gateway=interfaces.SelectMany(n=>n.GetIPProperties().GatewayAddresses).Select(x=>x.Address).FirstOrDefault(x=>x.AddressFamily==System.Net.Sockets.AddressFamily.InterNetwork);
                if(gateway!=null)using(var p=new Ping()){var resposta=p.Send(gateway,350);if(resposta.Status==IPStatus.Success)ping=(int)resposta.RoundtripTime;}
            }catch{}
            if(ciclos++%4==0)
            {
                try
                {
                    var categoria=new PerformanceCounterCategory("GPU Engine");
                    var lista=categoria.GetInstanceNames().Where(x=>x.EndsWith("engtype_3D")).Take(100).Select(x=>new PerformanceCounter("GPU Engine","Utilization Percentage",x,true)).ToList();
                    try {foreach(var p in lista)p.NextValue(); System.Threading.Thread.Sleep(350);gpu=lista.Count==0?-1:Math.Min(100,(int)Math.Round(lista.Sum(p=>p.NextValue())));}
                    finally {foreach(var p in lista)p.Dispose();}
                }catch{gpu=-1;}
            }
            return ping;
        }
        [DllImport("kernel32.dll")] static extern ulong GetTickCount64();
        public void Indicadores(int cpu,int mem,int disco,int volume,int ping,int video)
        {
            textos["rede"].Text=velocidade; var t=TimeSpan.FromMilliseconds(GetTickCount64()); textos["ligado"].Text=(int)t.TotalHours+"h"+t.Minutes.ToString("00");
            for(int i=0;i<3;i++)
            {
                int v=new[]{cpu,mem,video}[i];
                textos["uso"+i].Text=v<0?"—":v+"%";
                linhas[i].Visibility=pontos[i].Visibility=V(v>=0);
                var ultimos=historico[i];
                if(v<0) { ultimos.Clear(); continue; }
                // Dois minutos de leituras. Até a segunda amostra, exibe o valor atual.
                ultimos.Enqueue(Math.Min(100,v)); if(ultimos.Count>30) ultimos.Dequeue();
                var curva=new PointCollection(); int k=0;
                foreach(int uso in ultimos) curva.Add(new Point(185.0*k++/Math.Max(1,ultimos.Count-1),76-.76*uso));
                if(curva.Count==1) curva.Add(new Point(185,curva[0].Y));
                linhas[i].Points=curva;
                Canvas.SetLeft(pontos[i],196.5); Canvas.SetTop(pontos[i],14.5+curva[curva.Count-1].Y);
            }
            for(int i=0;i<4;i++)
            {
                int v=new[]{mem,ping,disco,volume}[i]; textos["med"+i].Text=v<0?"—":v+(i==1?" ms":"%");
                double a=Math.Min(.9999,Math.Max(0,v/100.0))*2*Math.PI;
                var g=new StreamGeometry();
                using(var ctx=g.Open()){ctx.BeginFigure(new Point(21,0),false,false);if(a>0)ctx.ArcTo(new Point(21+21*Math.Sin(a),21-21*Math.Cos(a)),new Size(21,21),0,a>Math.PI,SweepDirection.Clockwise,true,false);}
                aneis[i].Data=g;
            }
        }
    }
}
