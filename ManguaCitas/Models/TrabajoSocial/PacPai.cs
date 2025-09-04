using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacPai
{
    public int IdPais { get; set; }

    public string? PaisDescripcion { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public int? UsuarioCrea { get; set; }

    public virtual ICollection<PacDepartamento> PacDepartamentos { get; set; } = new List<PacDepartamento>();

    public virtual ICollection<PacMunicipio> PacMunicipios { get; set; } = new List<PacMunicipio>();

    public virtual ICollection<PacZona> PacZonas { get; set; } = new List<PacZona>();
}
