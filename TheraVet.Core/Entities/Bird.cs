using System;
using TheraVet.Core.Enums;

namespace TheraVet.Core.Entities
{
    /// <summary>
    /// OOP Kalıtım & Polimorfizm: Pet sınıfından türeyen Kuş sınıfı
    /// </summary>
    public class Bird : Pet
    {
        public Bird()
        {
            Species = SpeciesType.Bird;
        }

        public override string EntityTitle => "Kanatlı / Kuş Hastası";
        public double WingSpanCm { get; set; } = 20;

        public override double CalculateDailyCalorieNeed()
        {
            var baseRer = base.CalculateDailyCalorieNeed();
            // Kanatlılarda bazal metabolizma hızı memelilerden daha yüksektir (x2.0)
            return Math.Round(baseRer * 2.0, 1);
        }

        public override string GetCareProfile()
        {
            return "Kanatlı Yüksek Metabolizma Profili (MER x2.0) • Gaga/tırnak kontrolü, A vitamini desteği ve hava akımından korunmuş kafes hijyeni önerilir.";
        }
    }
}
