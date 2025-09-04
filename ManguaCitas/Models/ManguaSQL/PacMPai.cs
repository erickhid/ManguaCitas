using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento paises
/// </summary>
public partial class PacMPai
{
    public int IdPais { get; set; }

    public string? NomPais { get; set; }

    public virtual ICollection<PacBasale> PacBasalePaisNacimientoNavigations { get; set; } = new List<PacBasale>();

    public virtual ICollection<PacBasale> PacBasalePaisResidenciaNavigations { get; set; } = new List<PacBasale>();

    public virtual ICollection<PersonaExt> PersonaExtPaisNacimientoNavigations { get; set; } = new List<PersonaExt>();

    public virtual ICollection<PersonaExt> PersonaExtPaisResidenciaNavigations { get; set; } = new List<PersonaExt>();
}
