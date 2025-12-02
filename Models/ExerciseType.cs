using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeFit.Models
{
    // Typ ćwiczenia (np. 'Wyciskanie na ławce', 'Przysiady')
    public class ExerciseType
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Nazwa ćwiczenia jest wymagana.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Nazwa musi mieć od 3 do 100 znaków.")]
        [Display(Name = "Nazwa ćwiczenia", Description = "Unikalna nazwa typu ćwiczenia, np. 'Wyciskanie na ławce'.")]
        public string Name { get; set; } = string.Empty;

        // Pole opcjonalne, dla lepszego opisu (nie wymagane przez projekt, ale często przydatne)
        [StringLength(500, ErrorMessage = "Opis może mieć maksymalnie 500 znaków.")]
        [Display(Name = "Opis", Description = "Krótki opis techniki lub grupy mięśniowej.")]
        public string? Description { get; set; }

        // Wymagana kolekcja do relacji One-to-Many
        public ICollection<PerformedExercise> PerformedExercises { get; set; } = new List<PerformedExercise>();
    }
}