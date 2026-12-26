using System.Threading.Tasks;

namespace TheraVet.Core.Interfaces
{
    /// <summary>
    /// Yapay Zeka Entegrasyon Arayüzü (Google Gemini API + Akıllı Klinik Kural Motoru)
    /// </summary>
    public interface IAiService
    {
        bool IsLiveApiConfigured { get; }

        Task<string> GenerateClinicalAdviceAsync(
            string petName,
            string petSpecies,
            string breed,
            string ageDisplay,
            double weight,
            double dailyCalories,
            string symptomsOrNotes,
            string vaccinationHistorySummary = "");

        Task<string> GenerateVaccineScheduleAdviceAsync(
            string petName,
            string petSpecies,
            string breed,
            int ageMonths,
            string existingVaccinesSummary = "");
    }
}
