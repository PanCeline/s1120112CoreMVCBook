using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using _411201126CoreMVC.Data;
using _411201126CoreMVC.Models;

namespace _411201126CoreMVC.Controllers
{
    public class SpotController : Controller
    {
        private readonly TourSurveyContext _context;

        public SpotController(TourSurveyContext context)
        {
            _context = context;
        }

        // GET: Spot
        public async Task<IActionResult> Index()
        {
            var tourSurveyContext = _context.Spot.Include(s => s.Recommender);
            return View(await tourSurveyContext.ToListAsync());
        }

        // GET: Spot/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var spot = await _context.Spot
                .Include(s => s.Recommender)
                .FirstOrDefaultAsync(m => m.SpotId == id);
            if (spot == null)
            {
                return NotFound();
            }

            return View(spot);
        }

        // GET: Spot/Create
        public IActionResult Create()
        {
            ViewData["RecommenderId"] = new SelectList(_context.Student, "StudentId", "Email");
            return View();
        }

        // POST: Spot/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("SpotId,Name,Description,Location,CreatedAt,RecommenderId")] Spot spot)
        {
            if (ModelState.IsValid)
            {
                _context.Add(spot);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            ViewData["RecommenderId"] = new SelectList(_context.Student, "StudentId", "Email", spot.RecommenderId);
            return View(spot);
        }

        // GET: Spot/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var spot = await _context.Spot.FindAsync(id);
            if (spot == null)
            {
                return NotFound();
            }
            ViewData["RecommenderId"] = new SelectList(_context.Student, "StudentId", "Email", spot.RecommenderId);
            return View(spot);
        }

        // POST: Spot/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("SpotId,Name,Description,Location,CreatedAt,RecommenderId")] Spot spot)
        {
            if (id != spot.SpotId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(spot);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!SpotExists(spot.SpotId))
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
            ViewData["RecommenderId"] = new SelectList(_context.Student, "StudentId", "Email", spot.RecommenderId);
            return View(spot);
        }

        // GET: Spot/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var spot = await _context.Spot
                .Include(s => s.Recommender)
                .FirstOrDefaultAsync(m => m.SpotId == id);
            if (spot == null)
            {
                return NotFound();
            }

            return View(spot);
        }

        // POST: Spot/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var spot = await _context.Spot.FindAsync(id);
            if (spot != null)
            {
                _context.Spot.Remove(spot);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool SpotExists(int id)
        {
            return _context.Spot.Any(e => e.SpotId == id);
        }
    }
}
