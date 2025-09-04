using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos basales adicionales para pacientes pediátricos
/// </summary>
public partial class PediatricoBasale
{
    /// <summary>
    /// Identificador de paciente [PAC_ID]
    /// </summary>
    public int IdPaciente { get; set; }

    /// <summary>
    /// Vía de parto [PEDIATRICO_M_VIA_PARTO]
    /// </summary>
    public int? ViaParto { get; set; }

    /// <summary>
    /// Tipo de presentación [PEDIATRICO_M_TIPO_PRESENTACION]
    /// </summary>
    public int? TipoPresentacion { get; set; }

    /// <summary>
    /// Num orden en nacimiento
    /// </summary>
    public int? NumOrdenNacimiento { get; set; }

    /// <summary>
    /// Amniorrexis [PEDIATRICO_M_AMNIORREXIS]
    /// </summary>
    public int? Amniorrexis { get; set; }

    /// <summary>
    /// Tiempo de bolsa rota (minutas)
    /// </summary>
    public int? TiempoBolsaRota { get; set; }

    /// <summary>
    /// Procedimientos invasivos parto [PEDIATRICO_M_PROC_INVASIVOS]
    /// </summary>
    public int? ProcInvasivos { get; set; }

    /// <summary>
    /// Profilaxis antirretroviral intra parto [PEDIATRICO_M_PROF_ARV]
    /// </summary>
    public int? ProfArv { get; set; }

    /// <summary>
    /// Aspecto líquido amniótico [PEDIATRICO_M_ASPECTO_LIQUIDO]
    /// </summary>
    public int? AspectoLiquido { get; set; }

    /// <summary>
    /// Apgar (num)
    /// </summary>
    public int? Apgar { get; set; }

    /// <summary>
    /// Saturación oxigeno en el niño/a (0-100%)
    /// </summary>
    public int? SaturacionOxigeno { get; set; }

    /// <summary>
    /// Fecha inicio de lactancia materna
    /// </summary>
    public DateTime? FechaLactanciaInicio { get; set; }

    /// <summary>
    /// Fecha fin de lactancia materna
    /// </summary>
    public DateTime? FechaLactanciaFin { get; set; }

    public DateTime? FechaModificacion { get; set; }

    /// <summary>
    /// Talla en nacimiento
    /// </summary>
    public int? Talla { get; set; }

    /// <summary>
    /// Peso en nacimiento
    /// </summary>
    public double? Peso { get; set; }

    /// <summary>
    /// Apgar 5 minutos
    /// </summary>
    public int? Apgar5 { get; set; }

    /// <summary>
    /// Anomalias congenitas
    /// </summary>
    public byte? AnomaliasCongenitas { get; set; }

    /// <summary>
    /// Riesgo
    /// </summary>
    public byte? Riesgo { get; set; }

    /// <summary>
    /// Tamano de crecimiento
    /// </summary>
    public int? TamanoCrecimiento { get; set; }

    /// <summary>
    /// Edad gestacional
    /// </summary>
    public int? EdadGestacional { get; set; }

    /// <summary>
    /// Lactancia antes de ingreso. Dias
    /// </summary>
    public int? LactanciaDias { get; set; }

    /// <summary>
    /// Tipo de lactancia
    /// </summary>
    public int? LactanciaTipo { get; set; }

    /// <summary>
    /// Semanas de embarazo
    /// </summary>
    public int? SemanasEmbarazo { get; set; }

    public virtual PediatricoMAmniorrexi? AmniorrexisNavigation { get; set; }

    public virtual PediatricoMAspectoLiquido? AspectoLiquidoNavigation { get; set; }

    public virtual PacId IdPacienteNavigation { get; set; } = null!;

    public virtual PediatricoMProcInvasivo? ProcInvasivosNavigation { get; set; }

    public virtual PediatricoMProfArv? ProfArvNavigation { get; set; }

    public virtual PediatricoMTipoPresentacion? TipoPresentacionNavigation { get; set; }

    public virtual PediatricoMViaParto? ViaPartoNavigation { get; set; }
}
