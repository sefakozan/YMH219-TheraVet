using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TheraVet.Business.DTOs;
using TheraVet.Core.Entities;
using TheraVet.Core.Enums;
using TheraVet.Core.Interfaces;

namespace TheraVet.Business.Services
{
    /// <summary>
    /// Ana Kontrol Paneli (Dashboard) İstatistik ve Grafik Veri Servisi.
    /// </summary>
    public class DashboardService
    {
        private readonly IRepository<Owner> _ownerRepo;
        private readonly IRepository<Pet> _petRepo;
        private readonly IRepository<VaccinationRecord> _vaccineRecordRepo;
        private readonly IRepository<Appointment> _appointmentRepo;

        public DashboardService(
            IRepository<Owner> ownerRepo,
            IRepository<Pet> petRepo,
            IRepository<VaccinationRecord> vaccineRecordRepo,
            IRepository<Appointment> appointmentRepo)
        {
            _ownerRepo = ownerRepo;
            _petRepo = petRepo;
            _vaccineRecordRepo = vaccineRecordRepo;
            _appointmentRepo = appointmentRepo;
        }

        public async Task<DashboardSummaryDto> GetSummaryAsync()
        {
            var pets = await _petRepo.Query().Include(p => p.Owner).ToListAsync();
            var totalOwners = await _ownerRepo.CountAsync();
            var records = await _vaccineRecordRepo.Query()
                .Include(r => r.Pet)
                    .ThenInclude(p => p!.Owner)
                .Include(r => r.Vaccine)
                .ToListAsync();
            var appointments = await _appointmentRepo.Query()
                .Include(a => a.Pet)
                    .ThenInclude(p => p!.Owner)
                .ToListAsync();

            var vaccineRevenue = records.Sum(r => r.AppliedPrice);
            var completedAppointmentRevenue = appointments
                .Where(a => a.Status == AppointmentStatus.Completed)
                .Sum(a => a.TotalCost);

            var summary = new DashboardSummaryDto
            {
                TotalPets = pets.Count,
                TotalOwners = totalOwners,
                OverdueVaccinesCount = records.Count(r => r.IsOverdue),
                ApproachingVaccinesCount = records.Count(r => r.IsApproaching),
                ScheduledAppointmentsCount = appointments.Count(a => a.Status == AppointmentStatus.Scheduled),
                TotalClinicRevenue = vaccineRevenue + completedAppointmentRevenue
            };

            summary.SpeciesDistribution = pets
                .GroupBy(p => p.Species)
                .Select(g => new ChartPointDto
                {
                    Category = g.Key.ToTurkish(),
                    Value = g.Count()
                })
                .OrderByDescending(x => x.Value)
                .ToList();

            summary.RevenueByProcedure = appointments
                .Where(a => a.Status != AppointmentStatus.Cancelled)
                .GroupBy(a => a.ProcedureType)
                .Select(g => new ChartPointDto
                {
                    Category = g.Key.ToTurkish(),
                    Value = g.Sum(x => x.TotalCost)
                })
                .OrderByDescending(x => x.Value)
                .ToList();

            summary.VaccineAlerts = records
                .OrderBy(r => r.NextDueDate)
                .Select(r => new VaccineAlertDto
                {
                    RecordId = r.Id,
                    PetName = r.Pet?.Name ?? "-",
                    Species = r.Pet != null ? r.Pet.Species.ToTurkish() : "-",
                    OwnerName = r.Pet?.Owner?.FullName ?? "-",
                    OwnerPhone = r.Pet?.Owner?.Phone ?? "-",
                    VaccineName = r.Vaccine?.Name ?? "-",
                    NextDueDate = r.NextDueDate,
                    DaysRemaining = r.DaysUntilDue,
                    Status = r.ScheduleStatus
                })
                .ToList();

            summary.UpcomingAppointments = appointments
                .OrderByDescending(a => a.Status == AppointmentStatus.Scheduled)
                .ThenBy(a => a.AppointmentDate)
                .Take(10)
                .Select(a => new RecentAppointmentDto
                {
                    AppointmentId = a.Id,
                    AppointmentDate = a.AppointmentDate,
                    PetName = a.Pet?.Name ?? "-",
                    OwnerName = a.Pet?.Owner?.FullName ?? "-",
                    Procedure = a.ProcedureType.ToTurkish(),
                    Status = a.Status.ToTurkish(),
                    Cost = a.TotalCost
                })
                .ToList();

            return summary;
        }
    }
}
