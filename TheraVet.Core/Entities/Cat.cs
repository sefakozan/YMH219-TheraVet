using System;
using TheraVet.Core.Enums;

namespace TheraVet.Core.Entities
{
    /// <summary>
    /// OOP Kalıtım & Polimorfizm: Pet sınıfından türeyen Kedi sınıfı
    /// </summary>
    public class Cat : Pet
    {
        public Cat()
        {
            Species = SpeciesType.Cat;
        }

        public override string EntityTitle => "Kedi Hastası";
        public bool IsIndoor { get; set; } = true;
        public bool IsSterilized { get; set; } = false;

        public override double CalculateDailyCalorieNeed()
        {
            var baseRer = base.CalculateDailyCalorieNeed();
            double factor = AgeInMonths < 12 ? 2.2 : (IsSterilized ? 1.2 : 1.4);
            return Math.Round(baseRer * factor, 1);
        }

        public override string GetCareProfile()
        {
            string status = IsSterilized ? "Kısırlaştırılmış (Obezite/üriner diyet kontrolü)" : "Kısırlaştırılmamış";
            string living = IsIndoor ? "Ev kedisi" : "Dış ortam temaslı";
            return $"Kedi Metabolizma Profili ({status}, {living}) • Yıllık RCP Karma + Lösemi + Kuduz takibi ve taze su tüketimi izlemi önerilir.";
        }
    }
}
