using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacHistoricoDireccion
{
    public int IdHistoritoDireccion { get; set; }

    public int IdPaciente { get; set; }

    public string Nhc { get; set; } = null!;

    public int? IdPais { get; set; }

    public int? IdDepartamento { get; set; }

    public int? IdMunicipio { get; set; }

    public int? IdZona { get; set; }

    public string? Direccion { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public int? UsuarioCrea { get; set; }
}
