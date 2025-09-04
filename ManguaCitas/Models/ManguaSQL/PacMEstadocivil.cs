using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Estado Civil
/// </summary>
public partial class PacMEstadocivil
{
    public int IdEstadoCivil { get; set; }

    public string? NomEstadoCivil { get; set; }

    public virtual ICollection<PacBasale> PacBasales { get; set; } = new List<PacBasale>();

    public virtual ICollection<PacSociodemog> PacSociodemogs { get; set; } = new List<PacSociodemog>();

    public virtual ICollection<PersonaExt> PersonaExts { get; set; } = new List<PersonaExt>();
}
