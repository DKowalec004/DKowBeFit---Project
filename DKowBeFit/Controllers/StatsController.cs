using System;
using System.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DKowBeFit.Data;
using System.Security.Claims;

namespace DKowBeFit.Controllers
{
    [Authorize]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        private string GetUserId()
            => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        public ActionResult Index()
        {
            var userId = GetUserId();
            DateTime fourWeeks = DateTime.Now.AddDays(-28);

            var stats = _context.SessionInfo
                .Where(si => si.CreatedById == userId)
                .Where(si => si.Session.StartTime >= fourWeeks)
                .GroupBy(si => si.Exercise.Name)
                .Select(g => new
                {
                    ExerciseName = g.Key,
                    TimesPerformed = g.Select(x => x.SessionId).Distinct().Count(),
                    TotalReps = g.Sum(x => x.Repeats * x.SeriesNum),
                    AverageWeight = g.Average(x => x.Weight),
                    MaxWeight = g.Max(x => x.Weight),
                })
                .ToList();

            ViewBag.Stats = stats;
            return View();
        }
    }
}
