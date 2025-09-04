using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class ListaAnaBioquimicaMangua
{
    public int IdListaAnaBioquimica { get; set; }

    public int? IdPaciente { get; set; }

    public DateTime? FechaAnalitica { get; set; }

    public double? CreatininaSerica { get; set; }

    public double? Bun { get; set; }

    public double? AcidoUrico { get; set; }

    public double? Tgo { get; set; }

    public double? Amilasa { get; set; }

    public double? Fosfatasa { get; set; }

    public double? Ggt { get; set; }

    public double? Lipasa { get; set; }

    public double? Bbsstotal { get; set; }

    public double? Bbssindirecta { get; set; }

    public double? Bbssdirecta { get; set; }
}
