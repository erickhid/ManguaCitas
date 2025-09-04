using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos Signos Vitales
/// </summary>
public partial class Signosvitale
{
    public int IdSignosVitales { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaVisita { get; set; }

    public DateTime? FechaProximaVisita { get; set; }

    public int? TipoVisita { get; set; }

    public double? Peso { get; set; }

    public int? Talla { get; set; }

    public double? Imc { get; set; }

    public int? Karnofsky { get; set; }

    public int? Estadio { get; set; }

    public int? FrecCardiaca { get; set; }

    public int? FrecRespiratoria { get; set; }

    public int? PresionArterialSist { get; set; }

    public int? PresionArterialDiast { get; set; }

    public int? SaturacionOxigeno { get; set; }

    public double? Temperatura { get; set; }

    public int? Embarazada { get; set; }

    public DateTime? InicioGestacion { get; set; }

    public DateTime? FinGestacion { get; set; }

    /// <summary>
    /// Nou! Nov08
    /// </summary>
    public int? SemanasGestacion { get; set; }

    public int? ProgramaNutricionSupl { get; set; }

    public int? ParticipaEc { get; set; }

    public int? Papanicolau { get; set; }

    public DateTime? FechaUltimoPapanicolau { get; set; }

    public string? MotivoConsulta { get; set; }

    public int? NumVisita { get; set; }

    public DateTime? FechaModificacion { get; set; }

    /// <summary>
    /// Lactancia materna [M_SINONC]
    /// </summary>
    public int? LactanciaMaterna { get; set; }

    /// <summary>
    /// Perímetro cefálico
    /// </summary>
    public int? PerimCefalico { get; set; }

    /// <summary>
    /// Médico
    /// </summary>
    public string? Medico { get; set; }

    /// <summary>
    /// Altura uterina
    /// </summary>
    public int? AlturaUterina { get; set; }

    /// <summary>
    /// FCF
    /// </summary>
    public int? Fcf { get; set; }

    /// <summary>
    /// Peso-Talla
    /// </summary>
    public double? PesoTalla { get; set; }

    /// <summary>
    /// Talla-Edad
    /// </summary>
    public double? TallaEdad { get; set; }

    /// <summary>
    /// PuntajeZ1
    /// </summary>
    public double? PuntajeZ1 { get; set; }

    /// <summary>
    /// PuntajeZ2
    /// </summary>
    public double? PuntajeZ2 { get; set; }

    /// <summary>
    /// PuntajeZ3
    /// </summary>
    public double? PuntajeZ3 { get; set; }

    /// <summary>
    /// Metodo de planificación familiar
    /// </summary>
    public int? MetodoPlanificacion { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }

    public virtual ICollection<SignosvitalesPlanificacion> SignosvitalesPlanificacions { get; set; } = new List<SignosvitalesPlanificacion>();
}
