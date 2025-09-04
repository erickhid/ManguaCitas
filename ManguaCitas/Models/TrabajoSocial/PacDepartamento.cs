using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacDepartamento
{
    public int IdDepartamento { get; set; }

    public int? IdPais { get; set; }

    public string? DepartamentoDescripcion { get; set; }

    public string? Estado { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public int? UsuarioCrea { get; set; }

    public virtual PacPai? IdPaisNavigation { get; set; }

    public virtual ICollection<PacMunicipio> PacMunicipios { get; set; } = new List<PacMunicipio>();

    public virtual ICollection<PacZona> PacZonas { get; set; } = new List<PacZona>();
}
