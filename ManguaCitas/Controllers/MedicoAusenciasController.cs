using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Models.TablasGeneradas;

namespace ManguaCitas.Controllers
{
    public class MedicoAusenciasController : Controller
    {
        private readonly TrabajoSocialContext _context;

        public MedicoAusenciasController(TrabajoSocialContext context)
        {
            _context = context;
        }

        // GET: MedicoAusencias
        public async Task<IActionResult> Index()
        {
            var medicoAusencias = await _context.MedicoAusencias
                .Include(m => m.Medico)  // Incluye los datos del médico                
                .OrderByDescending(ma => ma.FechaInicio) // Ordenar por FechaInicio de forma descendente
                .ToListAsync();

            return View(medicoAusencias);
        }

        // GET: MedicoAusencias/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicoAusencia = await _context.MedicoAusencias
                .Include(ma => ma.Medico)  // Cargar la relación con el modelo Medico
                .FirstOrDefaultAsync(m => m.IdAusenciaMedico == id);
            if (medicoAusencia == null)
            {
                return NotFound();
            }

            return View(medicoAusencia);
        }

        // GET: MedicoAusencias/Create
        public IActionResult Create()
        {
            // Obtener la lista de médicos para el dropdown
            ViewBag.Medicos = new SelectList(_context.Medicos, "IdMedico", "Nombre"); // Asegúrate de que 'Medicos' es una tabla de tu modelo

            return View(new MedicoAusencia());
        }

        // POST: MedicoAusencias/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IdAusenciaMedico,IdMedico,TipoAusencia,FechaInicio,FechaFin,Descripcion,Estado")] MedicoAusencia medicoAusencia)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Asignar el usuario que crea desde la sesión
                    var usuarioCrea = HttpContext.User.Identity.Name; // O según cómo manejes el nombre de usuario en la sesión
                    medicoAusencia.UsuarioCrea = usuarioCrea;
                    medicoAusencia.Estado = "Activo"; // Asignar un estado por defecto.

                    // Guardar el registro en la base de datos
                    _context.Add(medicoAusencia);
                    await _context.SaveChangesAsync();

                    // Redirigir a la vista Index después de guardar
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    // Si ocurre un error, agregarlo al ModelState
                    ModelState.AddModelError("", "Hubo un error al guardar los datos. Intente nuevamente.");

                    // Puedes guardar el detalle del error para depuración si lo deseas
                    // Log.Error(ex, "Error al guardar la ausencia del médico");

                    // Volver a cargar la lista de médicos en caso de error
                    ViewBag.Medicos = new SelectList(_context.Medicos, "IdMedico", "Nombre");

                    // Mostrar el formulario con el mensaje de error
                    return View(medicoAusencia);
                }
            }

            // Si el modelo no es válido, volvemos a cargar la lista de médicos
            ViewBag.Medicos = new SelectList(_context.Medicos, "IdMedico", "Nombre");
            return View(medicoAusencia);
        }




        // GET: MedicoAusencias/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            // Obtener el registro MedicoAusencia desde la base de datos
            var medicoAusencia = await _context.MedicoAusencias.FindAsync(id);
            if (medicoAusencia == null)
            {
                return NotFound();
            }

            // Pasar la lista de médicos al ViewBag para que esté disponible en la vista
            ViewBag.Medicos = new SelectList(_context.Medicos, "IdMedico", "Nombre", medicoAusencia.IdMedico);

            return View(medicoAusencia);
        }

        // POST: MedicoAusencias/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IdAusenciaMedico,IdMedico,TipoAusencia,FechaInicio,FechaFin,Descripcion,Estado,UsuarioCrea,FechaCrea")] MedicoAusencia medicoAusencia)
        {
            if (id != medicoAusencia.IdAusenciaMedico)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(medicoAusencia);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!MedicoAusenciaExists(medicoAusencia.IdAusenciaMedico))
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
            // En caso de que el modelo no sea válido, pasar nuevamente la lista de médicos al ViewBag
            ViewBag.Medicos = new SelectList(_context.Medicos, "IdMedico", "Nombre", medicoAusencia.IdMedico);

            return View(medicoAusencia);
        }

        // GET: MedicoAusencias/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var medicoAusencia = await _context.MedicoAusencias
                .Include(ma => ma.Medico)  // Cargar la relación con el modelo Medico
                .FirstOrDefaultAsync(m => m.IdAusenciaMedico == id);
            if (medicoAusencia == null)
            {
                return NotFound();
            }

            return View(medicoAusencia);
        }

        // POST: MedicoAusencias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var medicoAusencia = await _context.MedicoAusencias.FindAsync(id);
            if (medicoAusencia != null)
            {
                _context.MedicoAusencias.Remove(medicoAusencia);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool MedicoAusenciaExists(int id)
        {
            return _context.MedicoAusencias.Any(e => e.IdAusenciaMedico == id);
        }
    }
}
