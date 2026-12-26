using System;
using TheraVet.Core.Enums;

namespace TheraVet.Core.Entities
{
    /// <summary>
    /// Aşı Kataloğu / Tanım Varlığı
    /// </summary>
    public class Vaccine : BaseEntity
    {
        private string _name = string.Empty;
        private int _periodDays = 365;
        private decimal _basePrice;

        public override string EntityTitle => "Aşı Tanımı";

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Aşı adı boş bırakılamaz.");
                _name = value.Trim();
            }
        }

        public string Manufacturer { get; set; } = string.Empty;
        public SpeciesType TargetSpecies { get; set; } = SpeciesType.Dog;

        public int PeriodDays
        {
            get => _periodDays;
            set
            {
                if (value <= 0)
                    throw new ArgumentOutOfRangeException(nameof(PeriodDays), "Tekrar periyodu 0'dan büyük olmalıdır.");
                _periodDays = value;
            }
        }

        public decimal BasePrice
        {
            get => _basePrice;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(BasePrice), "Aşı fiyatı negatif olamaz.");
                _basePrice = value;
            }
        }

        public bool IsMandatory { get; set; } = true;
        public string? Description { get; set; }

        public override string GetSummary()
        {
            return $"{Name} ({TargetSpecies.ToTurkish()}) • {BasePrice:C2} • Periyot: {PeriodDays} gün";
        }
    }
}
