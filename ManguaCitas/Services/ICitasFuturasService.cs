using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Models;
using Microsoft.EntityFrameworkCore;

namespace ManguaCitas.Services
{
    public interface ICitasFuturasService
    {
        Task<List<CitaFuturaDto>> ObtenerPorNHCAsync(string nhc);
        Task<List<CitaFuturaDto>> ObtenerPorPacienteAsync(int idPaciente);
    }

    
}
