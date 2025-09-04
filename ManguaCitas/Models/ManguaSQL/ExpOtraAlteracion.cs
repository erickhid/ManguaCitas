using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class ExpOtraAlteracion
{
    public int IdOtraAlteracionPaciente { get; set; }

    public int? IdExploracionPaciente { get; set; }

    public int? IdExploracion { get; set; }

    public string? Descripcion { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual ExpMTipoexploracion? IdExploracionNavigation { get; set; }

    public virtual Exploracion? IdExploracionPacienteNavigation { get; set; }
}
