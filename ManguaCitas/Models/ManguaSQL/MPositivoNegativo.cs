using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Positivo, Negativo, NR
/// 
/// </summary>
public partial class MPositivoNegativo
{
    public int IdPositivoNegativo { get; set; }

    public string? NomPositivoNegativo { get; set; }

    public virtual ICollection<AnaCitologium> AnaCitologia { get; set; } = new List<AnaCitologium>();

    public virtual ICollection<PacBasale> PacBasales { get; set; } = new List<PacBasale>();

    public virtual ICollection<PersonaExt> PersonaExts { get; set; } = new List<PersonaExt>();
}
