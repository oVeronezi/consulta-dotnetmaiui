using MauiAppMinhasCompras.Models;
using System.Collections.ObjectModel;

namespace MauiAppMinhasCompras.Views;

public partial class ListaProdutos : ContentPage
{
    ObservableCollection<Produto> lista_podutos = new()
    {
        new Produto {Id=1, Descricao="Café", Preco=25.5, Quantidade=5},
        new Produto {Id=2, Descricao="Leite", Preco=7.5, Quantidade=10},
        new Produto {Id=3, Descricao="Pão", Preco=10.5, Quantidade=0.5},
        new Produto {Id=4, Descricao="Manteiga", Preco=15, Quantidade=1},
    };
	public ListaProdutos()
	{
		InitializeComponent();
        lst_produtos.ItemsSource = lista_podutos;
	}

    private void ToolbarItem_Clicked(object sender, EventArgs e)
    {

    }

    private void ToolbarItem_Clicked_1(object sender, EventArgs e)
    {

    }

    private void txt_search_TextChanged(object sender, TextChangedEventArgs e)
    {

    }

    private void lst_produtos_Refreshing(object sender, EventArgs e)
    {

    }

    private void lst_produtos_ItemSelected(object sender, SelectedItemChangedEventArgs e)
    {

    }

    private void MenuItem_Clicked(object sender, EventArgs e)
    {

    }
}