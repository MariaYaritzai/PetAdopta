using PetAdopta.Models;

namespace PetAdopta;

public partial class RegistroAdoptantePage : ContentPage
{
    public RegistroAdoptantePage()
    {
        InitializeComponent();
    }

    private async void OnGuardarClicked(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(TxtNombreAdoptante.Text) ||
            string.IsNullOrWhiteSpace(TxtTelefono.Text) ||
            string.IsNullOrWhiteSpace(TxtCorreo.Text) ||
            string.IsNullOrWhiteSpace(TxtDireccion.Text))
        {
            await DisplayAlertAsync(
                "Datos incompletos",
                "Completa nombre, teléfono, correo y dirección.",
                "OK");
            return;
        }

        try
        {
            using var db = new PetAdoptaContext();

            db.Adoptantes.Add(new Adoptantes(
                TxtNombreAdoptante.Text,
                TxtTelefono.Text,
                TxtCorreo.Text)
            {
                Direccion = TxtDireccion.Text
            });

            await db.SaveChangesAsync();

            await DisplayAlertAsync(
                "Registro exitoso",
                "El adoptante quedó registrado.",
                "OK");

            await Navigation.PopModalAsync();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Error", ex.Message, "OK");
        }
    }

    private async void OnCancelarClicked(object? sender, EventArgs e)
    {
        await Navigation.PopModalAsync();
    }
}