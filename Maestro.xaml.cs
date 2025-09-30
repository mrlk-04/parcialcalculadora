using Calculadora.Views;

namespace Calculadora;

public partial class Maestro : ContentPage
{
	public Maestro()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
        IrA(new CalculadoraPage());
    }

    private void Button_Clicked_1(object sender, EventArgs e)
    {
        IrA(new PaguemosPage());
    }

    private void Button_Clicked_2(object sender, EventArgs e)
    {
        IrA(new MiTematicaTabbedPage());
    }

    private void Button_Clicked_3(object sender, EventArgs e)
    {
        IrA(new MisMaterialesPage());
    }
    private void IrA(Page page)
    {
        App._FlyoutPage.Detail.Navigation.PushAsync (page);
        App._FlyoutPage.IsPresented = false;
    }
}