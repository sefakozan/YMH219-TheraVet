using System;
using System.Collections.Generic;

namespace TheraVet.Business.DTOs
{
    public class DashboardSummaryDto
    {
        public int TotalPets { get; set; }
        public int TotalOwners { get; set; }
        public int OverdueVaccinesCount { get; set; }
        public int ApproachingVaccinesCount { get; set; }
        public int ScheduledAppointmentsCount { get; set; }
        public decimal TotalClinicRevenue { get; set; }

        public List<ChartPointDto> SpeciesDistribution { get; set; } = new();
        public List<ChartPointDto> RevenueByProcedure { get; set; } = new();
        public List<VaccineAlertDto> VaccineAlerts { get; set; } = new();
        public List<RecentAppointmentDto> UpcomingAppointments { get; set; } = new();
    }

    public class ChartPointDto
    {
        public string Category { get; set; } = string.Empty;
        public decimal Value { get; set; }
    }

    public class VaccineAlertDto
    {
        public int RecordId { get; set; }
        public string PetName { get; set; } = string.Empty;
        public string Species { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public string OwnerPhone { get; set; } = string.Empty;
        public string VaccineName { get; set; } = string.Empty;
        public DateTime NextDueDate { get; set; }
        public int DaysRemaining { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class RecentAppointmentDto
    {
        public int AppointmentId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string PetName { get; set; } = string.Empty;
        public string OwnerName { get; set; } = string.Empty;
        public string Procedure { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal Cost { get; set; }
    }
}
