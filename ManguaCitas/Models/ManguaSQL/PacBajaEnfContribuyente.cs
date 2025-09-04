using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos Enfermedades Contribuyentes a la Muerte
/// </summary>
public partial class PacBajaEnfContribuyente
{
    public int IdEnfContribuyente { get; set; }

    public int? IdPaciente { get; set; }

    public string? NomEnfContribuyente { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }

    public virtual MEnfermedadCim10? NomEnfContribuyenteNavigation { get; set; }
}
