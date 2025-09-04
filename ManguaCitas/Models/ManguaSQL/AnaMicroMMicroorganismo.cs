using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento Microorganismos de las analíticas de Microbiología.
/// </summary>
public partial class AnaMicroMMicroorganismo
{
    public int IdMicroorganismo { get; set; }

    public string? NomMicroorganismo { get; set; }

    public int? TipoMicroorganismo { get; set; }

    public virtual AnaMicroMTipomicro? TipoMicroorganismoNavigation { get; set; }
}
