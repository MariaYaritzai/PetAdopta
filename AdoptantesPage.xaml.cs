using System.Linq;
using Microsoft.EntityFrameworkCore;
using PetAdopta.Models;

namespace PetAdopta;

public partial class AdoptantesPage : ContentPage
{
    public AdoptantesPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CargarAsync();
    }

    private async Task CargarAsync()
    {
        try
        {
            LblEstado.Text = "Cargando...";

            using var db = new PetAdoptaContext();

            var adoptantes = await db.Adoptantes
                .AsNoTracking()
                .OrderBy(a => a.Nombre)
                .ToListAsync();

            Lista.ItemsSource = adoptantes;
            LblEstado.Text = $"{adoptantes.Count} adoptantes";
        }
        catch (Exception ex)
        {
            LblEstado.Text = "Error de conexión";
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void OnRegistrarClicked(object? sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new RegistroAdoptantePage());
    }

    private async void OnAdoptanteSeleccionado(
        object? sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Adoptantes adoptante)
            return;

        Lista.SelectedItem = null;

        await DisplayAlertAsync(
            adoptante.Nombre,
            $"ID: {adoptante.IdAdoptante}\n" +
            $"Teléfono: {adoptante.Telefono}\n" +
            $"Correo: {adoptante.Correo}\n" +
            $"Dirección: {adoptante.Direccion}",
            "OK");
    }
}