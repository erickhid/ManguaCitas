using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Hospitales
/// </summary>
public partial class MHospital
{
    public int IdHospital { get; set; }

    public string? NomHospital { get; set; }

    public string? Localizacion { get; set; }

    public virtual ICollection<PacBaja> PacBajas { get; set; } = new List<PacBaja>();

    public virtual ICollection<PacBasale> PacBasales { get; set; } = new List<PacBasale>();
}
