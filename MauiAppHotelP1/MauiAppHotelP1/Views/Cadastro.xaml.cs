using MauiAppHotelP1.Models;

namespace MauiAppHotelP1.Views;

public partial class Cadastro : ContentPage
{
	public Cadastro()
	{
		InitializeComponent();
	}

    // botão "Salvar Cadastro": valida os campos e guarda o usuário no array do App
    private async void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            // validações feitas na tela (campo vazio) antes de montar o objeto
            if (string.IsNullOrWhiteSpace(txt_nome.Text))
            {
                await DisplayAlertAsync("Atenção", "Por favor, preencha o nome.", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_cpf.Text))
            {
                await DisplayAlertAsync("Atenção", "Por favor, preencha o CPF.", "OK");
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

            // as duas senhas digitadas precisam ser iguais
            if (txt_senha.Text != txt_confirma_senha.Text)
            {
                await DisplayAlertAsync("Atenção", "As senhas não coincidem.", "OK");
                return;
            }

            // o Model valida o CPF (11 números) e dispara exception se estiver errado
            Usuario novoUsuario = new()
            {
                Nome = txt_nome.Text.Trim(),
                Cpf = txt_cpf.Text,
                Email = txt_email.Text.Trim(),
                Senha = txt_senha.Text
            };

            // não deixa cadastrar dois usuários com o mesmo e-mail
            bool emailJaExiste = App.arr_usuarios.Any(u => u.Email?.ToLower() == novoUsuario.Email?.ToLower());
            if (emailJaExiste)
            {
                await DisplayAlertAsync("Ops!", "Já existe um usuário cadastrado com esse e-mail.", "OK");
                return;
            }

            // não deixa cadastrar dois usuários com o mesmo CPF
            bool cpfJaExiste = App.arr_usuarios.Any(u => u.Cpf == novoUsuario.Cpf);
            if (cpfJaExiste)
            {
                await DisplayAlertAsync("Ops!", "Já existe um usuário cadastrado com esse CPF.", "OK");
                return;
            }

            // guarda o novo usuário no array estático do App
            App.arr_usuarios.Add(novoUsuario);

            await DisplayAlertAsync("Sucesso!", "Cadastro realizado com sucesso!", "OK");

            // fecha a tela de cadastro e volta para a anterior
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            // mostra a mensagem das exceptions disparadas pelos setters do Model
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    // botão "Voltar ao Login": só fecha a tela
    private async void Button_Voltar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
