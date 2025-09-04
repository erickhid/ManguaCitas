using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Models.TrabajoSocial;

namespace ManguaCitas.Controllers
{
    public class CitasFechasNodisponiblesController : Controller
    {
        private readonly TrabajoSocialContext _context;

        public CitasFechasNodisponiblesController(TrabajoSocialContext context)
        {
            _context = context;
        }

        // GET: CitasFechasNodisponibles
        public async Task<IActionResult> Index(int? anio)
        {
            var añoActual = anio ?? DateTime.Now.Year;

            var fechas = await _context.CitasFechasNodisponibles
                                .Where(f => f.FechaNoDisponible.HasValue && f.FechaNoDisponible.Value.Year == añoActual)
                                .OrderBy(f => f.FechaNoDisponible)
                                .ToListAsync();

            ViewBag.AnioSeleccionado = añoActual;

            // Para llenar el dropdown con años disponibles
            var aniosBD = await _context.CitasFechasNodisponibles
                                .Where(f => f.FechaNoDisponible.HasValue)
                                .Select(f => f.FechaNoDisponible.Value.Year)
                                .Distinct()
                                .ToListAsync();

            int anioMaximo = aniosBD.Any() ? aniosBD.Max() : DateTime.Now.Year;
            int anioLimite = anioMaximo + 2;

            var aniosDisponibles = Enumerable.Range(aniosBD.Min(), anioLimite - aniosBD.Min() + 1)
                .Distinct()
                .OrderByDescending(y => y)
                .ToList();

            ViewBag.AniosDisponibles = aniosDisponibles;


            return View(fechas);
        }

        // GET: CitasFechasNodisponibles/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var citasFechasNodisponible = await _context.CitasFechasNodisponibles
                .FirstOrDefaultAsync(m => m.IdCitaNoDisponible == id);
            if (citasFechasNodisponible == null)
            {
                return NotFound();
            }

            return View(citasFechasNodisponible);
        }

        // GET: CitasFechasNodisponibles/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CitasFechasNodisponibles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CitasFechasNodisponible model)
        {
            if (ModelState.IsValid)
            {
                var idUsuarioClaim = User.FindFirst("IdUsuario");
                if (idUsuarioClaim != null && int.TryParse(idUsuarioClaim.Value, out int idUsuario))
                {
                    model.UsuarioCrea = idUsuario;
                }
                else
                {
                    // Si no se puede obtener el usuario, puedes lanzar una excepción o asignar un valor por defecto
                    ModelState.AddModelError("", "No se pudo obtener el ID del usuario autenticado.");
                    return View(model);
                }

                _context.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index), new { anio = model.FechaNoDisponible?.Year });
            }

            return View(model);
        }

        // GET: CitasFechasNodisponibles/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var citasFechasNodisponible = await _context.CitasFechasNodisponibles.FindAsync(id);
            if (citasFechasNodisponible == null)
            {
                return NotFound();
            }
            return View(citasFechasNodisponible);
        }

        // POST: CitasFechasNodisponibles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdCitaNoDisponible,Descripcion,FechaNoDisponible,UsuarioCrea,FechaCrea")] CitasFechasNodisponible citasFechasNodisponible)
        {
            if (id != citasFechasNodisponible.IdCitaNoDisponible)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(citasFechasNodisponible);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CitasFechasNodisponibleExists(citasFechasNodisponible.IdCitaNoDisponible))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return View(citasFechasNodisponible);
        }

        // GET: CitasFechasNodisponibles/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var citasFechasNodisponible = await _context.CitasFechasNodisponibles
                .FirstOrDefaultAsync(m => m.IdCitaNoDisponible == id);
            if (citasFechasNodisponible == null)
            {
                return NotFound();
            }

            return View(citasFechasNodisponible);
        }

        // POST: CitasFechasNodisponibles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var citasFechasNodisponible = await _context.CitasFechasNodisponibles.FindAsync(id);
            if (citasFechasNodisponible != null)
            {
                _context.CitasFechasNodisponibles.Remove(citasFechasNodisponible);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CitasFechasNodisponibleExists(int id)
        {
            return _context.CitasFechasNodisponibles.Any(e => e.IdCitaNoDisponible == id);
        }
    }
}
