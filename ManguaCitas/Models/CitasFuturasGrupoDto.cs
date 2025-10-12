using ManguaCitas.Models;

public class CitasFuturasGrupoDto
{
    public DateTime? Fecha { get; set; }
    public PacientesTSDto Paciente { get; set; }
    public List<CitaFuturaDto> Citas { get; set; }
}

