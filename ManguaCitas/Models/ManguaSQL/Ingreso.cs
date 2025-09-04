using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos ingresos del paciente
/// </summary>
public partial class Ingreso
{
    public int IdIngreso { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaIngreso { get; set; }

    public string? MotivoIngreso { get; set; }

    public string? DiagnosticoIngreso { get; set; }

    public string? NomDiagnosticoIngreso { get; set; }

    public int? ReferidoDesde { get; set; }

    public int? MotivoVih { get; set; }

    public DateTime? FechaAltaIngreso { get; set; }

    public int? MotivoAlta { get; set; }

    public string? DiagnosticoAlta { get; set; }

    public string? NomDiagnosticoAlta { get; set; }

    public int? ReferidoA { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }
}
