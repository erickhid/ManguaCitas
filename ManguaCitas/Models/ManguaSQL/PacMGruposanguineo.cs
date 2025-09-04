using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Grupo Sanguíneo
/// </summary>
public partial class PacMGruposanguineo
{
    public int IdGrupoSanguineo { get; set; }

    public string? NomGrupoSanguineo { get; set; }

    public virtual ICollection<PacBasale> PacBasales { get; set; } = new List<PacBasale>();

    public virtual ICollection<PersonaExt> PersonaExts { get; set; } = new List<PersonaExt>();
}
