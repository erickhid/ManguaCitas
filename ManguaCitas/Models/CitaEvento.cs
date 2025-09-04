using System;

namespace ManguaCitas.Models
{
    public class CitaEvento
    {
        public int Id { get; set; }
        public string? CodigoPaciente { get; set; }
        public string? NombrePaciente { get; set; }
        public DateTime? Start { get; set; }
        public DateTime? End { get; set; }
        public string? Title { get; set; }
    }
}
