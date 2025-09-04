using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos de las exploraciones físicas
/// </summary>
public partial class Exploracion
{
    public int IdExploracionPaciente { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaExploracionFisica { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public string? Alteraciones { get; set; }

    public virtual ICollection<ExpAlteracion> ExpAlteracions { get; set; } = new List<ExpAlteracion>();

    public virtual ICollection<ExpOtraAlteracion> ExpOtraAlteracions { get; set; } = new List<ExpOtraAlteracion>();

    public virtual PacId? IdPacienteNavigation { get; set; }
}
