using SQLite;

namespace MauiAppTempoP2.Models
{
    // Classe que guarda os dados de uma consulta de previsão do tempo.
    // Cada objeto vira uma linha da tabela "Tempo" no banco SQLite.
    public class Tempo
    {
        // Código da consulta, gerado sozinho pelo banco
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        // Dia e hora em que a consulta foi feita
        [NotNull]
        public DateTime data_consulta { get; set; }

        // Dados da cidade
        [NotNull] public string? cidade { get; set; }
        [NotNull] public string? pais { get; set; }
        [NotNull] public double? lon { get; set; }
        [NotNull] public double? lat { get; set; }
        [NotNull] public int? timezone { get; set; }

        // Dados da temperatura (em °C)
        [NotNull] public double? temp { get; set; }
        [NotNull] public double? temp_min { get; set; }
        [NotNull] public double? temp_max { get; set; }
        [NotNull] public double? feels_like { get; set; }

        // Outros dados do tempo
        [NotNull] public int? pressure { get; set; }
        [NotNull] public int? humidity { get; set; }
        [NotNull] public int? visibility { get; set; }
        [NotNull] public double? wind_speed { get; set; }
        [NotNull] public int? wind_deg { get; set; }
        [NotNull] public int? clouds { get; set; }

        // Descrição do tempo e código do ícone (ex.: "10d" = chuva de dia)
        [NotNull] public string? main { get; set; }
        [NotNull] public string? description { get; set; }
        [NotNull] public string? icon { get; set; }

        // Horário do nascer e do pôr do sol
        [NotNull] public DateTime? sunrise { get; set; }
        [NotNull] public DateTime? sunset { get; set; }

        // [Ignore] = não é gravado no banco, serve só para mostrar na tela

        // Endereço da imagem do ícone no site da Open Weather
        [Ignore]
        public string IconeUrl => $"https://openweathermap.org/img/wn/{icon}@2x.png";

        // Texto com todos os dados da consulta
        [Ignore]
        public string Detalhes =>
            $"Cidade: {cidade} - {pais} \n" +
            $"Consulta feita em: {data_consulta:dd/MM/yyyy HH:mm} \n" +
            $"Latitude: {lat} \n" +
            $"Longitude: {lon} \n" +
            $"Tempo: {main} ({description}) \n" +
            $"Temperatura: {temp:N1} °C \n" +
            $"Temperatura Máxima: {temp_max:N1} °C \n" +
            $"Temperatura Mínima: {temp_min:N1} °C \n" +
            $"Sensação Térmica: {feels_like:N1} °C \n" +
            $"Umidade: {humidity}% \n" +
            $"Pressão: {pressure} hPa \n" +
            $"Vento: {wind_speed} m/s ({wind_deg}°) \n" +
            $"Nuvens: {clouds}% \n" +
            $"Visibilidade: {visibility} m \n" +
            $"Nascer do Sol: {sunrise:HH:mm} \n" +
            $"Pôr do Sol: {sunset:HH:mm} \n" +
            $"Fuso horário: {timezone / 3600} h";
    }
}
