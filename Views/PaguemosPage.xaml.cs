using System.Globalization;

namespace Calculadora.Views;

public partial class PaguemosPage : ContentPage
{
    public PaguemosPage()
    {
        InitializeComponent();
    }

    // NOTA: OnEntryTextChanged se mantiene para validar la entrada numérica
    private void OnEntryTextChanged(object sender, TextChangedEventArgs e)
    {
        // Validar que solo se ingresen números válidos
        var entry = sender as Entry;
        if (entry != null && !string.IsNullOrEmpty(e.NewTextValue))
        {
            // Permitir solo numeros y un punto decimal
            if (!IsValidNumericInput(e.NewTextValue))
            {
                entry.Text = e.OldTextValue ?? "";
            }
        }
    }


    // NOTA: IsValidNumericInput se mantiene para la validación
    private bool IsValidNumericInput(string input)
    {
        if (string.IsNullOrEmpty(input))
            return true;

        // Permitir números, un punto decimal y máximo 2 decimales
        // Usamos @ para permitir la expresión regular sin problemas
        return System.Text.RegularExpressions.Regex.IsMatch(input, @"^\d*\.?\d{0,2}$");
    }

    private void OnCalcularClicked(object sender, EventArgs e)
    {
        try
        {
            // 1. OBTENER Y VALIDAR TOTAL DE CUENTA
            if (!TryParseDecimal(TotalCuentaEntry.Text, out decimal totalCuenta) || totalCuenta <= 0)
            {
                DisplayAlert("Error", "Por favor ingrese un total de cuenta válido mayor a 0.", "OK");
                return;
            }

            // 2. OBTENER Y VALIDAR INTEGRANTES
            if (!TryParseInt(IntegrantesEntry.Text, out int integrantes) || integrantes <= 0)
            {
                DisplayAlert("Error", "Por favor ingrese un número de integrantes válido mayor a 0.", "OK");
                return;
            }

            // 3. OBTENER Y VALIDAR PORCENTAJE DE PROPINA
            if (!TryParseDecimal(PropinaPorcentajeEntry.Text, out decimal porcentajePropina) || porcentajePropina < 0)
            {
                DisplayAlert("Error", "Por favor ingrese un porcentaje de propina válido.", "OK");
                return;
            }


            // 4. REALIZAR CALCULOS
            decimal valorPropina = totalCuenta * (porcentajePropina / 100);
            decimal propinaPorIntegrante = valorPropina / integrantes;
            decimal totalConPropina = totalCuenta + valorPropina;
            decimal totalPorIntegrante = totalConPropina / integrantes;

            // 5. MOSTRAR RESULTADOS
            MostrarResultados(valorPropina, propinaPorIntegrante, totalConPropina, totalPorIntegrante);

            // 6. Mostrar el frame de resultados
            ResultadosFrame.IsVisible = true;
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", $"Ocurrió un error al realizar los cálculos: {ex.Message}", "OK");
        }
    }

    private void MostrarResultados(decimal valorPropina, decimal propinaPorIntegrante,
                   decimal totalConPropina, decimal totalPorIntegrante)
    {
        // Formatear numeros con separador de miles y 2 decimales
        var culture = new CultureInfo("es-CO");

        ValorPropinaLabel.Text = valorPropina.ToString("C", culture);
        PropinaPorIntegranteLabel.Text = propinaPorIntegrante.ToString("C", culture);
        TotalConPropinaLabel.Text = totalConPropina.ToString("C", culture);
        TotalPorIntegranteLabel.Text = totalPorIntegrante.ToString("C", culture);
    }

    // NOTA: TryParseDecimal se mantiene para una validación robusta
    private bool TryParseDecimal(string input, out decimal result)
    {
        result = 0;
        if (string.IsNullOrWhiteSpace(input))
            return false;

        // Reemplazar coma por punto para el parsing y asegurar que funciona en todas las culturas.
        input = input.Replace(',', '.');

        return decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out result);
    }

    // NOTA: TryParseInt se mantiene para la validación de números enteros (integrantes)
    private bool TryParseInt(string input, out int result)
    {
        result = 0;
        if (string.IsNullOrWhiteSpace(input))
            return false;

        return int.TryParse(input, out result);
    }
}