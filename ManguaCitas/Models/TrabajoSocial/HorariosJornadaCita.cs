using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class HorariosJornadaCita
{
    public int IdBloqueH { get; set; }

    public string DescHorario { get; set; } = null!;

    public string? HorarioEspecial { get; set; }

    public string? EstatusHorario { get; set; }

    public int? UsuarioCrea { get; set; }

    public DateTime? FechaCrea { get; set; }

    public int? UsuarioModifica { get; set; }

    public DateTime? FechaModifica { get; set; }

    public string? HoraFinal { get; set; }

    public string? HoraInicial { get; set; }

    public int? MaxCitas { get; set; }

    public string? AgrupadorHorario { get; set; }

    [Column(TypeName = "time")]
    public TimeSpan? HoraIni { get; set; }

    [Column(TypeName = "time")]
    public TimeSpan? HoraFn { get; set; }
}
