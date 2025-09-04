using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class SignosvitalesT
{
    public int? IdPaciente { get; set; }

    public DateOnly? FechaVisita { get; set; }
}
