using System;
using System.Collections.Generic;
using TheraVet.Core.Enums;

namespace TheraVet.Core.Entities
{
    /// <summary>
    /// OOP İlkesi: Kalıtım (Inheritance), Kapsülleme (Encapsulation) ve Çok Biçimlilik (Polymorphism)
    /// Evcil hayvanlar için temel varlık sınıfı.
    /// </summary>
    public class Pet : BaseEntity
    {
        private string _name = string.Empty;
        private double _weight;
        private DateTime _birthDate = DateTime.Today.AddYears(-1);

        public override string EntityTitle => "Evcil Hayvan";

        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Evcil hayvan adı boş bırakılamaz.");
                _name = value.Trim();
            }
        }

        public SpeciesType Species { get; set; } = SpeciesType.Dog;
        public string Breed { get; set; } = string.Empty;
        public GenderType Gender { get; set; } = GenderType.Female;
        public string? MicrochipNumber { get; set; }
        public string? SpecialNotes { get; set; }

        public double Weight
        {
            get => _weight;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(Weight), "Ağırlık 0'dan küçük olamaz.");
                _weight = Math.Round(value, 2);
            }
        }

        public DateTime BirthDate
        {
            get => _birthDate;
            set
            {
                if (value.Date > DateTime.Today)
                    throw new ArgumentOutOfRangeException(nameof(BirthDate), "Doğum tarihi bugünden ileri bir tarih olamaz.");
                _birthDate = value.Date;
            }
        }

        public int AgeInMonths
        {
            get
            {
                int months = ((DateTime.Today.Year - BirthDate.Year) * 12) + DateTime.Today.Month - BirthDate.Month;
                if (DateTime.Today.Day < BirthDate.Day) months--;
                return Math.Max(0, months);
            }
        }

        public int AgeInYears
        {
            get
            {
                var age = DateTime.Today.Year - BirthDate.Year;
                if (BirthDate.Date > DateTime.Today.AddYears(-age)) age--;
                return Math.Max(0, age);
            }
        }

        public string AgeDisplay => AgeInMonths < 12 ? $"{AgeInMonths} Aylık" : $"{AgeInYears} Yaş";

        public int OwnerId { get; set; }
        public virtual Owner? Owner { get; set; }

        public virtual ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
        public virtual ICollection<VaccinationRecord> VaccinationRecords { get; set; } = new List<VaccinationRecord>();

        /// <summary>
        /// OOP Çok Biçimlilik (Polymorphism): Temel Dinlenme Enerji İhtiyacı (RER = 70 * W^0.75).
        /// Alt sınıflarda (Dog, Cat, Bird, ExoticPet) türe özgü metabolik katsayılarla override edilir.
        /// </summary>
        public virtual double CalculateDailyCalorieNeed()
        {
            if (Weight <= 0) return 0;
            return Math.Round(70 * Math.Pow(Weight, 0.75), 1);
        }

        /// <summary>
        /// OOP Çok Biçimlilik (Polymorphism): Türe özgü bakım ve kontrol rehberi.
        /// </summary>
        public virtual string GetCareProfile()
        {
            return "Standart yıllık veteriner kontrolü ve dengeli beslenme önerilir.";
        }

        public override string GetSummary()
        {
            return $"{Name} ({Species.ToTurkish()} - {Breed}), {AgeDisplay}, {Weight:N1} kg • Sahibi: {Owner?.FullName ?? "-"}";
        }
    }
}
