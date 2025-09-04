using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class HistoriaCambio
{
    public int IdHistoriaCambios { get; set; }

    public int IdPaciente { get; set; }

    public int Campo { get; set; }

    public string? Valor { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual PacId IdPacienteNavigation { get; set; } = null!;
}
