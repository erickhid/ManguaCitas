using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos tratamiento con Profilaxis
/// </summary>
public partial class TratamientoProfilaxis
{
    public int IdTratamientoProfilaxis { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaInicio { get; set; }

    public int? Profilaxis { get; set; }

    public double? Tableta { get; set; }

    public DateTime? FechaFin { get; set; }

    public DateTime? FechaModificacion { get; set; }

    /// <summary>
    /// Nous camps Nov08
    /// </summary>
    public int? Dosis { get; set; }

    public int? Presentacion { get; set; }

    public int? ViaAdministracion { get; set; }

    public int? Frecuencia { get; set; }

    public int? Proveedor { get; set; }

    public int? Generico { get; set; }

    /// <summary>
    /// Campo calculado que nos dice si tiene Efectos Secundarios
    /// </summary>
    public bool TieneEs { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }

    public virtual TtmMProfilaxis? ProfilaxisNavigation { get; set; }
}
