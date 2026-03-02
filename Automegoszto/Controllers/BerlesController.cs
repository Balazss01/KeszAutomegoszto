using Automegoszto.Data;
using Automegoszto.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Automegoszto.Controllers
{
    [Authorize]
    public class BerlesController : Controller
    {
        private readonly AutomegosztoContext _context;

        public BerlesController(AutomegosztoContext context)
        {
            _context = context;
        }

        // GET: Berles
        [AllowAnonymous]
        public async Task<IActionResult> Index(DateTime? datum, decimal? tav)
        {
            var berlesek = _context.Berlesek.Include(n => n.Auto).AsQueryable();
            if (datum.HasValue)
            {
                berlesek = berlesek
                .Where(n => n.Datum == datum);
                ViewData["AktualisDatumSzuro"] = datum.Value.ToString("yyyy-MM-dd");
            }
            if (tav != null && tav > 0)
            {
                berlesek = berlesek
                .Where(b => b.Tav == tav);
                ViewData["AktualisTavSzuro"] = tav;
            }
          
            return View(await berlesek.ToListAsync());
        }

        // GET: Berles/Details/5
        [AllowAnonymous]
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var berles = await _context.Berlesek
                .Include(b => b.Auto)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (berles == null)
            {
                return NotFound();
            }

            return View(berles);
        }

        // GET: Berles/Create
        [Authorize(Roles = "User,Admin")]
        public IActionResult Create()
        {
            ViewData["AutoID"] = new SelectList(_context.Autok, "ID", "Meghajtas");
            return View();
        }

        // POST: Berles/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Create([Bind("ID,AutoID,Datum,Tol,Ig,Tav")] Berles berles)
        {
            if (ModelState.IsValid)
            {
                _context.Add(berles);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["AutoID"] = new SelectList(_context.Autok, "ID", "Meghajtas", berles.AutoID);
            return View(berles);
        }

        // GET: Berles/Edit/5
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var berles = await _context.Berlesek.FindAsync(id);
            if (berles == null)
            {
                return NotFound();
            }
            ViewData["AutoID"] = new SelectList(_context.Autok, "ID", "Meghajtas", berles.AutoID);
            return View(berles);
        }

        // POST: Berles/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "User,Admin")]
        public async Task<IActionResult> Edit(int id, [Bind("ID,AutoID,Datum,Tol,Ig,Tav")] Berles berles)
        {
            if (id != berles.ID)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(berles);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BerlesExists(berles.ID))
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
            ViewData["AutoID"] = new SelectList(_context.Autok, "ID", "Meghajtas", berles.AutoID);
            return View(berles);
        }

        // GET: Berles/Delete/5
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var berles = await _context.Berlesek
                .Include(b => b.Auto)
                .FirstOrDefaultAsync(m => m.ID == id);
            if (berles == null)
            {
                return NotFound();
            }

            return View(berles);
        }

        // POST: Berles/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var berles = await _context.Berlesek.FindAsync(id);
            if (berles != null)
            {
                _context.Berlesek.Remove(berles);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BerlesExists(int id)
        {
            return _context.Berlesek.Any(e => e.ID == id);
        }
    }
}
