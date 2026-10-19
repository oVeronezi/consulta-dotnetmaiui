using MauiAppHotelP1.Models;

namespace MauiAppHotelP1.Views;

public partial class Login : ContentPage
{
    public Login()
    {
        InitializeComponent();
    }

    // botão "Entrar": procura o usuário no array e faz o login persistente
    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            // o Model dispara exception se e-mail ou senha estiverem vazios
            Usuario dados_digitados = new()
            {
                Email = txt_email.Text,
                Senha = txt_senha.Text
            };

            // procura no array um usuário com o mesmo e-mail (sem diferenciar maiúsculas) e a mesma senha
            bool encontrou = App.arr_usuarios.Any(i =>
                i.Email?.Trim().ToLower() == dados_digitados.Email?.Trim().ToLower() &&
                i.Senha == dados_digitados.Senha);

            if (encontrou)
            {
                await DisplayAlertAsync("Oba!", "Login realizado com sucesso!", "Ok");

                // faz a persistência do usuário logado no SecureStorage (continua logado mesmo fechando o app)
                await SecureStorage.SetAsync("usuario_logado", dados_digitados.Email);

                // fecha a tela de login e volta para a tela anterior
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

    // botão "Não tem conta?": abre a tela de cadastro
    private async void Button_Cadastro_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Cadastro());
    }
}
