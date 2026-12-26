using System;
using TheraVet.Core.Entities;
using TheraVet.Core.Interfaces;
using TheraVet.DataAccess.Context;
using TheraVet.DataAccess.Repositories;
using TheraVet.DataAccess.Seed;

namespace TheraVet.Business.Services
{
    /// <summary>
    /// Katmanlı Mimari Birim Çalışma Alanı (Facade / Unit-of-Work):
    /// UI katmanının DataAccess/DbContext detaylarına doğrudan bağımlı olmasını önler;
    /// tüm iş servislerini Generic Repository&lt;T&gt; üzerinden sağlar.
    /// </summary>
    public sealed class ClinicWorkspace : IDisposable
    {
        private readonly TheraVetDbContext _context;

        public IRepository<Owner> OwnerRepository { get; }
        public IRepository<Pet> PetRepository { get; }
        public IRepository<Vaccine> VaccineRepository { get; }
        public IRepository<VaccinationRecord> VaccinationRecordRepository { get; }
        public IRepository<Appointment> AppointmentRepository { get; }

        public OwnerService Owners { get; }
        public PetService Pets { get; }
        public VaccinationService Vaccinations { get; }
        public AppointmentService Appointments { get; }
        public DashboardService Dashboard { get; }

        public string DatabasePath => _context.DbPath;

        public ClinicWorkspace()
        {
            _context = new TheraVetDbContext();

            OwnerRepository = new Repository<Owner>(_context);
            PetRepository = new Repository<Pet>(_context);
            VaccineRepository = new Repository<Vaccine>(_context);
            VaccinationRecordRepository = new Repository<VaccinationRecord>(_context);
            AppointmentRepository = new Repository<Appointment>(_context);

            Owners = new OwnerService(OwnerRepository, PetRepository);
            Pets = new PetService(PetRepository);
            Vaccinations = new VaccinationService(VaccineRepository, VaccinationRecordRepository);
            Appointments = new AppointmentService(AppointmentRepository);
            Dashboard = new DashboardService(OwnerRepository, PetRepository, VaccinationRecordRepository, AppointmentRepository);
        }

        public static void EnsureDatabaseSeeded()
        {
            using var context = new TheraVetDbContext();
            DbInitializer.Initialize(context);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
