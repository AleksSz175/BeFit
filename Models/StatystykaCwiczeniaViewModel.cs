using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;
using System.Linq;

namespace BeFit.Models
{
    // Model szczegółowej statystyki dla pojedynczego typu ćwiczenia
    public class StatystykaCwiczeniaViewModel
    {
        [Display(Name = "Nazwa Ćwiczenia")]
        public string ExerciseName { get; set; } = string.Empty;

        [Display(Name = "Liczba wykonań (sesji)")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public int Count { get; set; } // Liczba unikalnych sesji, w których to ćwiczenie wystąpiło

        [Display(Name = "Łączna liczba powtórzeń")]
        [DisplayFormat(DataFormatString = "{0:N0}")]
        public int TotalReps { get; set; } // Suma (SeriesCount * RepsCount)

        [Display(Name = "Maksymalne obciążenie (kg)")]
        [DisplayFormat(DataFormatString = "{0:N2} kg")]
        public decimal MaxWeight { get; set; }

        [Display(Name = "Średnie obciążenie (kg)")]
        [DisplayFormat(DataFormatString = "{0:N2} kg")]
        public decimal AverageWeight { get; set; }
    }

    // Główny model widoku statystyk, którego szuka Razor
    public class StatystykiUzytkownikaViewModel
    {
        [Display(Name = "Podsumowanie z ostatnich 4 tygodni")]
        public List<StatystykaCwiczeniaViewModel> StatystykiCwiczen { get; set; } = new List<StatystykaCwiczeniaViewModel>();
        
        [Display(Name = "Okres analizy")]
        public string OkresAnalizy { get; set; } = string.Empty;
    }
}