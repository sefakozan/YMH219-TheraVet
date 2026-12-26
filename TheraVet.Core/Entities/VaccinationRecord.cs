using System;

namespace TheraVet.Core.Entities
{
    /// <summary>
    /// Hayvana uygulanan aşı işlem kaydı ve gelecekteki tekrar takvim planı
    /// </summary>
    public class VaccinationRecord : BaseEntity
    {
        private decimal _appliedPrice;

        public override string EntityTitle => "Aşı Uygulama Kaydı";

        public int PetId { get; set; }
        public virtual Pet? Pet { get; set; }

        public int VaccineId { get; set; }
        public virtual Vaccine? Vaccine { get; set; }

        public DateTime AdministeredDate { get; set; } = DateTime.Today;
        public DateTime NextDueDate { get; set; } = DateTime.Today.AddDays(365);

        public string? BatchNumber { get; set; }
        public string VeterinarianName { get; set; } = "Vet. Hekim Sefa Kozan";
        public string? Notes { get; set; }

        public decimal AppliedPrice
        {
            get => _appliedPrice;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(AppliedPrice), "Uygulanan ücret negatif olamaz.");
                _appliedPrice = value;
            }
        }

        public int DaysUntilDue => (NextDueDate.Date - DateTime.Today).Days;
        public bool IsOverdue => DateTime.Today > NextDueDate.Date;
        public bool IsApproaching => !IsOverdue && DaysUntilDue <= 21;

        public string ScheduleStatus
        {
            get
            {
                if (IsOverdue) return "Gecikti";
                if (IsApproaching) return "Yaklaşıyor";
                return "Güncel";
            }
        }

        public override string GetSummary()
        {
            return $"{Pet?.Name ?? "-"} • {Vaccine?.Name ?? "-"} • Sonraki Doz: {NextDueDate:dd.MM.yyyy} ({ScheduleStatus})";
        }
    }
}
