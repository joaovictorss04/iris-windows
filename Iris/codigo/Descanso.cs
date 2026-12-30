// Modo descanso. É uma tela da Íris e não substitui o bloqueio de sessão do Windows.
using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Path = System.Windows.Shapes.Path;

public partial class Descanso : Window
{
    const string X = @"
<Grid xmlns='http://schemas.microsoft.com/winfx/2006/xaml/presentation' xmlns:x='http://schemas.microsoft.com/winfx/2006/xaml'
      Background='#101728' ClipToBounds='True' TextElement.FontFamily='Hanken Grotesk, Segoe UI Variable Text, Segoe UI' TextElement.Foreground='White'>
  <Grid.Resources>
    <Style x:Key='cartao' TargetType='Border'>
      <Setter Property='CornerRadius' Value='34'/><Setter Property='Margin' Value='7,0'/>
      <Setter Property='Background' Value='{DynamicResource fundo}'/>
      <Setter Property='Padding' Value='23,15'/>
    </Style>
    <Style x:Key='nome' TargetType='TextBlock'>
      <Setter Property='FontSize' Value='14'/><Setter Property='Opacity' Value='.85'/>
      <Setter Property='TextTrimming' Value='CharacterEllipsis'/>
    </Style>
    <Style x:Key='valor' TargetType='TextBlock'>
      <Setter Property='FontSize' Value='28'/><Setter Property='FontFamily' Value='Newsreader, Georgia'/>
      <Setter Property='TextTrimming' Value='CharacterEllipsis'/>
    </Style>
  </Grid.Resources>
  <Viewbox Stretch='UniformToFill' HorizontalAlignment='Center' VerticalAlignment='Center' x:Name='arte'>
    <Grid Width='1600' Height='900'>
      <Image x:Name='quadro' Stretch='UniformToFill'/>
      <Rectangle><Rectangle.Fill><LinearGradientBrush StartPoint='.5,0' EndPoint='.5,1'>
        <GradientStop Color='#CE071328' Offset='0'/><GradientStop Color='#74172943' Offset='.22'/>
        <GradientStop Color='#071D2540' Offset='.385'/><GradientStop Color='#12132036' Offset='.54'/>
        <GradientStop Color='#B808132A' Offset='.83'/><GradientStop Color='#F0071121' Offset='1'/>
      </LinearGradientBrush></Rectangle.Fill></Rectangle>
      <Rectangle><Rectangle.Fill><RadialGradientBrush Center='.49,.41' GradientOrigin='.49,.41' RadiusX='.63' RadiusY='.8'>
        <GradientStop Color='#000A1221' Offset='.4'/><GradientStop Color='#8B061427' Offset='1'/>
      </RadialGradientBrush></Rectangle.Fill></Rectangle>
      <Image x:Name='estrelas' Stretch='Fill'/>
      <Canvas>
        <Ellipse x:Name='centelha' Canvas.Left='647' Canvas.Top='343' Width='150' Height='150' RenderTransformOrigin='.5,.5'>
          <Ellipse.Fill><RadialGradientBrush><GradientStop Color='#FFFFFDE6' Offset='0'/><GradientStop Color='#99FFE5A2' Offset='.14'/><GradientStop Color='#00FFBA54' Offset='1'/></RadialGradientBrush></Ellipse.Fill>
        </Ellipse>
        <Ellipse x:Name='ponteiro' Width='7' Height='7' Fill='#FFFCE7' Stroke='#FFDEA0' StrokeThickness='1'/>
      </Canvas>
    </Grid>
  </Viewbox>
  <Viewbox x:Name='topo' HorizontalAlignment='Center' VerticalAlignment='Top' Stretch='Uniform'>
    <Grid Width='720' Height='264'>
      <TextBlock x:Name='dia' FontSize='24' HorizontalAlignment='Center' VerticalAlignment='Top' Margin='0,26,0,0'/>
      <Path x:Name='hora' HorizontalAlignment='Center' VerticalAlignment='Bottom' Margin='0,0,0,29' Stretch='Uniform' Height='147' StrokeThickness='1.45'>
        <Path.Fill><LinearGradientBrush StartPoint='.25,0' EndPoint='.37,1'>
          <GradientStop Offset='0' Color='#F5FFFFFF'/><GradientStop Offset='.42' Color='#C5F2F7FF'/>
          <GradientStop Offset='.72' Color='#90DEE9FF'/><GradientStop Offset='1' Color='#D6FFF8E5'/>
        </LinearGradientBrush></Path.Fill>
        <Path.Stroke><LinearGradientBrush StartPoint='0,0' EndPoint='1,.7'>
          <GradientStop Color='#B3DAE9FF' Offset='0'/><GradientStop Color='White' Offset='.37'/><GradientStop Color='#73E1F2FF' Offset='.73'/><GradientStop Color='White' Offset='1'/>
        </LinearGradientBrush></Path.Stroke>
        <Path.Effect><DropShadowEffect Color='#091629' BlurRadius='24' ShadowDepth='7' Opacity='.36'/></Path.Effect>
      </Path>
    </Grid>
  </Viewbox>
  <Viewbox x:Name='rodape' VerticalAlignment='Bottom' HorizontalAlignment='Center' Stretch='Uniform'>
    <StackPanel Width='1140'>
      <Grid Height='114'>
        <Grid.ColumnDefinitions><ColumnDefinition Width='350'/><ColumnDefinition Width='251'/><ColumnDefinition Width='223'/><ColumnDefinition Width='316'/></Grid.ColumnDefinitions>
        <Border Style='{StaticResource cartao}'>
          <DockPanel VerticalAlignment='Center'>
            <Grid Width='70' Height='70' Margin='0,0,16,0'>
              <Ellipse Fill='#32122138' Stroke='#41FFFFFF'/>
              <Ellipse x:Name='capa' Margin='3'/>
              <TextBlock x:Name='nota' Text='&#xE8D6;' FontSize='25' FontFamily='Segoe MDL2 Assets' VerticalAlignment='Center' HorizontalAlignment='Center'/>
            </Grid>
            <StackPanel VerticalAlignment='Center'>
              <TextBlock x:Name='faixa' Style='{StaticResource valor}' FontSize='21'/>
              <TextBlock x:Name='artista' Style='{StaticResource nome}' Margin='0,4,0,0'/>
              <Grid x:Name='trilho' Width='198' HorizontalAlignment='Left' Height='4' Margin='0,12,0,0'>
                <Border Background='#39FFFFFF' CornerRadius='2'/><Border x:Name='andou' Background='White' CornerRadius='2' HorizontalAlignment='Left'/>
              </Grid>
            </StackPanel>
          </DockPanel>
        </Border>
        <Border Grid.Column='1' Style='{StaticResource cartao}'>
          <StackPanel VerticalAlignment='Center'>
            <TextBlock x:Name='cidade' Style='{StaticResource nome}'/>
            <StackPanel Orientation='Horizontal'><TextBlock x:Name='icone' FontSize='23' FontFamily='Segoe MDL2 Assets' VerticalAlignment='Center' Margin='0,0,9,0'/>
              <TextBlock x:Name='graus' Style='{StaticResource valor}'/></StackPanel>
            <TextBlock x:Name='ceu' Style='{StaticResource nome}'/>
          </StackPanel>
        </Border>
        <Border Grid.Column='2' Style='{StaticResource cartao}'>
          <DockPanel VerticalAlignment='Center'>
            <Grid Width='50' Height='50' Margin='0,0,14,0'>
              <Ellipse Stroke='#37FFFFFF' StrokeThickness='4'/>
              <Path x:Name='anel' Stroke='#A7E9FF' StrokeThickness='4' StrokeStartLineCap='Round' StrokeEndLineCap='Round'/>
              <Path Fill='#CCBDEFFF' Data='M25,11 C22,18 15,23 15,29 A10,10 0 0 0 35,29 C35,23 28,18 25,11Z'/>
            </Grid>
            <StackPanel VerticalAlignment='Center'><TextBlock Text='Água hoje' Style='{StaticResource nome}'/><TextBlock x:Name='agua' Style='{StaticResource valor}'/></StackPanel>
          </DockPanel>
        </Border>
        <Border Grid.Column='3' Style='{StaticResource cartao}'>
          <StackPanel VerticalAlignment='Center'>
            <TextBlock x:Name='agenda' Style='{StaticResource nome}'/>
            <TextBlock x:Name='tarefas' TextWrapping='Wrap' MaxHeight='53' FontSize='18' FontWeight='SemiBold' TextTrimming='CharacterEllipsis' Margin='0,6,0,0'/>
          </StackPanel>
        </Border>
      </Grid>
      <TextBlock Text='Clique ou pressione uma tecla para voltar' HorizontalAlignment='Center' FontSize='14' Foreground='#CCFFFFFF' Margin='0,27,0,16'/>
      <Border Width='112' Height='4' CornerRadius='2' Background='#B8FFFFFF' Margin='0,0,0,17'/>
    </StackPanel>
  </Viewbox>
</Grid>";
    readonly Iris g;
    readonly FrameworkElement r;
    static readonly CultureInfo pt = CultureInfo.GetCultureInfo("pt-BR");
    T N<T>(string n) where T : class { return r.FindName(n) as T; }
    string momento;
    public Descanso(Iris dona)
    {
        g=dona; Title="Íris, modo descanso"; WindowStyle=WindowStyle.None; ResizeMode=ResizeMode.NoResize;
        ShowInTaskbar=false; Topmost=true; Left=Top=0; Width=SystemParameters.PrimaryScreenWidth;
        Height=SystemParameters.PrimaryScreenHeight; Background=Brushes.Black; Cursor=Cursors.None;
        r=(FrameworkElement)XamlReader.Parse(X); Content=r;
        r.Resources["fundo"]=FundoMesa.Padrao;
        string f=System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"pintura.jpg");
        if (File.Exists(f))
        {
            var b=new BitmapImage(); b.BeginInit(); b.CacheOption=BitmapCacheOption.OnLoad;
            b.UriSource=new Uri(f); b.EndInit(); b.Freeze(); N<Image>("quadro").Source=b;
        }
        N<Image>("estrelas").Source=Firmamento(!Anda(g));
        r.SizeChanged+=delegate {
            double w=r.ActualWidth, h=r.ActualHeight;
            N<Viewbox>("topo").Height=Math.Min(h*.277,w*.32);
            N<Viewbox>("rodape").Width=Math.Min(w*.88,h*1.34);
            // Preenche e centraliza a composição, mesmo em monitores ultralargos.
            N<Viewbox>("arte").Height=Math.Max(h,w*9/16);
            N<Viewbox>("arte").Width=Math.Max(w,h*16/9);
        };
        if (Anda(g))
        {
            Vive();
            var brilho=new DoubleAnimation(.36,1,TimeSpan.FromSeconds(3.8)) { AutoReverse=true,RepeatBehavior=RepeatBehavior.Forever, EasingFunction=new SineEase() };
            N<Ellipse>("centelha").BeginAnimation(OpacityProperty,brilho);
        }
        KeyDown+=delegate { Close(); }; MouseDown+=delegate { Close(); }; Pulso();
    }

    // A geometria é fixa, construída uma vez. Só a centelha e a marca dos segundos se movem.
    static DrawingImage Firmamento(bool parada)
    {
        var mapa=new DrawingGroup(); var acaso=new Random(79);
        var ponto=new Point(722,418);
        using (var c=mapa.Open())
        {
            c.DrawRectangle(Brushes.Transparent,null,new Rect(0,0,1600,900));
            for(int i=0;i<280;i++)
            {
                double x=acaso.NextDouble()*1600,y=acaso.NextDouble()*900;
                if(y>252 && y<643 && acaso.NextDouble()<.8)continue;
                double tam=.35+acaso.NextDouble()*.9;
                var tinta=new SolidColorBrush(Color.FromArgb((byte)acaso.Next(60,186),241,245,255));
                c.DrawEllipse(tinta,null,new Point(x,y),tam,tam);
                if(i%14==0) Estrela(c,new Point(x,y),tam*6,tinta);
            }
            var ouro=new SolidColorBrush(Color.FromArgb(144,255,231,173));
            var fino=new Pen(ouro,.9);
            c.DrawEllipse(null,fino,ponto,66,66);
            c.DrawEllipse(null,new Pen(new SolidColorBrush(Color.FromArgb(70,255,232,185)),.8),ponto,91,91);
            for(int i=0;i<60;i++)
            {
                double ang=i*Math.PI/30;
                c.DrawLine(fino,Orbita(ang,70),Orbita(ang,i%5==0?78:72));
            }
            c.PushTransform(new RotateTransform(-19,722,418));
            c.DrawEllipse(null,new Pen(ouro,.75),ponto,147,36);
            if(parada)c.DrawEllipse(Brushes.AntiqueWhite,null,new Point(857,404),3,3); // em movimento, a lua é a de DescansoVida.cs
            c.Pop();
            var luz=new RadialGradientBrush(Color.FromArgb(235,255,230,146),Color.FromArgb(0,255,175,77));
            c.DrawEllipse(luz,null,ponto,46,46);
            c.DrawEllipse(luz,null,ponto,106,3);
            Estrela(c,ponto,28,Brushes.FloralWhite);
            c.DrawEllipse(Brushes.White,null,ponto,4,4);
            Estrela(c,new Point(779,361),7,Brushes.FloralWhite);
            Estrela(c,new Point(663,476),5,Brushes.AntiqueWhite);
        }
        mapa.Freeze();return new DrawingImage(mapa);
    }
    static Point Orbita(double a,double raio)
    {
        return new Point(722+raio*Math.Sin(a),418-raio*Math.Cos(a));
    }
    static void Estrela(DrawingContext c,Point p,double r,Brush b)
    {
        var estrela=new StreamGeometry();
        using(var x=estrela.Open())
        {
            x.BeginFigure(new Point(p.X,p.Y-r),true,true);
            for(int i=1;i<8;i++)
            {
                double a=i*Math.PI/4, d=i%2==0?r:r*.16;
                x.LineTo(new Point(p.X+d*Math.Sin(a),p.Y-d*Math.Cos(a)),false,false);
            }
        }
        estrela.Freeze(); c.DrawGeometry(b,null,estrela);
    }
    public void Pulso()
    {
        DateTime a=DateTime.Now; string hora=a.ToString("HH:mm");
        if(hora!=momento)
        {
            if(momento!=null)TrocaHora(); momento=hora;
            var tipo=new Typeface(new FontFamily("Newsreader, Georgia"),FontStyles.Normal,FontWeights.Normal,FontStretches.Normal);
            var texto=new FormattedText(hora,pt,FlowDirection.LeftToRight,tipo,170,Brushes.White,1.0);
            N<Path>("hora").Data=texto.BuildGeometry(new Point());
            string data=a.ToString("dddd, d 'de' MMMM",pt);
            N<TextBlock>("dia").Text=char.ToUpper(data[0],pt)+data.Substring(1);
        }
        var marca=N<Ellipse>("ponteiro"); Point pos=Orbita(a.Second*Math.PI/30,66);
        Canvas.SetLeft(marca,pos.X-3.5);Canvas.SetTop(marca,pos.Y-3.5);
        bool musica=!string.IsNullOrEmpty(g.Faixa);
        N<TextBlock>("faixa").Text=musica?g.Faixa:"Música";
        N<TextBlock>("artista").Text=musica?g.Artista:"Nada tocando";
        N<Ellipse>("capa").Fill=musica?g.CapaAtual:null;
        N<TextBlock>("nota").Visibility=musica && g.CapaAtual is ImageBrush?Visibility.Hidden:Visibility.Visible;
        N<Border>("andou").Width=198*g.Andamento; GiraDisco(musica && g.EstaTocando);
        N<TextBlock>("cidade").Text=string.IsNullOrWhiteSpace(Cerebro.Dados.Cidade)?"Tempo agora":Cerebro.Dados.Cidade;
        N<TextBlock>("icone").Text=Tempo.Sol?"\uE706":"\uE753";
        N<TextBlock>("graus").Text=Tempo.Tem?Tempo.Graus+"°":"—";
        N<TextBlock>("ceu").Text=Tempo.Tem?Tempo.Ceu:"Sem previsão";
        N<TextBlock>("agua").Text=(Cerebro.Agua/1000.0).ToString("0.0",pt)+" L";
        double v=Math.Min(.9999,Math.Max(0,(double)Cerebro.Agua/Math.Max(1,Cerebro.Dados.AguaMeta)));
        var anel=new StreamGeometry();
        if(v>0)using(var x=anel.Open())
        {
            double ang=v*2*Math.PI;
            x.BeginFigure(new Point(25,2),false,false);
            x.ArcTo(new Point(25+23*Math.Sin(ang),25-23*Math.Cos(ang)),new Size(23,23),0,v>.5,SweepDirection.Clockwise,true,false);
        }
        N<Path>("anel").Data=anel;
        var lista=Cerebro.Dados.Tarefas.Where(y=>!y.Feita).Take(3).ToList();
        N<TextBlock>("agenda").Text=lista.Count==0?"Meu dia":lista.Count==1?"Próxima tarefa":"Próximas tarefas";
        N<TextBlock>("tarefas").Text=lista.Count==0?"Tudo em dia":string.Join("  ·  ",lista.Select(y=>y.Texto));
    }
}
