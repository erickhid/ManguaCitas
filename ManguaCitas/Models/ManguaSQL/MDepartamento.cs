using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento departamentos 
/// </summary>
public partial class MDepartamento
{
    public int IdDepartamento { get; set; }

    public string? NomDepartamento { get; set; }

    public virtual ICollection<MMunicipio> MMunicipios { get; set; } = new List<MMunicipio>();

    public virtual ICollection<PacBasale> PacBasaleDepartamentoNacimientoNavigations { get; set; } = new List<PacBasale>();

    public virtual ICollection<PacBasale> PacBasaleDepartamentoResidenciaNavigations { get; set; } = new List<PacBasale>();

    public virtual ICollection<PersonaExt> PersonaExtDepartamentoNacimientoNavigations { get; set; } = new List<PersonaExt>();

    public virtual ICollection<PersonaExt> PersonaExtDepartamentoResidenciaNavigations { get; set; } = new List<PersonaExt>();
}
