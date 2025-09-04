using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class XfForm
{
    public int IdForm { get; set; }

    public int? CodigoNombre { get; set; }

    public int? TypeForm { get; set; }

    public byte Eliminado { get; set; }

    public string? Identificador { get; set; }

    public virtual ICollection<XfFormItem> XfFormItems { get; set; } = new List<XfFormItem>();

    public virtual ICollection<XfPatientForm> XfPatientForms { get; set; } = new List<XfPatientForm>();
}
