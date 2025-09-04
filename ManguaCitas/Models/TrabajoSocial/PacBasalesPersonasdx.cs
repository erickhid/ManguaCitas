using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class PacBasalesPersonasdx
{
    public int IdBasalesPersonasDx { get; set; }

    public int IdBasalesTs { get; set; }

    public DateTime Fecha { get; set; }

    public int PersonasDx { get; set; }

    public string? Usuario { get; set; }
}
