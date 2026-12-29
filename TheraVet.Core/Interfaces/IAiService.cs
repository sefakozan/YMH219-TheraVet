using System.Threading.Tasks;

namespace TheraVet.Core.Interfaces
{
    public sealed record AiAdviceResult(string Text, string? GeminiModel, string? LocalReason);

    /// <summary>
    /// Yapay Zeka Entegrasyon Arayüzü (Google Gemini API + Akıllı Klinik Kural Motoru)
    /// </summary>
    public interface IAiService
    {
        bool IsLiveApiConfigured { get; }

        Task<AiAdviceResult> GenerateClinicalAdviceAsync(
            string petName,
            string petSpecies,
            string breed,
            string ageDisplay,
            double weight,
            double dailyCalories,
            string symptomsOrNotes,
            string vaccinationHistorySummary = "");

        Task<AiAdviceResult> GenerateVaccineScheduleAdviceAsync(
            string petName,
            string petSpecies,
            string breed,
            int ageMonths,
            string existingVaccinesSummary = "");
    }
}
