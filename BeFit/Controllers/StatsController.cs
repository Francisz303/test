using System.Security.Claims;
using BeFit.Data;
using BeFit.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;


namespace BeFit.Controllers
{
    [Authorize]
    public class StatsController : Controller
    {
        private ApplicationDbContext _context;
        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }
        private string GetUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;
        }
        public async Task<IActionResult> Index()
        {

            var CurrentDate = DateTime.Now;
            var FourWeekAgoDate = CurrentDate.AddDays(-28);

            var exerciseDbContext = _context.Exercise.Include(c => c.ExerciseType).Include(c => c.TrainingSession).Where(c => c.TrainingSession.EndDate >= FourWeekAgoDate && c.TrainingSession.EndDate <= CurrentDate && c.TrainingSession.CreatedById == GetUserId()).GroupBy(e => e.ExerciseType.Name).Select(g => new FourWeekDataDTO
            {
                ExerciseName = g.Key,

                ExerciseCount = g.Sum(e => e.SeriesCount * e.SeriesRepeatCount)
            });
            
            return View(await exerciseDbContext.ToListAsync());
        }
    }
}
