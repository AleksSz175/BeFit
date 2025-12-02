using BeFit.Data;
using BeFit.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Linq; // Wymagane dla LINQ
using System.Threading.Tasks; // Wymagane dla Task<IActionResult>

namespace BeFit.Controllers
{
    // Dostęp tylko dla zalogowanych użytkowników
    [Authorize]
    public class StatsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StatsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Stats
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            
            // Definicja okresu: 4 tygodnie (28 dni) wstecz
            var startDate = DateTime.UtcNow.AddDays(-28);
            var endDate = DateTime.UtcNow;

            // Krok 1: Pobranie i filtrowanie wszystkich wykonanych ćwiczeń z sesji użytkownika
            // w wymaganym okresie.
            var relevantExercises = _context.PerformedExercises
                .Include(pe => pe.TrainingSession)
                .Include(pe => pe.ExerciseType)
                // WAŻNY FILTR: tylko sesje aktualnego użytkownika i tylko z ostatnich 4 tygodni
                .Where(pe => pe.TrainingSession.UserId == userId && pe.TrainingSession.StartTime >= startDate)
                .AsEnumerable(); 

            // Krok 2: Grupujemy dane według typu ćwiczenia (ExerciseTypeId)
            var stats = relevantExercises
                .GroupBy(pe => pe.ExerciseTypeId)
                .Select(g => new StatystykaCwiczeniaViewModel
                {
                    // 1. Nazwa Ćwiczenia (grupujemy, więc bierzemy pierwszą z grupy)
                    ExerciseName = g.First().ExerciseType.Name, 
                    
                    // 2. Liczba wykonań (unikalne sesje)
                    Count = g.Select(pe => pe.TrainingSessionId).Distinct().Count(), 

                    // 3. Łączna liczba powtórzeń (SeriesCount * RepsCount)
                    TotalReps = g.Sum(pe => pe.SeriesCount * pe.RepsCount), 

                    // 4. Maksymalne obciążenie
                    MaxWeight = g.Max(pe => pe.Weight), 
                    
                    // 5. Średnie obciążenie
                    AverageWeight = g.Average(pe => pe.Weight)
                })
                .OrderByDescending(s => s.TotalReps)
                .ToList();

            // Krok 3: Tworzenie głównego ViewModelu
            var viewModel = new StatystykiUzytkownikaViewModel
            {
                StatystykiCwiczen = stats,
                OkresAnalizy = $"Dane od {startDate.ToShortDateString()} do {endDate.ToShortDateString()}"
            };

            return View(viewModel);
        }
    }
}