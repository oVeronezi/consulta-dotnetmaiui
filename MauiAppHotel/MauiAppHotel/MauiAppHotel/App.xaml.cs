using MauiAppHotel.Models;
using Microsoft.Extensions.DependencyInjection;

namespace MauiAppHotel
{
    public partial class App : Application
    {
        public static List<Usuario> arr_usuarios = new()
        {
            new Usuario {Nome = "Leonardo", Email = "leo@email.com", Senha = "123"},
        };
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var w = new Window(new AppShell());
            w.Height = 700;
            w.Width = 400;
            return w;
        }
    }
}