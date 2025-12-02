
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BeFit.Models;

namespace BeFit.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<ExerciseType> ExerciseTypes => Set<ExerciseType>();
        public DbSet<TrainingSession> TrainingSessions => Set<TrainingSession>();
        public DbSet<PerformedExercise> PerformedExercises => Set<PerformedExercise>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Prosta walidacja relacji: EndTime > StartTime po stronie bazy (check constraint od EF Core 7/8).
            builder.Entity<TrainingSession>()
                .ToTable(tb => tb.HasCheckConstraint("CK_TrainingSession_End_After_Start", "\"EndTime\" > \"StartTime\""));

            // Indeksy pomocnicze
            builder.Entity<TrainingSession>()
                .HasIndex(ts => ts.UserId);
            builder.Entity<PerformedExercise>()
                .HasIndex(pe => new { pe.TrainingSessionId, pe.ExerciseTypeId });
        }
    }
}
