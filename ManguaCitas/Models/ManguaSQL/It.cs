using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos de las ITSs del paciente
/// </summary>
public partial class It
{
    public int IdIts { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaIts { get; set; }

    /// <summary>
    /// m
    /// </summary>
    public int? AgenteIts { get; set; }

    /// <summary>
    /// m
    /// </summary>
    public int? SindromeIts { get; set; }

    /// <summary>
    /// si o no
    /// </summary>
    public int? Tratado { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual ItsMAgente? AgenteItsNavigation { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }

    public virtual ItsMSindrome? SindromeItsNavigation { get; set; }
}
