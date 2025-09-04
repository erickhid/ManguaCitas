using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class XfPatientForm
{
    public int IdPatientForm { get; set; }

    public DateTime Fecha { get; set; }

    public int IdPaciente { get; set; }

    public int IdForm { get; set; }

    public virtual XfForm IdFormNavigation { get; set; } = null!;

    public virtual PacId IdPacienteNavigation { get; set; } = null!;
}
