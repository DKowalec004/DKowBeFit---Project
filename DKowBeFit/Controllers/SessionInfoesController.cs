using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DKowBeFit.Data;
using DKowBeFit.Models;
using System.Security.Claims;
using DKowBeFit.DTOs;

namespace DKowBeFit.Controllers
{
    [Authorize]
    public class SessionInfoesController : Controller
    {
        private readonly ApplicationDbContext _context;

        private string GetUserId()
            => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        public SessionInfoesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: SessionInfoes
        public async Task<IActionResult> Index()
        {
            var userId = GetUserId();

            var items = await _context.SessionInfo
                .Where(s => s.CreatedById == userId)
                .Include(s => s.Exercise)
                .Include(s => s.Session)
                .OrderBy(s => s.Session != null ? s.Session.StartTime : DateTime.MaxValue)
                .ToListAsync();

            return View(items);
        }

        // GET: SessionInfoes/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetUserId();

            var sessionInfo = await _context.SessionInfo
                .Where(s => s.CreatedById == userId)
                .Include(s => s.Exercise)
                .Include(s => s.Session)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (sessionInfo == null) return NotFound();

            return View(sessionInfo);
        }

        // GET: SessionInfoes/Create
        public IActionResult Create()
        {
            var userId = GetUserId();

            ViewData["ExerciseId"] = new SelectList(
                _context.Exercise,
                "Id", "Name"
            );

            ViewData["SessionId"] = new SelectList(
                _context.Session.Where(s => s.CreatedById == userId).OrderBy(s => s.StartTime),
                "Id", "StartTime"
            );

            return View();
        }

        // POST: SessionInfoes/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(SessionInfoDTO dto)
        {
            var userId = GetUserId();

            bool exerciseExists = await _context.Exercise
                .AnyAsync(e => e.Id == dto.ExerciseId);

            // Weryfikacja czy sesja należy do użytkownika
            bool ownsSession = await _context.Session
                .AnyAsync(s => s.Id == dto.SessionId && s.CreatedById == userId);

            if (!exerciseExists || !ownsSession)
                return Unauthorized();

            var sessionInfo = new SessionInfo
            {
                ExerciseId = dto.ExerciseId,
                SessionId = dto.SessionId,
                Weight = dto.Weight,
                SeriesNum = dto.SeriesNum,
                Repeats = dto.Repeats,
                CreatedById = userId
            };

            if (!ModelState.IsValid)
                return View(sessionInfo);

            _context.Add(sessionInfo);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: SessionInfoes/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetUserId();

            var sessionInfo = await _context.SessionInfo
                .Where(s => s.CreatedById == userId)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sessionInfo == null) return NotFound();

            // Exercise nadal BEZ filtrowania
            ViewData["ExerciseId"] = new SelectList(
                _context.Exercise,
                "Id", "Name", sessionInfo.ExerciseId
            );

            ViewData["SessionId"] = new SelectList(
                _context.Session.Where(s => s.CreatedById == userId).OrderBy(s => s.StartTime),
                "Id", "StartTime", sessionInfo.SessionId
            );

            return View(sessionInfo);
        }

        // POST: SessionInfoes/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, SessionInfo sessionInfo)
        {
            var userId = GetUserId();

            var dbItem = await _context.SessionInfo
                .Where(s => s.CreatedById == userId)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (dbItem == null) return NotFound();

            dbItem.Weight = sessionInfo.Weight;
            dbItem.SeriesNum = sessionInfo.SeriesNum;
            dbItem.Repeats = sessionInfo.Repeats;

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: SessionInfoes/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var userId = GetUserId();

            var sessionInfo = await _context.SessionInfo
                .Where(s => s.CreatedById == userId)
                .Include(s => s.Exercise)
                .Include(s => s.Session)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sessionInfo == null) return NotFound();

            return View(sessionInfo);
        }

        // POST: SessionInfoes/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = GetUserId();

            var sessionInfo = await _context.SessionInfo
                .Where(s => s.CreatedById == userId)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (sessionInfo != null)
            {
                _context.SessionInfo.Remove(sessionInfo);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
