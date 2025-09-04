using ManguaCitas.Data.AdminUsuarios;
using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Models.TrabajoSocial;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading;
using System.Threading.Tasks;

namespace ManguaCitas.Services
{
    public class MenuService : IMenuService
    {
        private readonly TrabajoSocialContext _db;                  // <-- REEMPLAZA por tu DbContext principal
        private readonly IMemoryCache _cache;
        private readonly AdminUsuarios? _adminDb;   // opcional (fallback nombres → id)

        public MenuService(TrabajoSocialContext db, IMemoryCache cache, AdminUsuarios? adminDb = null)
        {
            _db = db;
            _cache = cache;
            _adminDb = adminDb;
        }

        public async Task<List<MenuItem>> GetMenuAsync(ClaimsPrincipal user, int? idDbAcceso = null, CancellationToken ct = default)
        {
            // 1) IdPerfil desde claim "RoleId" (lo agregas al autenticar)
            var roleIds = user.Claims
                .Where(c => c.Type == "RoleId")
                .Select(c => c.Value)
                .Where(v => int.TryParse(v, out _))
                .Select(int.Parse)
                .Distinct()
                .ToList();

            // 2) Fallback opcional: mapear por nombres si no hay "RoleId"
            if (roleIds.Count == 0 && _adminDb != null)
            {
                var roleNames = user.Claims
                    .Where(c => c.Type == ClaimTypes.Role)
                    .Select(c => c.Value)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .ToList();

                if (roleNames.Count > 0)
                {
                    roleIds = await _adminDb.Perfils
                        .Where(p => roleNames.Contains(p.NomPerfil))
                        .Select(p => p.IdPerfil)
                        .Distinct()
                        .ToListAsync(ct);
                }
            }

            // 3) IdDBAcceso (si lo usas)
            if (idDbAcceso == null)
            {
                var ub = user.FindFirst("IdDBAcceso")?.Value;
                if (int.TryParse(ub, out var parsed)) idDbAcceso = parsed;
            }

            // 4) Cache por combinación de perfiles + ubicación
            var cacheKey = $"menu:ids:{string.Join(",", roleIds.OrderBy(x => x))}:{idDbAcceso?.ToString() ?? "none"}";
            if (_cache.TryGetValue(cacheKey, out List<MenuItem>? cached) && cached is not null)
                return cached;

            // 5) Traer ítems + relaciones
            var all = await _db.MenuItems
                .AsNoTracking()
                .Where(m => m.Activo)
                .Include(m => m.Perfiles)
                .OrderBy(m => m.Orden)
                .ToListAsync(ct);

            // 6) Filtrar por IdPerfil (si no tiene registros, lo tratamos como público)
            all = all.Where(m =>
            {
                var perf = m.Perfiles;
                return perf.Count == 0 || perf.Any(p => roleIds.Contains(p.IdPerfil));
            }).ToList();

            // 7) Filtrar por ubicación (si hay registros, exigir match)
            if (idDbAcceso != null)
            {
                var ubId = idDbAcceso.Value;
                all = all.Where(m =>
                {
                    var u = m.Ubicaciones;
                    return u.Count == 0 || u.Any(x => x.IdDBAcceso == ubId);
                }).ToList();
            }

            // 8) Armar árbol
            var dict = all.ToDictionary(m => m.Id);
            foreach (var item in all)
            {
                if (item.ParentId != null && dict.TryGetValue(item.ParentId.Value, out var parent))
                    parent.Children.Add(item);
            }
            var root = all.Where(m => m.ParentId == null).OrderBy(m => m.Orden).ToList();

            _cache.Set(cacheKey, root, TimeSpan.FromMinutes(15));
            return root;
        }
    }
}
