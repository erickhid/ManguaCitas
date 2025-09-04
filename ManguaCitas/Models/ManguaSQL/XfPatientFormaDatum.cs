using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class XfPatientFormaDatum
{
    public int IdPatientFormData { get; set; }

    public int IdPatientForm { get; set; }

    public int IdItem { get; set; }

    public string? Valor { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual XfFormItem IdItemNavigation { get; set; } = null!;
}
