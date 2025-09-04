using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class CargasVirale
{
    public int Id { get; set; }

    public int? IdPaciente { get; set; }

    public int? CvBasal { get; set; }

    public DateOnly? FechaCargaViralBasal { get; set; }
}
