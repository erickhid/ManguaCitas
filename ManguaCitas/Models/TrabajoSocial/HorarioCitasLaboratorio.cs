using System;
using System.Collections.Generic;

namespace ManguaCitas.Models.TrabajoSocial;

public partial class HorarioCitasLaboratorio
{
    public int IdHorarioLab { get; set; }

    public string? Descripcion { get; set; }

    public string? HoraInicial { get; set; }

    public string? HoraFinal { get; set; }

    public int? MaxCitas { get; set; }

    public string? EstatusHorario { get; set; }

    public DateTime? FechaCrea { get; set; }

    public string? UsuarioCrea { get; set; }

    public DateTime? FechaModifica { get; set; }

    public string? UsuarioModifica { get; set; }
}
