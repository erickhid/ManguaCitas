using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Models.TablasGeneradas;
using Microsoft.AspNetCore.Authorization;

namespace ManguaCitas.Controllers
{
    
    public class CohortePacientesController : Controller
    {
        private readonly TrabajoSocialContext _context;

        public CohortePacientesController(TrabajoSocialContext context)
        {
            _context = context;
        }

        // GET: CohortePacientes
        public async Task<IActionResult> Index()
        {
            return View(await _context.CohortePacientes.ToListAsync());
        }

        // GET: CohortePacientes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cohortePaciente = await _context.CohortePacientes
                .FirstOrDefaultAsync(m => m.IdCohortePaciente == id);
            if (cohortePaciente == null)
            {
                return NotFound();
            }

            return View(cohortePaciente);
        }

        // GET: CohortePacientes/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: CohortePacientes/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdCohortePaciente,IdPaciente,IdMedico,ColorCohorte,FechaAsignacion,UsuarioAsigna")] CohortePaciente cohortePaciente)
        {
            if (ModelState.IsValid)
            {
                _context.Add(cohortePaciente);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(cohortePaciente);
        }

        // GET: CohortePacientes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cohortePaciente = await _context.CohortePacientes.FindAsync(id);
            if (cohortePaciente == null)
            {
                return NotFound();
            }
            return View(cohortePaciente);
        }

        // POST: CohortePacientes/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdCohortePaciente,IdPaciente,IdMedico,ColorCohorte,FechaAsignacion,UsuarioAsigna")] CohortePaciente cohortePaciente)
        {
            if (id != cohortePaciente.IdCohortePaciente)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(cohortePaciente);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CohortePacienteExists(cohortePaciente.IdCohortePaciente))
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
            return View(cohortePaciente);
        }

        // GET: CohortePacientes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cohortePaciente = await _context.CohortePacientes
                .FirstOrDefaultAsync(m => m.IdCohortePaciente == id);
            if (cohortePaciente == null)
            {
                return NotFound();
            }

            return View(cohortePaciente);
        }

        // POST: CohortePacientes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var cohortePaciente = await _context.CohortePacientes.FindAsync(id);
            if (cohortePaciente != null)
            {
                _context.CohortePacientes.Remove(cohortePaciente);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool CohortePacienteExists(int id)
        {
            return _context.CohortePacientes.Any(e => e.IdCohortePaciente == id);
        }
    }
}
