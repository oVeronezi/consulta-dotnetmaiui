using MauiAppHotelP1.Models;
using System.Collections.ObjectModel;

namespace MauiAppHotelP1.Views;

public partial class Contratacao : ContentPage
{
    // lista de quartos que aparece no Picker
    ObservableCollection<Quarto> lista_quartos = new()
    {
        new Quarto()
        {
            Descricao = "Suite Master",
            ValorDiariaAdulto = 200,
            ValorDiariaCrianca = 100
        },

        new Quarto()
        {
            Descricao = "Suíte Premium",
            ValorDiariaAdulto = 150,
            ValorDiariaCrianca = 75
        },

        new Quarto()
        {
            Descricao = "Suíte Plus",
            ValorDiariaAdulto = 100,
            ValorDiariaCrianca = 50
        },

        new Quarto()
        {
            Descricao = "Suíte Crise",
            ValorDiariaAdulto = 50,
            ValorDiariaCrianca = 25
        }
    };

	public Contratacao()
	{
		InitializeComponent();

        // liga a lista de quartos ao Picker
        pck_quarto.ItemsSource = lista_quartos;

        // não permite datas passadas: check-in a partir de hoje e check-out a partir de amanhã
        dtpck_checkin.MinimumDate = DateTime.Now;
        dtpck_checkout.MinimumDate = DateTime.Now.AddDays(1);
	}

    // roda toda vez que a tela aparece (inclusive ao voltar do Login ou do Meus dados)
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // lê do SecureStorage se existe usuário logado
        string? usuarioLogado = await SecureStorage.GetAsync("usuario_logado");
        bool logado = !string.IsNullOrEmpty(usuarioLogado);

        // muda o texto do botão e mostra "Meus dados" só para quem está logado
        btn_entrar_sair.Text = logado ? "Sair" : "Entrar";
        btn_meus_dados.IsVisible = logado;
    }

    // quando escolhe o check-in, o check-out só pode ser a partir do dia seguinte
    private void dtpck_checkin_DateSelected(object sender, DateChangedEventArgs e)
    {
        dtpck_checkout.MinimumDate = e.NewDate?.AddDays(1);
    }

    // botão "Avançar": monta a hospedagem e abre a tela com o resumo
    private void Button_Clicked(object sender, EventArgs e)
    {
        try
        {
            // os setters do Model validam os dados e disparam exception se algo estiver errado
            Hospedagem h = new()
            {
                QntAdultos = Convert.ToInt16(stp_adultos.Value),
                QntCriancas = Convert.ToInt16(stp_criancas.Value),
                QuartoSelecionado = (Quarto)pck_quarto.SelectedItem,
                DataCheckin = dtpck_checkin.Date,
                DataCheckout = dtpck_checkout.Date,
            };

            // abre a próxima tela já entregando a hospedagem pelo BindingContext
            Navigation.PushAsync(new HospedagemContratada()
            {
                BindingContext = h
            });
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Epa", ex.Message, "Ok");
        }
    }

    // botão Entrar/Sair: faz o login ou o logout usando o SecureStorage
    private async void Button_Entrar_CriarConta(object sender, EventArgs e)
    {
        try
        {
            // validando se está logado
            string? usuarioLogado = await SecureStorage.GetAsync("usuario_logado");

            if (!string.IsNullOrEmpty(usuarioLogado))
            {
                // já está logado: pergunta se quer sair
                bool confirmar = await DisplayAlertAsync("Desconectar", $"Deseja sair da conta ({usuarioLogado})?", "Sim", "Não");
                if (confirmar)
                {
                    // logout: apaga o usuário do SecureStorage
                    SecureStorage.Remove("usuario_logado");

                    // muda o texto do botão e esconde o "Meus dados"
                    btn_entrar_sair.Text = "Entrar";
                    btn_meus_dados.IsVisible = false;
                    await DisplayAlertAsync("Desconectado", "Você saiu da sua conta.", "OK");
                }
            }
            else
            {
                // não está logado: abre a tela de login
                await Navigation.PushAsync(new Login());
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    // botão "Meus dados": abre a tela para o usuário alterar seus dados
    private async void Button_Meus_Dados_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AlterarDados());
    }

    // botão "Criar conta": abre a tela de cadastro
    private async void Criar_conta(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Cadastro());
    }
}
