using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;
using TheraVet.Core.Entities;

namespace TheraVet.Core.Interfaces
{
    /// <summary>
    /// OOP İlkesi: Arayüz (Interface) ve Generic Yapılar
    /// Tüm veri erişim sınıflarının uyguladığı jenerik depo sözleşmesi.
    /// </summary>
    public interface IRepository<T> where T : BaseEntity
    {
        IQueryable<T> Query();
        Task<T?> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync();
        Task<List<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task AddAsync(T entity);
        void Update(T entity);
        void Delete(T entity);
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null);
        Task<int> SaveChangesAsync();
    }
}
