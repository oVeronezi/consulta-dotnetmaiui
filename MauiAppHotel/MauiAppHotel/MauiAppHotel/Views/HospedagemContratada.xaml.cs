using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class HospedagemContratada : ContentPage
{
	public HospedagemContratada()
	{
		InitializeComponent();
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            // Verifica se o usuário está logado no SecureStorage
            string? usuarioLogado = await SecureStorage.GetAsync("usuario_logado");

            if (string.IsNullOrEmpty(usuarioLogado))
            {
                await DisplayAlertAsync("Atenção", "Você precisa estar logado para finalizar o pedido.", "Fazer Login");

                // Redireciona para a página de login
                await Navigation.PushAsync(new Login());
                return;
            }

            await DisplayAlertAsync("Sucesso!", $"Hospedagem contratada com sucesso para o usuário: {usuarioLogado}", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }
}