using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PetAdopta.Models;

namespace PetAdopta;

public partial class DetalleMascotaPage : ContentPage
{
    private readonly int _idMascota;

    public DetalleMascotaPage(int idMascota)
    {
        InitializeComponent();
        _idMascota = idMascota;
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
            using var db = new PetAdoptaContext();

            var mascota = await db.Mascotas
                .AsNoTracking()
                .FirstOrDefaultAsync(m => m.IdMascota == _idMascota);

            if (mascota is null)
            {
                await DisplayAlertAsync(
                    "Aviso",
                    "No se encontró la mascota.",
                    "OK");
                return;
            }

            LblNombre.Text = mascota.Nombre;
            LblEspecie.Text = $"Especie: {mascota.Especie}";
            LblRaza.Text = $"Raza: {mascota.Raza ?? "Sin especificar"}";
            LblEdad.Text = $"Edad: {mascota.Edad}";
            LblSexo.Text = $"Sexo: {mascota.Sexo}";
            LblDescripcion.Text =
                mascota.Descripcion ?? "Sin descripción";
            LblEstado.Text = $"Estado: {mascota.Estado}";

            // Muestra el mensaje definido en Perro o Gato.
            LblCuidados.Text = mascota.ObtenerCuidados();

            var solicitudes = await db.SolicitudesAdopcion
                .AsNoTracking()
                .Where(s => s.IdMascota == _idMascota)
                .Include(s => s.IdAdoptanteNavigation)
                .OrderByDescending(s => s.FechaSolicitud)
                .ToListAsync();

            var adoptantesInteresados = solicitudes
                .Where(s => s.IdAdoptanteNavigation is not null)
                .Select(s => s.IdAdoptanteNavigation!)
                .GroupBy(a => a.IdAdoptante)
                .Select(grupo => grupo.First())
                .OrderBy(a => a.Nombre)
                .ToList();

            ListaSolicitudes.SelectedItem = null;
            ListaSolicitudes.ItemsSource = solicitudes;
            ListaAdoptantesInteresados.ItemsSource =
                adoptantesInteresados;

            LblTotalSolicitudes.Text =
                $"Total: {solicitudes.Count}";

            LblTotalAdoptantes.Text =
                $"Personas: {adoptantesInteresados.Count}";
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void OnAgregarClicked(object? sender, EventArgs e)
    {
        if (!int.TryParse(TxtIdAdoptante.Text, out int idAdoptante))
        {
            await DisplayAlertAsync(
                "Dato incorrecto",
                "Ingresa un ID de adoptante válido.",
                "OK");
            return;
        }

        try
        {
            using var db = new PetAdoptaContext();

            var mascota = await db.Mascotas
                .FirstOrDefaultAsync(m => m.IdMascota == _idMascota);

            if (mascota is null)
            {
                await DisplayAlertAsync(
                    "Aviso",
                    "No se encontró la mascota.",
                    "OK");
                return;
            }

            bool tieneSolicitudAprobada =
                await db.SolicitudesAdopcion.AnyAsync(s =>
                    s.IdMascota == _idMascota &&
                    s.EstadoSolicitud == "Aprobada");

            if (mascota.Estado == "Adoptado" ||
                tieneSolicitudAprobada)
            {
                await DisplayAlertAsync(
                    "Mascota adoptada",
                    "Esta mascota ya tiene una solicitud aprobada. " +
                    "No se pueden registrar más solicitudes.",
                    "OK");
                return;
            }

            bool existeAdoptante = await db.Adoptantes
                .AnyAsync(a => a.IdAdoptante == idAdoptante);

            if (!existeAdoptante)
            {
                await DisplayAlertAsync(
                    "Adoptante no encontrado",
                    "Verifica el ID ingresado.",
                    "OK");
                return;
            }

            db.SolicitudesAdopcion.Add(new SolicitudesAdopcion
            {
                IdMascota = _idMascota,
                IdAdoptante = idAdoptante,
                EstadoSolicitud = "Pendiente",
                Comentarios = TxtComentarios.Text?.Trim()
                    ?? string.Empty
            });

            mascota.Estado = "En proceso";

            await db.SaveChangesAsync();

            TxtIdAdoptante.Text = string.Empty;
            TxtComentarios.Text = string.Empty;

            await CargarAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void OnSolicitudSeleccionada(
        object? sender,
        SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault()
            is not SolicitudesAdopcion solicitud)
        {
            return;
        }

        ListaSolicitudes.SelectedItem = null;

        await Navigation.PushAsync(
            new SolicitudesPage(solicitud.IdSolicitud));
    }
}