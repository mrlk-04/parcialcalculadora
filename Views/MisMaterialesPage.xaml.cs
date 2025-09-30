using System.Collections.Generic;
using Microsoft.Maui.Controls;
using System.Linq;

// El namespace de tu vista
namespace Calculadora.Views;

public partial class MisMaterialesPage : ContentPage
{
    // Lista principal para guardar *todos* los materiales.
    // Usamos Calculadora.Material porque tu clase está en ese namespace.
    private List<Calculadora.Material> ListaMateriales;
     
    public MisMaterialesPage()
    {
        InitializeComponent(); 

        // 1. Inicializar la lista VACÍA:
        // La lista empieza sin elementos.
        ListaMateriales = new List<Calculadora.Material>();

        // 2. Mostrar la lista inicial (que ahora está vacía)
        ActualizarVista(ListaMateriales);
    }

    /// <summary>
    /// Método auxiliar que se encarga solo de asignar una lista al CollectionView.
    /// </summary>
    private void ActualizarVista(List<Calculadora.Material> listaAMostrar)
    {
        // Reasignamos el origen de datos para que el CollectionView se dibuje.
        MaterialesCollectionView.ItemsSource = null;
        MaterialesCollectionView.ItemsSource = listaAMostrar;
    }

    private void OnAñadirClicked(object sender, EventArgs e)
    {
        // 1. VALIDACIÓN
        if (string.IsNullOrWhiteSpace(EntryTipo.Text) ||
            string.IsNullOrWhiteSpace(NombreEntry.Text) ||
            !int.TryParse(UnidadesEntry.Text, out int unidades))
        {
            DisplayAlert("Error", "Por favor, complete todos los campos correctamente. Unidades debe ser un número.", "OK");
            return;
        }

        // 2. CREACIÓN DEL OBJETO
        var nuevoMaterial = new Calculadora.Material
        {
            // Leemos los valores de los tres Entries
            Tipo = EntryTipo.Text,
            Nombre = NombreEntry.Text,
            Unidades = unidades
        };

        // 3. AÑADIR A LA LISTA PRINCIPAL
        ListaMateriales.Add(nuevoMaterial);

        // 4. ACTUALIZAR LA VISTA: Refrescamos la lista respetando el filtro del SearchBar.
        AplicarFiltroYActualizar(MaterialSearchBar.Text);

        // 5. LIMPIEZA
        EntryTipo.Text = string.Empty;
        NombreEntry.Text = string.Empty;
        UnidadesEntry.Text = string.Empty;

        DisplayAlert("Éxito", $"'{nuevoMaterial.Nombre}' añadido al inventario.", "OK");
    }

    private void OnSearchBarTextChanged(object sender, TextChangedEventArgs e)
    {
        // Cuando el texto del SearchBar cambia, aplicamos el filtro.
        AplicarFiltroYActualizar(e.NewTextValue);
    }

    /// <summary>
    /// Contiene la lógica para filtrar la lista principal y llama a ActualizarVista().
    /// </summary>
    private void AplicarFiltroYActualizar(string filtro)
    {
        var filtroTexto = filtro?.ToLower();

        if (string.IsNullOrWhiteSpace(filtroTexto))
        {
            // Si el filtro está vacío, mostramos la lista principal completa
            ActualizarVista(ListaMateriales);
        }
        else
        {
            // Creamos una nueva lista solo con los materiales que coinciden
            List<Calculadora.Material> listaFiltrada = new List<Calculadora.Material>();

            foreach (var material in ListaMateriales)
            {
                // Buscamos si el nombre del material contiene el texto del filtro
                if (material.Nombre.ToLower().Contains(filtroTexto))
                {
                    listaFiltrada.Add(material);
                }
            }

            // Mostramos los resultados del filtro
            ActualizarVista(listaFiltrada);
        }
    }
}