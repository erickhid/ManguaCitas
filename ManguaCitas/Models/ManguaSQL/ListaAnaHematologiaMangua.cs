using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class ListaAnaHematologiaMangua
{
    public int IdListaAnaHematologia { get; set; }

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
}
