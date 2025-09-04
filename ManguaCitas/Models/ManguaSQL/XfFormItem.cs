using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class XfFormItem
{
    public int IdItem { get; set; }

    public int IdForm { get; set; }

    public int? Datatype { get; set; }

    public int? CodigoNombre { get; set; }

    public byte? Orden { get; set; }

    public int? Grupo { get; set; }

    public virtual XfForm IdFormNavigation { get; set; } = null!;

    public virtual ICollection<XfPatientFormaDatum> XfPatientFormaData { get; set; } = new List<XfPatientFormaDatum>();
}
