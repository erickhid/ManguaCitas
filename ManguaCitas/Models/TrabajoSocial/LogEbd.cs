using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class LogEbd
{
    public string IdUsuario { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public string Pagina { get; set; } = null!;

    public string Error { get; set; } = null!;

    public string ErrorMsg { get; set; } = null!;
}
