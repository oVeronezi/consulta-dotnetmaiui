using Microsoft.Maui.Controls.Platform;
using Microsoft.UI.Xaml.Controls.Primitives;

namespace MauiAppMeuCombustivel
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void button_enviar_Clicked(object sender, EventArgs e)
        {
            double etanol = Convert.ToDouble(text_etanol.Text);
            double gasolina = Convert.ToDouble(text_gasolina.Text);
            string msg;

            if((gasolina * 0.7) > etanol)
            {
                msg = "Compensa a GASOLINA";
            }
            else
            {
                msg = "Compensa o ETANOL";
            }

            DisplayAlertAsync("Resultado", msg, "OK");
        }
    }
}
