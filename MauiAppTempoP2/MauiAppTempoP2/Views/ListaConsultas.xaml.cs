using MauiAppTempoP2.Models;
using System.Collections.ObjectModel;

namespace MauiAppTempoP2.Views;

public partial class ListaConsultas : ContentPage
{
    // Lista ligada à ListView. Quando muda aqui, muda na tela também.
    ObservableCollection<Tempo> lista = new ObservableCollection<Tempo>();

    public ListaConsultas()
    {
        InitializeComponent();
        lst_consultas.ItemsSource = lista;
    }

    // Toda vez que a tela aparece, carrega as consultas do banco
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarConsultas();
    }

    // Busca as consultas no banco e coloca na lista
    private async Task CarregarConsultas()
    {
        try
        {
            lista.Clear();

            List<Tempo> tmp = await App.Db.Select();
            tmp.ForEach(i => lista.Add(i));
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }

    // Botão "Nova consulta": abre a tela que consulta o web service
    private async void ToolbarItem_Clicked_Nova(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new NovaConsulta());
    }

    // Botão "Buscar": abre a tela de busca por cidade e período
    private async void ToolbarItem_Clicked_Buscar(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new BuscarConsultas());
    }

    // Puxar a lista para baixo recarrega os dados
    private async void lst_consultas_Refreshing(object sender, EventArgs e)
    {
        await CarregarConsultas();
        lst_consultas.IsRefreshing = false;
    }

    // Ao tocar em uma consulta, mostra todos os dados dela
    private async void lst_consultas_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is Tempo t)
        {
            await DisplayAlertAsync(t.description, t.Detalhes, "OK");

            // Tira a seleção para poder tocar de novo na mesma linha
            lst_consultas.SelectedItem = null;
        }
    }

    // Menu de contexto "Remover": apaga a consulta do banco e da lista
    private async void MenuItem_Clicked_Remover(object sender, EventArgs e)
    {
        try
        {
            // Descobre qual consulta foi escolhida
            MenuItem selecionado = (MenuItem)sender;
            Tempo t = (Tempo)selecionado.BindingContext;

            bool confirmou = await DisplayAlertAsync(
                "Tem certeza?",
                $"Remover a consulta de {t.cidade} do dia {t.data_consulta:dd/MM/yyyy HH:mm}?",
                "Sim", "Não");

            if (confirmou)
            {
                await App.Db.Delete(t.Id);
                lista.Remove(t);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }
}
