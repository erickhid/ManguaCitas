using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

public partial class VEsquemasArvCodigoInfo
{
    public int? IdPaciente { get; set; }

    public DateTime? FechaInicio { get; set; }

    public DateTime? FechaFin { get; set; }

    public int EsqCodigo { get; set; }

    public int? EsqTipo { get; set; }

    public string Esquema { get; set; } = null!;

    public int? Lamivudina { get; set; }

    public int? Abacavir { get; set; }

    public int? Amprenavir { get; set; }

    public int? Atazanavir { get; set; }

    public int? Zidovudina { get; set; }

    public int? Estavudina { get; set; }

    public int? Didanosina { get; set; }

    public int? Efavirenz { get; set; }

    public int? Enfuvirtida { get; set; }

    public int? Fosamprenavir { get; set; }

    public int? Emtricitabina { get; set; }

    public int? Indinavir { get; set; }

    public int? LopinavirRitonavir { get; set; }

    public int? Nelfinavir { get; set; }

    public int? Delavirdina { get; set; }

    public int? Nevirapina { get; set; }

    public int? Otros { get; set; }

    public int? Darunavir { get; set; }

    public int? Ritonavir { get; set; }

    public int? Saquinavir { get; set; }

    public int? Tenofovir { get; set; }

    public int? Etravirina { get; set; }

    public int? Tripanavir { get; set; }
}
