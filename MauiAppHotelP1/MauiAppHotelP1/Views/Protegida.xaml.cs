namespace MauiAppHotelP1.Views;

public partial class Protegida : ContentPage
{
	public Protegida()
	{
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        string? usuarioLogado = await SecureStorage.GetAsync("usuario_logado");
        if (!string.IsNullOrEmpty(usuarioLogado))
        {
            lbl_boasvindas.Text = $"Boas-vindas, {usuarioLogado}!";
        }
    }

    private void Button_Clicked(object sender, EventArgs e)
    {
        SecureStorage.Remove("usuario_logado");
        App.Current.MainPage = new NavigationPage(new Login());
    }
}