using System;
using System.Collections.Generic;

namespace PetAdopta.Models;

public partial class SolicitudesAdopcion
{
    public int IdSolicitud { get; set; }

    public int IdMascota { get; set; }

    public int IdAdoptante { get; set; }

    public DateTime FechaSolicitud { get; set; }

    public string EstadoSolicitud { get; set; } = null!;

    public string? Comentarios { get; set; }

    public virtual Adoptantes IdAdoptanteNavigation { get; set; } = null!;

    public virtual Mascotas IdMascotaNavigation { get; set; } = null!;
}
