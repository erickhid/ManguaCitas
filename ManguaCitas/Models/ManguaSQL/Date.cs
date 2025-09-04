using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class Date
{
    public int? Id { get; set; }

    public DateOnly? FromDate { get; set; }

    public DateOnly? ToDate { get; set; }
}
