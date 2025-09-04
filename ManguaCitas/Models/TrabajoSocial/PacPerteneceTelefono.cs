using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacPerteneceTelefono
{
    public int IdPeteneceTelefono { get; set; }

    public string? PerteneceTabrevia { get; set; }

    public string? PerteneceTdescripcion { get; set; }

    public int? UsuarioCrea { get; set; }

    public DateTime? FechaCreacion { get; set; }
}
