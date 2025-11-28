using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DKowBeFit.Data;
using DKowBeFit.Models;
using System.Security.Claims;
using DKowBeFit.DTOs;

namespace DKowBeFit.Controllers
{
    [Authorize]
    public class SessionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        private string GetUserId()
            => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        public SessionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Sessions
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();
            var sessions = await _context.Session
                .Where(s => s.CreatedById == userId)
                .OrderBy(s => s.StartTime)
                .ToListAsync();

            return View(sessions);
        }

        // GET: Sessions/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetUserId();
            var session = await _context.Session
                .Where(s => s.CreatedById == userId)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null) return NotFound();

            return View(session);
        }

        // GET: Sessions/Create
        public IActionResult Create() => View();

        // POST: Sessions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SessionDTO sessionDTO)
        {
            var session = new Session
            {
                StartTime = sessionDTO.StartTime,
                EndTime = sessionDTO.EndTime,
                CreatedById = GetUserId()
            };

            if (!ModelState.IsValid)
                return View(session);

            _context.Add(session);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Sessions/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetUserId();
            var session = await _context.Session
                .Where(s => s.CreatedById == userId)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null) return NotFound();

            return View(session);
        }

        // POST: Sessions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("StartTime,EndTime")] Session session)
        {
            var userId = GetUserId();

            var sessionDb = await _context.Session
                .Where(s => s.CreatedById == userId)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (sessionDb == null) return NotFound();

            var isValid = ModelState["StartTime"]?.Errors.Count == 0 && 
                         ModelState["EndTime"]?.Errors.Count == 0;

            if (isValid)
            {
                sessionDb.StartTime = session.StartTime;
                sessionDb.EndTime = session.EndTime;

                try
                {
                    await _context.SaveChangesAsync();
                    return RedirectToAction(nameof(Index));
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!await _context.Session.AnyAsync(s => s.Id == id && s.CreatedById == userId))
                        return NotFound();
                    throw;
                }
            }

            return View(sessionDb);
        }

        // GET: Sessions/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetUserId();
            var session = await _context.Session
                .Where(s => s.CreatedById == userId)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (session == null) return NotFound();

            return View(session);
        }

        // POST: Sessions/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = GetUserId();
            var session = await _context.Session
                .Where(s => s.CreatedById == userId)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (session != null)
            {
                _context.Session.Remove(session);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
