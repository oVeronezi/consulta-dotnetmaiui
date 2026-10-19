using MauiAppHotelP1.Models;

namespace MauiAppHotelP1.Views;

public partial class HospedagemContratada : ContentPage
{
	public HospedagemContratada()
	{
		InitializeComponent();
	}

    // botão "Finalizar pedido": exige login e leva o usuário para a tela de pagamento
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

            // está logado: abre a tela de pagamento passando a mesma hospedagem (BindingContext)
            await Navigation.PushAsync(new Pagamento()
            {
                BindingContext = BindingContext
            });
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }
}
