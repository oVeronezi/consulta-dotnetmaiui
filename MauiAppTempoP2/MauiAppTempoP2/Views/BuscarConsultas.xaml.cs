using MauiAppTempoP2.Models;
using System.Collections.ObjectModel;

namespace MauiAppTempoP2.Views;

public partial class BuscarConsultas : ContentPage
{
    // Lista com o resultado da busca, ligada à ListView
    ObservableCollection<Tempo> lista = new ObservableCollection<Tempo>();

    public BuscarConsultas()
    {
        InitializeComponent();
        lst_resultado.ItemsSource = lista;

        // Já deixa preenchido: dos últimos 7 dias até o fim de hoje
        dtpck_inicio.Date = DateTime.Today.AddDays(-7);
        tmpck_inicio.Time = new TimeSpan(0, 0, 0);
        dtpck_fim.Date = DateTime.Today;
        tmpck_fim.Time = new TimeSpan(23, 59, 0);
    }

    // Botão "Buscar": procura no banco pela cidade e pelo período escolhido
    private async void Button_Clicked_Buscar(object sender, EventArgs e)
    {
        try
        {
            // Junta a data com a hora escolhida
            DateTime inicio = (dtpck_inicio.Date ?? DateTime.Today) + (tmpck_inicio.Time ?? TimeSpan.Zero);

            // AddSeconds(59) inclui o último minuto inteiro (ex.: até 23:59:59)
            DateTime fim = ((dtpck_fim.Date ?? DateTime.Today) + (tmpck_fim.Time ?? TimeSpan.Zero)).AddSeconds(59);

            if (inicio > fim)
                throw new Exception("A data inicial precisa ser antes da data final");

            string cidade = txt_cidade.Text?.Trim() ?? "";

            // Busca no banco e mostra o resultado na lista
            List<Tempo> tmp = await App.Db.Search(cidade, inicio, fim);

            lista.Clear();
            tmp.ForEach(i => lista.Add(i));

            lbl_total.Text = $"{lista.Count} consulta(s) encontrada(s)";
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }

    // Ao tocar em uma consulta, mostra todos os dados dela
    private async void lst_resultado_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {
        if (e.SelectedItem is Tempo t)
        {
            await DisplayAlertAsync(t.cidade, t.Detalhes, "OK");
            lst_resultado.SelectedItem = null;
        }
    }

    // Menu de contexto "Remover": apaga a consulta do banco e da lista
    private async void MenuItem_Clicked_Remover(object sender, EventArgs e)
    {
        try
        {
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
                lbl_total.Text = $"{lista.Count} consulta(s) encontrada(s)";
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }
}
