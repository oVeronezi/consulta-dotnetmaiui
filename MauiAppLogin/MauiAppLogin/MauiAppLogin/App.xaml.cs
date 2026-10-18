using Microsoft.Extensions.DependencyInjection;

namespace MauiAppLogin
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var x = new Window(new AppShell());
            x.Height = 600;
            x.Width = 400;

            return x;
        }
    }
}