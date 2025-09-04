using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class CitasFechasNodisponible
{
    public int IdCitaNoDisponible { get; set; }

    public string? Descripcion { get; set; }

    public DateTime? FechaNoDisponible { get; set; }

    public int? UsuarioCrea { get; set; }

    public DateTime? FechaCrea { get; set; }
}
