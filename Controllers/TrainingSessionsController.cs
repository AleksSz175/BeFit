using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BeFit.Controllers
{
    [Authorize]
    public class TrainingSessionsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public TrainingSessionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /TrainingSessions
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var sessions = await _context.TrainingSessions
                .Where(s => s.UserId == userId)
                .OrderByDescending(s => s.StartTime)
                .ToListAsync();

            return View(sessions);
        }

        // GET: /TrainingSessions/Create
        public IActionResult Create() => View();

        // POST: /TrainingSessions/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(TrainingSession model)
        {
            ModelState.Remove("UserId");
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                if (model.EndTime <= model.StartTime)
                {
                    ModelState.AddModelError("EndTime", "Data zakończenia musi być późniejsza niż rozpoczęcia.");
                    return View(model);
                }

                // NAPRAWA BŁĘDU NPGSQL: Konwersja dat na UTC przed zapisem
                model.StartTime = model.StartTime.ToUniversalTime();
                model.EndTime = model.EndTime.ToUniversalTime();

                // Przypisanie użytkownika
                model.UserId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

                _context.Add(model);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: /TrainingSessions/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var session = await _context.TrainingSessions.FindAsync(id);

            if (session == null || session.UserId != userId)
                return Forbid();

            return View(session);
        }

        // POST: /TrainingSessions/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, TrainingSession model)
        {
            if (id != model.Id)
                return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

            // Sprawdzamy właściciela w bazie
            var sessionOwnerId = await _context.TrainingSessions
                .Where(s => s.Id == id)
                .Select(s => s.UserId)
                .FirstOrDefaultAsync();

            if (sessionOwnerId == null || sessionOwnerId != userId)
                return Forbid();

            ModelState.Remove("UserId");
            ModelState.Remove("User");

            if (ModelState.IsValid)
            {
                if (model.EndTime <= model.StartTime)
                {
                    ModelState.AddModelError("EndTime", "Data zakończenia musi być późniejsza niż rozpoczęcia.");
                    return View(model);
                }

                try
                {
                    // NAPRAWA BŁĘDU NPGSQL: Konwersja dat na UTC przed zapisem
                    model.StartTime = model.StartTime.ToUniversalTime();
                    model.EndTime = model.EndTime.ToUniversalTime();

                    // Ustawiamy UserId ręcznie
                    model.UserId = userId;
                    
                    _context.Update(model);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.TrainingSessions.Any(e => e.Id == model.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }

            return View(model);
        }

        // GET: /TrainingSessions/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var session = await _context.TrainingSessions.FindAsync(id);

            // Sprawdzamy, czy sesja istnieje i należy do użytkownika
            if (session == null || session.UserId != userId)
                return Forbid();

            return View(session);
        }

        // POST: /TrainingSessions/Delete/5
        // Dodano ActionName("Delete"), aby obsłużyć żądanie POST na adres .../Delete/5
        [HttpPost, ActionName("Delete")] 
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var session = await _context.TrainingSessions.FindAsync(id);

            // Ponowne sprawdzenie bezpieczeństwa przed usunięciem
            if (session != null && session.UserId == userId)
            {
                _context.TrainingSessions.Remove(session);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }
        
        // GET: /TrainingSessions/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            var session = await _context.TrainingSessions
                .Include(s => s.PerformedExercises)
                .ThenInclude(pe => pe.ExerciseType)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (session == null || session.UserId != userId)
            {
                return Forbid();
            }

            return View(session);
        }
    }
}