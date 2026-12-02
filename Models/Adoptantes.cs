using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text.RegularExpressions;

namespace PetAdopta.Models;

// Clase Abstracta
public abstract class Persona(string nombre, string telefono, string correo)
{
    public int IdAdoptante { get; set; }

    // Agregamos el nombre privado para cumplir con encapsulamiento
    // validarlo y luego hacerlo publico
    private readonly string nomPriv =
        string.IsNullOrWhiteSpace(nombre)
        ? throw new ArgumentException("El nombre es obligatorio")
        : nombre.Length > 150
            ? throw new ArgumentException("El nombre no puede superar 150 caracteres")
            : nombre.Trim();

    public string Nombre => nomPriv;

    public string Telefono { get; } =
        string.IsNullOrWhiteSpace(telefono) ||
        Regex.Replace(telefono, @"\D", "").Length < 10
        ? throw new ArgumentException("El teléfono no es válido")
        : telefono.Trim();

    public string Correo { get; } =
        string.IsNullOrWhiteSpace(correo) ||
        correo.Length > 150 ||
        !MailAddress.TryCreate(correo, out var correoValidado) ||
        correoValidado.Address != correo.Trim()
        ? throw new ArgumentException("El correo electrónico no es válido")
        : correo.Trim();
}

public partial class Adoptantes(
    string nombre,
    string telefono,
    string correo
) : Persona(nombre, telefono, correo)
{
    public string Direccion { get; set; } = null!;

    public virtual ICollection<SolicitudesAdopcion>
        SolicitudesAdopcion { get; set; }
        = new List<SolicitudesAdopcion>();
}

