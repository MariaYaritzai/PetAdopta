using Microsoft.EntityFrameworkCore;
using PetAdopta.Models;
using PetAdopta.Services;

namespace PetAdopta;

public partial class MainPage : ContentPage
{
    public MainPage()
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
            await usarGenericos();
            LblEstado.Text = "Cargando...";

            using var db = new PetAdoptaContext();

            var mascotas = await db.Mascotas
                .OrderBy(m => m.Nombre)
                .ToListAsync();

            Lista.ItemsSource = mascotas;
            LblEstado.Text = $"{mascotas.Count} mascotas";
        }
        catch (Exception ex)
        {
            LblEstado.Text = "Error de conexión";
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void OnMascotaSeleccionada(
        object? sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Mascotas mascota)
            return;

        Lista.SelectedItem = null;

        await Navigation.PushAsync(
     new DetalleMascotaPage(mascota.IdMascota));
    }
    private async void OnRegistrarMascotaClicked(object? sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new RegistroMascotaPage());
    }
    private async void OnAdoptantesClicked(object? sender, EventArgs e)
    {
        await Navigation.PushAsync(new AdoptantesPage());
    }


    private async void OnEliminarMascotaClicked(
        object sender, EventArgs e)
    {
        // Identificar la mascota de la fila seleccionada
        if (sender is not Button boton ||
            boton.BindingContext is not Mascotas mascota)
            return;

        bool confirmar = await DisplayAlert(
            "Eliminar mascota",
            $"¿Deseas eliminar a {mascota.Nombre}?",
            "Sí",
            "No");

        if (!confirmar)
            return;

        try
        {
            using var db = new PetAdoptaContext();

            // Validamos que no tenga solicitudes
            bool tieneSolicitudes = await db.SolicitudesAdopcion
                .AnyAsync(s => s.IdMascota == mascota.IdMascota);

            if (tieneSolicitudes)
            {
                await DisplayAlert(
                    "No se puede eliminar",
                    "La mascota tiene solicitudes de adopción relacionadas.",
                    "Aceptar");
                return;
            }

            // Utilizar nuestra clase genérica
            var repositorio = new ClaseGenerica<Mascotas>(db);

            await repositorio.EliminarAsync(mascota);

            await DisplayAlert(
                "Eliminación exitosa",
                $"La mascota {mascota.Nombre} fue eliminada.",
                "Aceptar");

            await CargarAsync();
        }
        catch
        {
            await DisplayAlert(
                "Error",
                "No se pudo eliminar la mascota",
                "Aceptar");
        }
    }

    private async Task usarGenericos()
    {
        using var db = new PetAdoptaContext();

        // Obtener Mascotas
        var repositorioMascotas = new ClaseGenerica<Mascotas>(db);
        var mascotas = await repositorioMascotas.ObtenerTodosAsync();

        // Obtener Adoptantes
        var repositorioAdoptantes = new ClaseGenerica<Adoptantes>(db);
        var adoptantes = await repositorioAdoptantes.ObtenerTodosAsync();

        LblMascotas.Text = $"Mascotas disponibles: {mascotas.Count}";
        LblAdoptantes.Text = $"Adoptantes registrados: {adoptantes.Count}";
    }
 
}