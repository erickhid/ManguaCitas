using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ManguaCitas.Models;
using ManguaCitas.Models.TrabajoSocial;
using ManguaCitas.Data.TrabajoSocial; // Ajusta si la clase MedicoDescanso está en otro namespace

namespace ManguaCitas.Controllers
{
    public class MedicoDescansosController : Controller
    {
        private readonly TrabajoSocialContext _context;

        public MedicoDescansosController(TrabajoSocialContext context)
        {
            _context = context;
        }

        // GET: MedicoDescansos
        public async Task<IActionResult> Index()
        {
            var descansos = await _context.MedicoDescansos
                .Include(md => md.Medico)
                .Include(md => md.Horario)
                .ToListAsync();
            return View(descansos);
        }

        // GET: MedicoDescansos/Create
        public IActionResult Create()
        {
            var medicos = new SelectList(_context.Medicos.Where(m => m.EstatusMedico), "IdMedico", "Nombre");

            try
            {
                var horarios = new SelectList(
                    _context.HorariosJornadaCitas
                        .Where(h => h.AgrupadorHorario == "CM")
                        .OrderBy(h => h.HoraIni)
                        .Select(h => new {
                            h.IdBloqueH,
                            Descripcion = h.DescHorario
                        }),
                    "IdBloqueH", "Descripcion"); // <-- Corrección aquí

                ViewData["IdBloqueH"] = horarios;
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", $"Error al cargar los horarios: {ex.Message}");
                ViewData["IdBloqueH"] = new SelectList(new List<object>());
            }

            ViewData["IdMedico"] = medicos;
            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdMedico,IdBloqueH")] MedicoDescanso descanso)
        {
            if (!_context.MedicoDescansos.Any(md => md.IdMedico == descanso.IdMedico && md.IdBloqueH == descanso.IdBloqueH))
            {
                if (ModelState.IsValid)
                {
                    _context.Add(descanso);
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
            }
            else
            {
                ModelState.AddModelError("", "Este descanso ya ha sido registrado para el médico.");
            }

            ViewData["IdMedico"] = new SelectList(
                _context.Medicos.Where(m => m.EstatusMedico), "IdMedico", "Nombre", descanso.IdMedico);

            ViewData["IdBloqueH"] = new SelectList(
                _context.HorariosJornadaCitas
                .Where(h => h.AgrupadorHorario == "CM")
                .OrderBy(h => h.HoraIni)
                .Select(h => new {
                    h.IdBloqueH,
                    Descripcion = h.DescHorario
                }),
                "IdBloqueH", "Descripcion", descanso.IdBloqueH);

            foreach (var error in ModelState)
            {
                foreach (var subError in error.Value.Errors)
                {
                    Console.WriteLine($"Error en {error.Key}: {subError.ErrorMessage}");
                }
            }

            return View(descanso);
        }

        // GET: MedicoDescansos/Delete
        public async Task<IActionResult> Delete(int idMedico, int idBloqueH)
        {
            var descanso = await _context.MedicoDescansos
                .Include(md => md.Medico)
                .Include(md => md.Horario)
                .FirstOrDefaultAsync(md => md.IdMedico == idMedico && md.IdBloqueH == idBloqueH);

            if (descanso == null)
                return NotFound();

            return View(descanso);
        }

        // POST: MedicoDescansos/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int idMedico, int idBloqueH)
        {
            var descanso = await _context.MedicoDescansos.FindAsync(idMedico, idBloqueH);
            if (descanso != null)
            {
                _context.MedicoDescansos.Remove(descanso);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
