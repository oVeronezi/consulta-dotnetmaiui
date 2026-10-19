using MauiAppHotelP1.Models;

namespace MauiAppHotelP1.Views;

public partial class Pagamento : ContentPage
{
    // formas de pagamento que aparecem no Picker
    List<string> lista_formas = new()
    {
        "Dinheiro",
        "PIX",
        "Cartão"
    };

    public Pagamento()
    {
        InitializeComponent();

        // liga a lista de formas de pagamento ao Picker
        pck_forma.ItemsSource = lista_formas;
    }

    // quando muda a forma de pagamento: mostra as parcelas só no cartão e limpa o resultado antigo
    private void pck_forma_SelectedIndexChanged(object sender, EventArgs e)
    {
        // só o cartão pode ser parcelado
        grd_parcelas.IsVisible = pck_forma.SelectedItem?.ToString() == "Cartão";

        // esconde o resumo anterior, já que a forma de pagamento mudou
        brd_resumo.IsVisible = false;
        lbl_parcelas.IsVisible = false;
        btn_confirmar.IsVisible = false;
    }

    // botão "Calcular": simula o pagamento com desconto ou acréscimo
    private void Button_Calcular_Clicked(object sender, EventArgs e)
    {
        try
        {
            // o BindingContext desta tela é a hospedagem enviada pela tela anterior
            Hospedagem h = (Hospedagem)BindingContext;

            // os setters do Model validam a forma e as parcelas e disparam exception se estiverem erradas
            CondicaoPagamento c = new()
            {
                ValorBase = h.ValorTotal,
                Forma = pck_forma.SelectedItem?.ToString(),
            };

            // só o cartão usa as parcelas (as outras formas são à vista)
            if (c.Forma == "Cartão")
                c.Parcelas = Convert.ToInt16(stp_parcelas.Value);

            // entrega o objeto para o resumo mostrar os valores pelo Binding
            brd_resumo.BindingContext = c;
            brd_resumo.IsVisible = true;
            btn_confirmar.IsVisible = true;

            // no cartão mostra também o valor de cada parcela
            lbl_parcelas.IsVisible = c.Forma == "Cartão";
            lbl_parcelas.Text = $"{c.Parcelas}x de {c.ValorParcela:c}";
        }
        catch (Exception ex)
        {
            DisplayAlertAsync("Epa", ex.Message, "Ok");
        }
    }

    // botão "Confirmar pagamento": finaliza a simulação e volta para a tela anterior
    private async void Button_Confirmar_Clicked(object sender, EventArgs e)
    {
        try
        {
            // pega o usuário logado no SecureStorage para mostrar na mensagem
            string? usuarioLogado = await SecureStorage.GetAsync("usuario_logado");

            CondicaoPagamento c = (CondicaoPagamento)brd_resumo.BindingContext;

            await DisplayAlertAsync("Sucesso!",
                $"Pagamento de {c.ValorFinal:c} ({c.Forma}) confirmado para {usuarioLogado}.", "OK");

            // fecha a tela de pagamento e volta para a anterior
            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }
}
