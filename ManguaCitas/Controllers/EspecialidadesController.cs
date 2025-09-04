using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Models.TablasGeneradas;
using ManguaCitas.Models.TrabajoSocial;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ManguaCitas.Controllers
{
    public class EspecialidadesController : Controller
    {
        private readonly TrabajoSocialContext _context;

        public EspecialidadesController(TrabajoSocialContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            var especialidades = await _context.Especialidades.ToListAsync();
            return View(especialidades);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Especialidad especialidad)
        {
            if (ModelState.IsValid)
            {
                especialidad.UsuarioCrea = User.Identity?.Name ?? "Sistema";

                _context.Add(especialidad);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(especialidad);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var especialidad = await _context.Especialidades.FindAsync(id);
            return especialidad == null ? NotFound() : View(especialidad);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Especialidad especialidad)
        {
            if (id != especialidad.IdEspecialidad)
                return NotFound();

            if (ModelState.IsValid)
            {
                _context.Update(especialidad);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }

            return View(especialidad);
        }

        // GET: Especialidades/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var especialidad = await _context.Especialidades
                .FirstOrDefaultAsync(e => e.IdEspecialidad == id);

            if (especialidad == null)
                return NotFound();

            return View(especialidad);
        }

        // POST: Especialidades/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var especialidad = await _context.Especialidades.FindAsync(id);
            if (especialidad != null)
            {
                _context.Especialidades.Remove(especialidad);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }


        public async Task<IActionResult> Details(int id)
        {
            var especialidad = await _context.Especialidades.FindAsync(id);
            return especialidad == null ? NotFound() : View(especialidad);
        }
    }
}
