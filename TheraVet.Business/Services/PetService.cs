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
    /// Evcil Hayvan (Hasta) İş Mantığı Servisi — Kalıtım, Polimorfizm ve IRepository&lt;Pet&gt; kullanır.
    /// </summary>
    public class PetService
    {
        private readonly IRepository<Pet> _petRepository;

        public PetService(IRepository<Pet> petRepository)
        {
            _petRepository = petRepository ?? throw new ArgumentNullException(nameof(petRepository));
        }

        public async Task<List<Pet>> GetAllPetsWithDetailsAsync()
        {
            try
            {
                return await _petRepository.Query()
                    .Include(p => p.Owner)
                    .Include(p => p.VaccinationRecords.Where(vr => !vr.IsDeleted))
                        .ThenInclude(vr => vr.Vaccine)
                    .Include(p => p.Appointments.Where(a => !a.IsDeleted))
                    .OrderBy(p => p.Name)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                throw new TheraVetException("Evcil hayvan listesi yüklenirken bir hata oluştu.", ex);
            }
        }

        public async Task<Pet> GetPetByIdAsync(int id)
        {
            var pet = await _petRepository.Query()
                .Include(p => p.Owner)
                .Include(p => p.Appointments.Where(a => !a.IsDeleted))
                .Include(p => p.VaccinationRecords.Where(vr => !vr.IsDeleted))
                    .ThenInclude(vr => vr.Vaccine)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (pet == null)
                throw new EntityNotFoundException("Evcil Hayvan", id);

            return pet;
        }

        /// <summary>
        /// OOP Fabrika Yöntemi: Seçilen türe göre uygun alt sınıftan (Dog, Cat, Bird, ExoticPet) polimorfik nesne üretir.
        /// </summary>
        public static Pet CreatePolymorphicPet(SpeciesType species, bool specialFlag = false)
        {
            return species switch
            {
                SpeciesType.Dog => new Dog { IsTrained = specialFlag },
                SpeciesType.Cat => new Cat { IsSterilized = specialFlag, IsIndoor = true },
                SpeciesType.Bird => new Bird(),
                SpeciesType.Exotic => new ExoticPet(),
                _ => new Pet { Species = species }
            };
        }

        public async Task AddPetAsync(Pet pet)
        {
            ValidatePet(pet);
            await _petRepository.AddAsync(pet);
            await _petRepository.SaveChangesAsync();
        }

        public async Task UpdatePetAsync(Pet pet, bool specialFlag = false)
        {
            ValidatePet(pet);
            var existing = await _petRepository.GetByIdAsync(pet.Id);
            if (existing == null)
                throw new EntityNotFoundException("Evcil Hayvan", pet.Id);

            existing.Name = pet.Name;
            existing.Breed = pet.Breed;
            existing.Gender = pet.Gender;
            existing.Weight = pet.Weight;
            existing.BirthDate = pet.BirthDate;
            existing.MicrochipNumber = pet.MicrochipNumber;
            existing.SpecialNotes = pet.SpecialNotes;
            existing.OwnerId = pet.OwnerId;
            existing.Species = pet.Species;

            if (existing is Dog dog)
            {
                dog.IsTrained = specialFlag;
            }
            else if (existing is Cat cat)
            {
                cat.IsSterilized = specialFlag;
            }

            _petRepository.Update(existing);
            await _petRepository.SaveChangesAsync();
        }

        public async Task DeletePetAsync(int id)
        {
            var pet = await _petRepository.GetByIdAsync(id);
            if (pet == null)
                throw new EntityNotFoundException("Evcil Hayvan", id);

            _petRepository.Delete(pet);
            await _petRepository.SaveChangesAsync();
        }

        private static void ValidatePet(Pet pet)
        {
            if (pet == null)
                throw new ValidationException("Hasta bilgisi boş olamaz.");
            if (string.IsNullOrWhiteSpace(pet.Name))
                throw new ValidationException("Evcil hayvan adı boş bırakılamaz.");
            if (pet.OwnerId <= 0)
                throw new ValidationException("Lütfen geçerli bir hasta sahibi seçiniz.");
            if (pet.Weight <= 0)
                throw new ValidationException("Ağırlık değeri 0'dan büyük olmalıdır.");
            if (pet.BirthDate.Date > DateTime.Today)
                throw new ValidationException("Doğum tarihi bugünden ileri bir tarih olamaz.");
        }
    }
}
