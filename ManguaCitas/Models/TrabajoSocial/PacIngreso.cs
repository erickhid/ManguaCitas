using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacIngreso
{
    public int IdIngresos { get; set; }

    public int IdBasalesTs { get; set; }

    public DateTime Fecha { get; set; }

    public decimal? Ingresos { get; set; }

    public decimal? IngresosHogar { get; set; }

    public decimal? EgresoVivienda { get; set; }

    public decimal? EgresoEe { get; set; }

    public decimal? EgresoAgua { get; set; }

    public decimal? EgresoCable { get; set; }

    public decimal? EgresoTelefono { get; set; }

    public decimal? EgresoAlimentacion { get; set; }

    public decimal? EgresoTransporte { get; set; }

    public decimal? EgresoEducacion { get; set; }

    public decimal? EgresoBasura { get; set; }

    public decimal? EgresoOtros { get; set; }

    public decimal? TotalIngresos { get; set; }

    public decimal? TotalEgresos { get; set; }

    public decimal? DeficitSuperavit { get; set; }

    public string? Usuario { get; set; }

    public DateTime? FechaModificacion { get; set; }
}
