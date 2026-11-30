using MauiAppTempoP2.Helpers;

namespace MauiAppTempoP2
{
    public partial class App : Application
    {
        // Banco de dados que pode ser usado em qualquer tela com App.Db
        static SQLiteDatabaseHelper? _db;
        public static SQLiteDatabaseHelper Db
        {
            get
            {
                // Cria o banco só na primeira vez que ele for usado
                if (_db == null)
                {
                    string path = Path.Combine(
                        Environment.GetFolderPath(
                            Environment.SpecialFolder.LocalApplicationData),
                        "banco_tempo.db3");

                    _db = new SQLiteDatabaseHelper(path);
                }
                return _db;
            }
        }

        public App()
        {
            InitializeComponent();

            // Usa o formato brasileiro para datas e números
            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("pt-BR");
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Tamanho da janela no Windows, parecido com a tela de um celular
            var w = new Window(new AppShell());
            w.Height = 700;
            w.Width = 400;

            return w;
        }
    }
}
