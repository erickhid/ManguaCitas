using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacHistoricoTelefono
{
    public int IdHistoricoTelefono { get; set; }

    public int IdPaciente { get; set; }

    public string Nhc { get; set; } = null!;

    public string? Telefono1 { get; set; }

    public string? Telefono2 { get; set; }

    public string? Telefono3 { get; set; }

    public string? Telefono4 { get; set; }

    public string? PerTel1 { get; set; }

    public string? PerTel2 { get; set; }

    public string? PerTel3 { get; set; }

    public string? PerTel4 { get; set; }

    public string? ConTx1 { get; set; }

    public string? ConTx2 { get; set; }

    public string? ConTx3 { get; set; }

    public string? ConTx4 { get; set; }

    public DateTime? FechaCreacion { get; set; }

    public int? UsuarioCrea { get; set; }
}
