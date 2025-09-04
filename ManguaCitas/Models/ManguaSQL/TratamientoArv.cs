using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Datos tratamiento con ARV
/// </summary>
public partial class TratamientoArv
{
    public int IdTratamientoArv { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaInicio { get; set; }

    public int? Arv { get; set; }

    public int? Generico { get; set; }

    public int? Dosis { get; set; }

    public int? Presentacion { get; set; }

    public int? Frecuencia { get; set; }

    public DateTime? FechaFin { get; set; }

    public int? MotivoCambio { get; set; }

    public string? OtroMotivo { get; set; }

    /// <summary>
    /// Campo calculado que nos dice si tiene Efectos Secundarios
    /// </summary>
    public bool TieneEs { get; set; }

    public int? Proveedor { get; set; }

    public int? ViaAdministracion { get; set; }

    public double? UnidadesEnt { get; set; }

    public string? UnidadesDev { get; set; }

    public int? Adherencia { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual TtmMAdherencium? AdherenciaNavigation { get; set; }

    public virtual TtmMArv? ArvNavigation { get; set; }

    public virtual MSinonc? GenericoNavigation { get; set; }

    public virtual PacId? IdPacienteNavigation { get; set; }

    public virtual TtmMMotivocambio? MotivoCambioNavigation { get; set; }

    public virtual TtmMPresentacion? PresentacionNavigation { get; set; }

    public virtual TtmMProveedor? ProveedorNavigation { get; set; }
}
