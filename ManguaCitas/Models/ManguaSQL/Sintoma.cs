using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class Sintoma
{
    public int IdSintomaPaciente { get; set; }

    public int? IdSintomatologia { get; set; }

    public int? IdSintoma { get; set; }

    public DateTime? FechaModificacion { get; set; }

    public virtual SintomasMSintoma? IdSintomaNavigation { get; set; }

    public virtual Sintomatologium? IdSintomatologiaNavigation { get; set; }
}
