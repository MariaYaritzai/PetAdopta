
using System.Globalization;
using PetAdopta.Models;

namespace PetAdopta;

public partial class RegistroMascotaPage : ContentPage
{
    public RegistroMascotaPage()
    {
        InitializeComponent();
    }

    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        string nombre = TxtNombre.Text?.Trim() ?? string.Empty;
        string especieIngresada = TxtEspecie.SelectedItem?.ToString() ?? string.Empty;
        string sexoIngresado = TxtSexo.Text?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(nombre))
        {
            await DisplayAlertAsync(
                "Dato requerido",
                "Ingresa el nombre de la mascota.",
                "OK");
            return;
        }

        // Validar especie seleccionada
        string especie;

        if (especieIngresada.Equals(
                "Perro",
                StringComparison.OrdinalIgnoreCase))
        {
            especie = "Perro";
        }
        else if (especieIngresada.Equals(
                     "Gato",
                     StringComparison.OrdinalIgnoreCase))
        {
            especie = "Gato";
        }
        else
        {
            await DisplayAlertAsync(
                "Especie no válida",
                "Selecciona Perro o Gato.",
                "OK");
            return;
        }

        // Validar sexo
        string sexo;

        if (sexoIngresado.Equals(
                "Macho",
                StringComparison.OrdinalIgnoreCase))
        {
            sexo = "Macho";
        }
        else if (sexoIngresado.Equals(
                     "Hembra",
                     StringComparison.OrdinalIgnoreCase))
        {
            sexo = "Hembra";
        }
        else
        {
            await DisplayAlertAsync(
                "Sexo no válido",
                "Escribe Macho o Hembra.",
                "OK");
            return;
        }

        // Validar edad
        if (!decimal.TryParse(
                TxtEdad.Text,
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal edad) ||
            edad < 0)
        {
            await DisplayAlertAsync(
                "Edad no válida",
                "Ingresa una edad numérica igual o mayor que cero.",
                "OK");
            return;
        }

        try
        {
            // Crear la instancia según la especie
            Mascotas nuevaMascota = especie switch
            {
                "Perro" => new Perro(),
                "Gato" => new Gato(),
                _ => throw new InvalidOperationException(
                    "La especie seleccionada no es válida.")
            };

            nuevaMascota.Nombre = nombre;
            nuevaMascota.Especie = especie;

            nuevaMascota.Raza = string.IsNullOrWhiteSpace(TxtRaza.Text)
                ? null
                : TxtRaza.Text.Trim();

            nuevaMascota.Edad = edad;
            nuevaMascota.Sexo = sexo;

            nuevaMascota.Descripcion =
                string.IsNullOrWhiteSpace(TxtDescripcion.Text)
                    ? null
                    : TxtDescripcion.Text.Trim();

            nuevaMascota.Estado = "Disponible";

            using var db = new PetAdoptaContext();

            db.Mascotas.Add(nuevaMascota);
            await db.SaveChangesAsync();

            await DisplayAlertAsync(
                "Registro exitoso",
                "La mascota quedó registrada.",
                "OK");

            await Navigation.PopModalAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync(
                "Error",
                $"No se pudo registrar la mascota: {ex.Message}",
                "OK");
        }
    }

    private async void OnCancelarClicked(object? sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}
