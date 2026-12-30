// A cidade pela localização do próprio Windows (pelo Wi-Fi), para o clima. Ele pediu assim em 19/12/2026.
// O nome da cidade vem do BigDataCloud (grátis, sem cadastro), só com a posição arredondada (uns 1 km).
// Consulta ao ligar e depois a cada poucas horas; só troca a cidade se ele mudou de lugar. "Minha cidade é…" fixa uma cidade; "usa minha localização" volta para a automática.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using Windows.Devices.Geolocation;

public static class Local
{
    public static DateTime Quando = DateTime.MinValue;

    // Devolve o nome da cidade quando acha, null quando nada mudou, e "!motivo" quando não deu.
    public static async Task<string> Atualiza(bool forca)
    {
        Quando = DateTime.Now; if (Cerebro.Dados.CidadeManual && !forca) return null;
        var acesso = await Geolocator.RequestAccessAsync(); if (acesso != GeolocationAccessStatus.Allowed) return "!A localização do Windows está desligada para os programas. Dá para ligar em Configurações, Privacidade, Localização.";
        Geoposition p; try { p = await new Geolocator { DesiredAccuracy = PositionAccuracy.Default }.GetGeopositionAsync(TimeSpan.FromMinutes(30), TimeSpan.FromSeconds(15)); }
        catch (Exception) { return "!Não consegui achar onde o computador está agora."; }
        double lat = Math.Round(p.Coordinate.Point.Position.Latitude, 2), lon = Math.Round(p.Coordinate.Point.Position.Longitude, 2);
        if (!forca && !string.IsNullOrEmpty(Cerebro.Dados.Cidade) && !Cerebro.Dados.CidadeManual && Math.Abs(lat - Cerebro.Dados.Lat) < .03 && Math.Abs(lon - Cerebro.Dados.Lon) < .03) return null; // mesmo lugar
        string nome = await Task.Run(() => Nome(lat, lon));
        Cerebro.Dados.Lat = lat; Cerebro.Dados.Lon = lon; Cerebro.Dados.Cidade = nome ?? "Sua região"; Cerebro.Dados.CidadeManual = false; Cerebro.Salva();
        try { Tempo.Atualiza(); } catch (Exception) { }
        return Cerebro.Dados.Cidade;
    }

    static string Nome(double lat, double lon)
    {
        try
        {
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072; var inv = CultureInfo.InvariantCulture;
            var q = (HttpWebRequest)WebRequest.Create("https://api.bigdatacloud.net/data/reverse-geocode-client?localityLanguage=pt&latitude=" + lat.ToString("0.##", inv) + "&longitude=" + lon.ToString("0.##", inv)); q.Timeout = 8000; q.UserAgent = "Iris/1.0";
            Dictionary<string, object> r; using (var s = q.GetResponse()) using (var l = new StreamReader(s.GetResponseStream(), Encoding.UTF8)) r = new JavaScriptSerializer().DeserializeObject(l.ReadToEnd()) as Dictionary<string, object>;
            if (r == null) return null; object c; string n = r.TryGetValue("city", out c) ? Convert.ToString(c) : ""; if (string.IsNullOrWhiteSpace(n) && r.TryGetValue("locality", out c)) n = Convert.ToString(c);
            return string.IsNullOrWhiteSpace(n) ? null : n.Trim();
        }
        catch (Exception) { return null; }
    }
}
