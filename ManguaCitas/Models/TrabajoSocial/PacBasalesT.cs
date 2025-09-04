using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacBasalesT
{
    public int IdBasalesTs { get; set; }

    public int IdPaciente { get; set; }

    public string Nhc { get; set; } = null!;

    public DateTime FechaEstudioSe { get; set; }

    public string? Observaciones { get; set; }

    public int? Circuito { get; set; }

    public string? Usuario { get; set; }

    public DateTime? FechaModificacion { get; set; }
}
