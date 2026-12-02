using System;
using System.Collections.Generic;

// Clase Abstracta
namespace PetAdopta.Models;

public abstract class Mascotas
{
    public int IdMascota { get; set; }

    public string Nombre { get; set; } = null!;

    public string Especie { get; set; } = null!;

    public string? Raza { get; set; }

    public decimal Edad { get; set; }

    public string Sexo { get; set; } = null!;

    public string? Descripcion { get; set; }

    public string Estado { get; set; } = null!;

    public virtual ICollection<SolicitudesAdopcion> SolicitudesAdopcion { get; set; } = new List<SolicitudesAdopcion>();
    public abstract string ObtenerCuidados();
}

// Clase heredada
public class Perro : Mascotas
{
    public override string ObtenerCuidados()
    {
        return "Necesita paseos, agua limpia y atención veterinaria.";
    }
}

// Clase heredada
public class Gato : Mascotas
{
    public override string ObtenerCuidados()
    {
        return "Necesita un arenero limpio, agua y atención veterinaria.";
    }
}
