using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class TblPopulation
{
    public string? Country { get; set; }

    public string? State { get; set; }

    public string? City { get; set; }

    public int? PopulationInMillions { get; set; }
}
