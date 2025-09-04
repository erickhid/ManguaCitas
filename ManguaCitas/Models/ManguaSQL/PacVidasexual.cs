using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos vida sexual 
/// </summary>
public partial class PacVidasexual
{
    public int IdVidaSexual { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaVidaSexual { get; set; }

    public int? OrientacionSexual { get; set; }

    public int? RelacionesSexuales { get; set; }

    public int? RelacionesPenetracion { get; set; }

    public int? NumParejasSexuales { get; set; }

    public int? TipoParejasSexuales { get; set; }

    public int? EstadoSeroParejaActual { get; set; }

    public int? ParejaControladaAqui { get; set; }

    /// <summary>
    /// Nou camp enllaçat amb M_SIEMPRE_NUNCA
    /// </summary>
    public int? UsoConsistentePreservativo { get; set; }

    public int? AbusoSexual { get; set; }

    public int? IntercambioPorSexo { get; set; }

    public int? UltimaRelacionEstablePreservativo { get; set; }

    public int? UltimaRelacionOcasionalPreservativo { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }
}
