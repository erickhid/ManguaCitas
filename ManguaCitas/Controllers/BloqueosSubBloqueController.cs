using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Models;
using ManguaCitas.Models.TablasGeneradas;
using ManguaCitas.Models.TrabajoSocial;
using ManguaCitas.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ManguaCitas.Controllers
{
    public class BloqueosSubBloqueController : Controller
    {
        private readonly TrabajoSocialContext _context;

        public BloqueosSubBloqueController(TrabajoSocialContext context)
        {
            _context = context;
        }

        // GET: Index
        public async Task<IActionResult> Index()
        {
            var bloqueos = await _context.BloqueosSubBloqueGlobal
                .Select(b => new BloqueoSubBloqueViewModel
                {
                    IdBloqueo = b.IdBloqueo,
                    Fecha = b.Fecha,
                    IdHorario = b.IdHorario,
                    Motivo = b.Motivo,
                    UsuarioCrea = b.UsuarioCrea,
                    FechaCrea = b.FechaCrea,
                    HoraInicio = b.HoraInicio,
                    HoraFin = b.HoraFin
                })
                .ToListAsync();

            // Generamos la cadena para mostrar en la vista
            foreach (var b in bloqueos)
            {
                if (b.HoraInicio.HasValue && b.HoraFin.HasValue)
                {
                    b.Hora = b.HoraInicio.Value.ToString(@"hh\:mm") + " - " + b.HoraFin.Value.ToString(@"hh\:mm");
                }
                else
                {
                    b.Hora = "No definido";
                }
            }

            return View(bloqueos);
        }


        // GET: Create
        public IActionResult Create()
        {
            ViewData["Horarios"] = _context.HorariosJornadaCitas
                .Where(h => h.AgrupadorHorario == "CM")
                .Select(h => new SelectListItem
                {
                    Value = h.IdBloqueH.ToString(),
                    Text = h.HoraIni + " - " + h.HoraFn
                })
                .ToList();

            return View();
        }

        // POST: Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(BloqueoSubBloqueGlobal model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // --- Validación: rango o sub-bloque ---
            if (model.HoraInicio.HasValue && model.HoraFin.HasValue)
            {
                // Rango personalizado, ignoramos IdHorario
                model.IdHorario = null;
            }
            else if (model.IdHorario.HasValue)
            {
                // Sub-bloque individual
                var horario = await _context.HorariosJornadaCitas
                    .FirstOrDefaultAsync(h => h.IdBloqueH == model.IdHorario);

                if (horario != null)
                {
                    model.HoraInicio = horario.HoraIni;
                    model.HoraFin = horario.HoraFn;
                }
                else
                {
                    ModelState.AddModelError("", "El sub-bloque seleccionado no existe.");
                    return View(model);
                }
            }
            else
            {
                ModelState.AddModelError("", "Debe seleccionar un sub-bloque o un rango de horas.");
                return View(model);
            }

            model.UsuarioCrea = User.Identity?.Name ?? "Sistema";
            model.FechaCrea = DateTime.Now;

            _context.BloqueosSubBloqueGlobal.Add(model);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Edit
        // GET: Edit
        public async Task<IActionResult> Edit(int id)
        {
            var model = await _context.BloqueosSubBloqueGlobal.FindAsync(id);
            if (model == null) return NotFound();

            ViewData["Horarios"] = _context.HorariosJornadaCitas
                .Where(h => h.AgrupadorHorario == "CM")
                .Select(h => new SelectListItem
                {
                    Value = h.IdBloqueH.ToString(),
                    Text = h.HoraIni + " - " + h.HoraFn
                })
                .ToList();

            return View(model);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, BloqueoSubBloqueGlobal model)
        {
            if (id != model.IdBloqueo)
                return BadRequest();

            if (!ModelState.IsValid)
                return View(model);

            // --- Rango o sub-bloque ---
            if (model.HoraInicio.HasValue && model.HoraFin.HasValue)
            {
                model.IdHorario = null;
            }
            else if (model.IdHorario.HasValue)
            {
                var horario = await _context.HorariosJornadaCitas
                    .FirstOrDefaultAsync(h => h.IdBloqueH == model.IdHorario);

                if (horario != null)
                {
                    model.HoraInicio = horario.HoraIni;
                    model.HoraFin = horario.HoraFn;
                }
                else
                {
                    ModelState.AddModelError("", "El sub-bloque seleccionado no existe.");
                    return View(model);
                }
            }
            else
            {
                ModelState.AddModelError("", "Debe seleccionar un sub-bloque o un rango de horas.");
                return View(model);
            }

            try
            {
                // --- Recuperar el registro original ---
                var original = await _context.BloqueosSubBloqueGlobal
                    .AsNoTracking()
                    .FirstOrDefaultAsync(b => b.IdBloqueo == id);

                if (original == null)
                    return NotFound();

                // --- Mantener UsuarioCrea y FechaCrea ---
                model.UsuarioCrea = original.UsuarioCrea;
                model.FechaCrea = original.FechaCrea;

                _context.Update(model);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.BloqueosSubBloqueGlobal.Any(e => e.IdBloqueo == id))
                    return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

        private bool BloqueoExists(int id)
        {
            return _context.BloqueosSubBloqueGlobal.Any(e => e.IdBloqueo == id);
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int id)
        {
            var bloqueo = await _context.BloqueosSubBloqueGlobal.FindAsync(id);
            if (bloqueo == null) return NotFound();
            return View(bloqueo);
        }

        // POST: Delete
        // POST: DeleteConfirmed
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var bloqueo = await _context.BloqueosSubBloqueGlobal.FindAsync(id);
            if (bloqueo == null) return NotFound();

            _context.BloqueosSubBloqueGlobal.Remove(bloqueo);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

    }
}
