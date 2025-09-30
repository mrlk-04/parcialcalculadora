namespace Calculadora
{
    public partial class App : Application
    {
        public static FlyoutPage _FlyoutPage { get; set; }
        public App()
        {
            InitializeComponent();

            MainPage = new Principal();

        }
    }
}
