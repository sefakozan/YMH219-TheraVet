using System;
using TheraVet.Core.Enums;

namespace TheraVet.Core.Entities
{
    /// <summary>
    /// OOP Kalıtım & Polimorfizm: Pet sınıfından türeyen Köpek sınıfı
    /// </summary>
    public class Dog : Pet
    {
        public Dog()
        {
            Species = SpeciesType.Dog;
        }

        public override string EntityTitle => "Köpek Hastası";
        public bool IsTrained { get; set; } = false;
        public string? FavoriteToy { get; set; }

        public override double CalculateDailyCalorieNeed()
        {
            var baseRer = base.CalculateDailyCalorieNeed();
            // Yavru köpeklerde büyüme faktörü 2.0, yetişkin köpeklerde 1.6 MER katsayısı
            double factor = AgeInMonths < 12 ? 2.0 : 1.6;
            return Math.Round(baseRer * factor, 1);
        }

        public override string GetCareProfile()
        {
            string training = IsTrained ? "Temel itaat eğitimli" : "Sosyalleşme/eğitim sürecinde";
            return $"Köpek Metabolizma Profili (MER x{(AgeInMonths < 12 ? "2.0" : "1.6")}) • {training}. Yıllık Kuduz + DHPPi Karma + Bronşin ve 3 ayda bir iç/dış parazit koruması önerilir.";
        }
    }
}
