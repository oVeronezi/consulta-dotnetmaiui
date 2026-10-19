using MauiAppHotelP1.Models;
using Microsoft.Extensions.DependencyInjection;

namespace MauiAppHotelP1
{
    public partial class App : Application
    {
        // lista (array) estática de usuários cadastrados: fica acessível em qualquer tela
        // por App.arr_usuarios (os dados somem quando o app é fechado)
        public static List<Usuario> arr_usuarios = new()
        {
            // usuário de exemplo para testar o login
            new Usuario {Nome = "Leonardo", Cpf = "12345678909", Email = "leo@email.com", Senha = "123"},
        };

        public App()
        {
            InitializeComponent();
        }

        // cria a janela do app (no Windows define o tamanho de celular)
        protected override Window CreateWindow(IActivationState? activationState)
        {
            var w = new Window(new AppShell());
            w.Height = 700;
            w.Width = 400;
            return w;
        }
    }
}
