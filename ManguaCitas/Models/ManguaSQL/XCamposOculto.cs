using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class XCamposOculto
{
    public int Id { get; set; }

    public string? NPantalla { get; set; }

    public string? NRoot { get; set; }

    public string? NSub { get; set; }

    public string? NCampo { get; set; }

    public int? Action { get; set; }
}
