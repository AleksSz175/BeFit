using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BeFit.Controllers
{
    [Authorize]
    public class PerformedExercisesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public PerformedExercisesController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: PerformedExercises
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var exercises = await _context.PerformedExercises
                .Include(pe => pe.ExerciseType)
                .Include(pe => pe.TrainingSession)
                .Where(pe => pe.TrainingSession != null && pe.TrainingSession.UserId == userId)
                .OrderByDescending(pe => pe.TrainingSession.StartTime)
                .ToListAsync();
            return View(exercises);
        }

        // GET: PerformedExercises/Create
        // Ta metoda odpowiada za WYŚWIETLENIE formularza (Method Not Allowed 405 znika, gdy ta metoda istnieje)
        public IActionResult Create(int? sessionId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            var exerciseTypes = _context.ExerciseTypes.OrderBy(e => e.Name).ToList();
            var userSessions = _context.TrainingSessions
                .Where(ts => ts.UserId == userId)
                .OrderByDescending(ts => ts.StartTime)
                .ToList();

            ViewBag.ExerciseTypeId = new SelectList(exerciseTypes, "Id", "Name");
            // Ustawiamy wybraną sesję, jeśli sessionId zostało przekazane w linku
            ViewBag.TrainingSessionId = new SelectList(userSessions, "Id", "StartTime", sessionId);
            
            return View();
        }

        // POST: PerformedExercises/Create
        // Ta metoda odpowiada za ZAPISANIE danych z formularza
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PerformedExercise model)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Sprawdzenie czy sesja należy do usera
            var session = await _context.TrainingSessions.AsNoTracking()
                .FirstOrDefaultAsync(s => s.Id == model.TrainingSessionId);

            if (session == null || session.UserId != userId)
                return Forbid();

            // POPRAWKA: Usuwamy właściwości nawigacyjne z walidacji, aby formularz nie odświeżał się bez błędu
            ModelState.Remove("TrainingSession");
            ModelState.Remove("ExerciseType");

            if (ModelState.IsValid)
            {
                _context.Add(model);
                await _context.SaveChangesAsync();
                
                // Po sukcesie wracamy do szczegółów sesji
                return RedirectToAction("Details", "TrainingSessions", new { id = model.TrainingSessionId });
            }

            // Jeśli coś poszło nie tak, ładujemy listy ponownie i wyświetlamy błędy
            var exerciseTypes = _context.ExerciseTypes.OrderBy(e => e.Name).ToList();
            var userSessions = _context.TrainingSessions.Where(ts => ts.UserId == userId).ToList();
            ViewBag.ExerciseTypeId = new SelectList(exerciseTypes, "Id", "Name", model.ExerciseTypeId);
            ViewBag.TrainingSessionId = new SelectList(userSessions, "Id", "StartTime", model.TrainingSessionId);

            return View(model);
        }

        // GET: PerformedExercises/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var performedExercise = await _context.PerformedExercises
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (performedExercise == null || performedExercise.TrainingSession.UserId != userId)
            {
                return Forbid();
            }

            ViewBag.ExerciseTypeId = new SelectList(_context.ExerciseTypes, "Id", "Name", performedExercise.ExerciseTypeId);
            ViewBag.TrainingSessionId = new SelectList(_context.TrainingSessions.Where(ts => ts.UserId == userId), "Id", "StartTime", performedExercise.TrainingSessionId);
            
            return View(performedExercise);
        }

        // POST: PerformedExercises/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PerformedExercise model)
        {
            if (id != model.Id) return NotFound();

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var session = await _context.TrainingSessions.FindAsync(model.TrainingSessionId);

            if (session == null || session.UserId != userId) return Forbid();

            // POPRAWKA: Usuwamy nawigacje z walidacji również przy edycji
            ModelState.Remove("TrainingSession");
            ModelState.Remove("ExerciseType");

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(model);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.PerformedExercises.Any(e => e.Id == model.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction("Details", "TrainingSessions", new { id = model.TrainingSessionId });
            }
            
            ViewBag.ExerciseTypeId = new SelectList(_context.ExerciseTypes, "Id", "Name", model.ExerciseTypeId);
            ViewBag.TrainingSessionId = new SelectList(_context.TrainingSessions.Where(ts => ts.UserId == userId), "Id", "StartTime", model.TrainingSessionId);
            return View(model);
        }

        // GET: PerformedExercises/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var performedExercise = await _context.PerformedExercises
                .Include(p => p.ExerciseType)
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (performedExercise == null || performedExercise.TrainingSession.UserId != userId)
                return Forbid();

            return View(performedExercise);
        }

        // POST: PerformedExercises/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var performedExercise = await _context.PerformedExercises
                .Include(p => p.TrainingSession)
                .FirstOrDefaultAsync(p => p.Id == id);
            
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (performedExercise != null && performedExercise.TrainingSession.UserId == userId)
            {
                int sessionId = performedExercise.TrainingSessionId;
                _context.PerformedExercises.Remove(performedExercise);
                await _context.SaveChangesAsync();
                return RedirectToAction("Details", "TrainingSessions", new { id = sessionId });
            }
            
            return RedirectToAction(nameof(Index));
        }
        
        // GET: PerformedExercises/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var performedExercise = await _context.PerformedExercises
                .Include(pe => pe.ExerciseType)
                .Include(pe => pe.TrainingSession)
                .FirstOrDefaultAsync(m => m.Id == id);

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (performedExercise == null || performedExercise.TrainingSession.UserId != userId)
            {
                return Forbid();
            }

            return View(performedExercise);
        }
    }
}