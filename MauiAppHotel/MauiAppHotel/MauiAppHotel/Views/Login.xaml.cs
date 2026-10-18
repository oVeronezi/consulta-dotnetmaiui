using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class Login : ContentPage
{
    public Login()
    {
        InitializeComponent();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            Usuario dados_digitados = new()
            {
                Email = txt_email.Text,
                Senha = txt_senha.Text
            };

            bool encontrou = App.arr_usuarios.Any(i =>
                i.Email?.Trim().ToLower() == dados_digitados.Email?.Trim().ToLower() &&
                i.Senha == dados_digitados.Senha);

            if (encontrou)
            {
                await DisplayAlertAsync("Oba!", "Login realizado com sucesso!", "Ok");

                // Faz a persistência do usuário logado no SecureStorage
                await SecureStorage.SetAsync("usuario_logado", dados_digitados.Email);

                await Navigation.PopAsync();
            }
            else
            {
                await DisplayAlertAsync("Ops!", "Usuário ou senha incorretos", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }

    private async void Button_Cadastro_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Cadastro());
    }
}