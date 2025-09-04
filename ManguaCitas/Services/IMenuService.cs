using ManguaCitas.Models.TrabajoSocial;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace ManguaCitas.Services
{
    public interface IMenuService
    {
        Task<List<MenuItem>> GetMenuAsync(ClaimsPrincipal user, int? idDbAcceso = null, CancellationToken ct = default);
    }
}
