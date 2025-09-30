namespace Calculadora.Views;

public partial class CalculadoraPage : ContentPage
{
    double numero1 = 0;
    double numero2 = 0;
    string operacion = "";
    bool limpiarPantalla = false;

    public CalculadoraPage()
    {
        InitializeComponent();
    }

    // Cuando se presiona un número
    private void OnNumber(object sender, EventArgs e)
    {
        var boton = (Button)sender;

        if (lblResultado.Text == "0" || limpiarPantalla)
        {
            lblResultado.Text = boton.Text;
            limpiarPantalla = false;
        }
        else
        {
            lblResultado.Text += boton.Text;
        }
    }

    // Cuando se presiona una operación (+, -, ×, ÷)
    private void OnOperation(object sender, EventArgs e)
    {
        var boton = (Button)sender;

        numero1 = double.Parse(lblResultado.Text); // Guardamos el primer número
        operacion = boton.Text; // Guardamos la operación
        limpiarPantalla = true; // La pantalla se limpia para escribir el segundo número
    }

    // Cuando se presiona "="
    private void OnCalculate(object sender, EventArgs e)
    {
        numero2 = double.Parse(lblResultado.Text);
        double resultado = 0;

        if (operacion == "+")
            resultado = numero1 + numero2;
        else if (operacion == "-")
            resultado = numero1 - numero2;
        else if (operacion == "×")
            resultado = numero1 * numero2;
        else if (operacion == "÷")
        {
            if (numero2 != 0)
                resultado = numero1 / numero2;
            else
            {
                lblResultado.Text = "Error";
                return;
            }
        }
        else if (operacion == "%")
            resultado = numero1 % numero2;

        lblResultado.Text = resultado.ToString();
        numero1 = resultado; // Se guarda para poder seguir operando
        limpiarPantalla = true;
    }

    // Botón para limpiar (C)
    private void OnClear(object sender, EventArgs e)
    {
        lblResultado.Text = "0";
        numero1 = 0;
        numero2 = 0;
        operacion = "";
        limpiarPantalla = false;
    }

    // Cambiar signo (±)
    private void OnSignChange(object sender, EventArgs e)
    {
        double valor = double.Parse(lblResultado.Text);
        valor = valor * -1;
        lblResultado.Text = valor.ToString();
    }
}
