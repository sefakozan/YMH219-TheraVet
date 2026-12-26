using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TheraVet.Core.Entities;
using TheraVet.Core.Exceptions;
using TheraVet.Core.Interfaces;

namespace TheraVet.Business.Services
{
    /// <summary>
    /// Aşı Kataloğu ve Aşı Takvimi Uygulama Kayıtları İş Mantığı Servisi.
    /// </summary>
    public class VaccinationService
    {
        private readonly IRepository<Vaccine> _vaccineRepository;
        private readonly IRepository<VaccinationRecord> _recordRepository;

        public VaccinationService(IRepository<Vaccine> vaccineRepository, IRepository<VaccinationRecord> recordRepository)
        {
            _vaccineRepository = vaccineRepository ?? throw new ArgumentNullException(nameof(vaccineRepository));
            _recordRepository = recordRepository ?? throw new ArgumentNullException(nameof(recordRepository));
        }

        // --- Aşı Kataloğu (Vaccine) CRUD ---
        public async Task<List<Vaccine>> GetAllVaccinesAsync()
        {
            return await _vaccineRepository.Query()
                .OrderBy(v => v.TargetSpecies)
                .ThenBy(v => v.Name)
                .ToListAsync();
        }

        public async Task AddVaccineAsync(Vaccine vaccine)
        {
            ValidateVaccine(vaccine);
            await _vaccineRepository.AddAsync(vaccine);
            await _vaccineRepository.SaveChangesAsync();
        }

        public async Task UpdateVaccineAsync(Vaccine vaccine)
        {
            ValidateVaccine(vaccine);
            var existing = await _vaccineRepository.GetByIdAsync(vaccine.Id);
            if (existing == null)
                throw new EntityNotFoundException("Aşı Tanımı", vaccine.Id);

            existing.Name = vaccine.Name;
            existing.Manufacturer = vaccine.Manufacturer;
            existing.TargetSpecies = vaccine.TargetSpecies;
            existing.PeriodDays = vaccine.PeriodDays;
            existing.BasePrice = vaccine.BasePrice;
            existing.IsMandatory = vaccine.IsMandatory;
            existing.Description = vaccine.Description;

            _vaccineRepository.Update(existing);
            await _vaccineRepository.SaveChangesAsync();
        }

        public async Task DeleteVaccineAsync(int id)
        {
            var existing = await _vaccineRepository.GetByIdAsync(id);
            if (existing == null)
                throw new EntityNotFoundException("Aşı Tanımı", id);

            int usageCount = await _recordRepository.CountAsync(r => r.VaccineId == id);
            if (usageCount > 0)
                throw new ValidationException($"Bu aşı tanımı {usageCount} adet hasta aşı kaydında kullanıldığı için silinemez.");

            _vaccineRepository.Delete(existing);
            await _vaccineRepository.SaveChangesAsync();
        }

        // --- Uygulanan Aşı ve Takvim Kayıtları (VaccinationRecord) CRUD ---
        public async Task<List<VaccinationRecord>> GetAllRecordsAsync()
        {
            return await _recordRepository.Query()
                .Include(r => r.Pet)
                    .ThenInclude(p => p!.Owner)
                .Include(r => r.Vaccine)
                .OrderBy(r => r.NextDueDate)
                .ToListAsync();
        }

        public async Task AddRecordAsync(VaccinationRecord record)
        {
            ValidateRecord(record);
            await _recordRepository.AddAsync(record);
            await _recordRepository.SaveChangesAsync();
        }

        public async Task UpdateRecordAsync(VaccinationRecord record)
        {
            ValidateRecord(record);
            var existing = await _recordRepository.GetByIdAsync(record.Id);
            if (existing == null)
                throw new EntityNotFoundException("Aşı Uygulama Kaydı", record.Id);

            existing.PetId = record.PetId;
            existing.VaccineId = record.VaccineId;
            existing.AdministeredDate = record.AdministeredDate;
            existing.NextDueDate = record.NextDueDate;
            existing.BatchNumber = record.BatchNumber;
            existing.VeterinarianName = record.VeterinarianName;
            existing.AppliedPrice = record.AppliedPrice;
            existing.Notes = record.Notes;

            _recordRepository.Update(existing);
            await _recordRepository.SaveChangesAsync();
        }

        public async Task DeleteRecordAsync(int id)
        {
            var existing = await _recordRepository.GetByIdAsync(id);
            if (existing == null)
                throw new EntityNotFoundException("Aşı Uygulama Kaydı", id);

            _recordRepository.Delete(existing);
            await _recordRepository.SaveChangesAsync();
        }

        private static void ValidateVaccine(Vaccine vaccine)
        {
            if (string.IsNullOrWhiteSpace(vaccine.Name))
                throw new ValidationException("Aşı adı boş bırakılamaz.");
            if (vaccine.PeriodDays <= 0)
                throw new ValidationException("Tekrar süresi (gün) 0'dan büyük olmalıdır.");
            if (vaccine.BasePrice < 0)
                throw new ValidationException("Aşı birim fiyatı negatif olamaz.");
        }

        private static void ValidateRecord(VaccinationRecord record)
        {
            if (record.PetId <= 0)
                throw new ValidationException("Lütfen aşı uygulanacak hastayı seçiniz.");
            if (record.VaccineId <= 0)
                throw new ValidationException("Lütfen uygulanacak aşıyı seçiniz.");
            if (record.NextDueDate.Date < record.AdministeredDate.Date)
                throw new ValidationException("Sonraki tekrar tarihi, uygulama tarihinden önce olamaz.");
        }
    }
}
