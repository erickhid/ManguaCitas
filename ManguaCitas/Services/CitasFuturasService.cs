using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace ManguaCitas.Services
{
    
    public class CitasFuturasService : ICitasFuturasService
    {
        private readonly TrabajoSocialContext _db;

        public CitasFuturasService(TrabajoSocialContext db)
        {
            _db = db;

        }        

        public async Task<List<CitaFuturaDto>> ObtenerPorNHCAsync(string nhc)
        {
            // Variante A (sp_CitasFuturasPorNHC)
            return await _db.Set<CitaFuturaDto>()
                .FromSqlInterpolated($@"EXEC dbo.sp_CitasFuturasPorNHC @NHC={nhc}")
                .ToListAsync();
        }

        public async Task<List<CitaFuturaDto>> ObtenerPorPacienteAsync(int idPaciente)
        {
            // Variante B (sp_CitasFuturasPorPaciente)
            return await _db.Set<CitaFuturaDto>()
                .FromSqlInterpolated($@"EXEC dbo.sp_CitasFuturasPorPaciente @IdPaciente={idPaciente}")
                .ToListAsync();
        }
    }
}
