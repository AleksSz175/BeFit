using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BeFit.Models
{
    public class TrainingSession
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Data rozpoczęcia jest wymagana.")]
        [Display(Name = "Rozpoczęcie sesji")]
        public DateTime StartTime { get; set; }

        [Required(ErrorMessage = "Data zakończenia jest wymagana.")]
        [Display(Name = "Zakończenie sesji")]
        public DateTime EndTime { get; set; }

        // Wymagana relacja z użytkownikiem
        [ForeignKey("User")]
        public string UserId { get; set; } = string.Empty;
        public IdentityUser User { get; set; } = null!;

        // Kolekcja dla relacji One-to-Many
        public ICollection<PerformedExercise> PerformedExercises { get; set; } = new List<PerformedExercise>();
    }
}