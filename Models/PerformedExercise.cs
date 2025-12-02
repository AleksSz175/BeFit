using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeFit.Models
{
    public class PerformedExercise
    {
        [Key]
        public int Id { get; set; }

        // Relacje
        [Display(Name = "Sesja treningowa")]
        public int TrainingSessionId { get; set; }
        public TrainingSession TrainingSession { get; set; } = null!;

        [Display(Name = "Typ ćwiczenia")]
        public int ExerciseTypeId { get; set; }
        public ExerciseType ExerciseType { get; set; } = null!;

        [Required(ErrorMessage = "Wymagana jest liczba serii.")]
        [Range(1, 100, ErrorMessage = "Liczba serii musi być między 1 a 100.")]
        [Display(Name = "Liczba serii", Description = "Ilość wykonanych serii.")]
        public int SeriesCount { get; set; }

        [Required(ErrorMessage = "Wymagana jest liczba powtórzeń.")]
        [Range(1, 50, ErrorMessage = "Liczba powtórzeń musi być między 1 a 50.")]
        [Display(Name = "Liczba powtórzeń", Description = "Ilość powtórzeń w każdej serii.")]
        public int RepsCount { get; set; }

        [Required(ErrorMessage = "Wymagane jest obciążenie.")]
        [Range(0.0, 500.0, ErrorMessage = "Obciążenie musi być między 0.0 a 500.0 kg.")]
        [Display(Name = "Obciążenie (kg)", Description = "Użyte obciążenie w kilogramach.")]
        [Column(TypeName = "decimal(5,2)")] // Precyzja dla bazy danych
        public decimal Weight { get; set; }
    }
}