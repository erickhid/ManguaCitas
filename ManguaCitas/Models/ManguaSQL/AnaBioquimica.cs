using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos analíticas tipo Bioquímica
/// </summary>
public partial class AnaBioquimica
{
    public int IdAnaliticaBioquimica { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaAnalitica { get; set; }

    public double? GlucosaPre { get; set; }

    public double? Sodio { get; set; }

    public double? Potasio { get; set; }

    public double? Calcio { get; set; }

    public double? Ldh { get; set; }

    public double? Creatinina { get; set; }

    public double? Urea { get; set; }

    public double? AcidoUrico { get; set; }

    public double? ColesterolTotal { get; set; }

    public double? ColesterolLdl { get; set; }

    public double? ColesterolHdl { get; set; }

    public double? Trigliceridos { get; set; }

    public double? Albumina { get; set; }

    public double? ProteinasTotales { get; set; }

    public double? Tgp { get; set; }

    public double? Tgo { get; set; }

    public double? Amilasa { get; set; }

    public double? Fosfatasa { get; set; }

    public double? Ggt { get; set; }

    public double? Bbsstotal { get; set; }

    public DateTime? FechaModificacion { get; set; }

    /// <summary>
    /// Nous camps
    /// </summary>
    public double? AcidoFolico { get; set; }

    public double? AlbuminaGlobulina { get; set; }

    public double? B12 { get; set; }

    public double? Bbssdirecta { get; set; }

    public double? Bbssindirecta { get; set; }

    public double? Bun { get; set; }

    public double? Cloro { get; set; }

    public double? Creatinina24 { get; set; }

    public double? CreatininaSerica { get; set; }

    public double? Fosforo { get; set; }

    public double? Globulina { get; set; }

    public double? GlucosaPost { get; set; }

    public double? Hemoglobina { get; set; }

    public double? Hierro { get; set; }

    public double? Lipasa { get; set; }

    public double? Magnesio { get; set; }

    public double? Proteinas { get; set; }

    public double? Proteinas24 { get; set; }

    public double? Diuresis { get; set; }

    public double? SodioSerico { get; set; }

    public double? Urea24 { get; set; }

    public double? DepuracionCreatinina { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }
}
