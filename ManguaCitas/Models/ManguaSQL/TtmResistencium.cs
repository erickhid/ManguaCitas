using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos de resistencia 
/// </summary>
public partial class TtmResistencium
{
    public int IdResistencia { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaTestResistencia { get; set; }

    public int? HayMutaciones { get; set; }

    public int? Arv { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public int? NivelResistencia { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }
}
