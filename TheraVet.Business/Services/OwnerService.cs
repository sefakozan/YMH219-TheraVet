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
    /// Hasta Sahibi (Müşteri) İş Mantığı Servisi — IRepository&lt;T&gt; üzerinden çalışır.
    /// </summary>
    public class OwnerService
    {
        private readonly IRepository<Owner> _ownerRepository;
        private readonly IRepository<Pet> _petRepository;

        public OwnerService(IRepository<Owner> ownerRepository, IRepository<Pet> petRepository)
        {
            _ownerRepository = ownerRepository ?? throw new ArgumentNullException(nameof(ownerRepository));
            _petRepository = petRepository ?? throw new ArgumentNullException(nameof(petRepository));
        }

        public async Task<List<Owner>> GetAllOwnersAsync()
        {
            return await _ownerRepository.Query()
                .Include(o => o.Pets.Where(p => !p.IsDeleted))
                .OrderBy(o => o.FirstName)
                .ThenBy(o => o.LastName)
                .ToListAsync();
        }

        public async Task<Owner> GetOwnerByIdAsync(int id)
        {
            var owner = await _ownerRepository.Query()
                .Include(o => o.Pets.Where(p => !p.IsDeleted))
                .FirstOrDefaultAsync(o => o.Id == id);

            if (owner == null)
                throw new EntityNotFoundException("Hasta Sahibi", id);

            return owner;
        }

        public async Task AddOwnerAsync(Owner owner)
        {
            ValidateOwner(owner);
            await _ownerRepository.AddAsync(owner);
            await _ownerRepository.SaveChangesAsync();
        }

        public async Task UpdateOwnerAsync(Owner owner)
        {
            ValidateOwner(owner);
            var existing = await _ownerRepository.GetByIdAsync(owner.Id);
            if (existing == null)
                throw new EntityNotFoundException("Hasta Sahibi", owner.Id);

            existing.FirstName = owner.FirstName;
            existing.LastName = owner.LastName;
            existing.Phone = owner.Phone;
            existing.Email = owner.Email;
            existing.Address = owner.Address;
            existing.Notes = owner.Notes;

            _ownerRepository.Update(existing);
            await _ownerRepository.SaveChangesAsync();
        }

        public async Task DeleteOwnerAsync(int id)
        {
            var existing = await _ownerRepository.GetByIdAsync(id);
            if (existing == null)
                throw new EntityNotFoundException("Hasta Sahibi", id);

            int activePets = await _petRepository.CountAsync(p => p.OwnerId == id);
            if (activePets > 0)
            {
                throw new ValidationException($"Bu müşteriye kayıtlı {activePets} adet aktif evcil hayvan bulunmaktadır. Veri bütünlüğü için önce hayvan kayıtlarını silin veya başka bir hasta sahibine aktarın.");
            }

            _ownerRepository.Delete(existing);
            await _ownerRepository.SaveChangesAsync();
        }

        private static void ValidateOwner(Owner owner)
        {
            if (owner == null)
                throw new ValidationException("Hasta sahibi bilgisi boş olamaz.");
            if (string.IsNullOrWhiteSpace(owner.FirstName) || string.IsNullOrWhiteSpace(owner.LastName))
                throw new ValidationException("Hasta sahibi adı ve soyadı zorunludur.");
            if (string.IsNullOrWhiteSpace(owner.Phone))
                throw new ValidationException("İletişim telefon numarası zorunludur.");
        }
    }
}
