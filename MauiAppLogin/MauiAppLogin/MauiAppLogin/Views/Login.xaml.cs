using MauiAppLogin.Models;
using System.Diagnostics;

namespace MauiAppLogin.Views;

public partial class Login : ContentPage
{
    List<Usuario> arr_usuarios = new()
    {
        new Usuario {Nome = "Leonardo", Email = "leo@email.com", Senha = "123"},
    };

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

            bool encontrou = arr_usuarios.Any(i =>
            (i.Email == dados_digitados.Email && i.Senha == dados_digitados.Senha));

            if (encontrou)
            {
                await DisplayAlertAsync("Oba!", "Encontrou", "Ok");

                // fazendo a persistencia do 'token' do usuário no SecureStorage
                await SecureStorage.SetAsync("usuario_logado", dados_digitados.Email);

                // trocando tela inicial, raíz, do app
                App.Current.MainPage = new Protegida();
            }
            else
            {
                await DisplayAlertAsync("Ops!", "Usuário ou senha incorretos", "ok");
            }

        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Ops", ex.Message, "Ok");
        }
    }
}