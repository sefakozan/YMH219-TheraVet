using System;
using TheraVet.Core.Enums;

namespace TheraVet.Core.Entities
{
    /// <summary>
    /// OOP Kalıtım & Polimorfizm: Pet sınıfından türeyen Egzotik Hayvan sınıfı
    /// </summary>
    public class ExoticPet : Pet
    {
        public ExoticPet()
        {
            Species = SpeciesType.Exotic;
        }

        public override string EntityTitle => "Egzotik Hasta";
        public string HabitatType { get; set; } = "Teraryum / Özel Kafes";

        public override double CalculateDailyCalorieNeed()
        {
            var baseRer = base.CalculateDailyCalorieNeed();
            return Math.Round(baseRer * 1.15, 1);
        }

        public override string GetCareProfile()
        {
            return $"Egzotik Bakım Profili ({HabitatType}) • Nem, ortam sıcaklığı, kalsiyum/UVB dengesi ve 6 ayda bir dışkı/parazit muayenesi önerilir.";
        }
    }
}
