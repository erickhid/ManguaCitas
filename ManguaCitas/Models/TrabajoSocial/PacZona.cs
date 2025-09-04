using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacZona
{
    public int IdZona { get; set; }

    public int? IdMunicipio { get; set; }

    public int? IdDepartamento { get; set; }

    public int? IdPais { get; set; }

    public string? ZonaDescripcion { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public int? UsuarioCrea { get; set; }

    public virtual PacDepartamento? IdDepartamentoNavigation { get; set; }

    public virtual PacMunicipio? IdMunicipioNavigation { get; set; }

    public virtual PacPai? IdPaisNavigation { get; set; }
}
