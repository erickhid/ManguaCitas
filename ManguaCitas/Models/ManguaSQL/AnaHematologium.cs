using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos analíticas tipo hematología
/// </summary>
public partial class AnaHematologium
{
    public int IdAnaliticaHematologia { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaAnalitica { get; set; }

    public double? Eritrocitos { get; set; }

    public double? Hemoglobina { get; set; }

    public double? Hematocrito { get; set; }

    public double? Vcm { get; set; }

    public double? Leucocitos { get; set; }

    public double? Neutrofilos { get; set; }

    public double? Linfocitos { get; set; }

    public double? Monocitos { get; set; }

    public double? Eosinofilos { get; set; }

    public double? Basofilos { get; set; }

    public double? Plaquetas { get; set; }

    public DateTime? FechaModificacion { get; set; }

    /// <summary>
    /// Camps nous (10)
    /// </summary>
    public double? Mch { get; set; }

    public double? Chcm { get; set; }

    public double? Rdw { get; set; }

    public double? Vse { get; set; }

    public double? Cayados { get; set; }

    public double? Protombina { get; set; }

    public double? Tromboplastina { get; set; }

    public double? Fibrinogeno { get; set; }

    public double? Reticulocitos { get; set; }

    public double? Reticulocitossangre { get; set; }

    public double? Reticulocitosmocos { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }
}
