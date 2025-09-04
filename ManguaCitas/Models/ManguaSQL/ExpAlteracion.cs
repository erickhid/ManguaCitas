using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class ExpAlteracion
{
    public int IdAlteracionPaciente { get; set; }

    public int? IdExploracionPaciente { get; set; }

    public int? IdAlteracion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual ExpMAlteracione? IdAlteracionNavigation { get; set; }

    public virtual Exploracion? IdExploracionPacienteNavigation { get; set; }
}
