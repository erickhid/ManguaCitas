using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos de gestacion
/// </summary>
public partial class Gestacion
{
    /// <summary>
    /// Identificador de la tabla [GESTACION]
    /// </summary>
    public int IdGestacion { get; set; }

    /// <summary>
    /// Identificador del paciente, tabla [PAC_ID]
    /// </summary>
    public int? IdPaciente { get; set; }

    /// <summary>
    /// Fecha inicio embarazo
    /// </summary>
    public DateTime? FechaInicioGestacion { get; set; }

    /// <summary>
    /// Fecha fin embarazo
    /// </summary>
    public DateTime? FechaFinGestacion { get; set; }

    /// <summary>
    /// Fecha última regla
    /// </summary>
    public DateTime? FechaUltimaRegla { get; set; }

    /// <summary>
    /// Fecha corregida de última regla
    /// </summary>
    public DateTime? FechaUltimaReglaCorr { get; set; }

    /// <summary>
    /// Peso habitual fuera de la gestación
    /// </summary>
    public double? PesoPregest { get; set; }

    /// <summary>
    /// Resultado del embarazo [GESTACION_M_RESULTADO_EMBARAZO]
    /// </summary>
    public int? ResultadoEmbarazo { get; set; }

    /// <summary>
    /// Motivo interrupción voluntaria del embarazo [GESTACION_M_MOTIVO_INTERRUPCION]
    /// </summary>
    public int? MotivoInterrupcion { get; set; }

    /// <summary>
    /// Lugar finalización de gestación [GESTACION_M_LUGAR_FIN]
    /// </summary>
    public int? LugarFinGestacon { get; set; }

    /// <summary>
    /// Cantidad de niños nacido
    /// </summary>
    public int? CantidadNinos { get; set; }

    public int? NumProductosCocepcion { get; set; }

    /// <summary>
    /// Consumo alcohol en gestación [M_SINONC]
    /// </summary>
    public int? ConsumoAlcohol { get; set; }

    /// <summary>
    /// Consumo de droga en gestación [M_SINONC]
    /// </summary>
    public int? ConsumoDroga { get; set; }

    /// <summary>
    /// Consumo de tabaco en gestación [M_SINONC]
    /// </summary>
    public int? ConsumoTabaco { get; set; }

    /// <summary>
    /// Numero de cigarillos per día
    /// </summary>
    public int? NumCigarillos { get; set; }

    /// <summary>
    /// Control prenanat durante la gestación [M_SINONC]
    /// </summary>
    public int? ControlPrenatal { get; set; }

    public DateTime? FechaModificacion { get; set; }

    /// <summary>
    /// Marcar si fechade de inicio de gestación esta estimada
    /// </summary>
    public byte? FechaInicioEstimada { get; set; }

    public virtual MSinonc? ConsumoAlcoholNavigation { get; set; }

    public virtual MSinonc? ConsumoDrogaNavigation { get; set; }

    public virtual MSinonc? ConsumoTabacoNavigation { get; set; }

    public virtual MSinonc? ControlPrenatalNavigation { get; set; }

    public virtual ICollection<GestacionAlcDroga> GestacionAlcDrogas { get; set; } = new List<GestacionAlcDroga>();

    public virtual PacId? IdPacienteNavigation { get; set; }

    public virtual GestacionMLugarFin? LugarFinGestaconNavigation { get; set; }

    public virtual GestacionMMotivoInterrupcion? MotivoInterrupcionNavigation { get; set; }

    public virtual GestacionMResultadoEmbarazo? ResultadoEmbarazoNavigation { get; set; }
}
