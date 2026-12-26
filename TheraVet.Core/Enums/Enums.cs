namespace TheraVet.Core.Enums
{
    public enum SpeciesType
    {
        Dog = 1,
        Cat = 2,
        Bird = 3,
        Exotic = 4
    }

    public enum GenderType
    {
        Female = 1,
        Male = 2
    }

    public enum AppointmentStatus
    {
        Scheduled = 1,
        Completed = 2,
        Cancelled = 3
    }

    public enum ProcedureType
    {
        GeneralExamination = 1,
        Vaccination = 2,
        Surgery = 3,
        Dental = 4,
        PeriodicCheckup = 5,
        Emergency = 6
    }

    public static class EnumDisplayExtensions
    {
        public static string ToTurkish(this SpeciesType species) => species switch
        {
            SpeciesType.Dog => "Köpek",
            SpeciesType.Cat => "Kedi",
            SpeciesType.Bird => "Kuş",
            SpeciesType.Exotic => "Egzotik",
            _ => species.ToString()
        };

        public static string ToTurkish(this GenderType gender) => gender switch
        {
            GenderType.Female => "Dişi",
            GenderType.Male => "Erkek",
            _ => gender.ToString()
        };

        public static string ToTurkish(this AppointmentStatus status) => status switch
        {
            AppointmentStatus.Scheduled => "Planlandı",
            AppointmentStatus.Completed => "Tamamlandı",
            AppointmentStatus.Cancelled => "İptal Edildi",
            _ => status.ToString()
        };

        public static string ToTurkish(this ProcedureType procedure) => procedure switch
        {
            ProcedureType.GeneralExamination => "Genel Muayene",
            ProcedureType.Vaccination => "Aşı Uygulaması",
            ProcedureType.Surgery => "Cerrahi Operasyon",
            ProcedureType.Dental => "Diş ve Ağız Bakımı",
            ProcedureType.PeriodicCheckup => "Periyodik Kontrol",
            ProcedureType.Emergency => "Acil Müdahale",
            _ => procedure.ToString()
        };
    }
}
