using ManguaCitas.Data.AdminUsuarios;
using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Models;               // MenuItem, MenuPerfil clases EF
using ManguaCitas.Models.Menu;         // MenuItemFormVM
using ManguaCitas.Models.TrabajoSocial;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ManguaCitas.Controllers
{
    [Authorize(Roles = "Admin,Super")]
    public class MenuAdminController : Controller
    {
        private readonly TrabajoSocialContext _db;
        private readonly AdminUsuarios _adminDb; // para leer Perfiles
        private readonly IMemoryCache _cache;

        public MenuAdminController(TrabajoSocialContext db, AdminUsuarios adminDb, IMemoryCache cache)
        {
            _db = db;
            _adminDb = adminDb;
            _cache = cache;
        }

        // ---------- LISTA ----------
        public async Task<IActionResult> Index()
        {
            var items = await _db.MenuItems
                .AsNoTracking()
                .Where(m => m.Activo)
                .OrderBy(m => m.Orden)
                .ToListAsync();

            // árbol en memoria
            var dict = items.ToDictionary(x => x.Id);
            foreach (var it in items)
            {
                if (it.ParentId != null && dict.TryGetValue(it.ParentId.Value, out var parent))
                    parent.Children.Add(it);
            }
            var roots = items.Where(x => x.ParentId == null).OrderBy(x => x.Orden).ToList();
            return View(roots);
        }

        // ---------- CREAR ----------
        [HttpGet]
        public async Task<IActionResult> Create(int? parentId)
        {
            var vm = new MenuItemFormVM
            {
                ParentId = parentId,
                PerfilesDisponibles = await GetPerfilesAsync()
            };
            vm.ParentsForSelect = await GetParentsForSelectAsync();
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MenuItemFormVM vm)
        {
            await ValidateUrlOrControllerAction(vm);
            if (!ModelState.IsValid)
            {
                vm.PerfilesDisponibles = await GetPerfilesAsync();
                vm.ParentsForSelect = await GetParentsForSelectAsync(vm.Id);
                return View(vm);
            }

            if (vm.IsContainer)
            {
                vm.Url = null;
                vm.Controller = null;
                vm.Action = null;
                vm.Area = null;
            }

            var entity = new MenuItem
            {
                ParentId = vm.ParentId,
                Titulo = vm.Titulo,
                Controller = vm.Controller,
                Action = vm.Action,
                Area = vm.Area,
                Url = vm.Url,
                IconCss = vm.IconCss,
                Orden = vm.Orden,
                Activo = vm.Activo
                // OJO: NO toques entity.Perfiles aquí
            };

            _db.MenuItems.Add(entity);
            await _db.SaveChangesAsync();  // aquí ya tienes entity.Id

            if (vm.SelectedPerfilIds?.Any() == true)
            {
                var perfiles = vm.SelectedPerfilIds
                    .Distinct()
                    .Select(id => new MenuPerfil { MenuId = entity.Id, IdPerfil = id })
                    .ToList();

                _db.MenuPerfiles.AddRange(perfiles);
                await _db.SaveChangesAsync();
            }

            // Invalidación rápida (tu opción A)
            if (_cache is MemoryCache mem) mem.Compact(1.0);

            return RedirectToAction(nameof(Index));
        }

        // ---------- EDITAR ----------
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var e = await _db.MenuItems
                .Include(m => m.Perfiles)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (e == null) return NotFound();

            var vm = new MenuItemFormVM
            {
                Id = e.Id,
                ParentId = e.ParentId,
                Titulo = e.Titulo,
                Controller = e.Controller,
                Action = e.Action,
                Area = e.Area,
                Url = e.Url,
                IconCss = e.IconCss,
                Orden = e.Orden,
                Activo = e.Activo,
                SelectedPerfilIds = e.Perfiles.Select(p => p.IdPerfil).ToList(),
                PerfilesDisponibles = await GetPerfilesAsync()
            };
            vm.ParentsForSelect = await GetParentsForSelectAsync(e.Id);
            return View(vm);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(MenuItemFormVM vm)
        {
            await ValidateUrlOrControllerAction(vm);
            if (!ModelState.IsValid)
            {
                vm.PerfilesDisponibles = await GetPerfilesAsync();
                vm.ParentsForSelect = await GetParentsForSelectAsync(vm.Id);
                return View(vm);
            }

            var e = await _db.MenuItems
                .Include(m => m.Perfiles)
                .FirstOrDefaultAsync(x => x.Id == vm.Id);

            if (e == null) return NotFound();

            if (vm.IsContainer)
            {
                vm.Url = null;
                vm.Controller = null;
                vm.Action = null;
                vm.Area = null;
            }

            // evitar ciclos: ParentId no puede ser él mismo ni un descendiente
            if (vm.ParentId == vm.Id || await IsDescendantAsync(vm.ParentId, (int)vm.Id))
            {
                ModelState.AddModelError(nameof(vm.ParentId), "El menú padre no puede ser el propio ítem ni uno de sus descendientes.");
                vm.PerfilesDisponibles = await GetPerfilesAsync();
                vm.ParentsForSelect = await GetParentsForSelectAsync(vm.Id);
                return View(vm);
            }

            e.ParentId = vm.ParentId;
            e.Titulo = vm.Titulo;
            e.Controller = vm.Controller;
            e.Action = vm.Action;
            e.Area = vm.Area;
            e.Url = vm.Url;
            e.IconCss = vm.IconCss;
            e.Orden = vm.Orden;
            e.Activo = vm.Activo;

            // actualizar perfiles
            var nuevos = vm.SelectedPerfilIds?.Distinct().ToHashSet() ?? new HashSet<int>();
            var actuales = e.Perfiles.Select(p => p.IdPerfil).ToHashSet();

            var paraAgregar = nuevos.Except(actuales).ToList();
            var paraQuitar = actuales.Except(nuevos).ToList();

            if (paraQuitar.Count > 0)
            {
                var quitar = e.Perfiles.Where(p => paraQuitar.Contains(p.IdPerfil)).ToList();
                _db.MenuPerfiles.RemoveRange(quitar);
            }
            if (paraAgregar.Count > 0)
            {
                var agregar = paraAgregar.Select(id => new MenuPerfil { MenuId = e.Id, IdPerfil = id });
                await _db.MenuPerfiles.AddRangeAsync(agregar);
            }

            await _db.SaveChangesAsync();
            InvalidateMenuCache();
            return RedirectToAction(nameof(Index));
        }

        // ------- GET: Delete --------
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var e = await _db.MenuItems
                .Include(m => m.Perfiles)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (e == null) return NotFound();

            var descendants = await GetSubtreeIdsAsync(id);

            var vm = new MenuDeleteVM
            {
                Id = e.Id,
                Titulo = e.Titulo,
                Controller = e.Controller,
                Action = e.Action,
                Area = e.Area,
                Url = e.Url,
                IconCss = e.IconCss,
                HasChildren = descendants.Count > 0,
                DescendantsCount = descendants.Count,
                PerfilIds = e.Perfiles.Select(p => p.IdPerfil).ToList()
            };

            return View(vm);
        }

        // ------- POST: Delete (Confirm) --------
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id, bool cascade = false)
        {
            var root = await _db.MenuItems.FirstOrDefaultAsync(x => x.Id == id);
            if (root == null) return NotFound();

            var subtree = await GetSubtreeIdsAsync(id); // ids de todos los descendientes

            if (subtree.Count > 0 && !cascade)
            {
                TempData["Error"] = "Este menú tiene submenús. Marca 'Eliminar en cascada' para eliminar todo el árbol.";
                return RedirectToAction(nameof(Delete), new { id });
            }

            using var tx = await _db.Database.BeginTransactionAsync();

            // 1) Eliminar relaciones de descendientes (si cascade)
            if (cascade && subtree.Count > 0)
            {
                // EF Core 7+: puedes usar ExecuteDeleteAsync() (descomenta si lo usas)
                // await _db.MenuPerfiles.Where(p => subtree.Contains(p.MenuId)).ExecuteDeleteAsync();
                // await _db.MenuUbicaciones.Where(u => subtree.Contains(u.MenuId)).ExecuteDeleteAsync();
                // await _db.MenuItems.Where(m => subtree.Contains(m.Id)).ExecuteDeleteAsync();

                // Compatibilidad amplia (EF Core < 7): cargar y RemoveRange
                var perfilesHijos = await _db.MenuPerfiles.Where(p => subtree.Contains(p.MenuId)).ToListAsync();
                if (perfilesHijos.Count > 0) _db.MenuPerfiles.RemoveRange(perfilesHijos);

                var ubicHijos = await _db.MenuUbicaciones.Where(u => subtree.Contains(u.MenuId)).ToListAsync();
                if (ubicHijos.Count > 0) _db.MenuUbicaciones.RemoveRange(ubicHijos);

                var hijos = await _db.MenuItems.Where(m => subtree.Contains(m.Id)).ToListAsync();
                if (hijos.Count > 0) _db.MenuItems.RemoveRange(hijos);
            }

            // 2) Eliminar relaciones del nodo raíz
            var perfilesRoot = await _db.MenuPerfiles.Where(p => p.MenuId == id).ToListAsync();
            if (perfilesRoot.Count > 0) _db.MenuPerfiles.RemoveRange(perfilesRoot);

            var ubicRoot = await _db.MenuUbicaciones.Where(u => u.MenuId == id).ToListAsync();
            if (ubicRoot.Count > 0) _db.MenuUbicaciones.RemoveRange(ubicRoot);

            // 3) Eliminar el nodo raíz
            _db.MenuItems.Remove(root);
            await _db.SaveChangesAsync();

            await tx.CommitAsync();

            // Invalidar cache (tu opción A)
            if (_cache is MemoryCache mem) mem.Compact(1.0);

            TempData["Ok"] = "Menú eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // ------- Helper: obtener todo el subárbol (ids descendientes) --------
        private async Task<List<int>> GetSubtreeIdsAsync(int rootId)
        {
            // Trae sólo Id y ParentId (o IdMenuPadre si ese es tu nombre)
            var rows = await _db.MenuItems
                .AsNoTracking()
                .Select(m => new { m.Id, m.ParentId })   // <-- si usas IdMenuPadre: new { m.Id, ParentId = m.IdMenuPadre }
                .ToListAsync();

            // Construir índice: ParentId -> lista de hijos (EXCLUYE ParentId == null)
            var map = rows
                .Where(x => x.ParentId.HasValue)
                .GroupBy(x => x.ParentId!.Value)
                .ToDictionary(g => g.Key, g => g.Select(z => z.Id).ToList());

            var result = new List<int>();

            // DFS iterativo: NO incluye el root, sólo sus descendientes
            var stack = new Stack<int>();
            stack.Push(rootId);

            while (stack.Count > 0)
            {
                var current = stack.Pop();
                if (map.TryGetValue(current, out var children))
                {
                    foreach (var child in children)
                    {
                        result.Add(child);
                        stack.Push(child);
                    }
                }
            }

            return result;
        }

        // ---------- MOVER ARRIBA / ABAJO (ajuste de Orden) ----------
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Move(int id, string dir) // dir: up/down
        {
            var item = await _db.MenuItems.FirstOrDefaultAsync(x => x.Id == id);
            if (item == null) return NotFound();

            var siblings = await _db.MenuItems
                .Where(x => x.ParentId == item.ParentId)
                .OrderBy(x => x.Orden)
                .ToListAsync();

            var idx = siblings.FindIndex(x => x.Id == id);
            if (idx < 0) return RedirectToAction(nameof(Index));

            if (dir == "up" && idx > 0)
            {
                var prev = siblings[idx - 1];
                (item.Orden, prev.Orden) = (prev.Orden, item.Orden);
            }
            else if (dir == "down" && idx < siblings.Count - 1)
            {
                var next = siblings[idx + 1];
                (item.Orden, next.Orden) = (next.Orden, item.Orden);
            }
            await _db.SaveChangesAsync();
            InvalidateMenuCache();
            return RedirectToAction(nameof(Index));
        }

        // ------------------- Helpers -------------------
        private async Task<List<(int Id, string Texto, int Nivel)>> GetParentsForSelectAsync(int? excludeId = null)
        {
            var items = await _db.MenuItems.AsNoTracking().OrderBy(x => x.Orden).ToListAsync();

            // arma árbol
            var dict = items.ToDictionary(x => x.Id);
            foreach (var it in items)
            {
                if (it.ParentId != null && dict.TryGetValue(it.ParentId.Value, out var parent))
                    parent.Children.Add(it);
            }
            var roots = items.Where(x => x.ParentId == null).OrderBy(x => x.Orden).ToList();

            var flat = new List<(int, string, int)>();
            void Walk(MenuItem n, int nivel)
            {
                if (excludeId != n.Id)
                    flat.Add((n.Id, n.Titulo, nivel));
                foreach (var c in n.Children.OrderBy(x => x.Orden))
                    Walk(c, nivel + 1);
            }
            foreach (var r in roots) Walk(r, 0);
            return flat;
        }

        private async Task<List<(int IdPerfil, string Nombre)>> GetPerfilesAsync()
        {
            return await _adminDb.Perfils
                .AsNoTracking()
                .OrderBy(p => p.IdPerfil)
                .Select(p => new ValueTuple<int, string>(p.IdPerfil, p.NomPerfil))
                .ToListAsync();
        }

        private async Task<bool> IsDescendantAsync(int? candidateParentId, int selfId)
        {
            if (candidateParentId == null) return false;
            // sube por la cadena de padres para verificar ciclos
            int? current = candidateParentId;
            while (current != null)
            {
                if (current == selfId) return true;
                current = await _db.MenuItems
                    .Where(x => x.Id == current.Value)
                    .Select(x => x.ParentId)
                    .FirstOrDefaultAsync();
            }
            return false;
        }

        private async Task ValidateUrlOrControllerAction(MenuItemFormVM vm)
        {
            if (vm.IsContainer)
            {
                // Si es contenedor, estos campos deben quedar vacíos
                vm.Url = null;
                vm.Controller = null;
                vm.Action = null;
                vm.Area = null;
                await Task.CompletedTask;
                return;
            }

            if (string.IsNullOrWhiteSpace(vm.Url) &&
                (string.IsNullOrWhiteSpace(vm.Controller) || string.IsNullOrWhiteSpace(vm.Action)))
            {
                ModelState.AddModelError(nameof(vm.Url), "Indica una URL o un Controller+Action (o marca 'Solo contenedor').");
                ModelState.AddModelError(nameof(vm.Controller), "Indica una URL o un Controller+Action (o marca 'Solo contenedor').");
                ModelState.AddModelError(nameof(vm.Action), "Indica una URL o un Controller+Action (o marca 'Solo contenedor').");
            }
            await Task.CompletedTask;
        }

        private void InvalidateMenuCache()
        {
            // invalidación simple: compacta todo (puedes hacerlo más fino guardando keys)
            if (_cache is Microsoft.Extensions.Caching.Memory.MemoryCache mem) { mem.Compact(1.0); }
        }
    }
}
