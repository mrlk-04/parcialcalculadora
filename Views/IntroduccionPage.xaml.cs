using System.Collections.Generic;
using Microsoft.Maui.Controls;

namespace Calculadora.Views;

public partial class IntroduccionPage : ContentPage
{
    public IntroduccionPage()
    {
        InitializeComponent();
        CargarImagenes();
    }

    /// <summary>
    /// Carga las imágenes en el CarouselView usando URLs directas enfocadas en Colombia.
    /// </summary>
    private void CargarImagenes()
    {
        // URLs directas de imágenes de alta calidad sobre el café colombiano
        var imagenesCafe = new List<string>
        {
            // 1. Finca de Café en la montaña (Paisaje de los Andes)
            "andes.jpg", 
            // 2. Cosecha y Recolección Manual (Cosechero colombiano)
            "cafe_finca.jpg",
            // 3. Granos de Café, el producto final
            "cafe_granos.jpg"
        };

        CarouselImagenes.ItemsSource = imagenesCafe;
    }
}