using System;
using System.Linq;
using TheraVet.Core.Entities;
using TheraVet.Core.Enums;
using TheraVet.DataAccess.Context;

namespace TheraVet.DataAccess.Seed
{
    /// <summary>
    /// SQLite veritabanını otomatik oluşturan ve gerçekçi klinik verileriyle tohumlayan sınıf.
    /// </summary>
    public static class DbInitializer
    {
        public static void Initialize(TheraVetDbContext context)
        {
            context.Database.EnsureCreated();

            // Şema güncelliğini doğrula; eski şema varsa temiz oluştur
            try
            {
                _ = context.VaccinationRecords.Select(v => v.VeterinarianName).FirstOrDefault();
                _ = context.Birds.Select(b => b.WingSpanCm).FirstOrDefault();
            }
            catch
            {
                context.Database.EnsureDeleted();
                context.Database.EnsureCreated();
            }

            if (context.Owners.Any())
            {
                return;
            }

            // 1. Hasta Sahipleri (Owners)
            var owner1 = new Owner
            {
                FirstName = "Mehmet",
                LastName = "Öztürk",
                Phone = "0532 555 12 34",
                Email = "mehmet.ozturk@ornek.com",
                Address = "Kadıköy, İstanbul",
                Notes = "Düzenli yıllık check-up müşterisi"
            };
            var owner2 = new Owner
            {
                FirstName = "Zeynep",
                LastName = "Demir",
                Phone = "0544 222 98 76",
                Email = "zeynep.demir@ornek.com",
                Address = "Beşiktaş, İstanbul",
                Notes = "SMS ile aşı hatırlatması tercih ediyor"
            };
            var owner3 = new Owner
            {
                FirstName = "Can",
                LastName = "Kaya",
                Phone = "0555 777 44 11",
                Email = "can.kaya@ornek.com",
                Address = "Çankaya, Ankara"
            };
            var owner4 = new Owner
            {
                FirstName = "Elif",
                LastName = "Yılmaz",
                Phone = "0530 918 45 20",
                Email = "elif.yilmaz@ornek.com",
                Address = "Nilüfer, Bursa"
            };
            var owner5 = new Owner
            {
                FirstName = "Burak",
                LastName = "Arslan",
                Phone = "0505 642 31 89",
                Email = "burak.arslan@ornek.com",
                Address = "Karşıyaka, İzmir"
            };

            context.Owners.AddRange(owner1, owner2, owner3, owner4, owner5);
            context.SaveChanges();

            // 2. Evcil Hayvanlar (Dog, Cat, Bird, ExoticPet - Kalıtım & Polimorfizm)
            var dog1 = new Dog
            {
                Name = "Pasha",
                Breed = "Golden Retriever",
                Gender = GenderType.Male,
                BirthDate = DateTime.Today.AddYears(-3).AddMonths(-2),
                Weight = 29.4,
                MicrochipNumber = "900215001234561",
                OwnerId = owner1.Id,
                IsTrained = true,
                FavoriteToy = "Tenis Topu",
                SpecialNotes = "Tavuk proteinine karşı hafif hassasiyet"
            };

            var dog2 = new Dog
            {
                Name = "Ares",
                Breed = "Alman Çoban Köpeği",
                Gender = GenderType.Male,
                BirthDate = DateTime.Today.AddYears(-4),
                Weight = 34.0,
                MicrochipNumber = "900215001234562",
                OwnerId = owner4.Id,
                IsTrained = true,
                FavoriteToy = "Diş İpi"
            };

            var cat1 = new Cat
            {
                Name = "Duman",
                Breed = "British Shorthair",
                Gender = GenderType.Male,
                BirthDate = DateTime.Today.AddYears(-2).AddMonths(-4),
                Weight = 4.9,
                MicrochipNumber = "900215001234563",
                OwnerId = owner2.Id,
                IsIndoor = true,
                IsSterilized = true,
                SpecialNotes = "Kısırlaştırılmış kedi maması kullanıyor"
            };

            var cat2 = new Cat
            {
                Name = "Mia",
                Breed = "Tekir",
                Gender = GenderType.Female,
                BirthDate = DateTime.Today.AddMonths(-9),
                Weight = 3.1,
                MicrochipNumber = "900215001234564",
                OwnerId = owner3.Id,
                IsIndoor = true,
                IsSterilized = false
            };

            var bird1 = new Bird
            {
                Name = "Limon",
                Breed = "Sultan Papağanı",
                Gender = GenderType.Male,
                BirthDate = DateTime.Today.AddYears(-1).AddMonths(-6),
                Weight = 0.11,
                MicrochipNumber = "RING-TR-4421",
                OwnerId = owner5.Id,
                WingSpanCm = 32
            };

            var exotic1 = new ExoticPet
            {
                Name = "Tarçın",
                Breed = "Hollanda Lop Tavşanı",
                Gender = GenderType.Female,
                BirthDate = DateTime.Today.AddYears(-1).AddMonths(-2),
                Weight = 1.85,
                MicrochipNumber = "900215001234566",
                OwnerId = owner4.Id,
                HabitatType = "Geniş İç Mekan Kafesi"
            };

            context.Pets.AddRange(dog1, dog2, cat1, cat2, bird1, exotic1);
            context.SaveChanges();

            // 3. Aşı Kataloğu (Vaccines)
            var vKuduzKopek = new Vaccine
            {
                Name = "Rabisin (Kuduz Aşısı)",
                Manufacturer = "Boehringer Ingelheim",
                TargetSpecies = SpeciesType.Dog,
                PeriodDays = 365,
                BasePrice = 750.00m,
                IsMandatory = true,
                Description = "Yıllık yasal zorunlu tek doz kuduz profilaksisi"
            };
            var vKarmaKopek = new Vaccine
            {
                Name = "Nobivac DHPPi-L4 (Köpek Karma)",
                Manufacturer = "MSD Animal Health",
                TargetSpecies = SpeciesType.Dog,
                PeriodDays = 365,
                BasePrice = 950.00m,
                IsMandatory = true,
                Description = "Distemper, Parvovirüs, Hepatit, Parainfluenza ve Leptospiroz koruması"
            };
            var vBronsin = new Vaccine
            {
                Name = "Bronchicine CAe (Bronşin)",
                Manufacturer = "Zoetis",
                TargetSpecies = SpeciesType.Dog,
                PeriodDays = 365,
                BasePrice = 820.00m,
                IsMandatory = false,
                Description = "Bordetella bronchiseptica (Kennel Cough) solunum yolu koruması"
            };
            var vKarmaKedi = new Vaccine
            {
                Name = "Purevax RCP (Kedi Karma)",
                Manufacturer = "Boehringer Ingelheim",
                TargetSpecies = SpeciesType.Cat,
                PeriodDays = 365,
                BasePrice = 880.00m,
                IsMandatory = true,
                Description = "Feline Rhinotracheitis, Calicivirus ve Panleukopenia koruması"
            };
            var vLosemiKedi = new Vaccine
            {
                Name = "Purevax FeLV (Kedi Lösemi)",
                Manufacturer = "Boehringer Ingelheim",
                TargetSpecies = SpeciesType.Cat,
                PeriodDays = 365,
                BasePrice = 920.00m,
                IsMandatory = false,
                Description = "Feline Leukemia Virus (FeLV) koruyucu aşısı"
            };
            var vParazit = new Vaccine
            {
                Name = "Broadline / NexGard İç-Dış Parazit",
                Manufacturer = "Boehringer Ingelheim",
                TargetSpecies = SpeciesType.Cat,
                PeriodDays = 90,
                BasePrice = 600.00m,
                IsMandatory = true,
                Description = "3 aylık periyodik iç ve dış parazit koruma uygulaması"
            };

            context.Vaccines.AddRange(vKuduzKopek, vKarmaKopek, vBronsin, vKarmaKedi, vLosemiKedi, vParazit);
            context.SaveChanges();

            // 4. Uygulanan Aşı Kayıtları (Gecikmiş, Yaklaşan ve Güncel örnekler)
            context.VaccinationRecords.AddRange(
                new VaccinationRecord
                {
                    PetId = dog1.Id,
                    VaccineId = vKarmaKopek.Id,
                    AdministeredDate = DateTime.Today.AddMonths(-8),
                    NextDueDate = DateTime.Today.AddMonths(4),
                    AppliedPrice = 950.00m,
                    BatchNumber = "NV-2026-A41",
                    VeterinarianName = "Vet. Hekim Sefa Kozan",
                    Notes = "Genel muayene normal, alerjik reaksiyon gözlenmedi."
                },
                new VaccinationRecord
                {
                    PetId = dog1.Id,
                    VaccineId = vKuduzKopek.Id,
                    AdministeredDate = DateTime.Today.AddDays(-355),
                    NextDueDate = DateTime.Today.AddDays(10), // Yaklaşıyor!
                    AppliedPrice = 750.00m,
                    BatchNumber = "RB-2026-K12",
                    VeterinarianName = "Vet. Hekim Sefa Kozan",
                    Notes = "Yıllık kuduz rapel dozu 10 gün içinde yapılmalı."
                },
                new VaccinationRecord
                {
                    PetId = dog2.Id,
                    VaccineId = vBronsin.Id,
                    AdministeredDate = DateTime.Today.AddDays(-378),
                    NextDueDate = DateTime.Today.AddDays(-13), // Gecikti!
                    AppliedPrice = 820.00m,
                    BatchNumber = "BR-2025-Z09",
                    VeterinarianName = "Vet. Hekim Selin Aksoy",
                    Notes = "Hasta sahibine gecikme hatırlatması iletilecek."
                },
                new VaccinationRecord
                {
                    PetId = cat1.Id,
                    VaccineId = vKarmaKedi.Id,
                    AdministeredDate = DateTime.Today.AddDays(-359),
                    NextDueDate = DateTime.Today.AddDays(6), // Yaklaşıyor!
                    AppliedPrice = 880.00m,
                    BatchNumber = "PV-2026-C18",
                    VeterinarianName = "Vet. Hekim Sefa Kozan",
                    Notes = "Yıllık karma tekrar dozu yaklaşıyor."
                },
                new VaccinationRecord
                {
                    PetId = cat1.Id,
                    VaccineId = vParazit.Id,
                    AdministeredDate = DateTime.Today.AddDays(-98),
                    NextDueDate = DateTime.Today.AddDays(-8), // Gecikti!
                    AppliedPrice = 600.00m,
                    BatchNumber = "BL-2026-P77",
                    VeterinarianName = "Vet. Hekim Sefa Kozan",
                    Notes = "3 aylık parazit damla süresi doldu."
                },
                new VaccinationRecord
                {
                    PetId = cat2.Id,
                    VaccineId = vLosemiKedi.Id,
                    AdministeredDate = DateTime.Today.AddMonths(-2),
                    NextDueDate = DateTime.Today.AddMonths(10),
                    AppliedPrice = 920.00m,
                    BatchNumber = "FL-2026-L05",
                    VeterinarianName = "Vet. Hekim Selin Aksoy",
                    Notes = "FeLV testi negatif sonrası 1. yıl koruma tamamlandı."
                }
            );

            // 5. Randevu & Muayene Kayıtları (Appointments)
            context.Appointments.AddRange(
                new Appointment
                {
                    PetId = dog1.Id,
                    AppointmentDate = DateTime.Today.AddDays(-12).AddHours(11),
                    Status = AppointmentStatus.Completed,
                    ProcedureType = ProcedureType.GeneralExamination,
                    VeterinarianName = "Vet. Hekim Sefa Kozan",
                    ChiefComplaint = "Hafif iştahsızlık ve mevsimsel tüy dökümü",
                    Diagnosis = "Mevsimsel tüy değişimi ve hafif gastrit hassasiyeti",
                    PrescribedTreatment = "Omega-3 somon yağı ve 7 gün probiyotik takviyesi reçete edildi.",
                    TotalCost = 1350.00m
                },
                new Appointment
                {
                    PetId = cat1.Id,
                    AppointmentDate = DateTime.Today.AddDays(-5).AddHours(14),
                    Status = AppointmentStatus.Completed,
                    ProcedureType = ProcedureType.Dental,
                    VeterinarianName = "Vet. Hekim Selin Aksoy",
                    ChiefComplaint = "Ağız kokusu ve diş taşı birikimi",
                    Diagnosis = "Hafif periodontal plak oluşumu",
                    PrescribedTreatment = "Ultrasonik diş taşı temizliği (detartraj) ve antiseptik jel uygulandı.",
                    TotalCost = 2400.00m
                },
                new Appointment
                {
                    PetId = bird1.Id,
                    AppointmentDate = DateTime.Today.AddDays(-2).AddHours(16),
                    Status = AppointmentStatus.Completed,
                    ProcedureType = ProcedureType.PeriodicCheckup,
                    VeterinarianName = "Vet. Hekim Sefa Kozan",
                    ChiefComplaint = "Gaga uzaması ve tüy parlaklığı kontrolü",
                    Diagnosis = "Fizyolojik gaga uzaması, solunum sesleri doğal",
                    PrescribedTreatment = "Gaga/tırnak törpüleme ve multivitamin damla önerildi.",
                    TotalCost = 850.00m
                },
                new Appointment
                {
                    PetId = cat2.Id,
                    AppointmentDate = DateTime.Today.AddHours(15).AddMinutes(30),
                    Status = AppointmentStatus.Scheduled,
                    ProcedureType = ProcedureType.Surgery,
                    VeterinarianName = "Vet. Hekim Sefa Kozan",
                    ChiefComplaint = "Kısırlaştırma (Ovariohisterektomi) operasyonu ön hazırlık",
                    TotalCost = 3800.00m
                },
                new Appointment
                {
                    PetId = dog2.Id,
                    AppointmentDate = DateTime.Today.AddDays(1).AddHours(10).AddMinutes(30),
                    Status = AppointmentStatus.Scheduled,
                    ProcedureType = ProcedureType.Vaccination,
                    VeterinarianName = "Vet. Hekim Selin Aksoy",
                    ChiefComplaint = "Geciken Bronşin aşısı rapel uygulaması ve genel kontrol",
                    TotalCost = 820.00m
                },
                new Appointment
                {
                    PetId = exotic1.Id,
                    AppointmentDate = DateTime.Today.AddDays(3).AddHours(13),
                    Status = AppointmentStatus.Scheduled,
                    ProcedureType = ProcedureType.PeriodicCheckup,
                    VeterinarianName = "Vet. Hekim Sefa Kozan",
                    ChiefComplaint = "Kesici diş kontrolü ve sindirim sistemi muayenesi",
                    TotalCost = 1100.00m
                }
            );

            context.SaveChanges();
        }
    }
}
