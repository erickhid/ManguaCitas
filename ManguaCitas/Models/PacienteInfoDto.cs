namespace ManguaCitas.Models
{
    public class PacienteInfoDto
    {
        public string? NHC { get; set; }
        public string? Nombre { get; set; }
        public string? Apellido { get; set; }
        public DateTime? FechaNacimiento { get; set; }
        public int? IdMedico { get; set; }
        public string? NombreMedico { get; set; }
    }
}
