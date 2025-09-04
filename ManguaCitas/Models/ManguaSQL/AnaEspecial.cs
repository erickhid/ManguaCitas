using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos analíticas especiales
/// </summary>
public partial class AnaEspecial
{
    public int IdAnaliticaEspecial { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaAnalitica { get; set; }

    public double? Cd4 { get; set; }

    public double? Cd4Pc { get; set; }

    public double? Cd8 { get; set; }

    public double? Cd8Pc { get; set; }

    public int? VihcvbDna { get; set; }

    public double? Vihcvlog10 { get; set; }

    public int? LimiteInf { get; set; }

    public int? LimiteSup { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public byte? CvnoDetectable { get; set; }

    public int? IdPruebaSolicitadaCd4 { get; set; }

    public int? IdPruebaSolicitadaCv { get; set; }

    public string? CodigoSolicitudCv { get; set; }

    public string? CodigoSolicitudCd4 { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }
}
