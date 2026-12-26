using System;
using TheraVet.Core.Enums;

namespace TheraVet.Core.Entities
{
    /// <summary>
    /// Klinik Randevu ve Muayene Kaydı
    /// </summary>
    public class Appointment : BaseEntity
    {
        private decimal _totalCost;

        public override string EntityTitle => "Muayene & Randevu";

        public int PetId { get; set; }
        public virtual Pet? Pet { get; set; }

        public DateTime AppointmentDate { get; set; } = DateTime.Now;
        public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled;
        public ProcedureType ProcedureType { get; set; } = ProcedureType.GeneralExamination;

        public string VeterinarianName { get; set; } = "Vet. Hekim Sefa Kozan";
        public string ChiefComplaint { get; set; } = string.Empty;
        public string? Diagnosis { get; set; }
        public string? PrescribedTreatment { get; set; }

        public decimal TotalCost
        {
            get => _totalCost;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(TotalCost), "Muayene ücreti negatif olamaz.");
                _totalCost = value;
            }
        }

        public override string GetSummary()
        {
            return $"{AppointmentDate:dd.MM.yyyy HH:mm} • {Pet?.Name ?? "-"} ({ProcedureType.ToTurkish()}) • {Status.ToTurkish()}";
        }
    }
}
