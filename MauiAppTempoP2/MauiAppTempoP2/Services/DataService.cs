using MauiAppTempoP2.Models;
using Newtonsoft.Json.Linq;

namespace MauiAppTempoP2.Services
{
    public class DataService
    {
        // Busca a previsão do tempo de uma cidade no web service da Open Weather
        public static async Task<Tempo?> GetTempo(string cidade)
        {
            Tempo? t = null;

            string chave = "f30ae167144ef33d1a0961d51774a9a1";

            // units=metric -> temperatura em °C
            // lang=pt_br   -> descrição do tempo em português
            string url = $"https://api.openweathermap.org/data/2.5/weather?" +
                         $"q={cidade}&units=metric&lang=pt_br&appid={chave}";

            using (HttpClient client = new HttpClient())
            {
                HttpResponseMessage resp = await client.GetAsync(url);

                if (resp.IsSuccessStatusCode)
                {
                    string json = await resp.Content.ReadAsStringAsync();
                    // Lê o conteúdo da resposta em Json

                    var rascunho = JObject.Parse(json);
                    // Transforma o texto Json em um objeto para pegar os dados

                    // O "?" evita erro se algum campo não vier na resposta.
                    // Nesse caso o valor fica nulo e a consulta não é gravada no banco.
                    long? nascer = (long?)rascunho["sys"]?["sunrise"];
                    long? por = (long?)rascunho["sys"]?["sunset"];

                    t = new()
                    {
                        data_consulta = DateTime.Now,
                        cidade = (string?)rascunho["name"],
                        pais = (string?)rascunho["sys"]?["country"],
                        lat = (double?)rascunho["coord"]?["lat"],
                        lon = (double?)rascunho["coord"]?["lon"],
                        timezone = (int?)rascunho["timezone"],
                        temp = (double?)rascunho["main"]?["temp"],
                        temp_min = (double?)rascunho["main"]?["temp_min"],
                        temp_max = (double?)rascunho["main"]?["temp_max"],
                        feels_like = (double?)rascunho["main"]?["feels_like"],
                        pressure = (int?)rascunho["main"]?["pressure"],
                        humidity = (int?)rascunho["main"]?["humidity"],
                        visibility = (int?)rascunho["visibility"],
                        wind_speed = (double?)rascunho["wind"]?["speed"],
                        wind_deg = (int?)rascunho["wind"]?["deg"],
                        clouds = (int?)rascunho["clouds"]?["all"],
                        main = (string?)rascunho["weather"]?[0]?["main"],
                        description = (string?)rascunho["weather"]?[0]?["description"],
                        icon = (string?)rascunho["weather"]?[0]?["icon"],

                        // Converte o horário que vem em segundos para data e hora local
                        sunrise = nascer != null ? DateTimeOffset.FromUnixTimeSeconds(nascer.Value).LocalDateTime : null,
                        sunset = por != null ? DateTimeOffset.FromUnixTimeSeconds(por.Value).LocalDateTime : null
                    };
                }
            }//fecha using

            return t;
        }
    }
}
