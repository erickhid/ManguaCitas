using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class DimFecha
{
    public int IdFecha { get; set; }

    public int IdCircuito { get; set; }

    public string Nhc { get; set; } = null!;

    public DateTime Date { get; set; }

    public string Day { get; set; } = null!;

    public string DaySuffix { get; set; } = null!;

    public string DayOfWeek { get; set; } = null!;

    public int DayOfYear { get; set; }

    public byte WeekOfYear { get; set; }

    public byte WeekOfMonth { get; set; }

    public string Month { get; set; } = null!;

    public string MonthName { get; set; } = null!;

    public byte Quarter { get; set; }

    public string QuarterName { get; set; } = null!;

    public string Year { get; set; } = null!;

    public string? StandardDate { get; set; }
}
