using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.ManguaSQL;

/// <summary>
/// Mantenimiento valores Sí, No, NS/NC
/// </summary>
public partial class MSinonc
{
    public int IdSiNoNc { get; set; }

    public string? NomSiNoNc { get; set; }

    public virtual ICollection<Gestacion> GestacionConsumoAlcoholNavigations { get; set; } = new List<Gestacion>();

    public virtual ICollection<Gestacion> GestacionConsumoDrogaNavigations { get; set; } = new List<Gestacion>();

    public virtual ICollection<Gestacion> GestacionConsumoTabacoNavigations { get; set; } = new List<Gestacion>();

    public virtual ICollection<Gestacion> GestacionControlPrenatalNavigations { get; set; } = new List<Gestacion>();

    public virtual ICollection<PacBaja> PacBajas { get; set; } = new List<PacBaja>();

    public virtual ICollection<TratamientoArv> TratamientoArvs { get; set; } = new List<TratamientoArv>();
}
