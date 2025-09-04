using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos síntomas
/// </summary>
public partial class Sintomatologium
{
    public int IdSintomatologia { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaSintomatologia { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public string? ListaSintomas { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }

    public virtual ICollection<Sintoma> Sintomas { get; set; } = new List<Sintoma>();
}
