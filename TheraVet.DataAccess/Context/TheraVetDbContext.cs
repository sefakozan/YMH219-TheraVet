using System;
using System.IO;
using Microsoft.EntityFrameworkCore;
using TheraVet.Core.Entities;

namespace TheraVet.DataAccess.Context
{
    /// <summary>
    /// Entity Framework Core SQLite Veritabanı Bağlamı (DbContext)
    /// Microsoft Access HARİÇ kuralına uygun, 5 ilişkili tablolu ilişkisel tasarım.
    /// </summary>
    public class TheraVetDbContext : DbContext
    {
        public DbSet<Owner> Owners => Set<Owner>();
        public DbSet<Pet> Pets => Set<Pet>();
        public DbSet<Dog> Dogs => Set<Dog>();
        public DbSet<Cat> Cats => Set<Cat>();
        public DbSet<Bird> Birds => Set<Bird>();
        public DbSet<ExoticPet> ExoticPets => Set<ExoticPet>();
        public DbSet<Vaccine> Vaccines => Set<Vaccine>();
        public DbSet<VaccinationRecord> VaccinationRecords => Set<VaccinationRecord>();
        public DbSet<Appointment> Appointments => Set<Appointment>();

        public string DbPath { get; }

        public TheraVetDbContext()
        {
            var folder = AppDomain.CurrentDomain.BaseDirectory;
            DbPath = Path.Combine(folder, "theravet.db");
        }

        public TheraVetDbContext(DbContextOptions<TheraVetDbContext> options) : base(options)
        {
            var folder = AppDomain.CurrentDomain.BaseDirectory;
            DbPath = Path.Combine(folder, "theravet.db");
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlite($"Data Source={DbPath}");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // 1-N: Owner -> Pets
            modelBuilder.Entity<Owner>()
                .HasMany(o => o.Pets)
                .WithOne(p => p.Owner)
                .HasForeignKey(p => p.OwnerId)
                .OnDelete(DeleteBehavior.Cascade);

            // 1-N: Pet -> Appointments
            modelBuilder.Entity<Pet>()
                .HasMany(p => p.Appointments)
                .WithOne(a => a.Pet)
                .HasForeignKey(a => a.PetId)
                .OnDelete(DeleteBehavior.Cascade);

            // 1-N: Pet -> VaccinationRecords
            modelBuilder.Entity<Pet>()
                .HasMany(p => p.VaccinationRecords)
                .WithOne(vr => vr.Pet)
                .HasForeignKey(vr => vr.PetId)
                .OnDelete(DeleteBehavior.Cascade);

            // 1-N: Vaccine -> VaccinationRecords
            modelBuilder.Entity<Vaccine>()
                .HasMany<VaccinationRecord>()
                .WithOne(vr => vr.Vaccine)
                .HasForeignKey(vr => vr.VaccineId)
                .OnDelete(DeleteBehavior.Restrict);

            // TPH (Table-Per-Hierarchy) Kalıtım Modeli
            modelBuilder.Entity<Pet>()
                .HasDiscriminator<string>("Discriminator")
                .HasValue<Pet>("Pet")
                .HasValue<Dog>("Dog")
                .HasValue<Cat>("Cat")
                .HasValue<Bird>("Bird")
                .HasValue<ExoticPet>("Exotic");
        }
    }
}
