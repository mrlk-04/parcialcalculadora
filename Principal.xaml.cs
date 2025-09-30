namespace Calculadora;

public partial class Principal : FlyoutPage

{
	public Principal()
	{
		InitializeComponent();
        Flyout = new Maestro();
        Detail = new NavigationPage(new Detalle());

        App._FlyoutPage = this;

    }
}