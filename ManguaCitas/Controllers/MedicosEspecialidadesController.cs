using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Models.TrabajoSocial;

namespace ManguaCitas.Controllers.TrabajoSocial
{
    public class MedicosEspecialidadesController : Controller
    {
        private readonly TrabajoSocialContext _context;

        public MedicosEspecialidadesController(TrabajoSocialContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var asignaciones = _context.MedicosEspecialidades
                .Include(m => m.Medico)
                .Include(e => e.Especialidad)
                .OrderBy(a => a.Medico.IdMedico);

            return View(await asignaciones.ToListAsync());
        }

        public IActionResult Create()
        {
            ViewData["IdMedico"] = new SelectList(_context.Medicos.OrderBy(m => m.IdMedico), "IdMedico", "NombreCorto");
            ViewData["IdEspecialidad"] = new SelectList(_context.Especialidades.OrderBy(e => e.IdEspecialidad), "IdEspecialidad", "NombreEspecialidad");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(MedicoEspecialidad model)
        {
            if (_context.MedicosEspecialidades.Any(me =>
                    me.IdMedico == model.IdMedico &&
                    me.IdEspecialidad == model.IdEspecialidad))
            {
                ModelState.AddModelError("", "Ya existe una asignación para este médico y especialidad.");
            }

            if (ModelState.IsValid)
            {
                model.UsuarioCrea = User.Identity?.Name ?? "Sistema";
                
                _context.Add(model);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            ViewData["IdMedico"] = new SelectList(_context.Medicos.OrderBy(m => m.Nombre), "IdMedico", "Nombre", model.IdMedico);
            ViewData["IdEspecialidad"] = new SelectList(_context.Especialidades.OrderBy(e => e.NombreEspecialidad), "IdEspecialidad", "NombreEspecialidad", model.IdEspecialidad);
            return View(model);
        }

        // GET: MedicosEspecialidades/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var model = await _context.MedicosEspecialidades.FindAsync(id);
            if (model == null) return NotFound();

            ViewData["IdMedico"] = new SelectList(_context.Medicos.OrderBy(m => m.Nombre), "IdMedico", "Nombre", model.IdMedico);
            ViewData["IdEspecialidad"] = new SelectList(_context.Especialidades.OrderBy(e => e.NombreEspecialidad), "IdEspecialidad", "NombreEspecialidad", model.IdEspecialidad);

            return View(model);
        }

        // POST: MedicosEspecialidades/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, MedicoEspecialidad model)
        {
            if (id != model.IdMedicoEspecialidad)
                return NotFound();

            if (_context.MedicosEspecialidades.Any(me =>
                    me.IdMedico == model.IdMedico &&
                    me.IdEspecialidad == model.IdEspecialidad &&
                    me.IdMedicoEspecialidad != model.IdMedicoEspecialidad))
            {
                ModelState.AddModelError("", "Ya existe otra asignación con este médico y especialidad.");
            }


            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(model);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.MedicosEspecialidades.Any(e => e.IdMedicoEspecialidad == id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewData["IdMedico"] = new SelectList(_context.Medicos.OrderBy(m => m.Nombre), "IdMedico", "Nombre", model.IdMedico);
            ViewData["IdEspecialidad"] = new SelectList(_context.Especialidades.OrderBy(e => e.NombreEspecialidad), "IdEspecialidad", "NombreEspecialidad", model.IdEspecialidad);
            return View(model);
        }


        // GET: MedicosEspecialidades/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var model = await _context.MedicosEspecialidades
                .Include(m => m.Medico)
                .Include(e => e.Especialidad)
                .FirstOrDefaultAsync(m => m.IdMedicoEspecialidad == id);

            if (model == null)
                return NotFound();

            return View(model);
        }

        // POST: MedicosEspecialidades/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var model = await _context.MedicosEspecialidades.FindAsync(id);
            if (model != null)
            {
                _context.MedicosEspecialidades.Remove(model);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

    }
}
