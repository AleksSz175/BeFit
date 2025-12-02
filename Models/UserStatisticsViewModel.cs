namespace BeFit.Models
{
    public class UserStatisticsViewModel
    {
        public string ExerciseName { get; set; } = string.Empty;
        public int ExecutionCount { get; set; } // Ile razy wykonywano
        public int TotalReps { get; set; }      // Suma powtórzeń (serie * powtórzenia)
        public double AvgWeight { get; set; }   // Średnie obciążenie
        public int MaxWeight { get; set; }      // Maksymalne obciążenie
    }
}