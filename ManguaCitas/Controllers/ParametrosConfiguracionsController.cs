using ManguaCitas.Data.TrabajoSocial;
using ManguaCitas.Models.TrabajoSocial;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ManguaCitas.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ParametrosConfiguracionsController : Controller
    {
        private readonly TrabajoSocialContext _context;

        public ParametrosConfiguracionsController(TrabajoSocialContext context)
        {
            _context = context;
        }

        // GET: ParametrosConfiguracions
        public async Task<IActionResult> Index()
        {
            return View(await _context.ParametrosConfiguracion.ToListAsync());
        }

        // GET: ParametrosConfiguracions/Details/5
        public async Task<IActionResult> Details(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var parametrosConfiguracion = await _context.ParametrosConfiguracion
                .FirstOrDefaultAsync(m => m.NombreParametro == id);
            if (parametrosConfiguracion == null)
            {
                return NotFound();
            }

            return View(parametrosConfiguracion);
        }

        // GET: ParametrosConfiguracions/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: ParametrosConfiguracions/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NombreParametro,ValorParametro")] ParametrosConfiguracion parametrosConfiguracion)
        {
            if (ModelState.IsValid)
            {
                _context.Add(parametrosConfiguracion);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(parametrosConfiguracion);
        }

        // GET: ParametrosConfiguracions/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var parametrosConfiguracion = await _context.ParametrosConfiguracion.FindAsync(id);
            if (parametrosConfiguracion == null)
            {
                return NotFound();
            }
            return View(parametrosConfiguracion);
        }

        // POST: ParametrosConfiguracions/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("NombreParametro,ValorParametro")] ParametrosConfiguracion parametrosConfiguracion)
        {
            if (id != parametrosConfiguracion.NombreParametro)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(parametrosConfiguracion);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!ParametrosConfiguracionExists(parametrosConfiguracion.NombreParametro))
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
            return View(parametrosConfiguracion);
        }

        // GET: ParametrosConfiguracions/Delete/5
        public async Task<IActionResult> Delete(string id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var parametrosConfiguracion = await _context.ParametrosConfiguracion
                .FirstOrDefaultAsync(m => m.NombreParametro == id);
            if (parametrosConfiguracion == null)
            {
                return NotFound();
            }

            return View(parametrosConfiguracion);
        }

        // POST: ParametrosConfiguracions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var parametrosConfiguracion = await _context.ParametrosConfiguracion.FindAsync(id);
            if (parametrosConfiguracion != null)
            {
                _context.ParametrosConfiguracion.Remove(parametrosConfiguracion);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool ParametrosConfiguracionExists(string id)
        {
            return _context.ParametrosConfiguracion.Any(e => e.NombreParametro == id);
        }
    }
}
