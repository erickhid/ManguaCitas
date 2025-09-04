using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Municipios
/// </summary>
public partial class MMunicipio
{
    public int IdMunicipio { get; set; }

    public string? NomMunicipio { get; set; }

    public int? Departamento { get; set; }

    public virtual MDepartamento? DepartamentoNavigation { get; set; }

    public virtual ICollection<PacBasale> PacBasaleMunicipioNacimientoNavigations { get; set; } = new List<PacBasale>();

    public virtual ICollection<PacBasale> PacBasaleMunicipioResidenciaNavigations { get; set; } = new List<PacBasale>();

    public virtual ICollection<PersonaExt> PersonaExtMunicipioNacimientoNavigations { get; set; } = new List<PersonaExt>();

    public virtual ICollection<PersonaExt> PersonaExtMunicipioResidenciaNavigations { get; set; } = new List<PersonaExt>();
}
