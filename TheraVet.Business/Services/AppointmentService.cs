using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TheraVet.Core.Entities;
using TheraVet.Core.Enums;
using TheraVet.Core.Exceptions;
using TheraVet.Core.Interfaces;

namespace TheraVet.Business.Services
{
    /// <summary>
    /// Randevu ve Klinik Muayene İş Mantığı Servisi.
    /// </summary>
    public class AppointmentService
    {
        private readonly IRepository<Appointment> _appointmentRepository;

        public AppointmentService(IRepository<Appointment> appointmentRepository)
        {
            _appointmentRepository = appointmentRepository ?? throw new ArgumentNullException(nameof(appointmentRepository));
        }

        public async Task<List<Appointment>> GetAllAppointmentsAsync()
        {
            return await _appointmentRepository.Query()
                .Include(a => a.Pet)
                    .ThenInclude(p => p!.Owner)
                .OrderByDescending(a => a.AppointmentDate)
                .ToListAsync();
        }

        public async Task AddAppointmentAsync(Appointment appointment)
        {
            ValidateAppointment(appointment);
            await _appointmentRepository.AddAsync(appointment);
            await _appointmentRepository.SaveChangesAsync();
        }

        public async Task UpdateAppointmentAsync(Appointment appointment)
        {
            ValidateAppointment(appointment);
            var existing = await _appointmentRepository.GetByIdAsync(appointment.Id);
            if (existing == null)
                throw new EntityNotFoundException("Randevu", appointment.Id);

            existing.PetId = appointment.PetId;
            existing.AppointmentDate = appointment.AppointmentDate;
            existing.ProcedureType = appointment.ProcedureType;
            existing.Status = appointment.Status;
            existing.VeterinarianName = appointment.VeterinarianName;
            existing.ChiefComplaint = appointment.ChiefComplaint;
            existing.Diagnosis = appointment.Diagnosis;
            existing.PrescribedTreatment = appointment.PrescribedTreatment;
            existing.TotalCost = appointment.TotalCost;

            _appointmentRepository.Update(existing);
            await _appointmentRepository.SaveChangesAsync();
        }

        public async Task CompleteAppointmentAsync(int appointmentId, string diagnosis, string treatment, decimal cost)
        {
            var existing = await _appointmentRepository.GetByIdAsync(appointmentId);
            if (existing == null)
                throw new EntityNotFoundException("Randevu", appointmentId);

            if (string.IsNullOrWhiteSpace(diagnosis))
                throw new ValidationException("Muayeneyi tamamlamak için teşhis / bulgu bilgisi girilmelidir.");

            existing.Diagnosis = diagnosis.Trim();
            existing.PrescribedTreatment = treatment?.Trim();
            existing.TotalCost = cost;
            existing.Status = AppointmentStatus.Completed;

            _appointmentRepository.Update(existing);
            await _appointmentRepository.SaveChangesAsync();
        }

        public async Task DeleteAppointmentAsync(int id)
        {
            var existing = await _appointmentRepository.GetByIdAsync(id);
            if (existing == null)
                throw new EntityNotFoundException("Randevu", id);

            _appointmentRepository.Delete(existing);
            await _appointmentRepository.SaveChangesAsync();
        }

        private static void ValidateAppointment(Appointment appointment)
        {
            if (appointment.PetId <= 0)
                throw new ValidationException("Randevu için bir evcil hayvan seçilmelidir.");
            if (string.IsNullOrWhiteSpace(appointment.ChiefComplaint))
                throw new ValidationException("Hasta şikayeti / geliş nedeni belirtilmelidir.");
            if (appointment.TotalCost < 0)
                throw new ValidationException("Muayene ücreti negatif olamaz.");
        }
    }
}
