using MauiAppHotel.Models;

namespace MauiAppHotel.Views;

public partial class Cadastro : ContentPage
{
	public Cadastro()
	{
		InitializeComponent();
	}

    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(txt_nome.Text))
            {
                await DisplayAlertAsync("Atenção", "Por favor, preencha o nome.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_email.Text))
            {
                await DisplayAlertAsync("Atenção", "Por favor, preencha o e-mail.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_senha.Text))
            {
                await DisplayAlertAsync("Atenção", "Por favor, preencha a senha.", "OK");
                return;
            }

            if (txt_senha.Text != txt_confirma_senha.Text)
            {
                await DisplayAlertAsync("Atenção", "As senhas não coincidem.", "OK");
                return;
            }

            bool jaExiste = App.arr_usuarios.Any(u => u.Email?.ToLower() == txt_email.Text.Trim().ToLower());
            if (jaExiste)
            {
                await DisplayAlertAsync("Ops!", "Já existe um usuário cadastrado com esse e-mail.", "OK");
                return;
            }

            Usuario novoUsuario = new()
            {
                Nome = txt_nome.Text.Trim(),
                Email = txt_email.Text.Trim(),
                Senha = txt_senha.Text
            };

            App.arr_usuarios.Add(novoUsuario);

            await DisplayAlertAsync("Sucesso!", "Cadastro realizado com sucesso!", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    private async void Button_Voltar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}