using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento niveles educativos
/// </summary>
public partial class PacMNiveleducativo
{
    public int IdNivelEducativo { get; set; }

    public string? NomNivelEducativo { get; set; }

    public virtual ICollection<PacBasale> PacBasales { get; set; } = new List<PacBasale>();

    public virtual ICollection<PacSociodemog> PacSociodemogs { get; set; } = new List<PacSociodemog>();

    public virtual ICollection<PersonaExt> PersonaExts { get; set; } = new List<PersonaExt>();
}
