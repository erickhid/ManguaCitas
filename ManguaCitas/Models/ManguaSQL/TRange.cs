using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class TRange
{
    public int RgeId { get; set; }

    public DateTime RgeFrom { get; set; }

    public DateTime RgeTill { get; set; }

    public string RgeStuffing { get; set; } = null!;

    public int? RgeLength { get; set; }

    public DateTime? RgeStartdate { get; set; }
}
