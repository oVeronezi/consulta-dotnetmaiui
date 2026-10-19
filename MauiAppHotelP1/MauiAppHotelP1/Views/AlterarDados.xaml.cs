using MauiAppHotelP1.Models;

namespace MauiAppHotelP1.Views;

public partial class AlterarDados : ContentPage
{
    // usuário logado que está sendo editado (é o mesmo objeto que está no array do App)
    Usuario? usuario_atual;

    public AlterarDados()
    {
        InitializeComponent();
    }

    // roda toda vez que a tela aparece: carrega os dados do usuário logado nos campos
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        try
        {
            // descobre quem está logado pelo SecureStorage
            string? usuarioLogado = await SecureStorage.GetAsync("usuario_logado");

            // procura esse usuário no array (pelo e-mail guardado no login)
            usuario_atual = null;
            foreach (Usuario u in App.arr_usuarios)
            {
                if (u.Email?.ToLower() == usuarioLogado?.ToLower())
                {
                    usuario_atual = u;
                }
            }

            if (usuario_atual == null)
            {
                await DisplayAlertAsync("Atenção", "Você precisa estar logado para alterar seus dados.", "OK");
                await Navigation.PopAsync();
                return;
            }

            // preenche os campos com os dados atuais
            txt_nome.Text = usuario_atual.Nome;
            txt_cpf.Text = usuario_atual.Cpf;
            txt_email.Text = usuario_atual.Email;
            txt_senha.Text = usuario_atual.Senha;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    // botão "Salvar alterações": valida os novos dados e atualiza o usuário
    private async void Button_Salvar_Clicked(object sender, EventArgs e)
    {
        try
        {
            if (usuario_atual == null)
                return;

            // monta um usuário temporário: os setters do Model validam tudo antes de mexer no original
            Usuario novos_dados = new()
            {
                Nome = txt_nome.Text,
                Cpf = txt_cpf.Text,
                Email = txt_email.Text?.Trim(),
                Senha = txt_senha.Text
            };

            // o e-mail não pode ser de outro usuário (ignora o próprio usuário na busca)
            bool emailJaExiste = App.arr_usuarios.Any(u =>
                u != usuario_atual && u.Email?.ToLower() == novos_dados.Email?.ToLower());
            if (emailJaExiste)
            {
                await DisplayAlertAsync("Ops!", "Já existe outro usuário com esse e-mail.", "OK");
                return;
            }

            // o CPF também não pode ser de outro usuário
            bool cpfJaExiste = App.arr_usuarios.Any(u =>
                u != usuario_atual && u.Cpf == novos_dados.Cpf);
            if (cpfJaExiste)
            {
                await DisplayAlertAsync("Ops!", "Já existe outro usuário com esse CPF.", "OK");
                return;
            }

            // tudo certo: copia os dados novos para o usuário que está no array
            usuario_atual.Nome = novos_dados.Nome;
            usuario_atual.Cpf = novos_dados.Cpf;
            usuario_atual.Email = novos_dados.Email;
            usuario_atual.Senha = novos_dados.Senha;

            // o e-mail identifica o usuário logado, então atualiza também no SecureStorage
            await SecureStorage.SetAsync("usuario_logado", usuario_atual.Email);

            await DisplayAlertAsync("Sucesso!", "Seus dados foram atualizados.", "OK");
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            // mostra a mensagem das exceptions disparadas pelos setters do Model
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    // botão "Voltar": fecha a tela sem salvar
    private async void Button_Voltar_Clicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
