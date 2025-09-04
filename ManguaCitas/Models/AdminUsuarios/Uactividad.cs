using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.AdminUsuarios;

public partial class Uactividad
{
    public int Id { get; set; }

    public int IdUsuario { get; set; }

    public string Tipo { get; set; } = null!;

    public DateTime Fecha { get; set; }

    public string Ip { get; set; } = null!;
}
