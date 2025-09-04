using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos uso de drogas
/// </summary>
public partial class PacDroga
{
    public int IdDrogaPaciente { get; set; }

    public int? IdConducta { get; set; }

    public int? IdDroga { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual PacConductariesgo? IdConductaNavigation { get; set; }

    public virtual PacMDroga? IdDrogaNavigation { get; set; }
}
