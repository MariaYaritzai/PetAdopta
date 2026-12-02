using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using PetAdopta.Models;

namespace PetAdopta;

public partial class SolicitudesPage : ContentPage
{
    private readonly int _idSolicitud;

    public SolicitudesPage(int idSolicitud)
    {
        InitializeComponent();
        _idSolicitud = idSolicitud;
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

            var solicitud = await db.SolicitudesAdopcion
                .Include(s => s.IdMascotaNavigation)
                .Include(s => s.IdAdoptanteNavigation)
                .FirstOrDefaultAsync(s => s.IdSolicitud == _idSolicitud);

            if (solicitud is null)
            {
                await DisplayAlertAsync(
                    "Aviso",
                    "No se encontró la solicitud.",
                    "OK");
                return;
            }

            LblIdSolicitud.Text = $"Solicitud: {solicitud.IdSolicitud}";
            LblMascota.Text =
                $"Mascota: {solicitud.IdMascotaNavigation.Nombre}";
            LblAdoptante.Text =
                $"Adoptante: {solicitud.IdAdoptanteNavigation.Nombre}";
            LblFecha.Text =
                $"Fecha: {solicitud.FechaSolicitud:dd/MM/yyyy}";
            LblComentarios.Text =
                $"Comentarios: {solicitud.Comentarios ?? "Sin comentarios"}";

            PickerEstado.SelectedItem = solicitud.EstadoSolicitud;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void OnActualizarClicked(object? sender, EventArgs e)
    {
        if (PickerEstado.SelectedItem is not string nuevoEstado)
        {
            await DisplayAlertAsync(
                "Estado requerido",
                "Selecciona el estado de la solicitud.",
                "OK");
            return;
        }

        try
        {
            using var db = new PetAdoptaContext();

            var solicitud = await db.SolicitudesAdopcion
                .FirstOrDefaultAsync(s => s.IdSolicitud == _idSolicitud);

            if (solicitud is null)
            {
                await DisplayAlertAsync(
                    "Aviso",
                    "No se encontró la solicitud.",
                    "OK");
                return;
            }

            if (nuevoEstado == "Aprobada")
            {
                bool existeOtraAprobada =
                    await db.SolicitudesAdopcion.AnyAsync(s =>
                        s.IdMascota == solicitud.IdMascota &&
                        s.IdSolicitud != solicitud.IdSolicitud &&
                        s.EstadoSolicitud == "Aprobada");

                if (existeOtraAprobada)
                {
                    await DisplayAlertAsync(
                        "Solicitud ya aprobada",
                        "Esta mascota ya tiene otra solicitud aprobada.",
                        "OK");
                    return;
                }
            }

            solicitud.EstadoSolicitud = nuevoEstado;

            var estadosRestantes = await db.SolicitudesAdopcion
                .Where(s =>
                    s.IdMascota == solicitud.IdMascota &&
                    s.IdSolicitud != solicitud.IdSolicitud)
                .Select(s => s.EstadoSolicitud)
                .ToListAsync();

            estadosRestantes.Add(nuevoEstado);

            var mascota = await db.Mascotas
                .FirstOrDefaultAsync(m =>
                    m.IdMascota == solicitud.IdMascota);

            if (mascota is not null)
            {
                if (estadosRestantes.Any(e => e == "Aprobada"))
                {
                    mascota.Estado = "Adoptado";
                }
                else if (estadosRestantes.Any(e => e == "Pendiente"))
                {
                    mascota.Estado = "En proceso";
                }
                else
                {
                    mascota.Estado = "Disponible";
                }
            }

            await db.SaveChangesAsync();

            await DisplayAlertAsync(
                "Actualización exitosa",
                $"El estado ahora es: {nuevoEstado}.",
                "OK");

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void OnEliminarClicked(object? sender, EventArgs e)
    {
        try
        {
            using var db = new PetAdoptaContext();

            var solicitud = await db.SolicitudesAdopcion
                .FirstOrDefaultAsync(s => s.IdSolicitud == _idSolicitud);

            if (solicitud is null)
            {
                await DisplayAlertAsync(
                    "Aviso",
                    "No se encontró la solicitud.",
                    "OK");
                return;
            }

            string estado = solicitud.EstadoSolicitud;

            bool sePuedeEliminar =
                string.Equals(
                    estado,
                    "Rechazada",
                    StringComparison.OrdinalIgnoreCase) ||
                string.Equals(
                    estado,
                    "Cancelada",
                    StringComparison.OrdinalIgnoreCase);

            if (!sePuedeEliminar)
            {
                await DisplayAlertAsync(
                    "No se puede eliminar",
                    "Solo se pueden eliminar solicitudes rechazadas o canceladas.",
                    "OK");
                return;
            }

            bool confirmar = await DisplayAlertAsync(
                "Confirmar eliminación",
                $"La solicitud está {estado}. ¿Deseas eliminarla?",
                "Eliminar",
                "Cancelar");

            if (!confirmar)
                return;

            int idMascota = solicitud.IdMascota;

            var estadosRestantes = await db.SolicitudesAdopcion
                .Where(s =>
                    s.IdMascota == idMascota &&
                    s.IdSolicitud != _idSolicitud)
                .Select(s => s.EstadoSolicitud)
                .ToListAsync();

            var mascota = await db.Mascotas
                .FirstOrDefaultAsync(m => m.IdMascota == idMascota);

            if (mascota is not null)
            {
                if (estadosRestantes.Any(e => e == "Aprobada"))
                {
                    mascota.Estado = "Adoptado";
                }
                else if (estadosRestantes.Any(e => e == "Pendiente"))
                {
                    mascota.Estado = "En proceso";
                }
                else
                {
                    mascota.Estado = "Disponible";
                }
            }

            db.SolicitudesAdopcion.Remove(solicitud);

            BtnEliminar.IsEnabled = false;
            BarraProgreso.Progress = 0;
            LblEstado.Text = "Eliminando solicitud...";

            var progreso = new Progress<int>(valor =>
            {
                BarraProgreso.Progress = valor / 100.0;
                LblEstado.Text = $"Avance: {valor}%";
            });

            await Task.Run(() => TrabajoLargo(progreso));

            await db.SaveChangesAsync();

            BarraProgreso.Progress = 1;
            LblEstado.Text = "Eliminado exitosamente";
            BtnEliminar.IsEnabled = true;

            await DisplayAlertAsync(
                "Solicitud eliminada",
                "La solicitud se eliminó.",
                "OK");

            await Navigation.PopAsync();
        }
        catch (Exception ex)
        {
            BtnEliminar.IsEnabled = true;

            await DisplayAlertAsync(
                "Error",
                ex.Message,
                "OK");
        }
    }
    private async void OnProgresoClicked(object? sender, EventArgs e)
    {
        BtnEliminar.IsEnabled = false;
        BarraProgreso.Progress = 0;

        var progreso = new Progress<int>(valor =>
        {
            BarraProgreso.Progress = valor / 100.0;
            LblEstado.Text = $"Avance: {valor}%";
        });

        await Task.Run(() => TrabajoLargo(progreso));

        LblEstado.Text = "Proceso completado";
        BtnEliminar.IsEnabled = true;
    }

    private void TrabajoLargo(IProgress<int> progreso)
    {
        for (int i = 1; i <= 100; i++)
        {
            Thread.Sleep(40);
            progreso.Report(i);
        }
    }

    private async void OnCancelarClicked(object? sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}