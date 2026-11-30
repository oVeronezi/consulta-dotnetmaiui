using MauiAppTempoP2.Models;
using MauiAppTempoP2.Services;

namespace MauiAppTempoP2.Views;

public partial class NovaConsulta : ContentPage
{
    public NovaConsulta()
    {
        InitializeComponent();
    }

    // Botão "Pesquisar": busca a previsão, mostra na tela e salva no banco
    private async void Button_Clicked_Previsao(object sender, EventArgs e)
    {
        try
        {
            if (!string.IsNullOrWhiteSpace(txt_cidade.Text))
            {
                // Busca a previsão do tempo da cidade no site da Open Weather
                Tempo? t = await DataService.GetTempo(txt_cidade.Text.Trim());

                if (t != null)
                {
                    // Mostra os dados e o ícone recebido
                    lbl_previsao.Text = t.Detalhes;
                    img_icone.Source = t.IconeUrl;

                    // Muda a cor e a mensagem do cartão conforme o ícone
                    AplicarVisual(t.icon);
                    card_previsao.IsVisible = true;

                    // Mostra o mapa da cidade (troca vírgula por ponto nas coordenadas)
                    string mapa = $"https://embed.windy.com/embed.html?" +
                                  $"type=map&location=coordinates&metricRain=mm&" +
                                  $"metricTemp=°C&metricWind=km/h&zoom=5&overlay=wind&" +
                                  $"product=ecmwf&level=surface&" +
                                  $"lat={t.lat.ToString()?.Replace(",", ".")}&" +
                                  $"lon={t.lon.ToString()?.Replace(",", ".")}";

                    wv_mapa.Source = mapa;
                    wv_mapa.IsVisible = true;

                    // Salva a consulta no banco SQLite (o Insert recusa dados nulos)
                    await App.Db.Insert(t);
                    await DisplayAlertAsync("Pronto!", "Consulta salva no histórico.", "OK");
                }
                else
                    throw new Exception("Não foi possível obter a previsão. Confira o nome da cidade.");
            }
            else
                throw new Exception("Informe a cidade");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }

    // Muda a cor, o texto e a mensagem do cartão de acordo com o ícone do tempo.
    // O ícone vem assim: "10d" -> "10" é o tipo do tempo e "d" é dia ("n" é noite).
    private void AplicarVisual(string? icon)
    {
        string codigo = icon?.Length >= 2 ? icon.Substring(0, 2) : "";
        bool noite = icon?.EndsWith("n") == true;

        string cor_fundo;
        string mensagem;
        bool texto_branco;

        switch (codigo)
        {
            case "01": // céu limpo
                if (noite)
                {
                    cor_fundo = "#1B5E20"; mensagem = "Noite de céu limpo 🌙"; texto_branco = true;
                }
                else
                {
                    cor_fundo = "#FFD54F"; mensagem = "Dia de sol! ☀️"; texto_branco = false;
                }
                break;

            case "02": // poucas nuvens
                cor_fundo = "#C8E6C9"; mensagem = "Poucas nuvens 🌤️"; texto_branco = false;
                break;

            case "03": // nuvens
            case "04": // muitas nuvens
                cor_fundo = "#BDBDBD"; mensagem = "Tempo nublado ☁️"; texto_branco = false;
                break;

            case "09": // chuvisco
            case "10": // chuva
                cor_fundo = "#2E7D32"; mensagem = "Está chovendo, leve o guarda-chuva! ☔"; texto_branco = true;
                break;

            case "11": // tempestade
                cor_fundo = "#0B3D1A"; mensagem = "Tempestade com raios! ⛈️"; texto_branco = true;
                break;

            case "13": // neve
                cor_fundo = "#F1F8E9"; mensagem = "Está nevando! ❄️"; texto_branco = false;
                break;

            case "50": // névoa
                cor_fundo = "#9E9E9E"; mensagem = "Névoa, cuidado na estrada 🌫️"; texto_branco = false;
                break;

            default: // ícone desconhecido
                cor_fundo = "#A5D6A7"; mensagem = "Previsão do tempo"; texto_branco = false;
                break;
        }

        // Aplica a cor de fundo e a cor do texto
        Color cor_texto = texto_branco ? Colors.White : Colors.Black;

        card_previsao.BackgroundColor = Color.FromArgb(cor_fundo);
        lbl_mensagem.Text = mensagem;
        lbl_mensagem.TextColor = cor_texto;
        lbl_previsao.TextColor = cor_texto;
    }
}
