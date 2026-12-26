using System;

namespace TheraVet.Core.Entities
{
    /// <summary>
    /// OOP İlkesi: Soyut Sınıf (Abstract Class), Kalıtım (Inheritance) ve Kapsülleme (Encapsulation)
    /// Tüm veritabanı varlıklarının türediği temel soyut sınıf.
    /// </summary>
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        private DateTime _createdAt = DateTime.UtcNow;
        public DateTime CreatedAt
        {
            get => _createdAt;
            set => _createdAt = value;
        }

        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; } = false;

        /// <summary>
        /// Alt sınıfların kendi varlık adını döndürmesini zorunlu kılan soyut özellik.
        /// </summary>
        public abstract string EntityTitle { get; }

        /// <summary>
        /// Nesne özeti (Polymorphism - alt sınıflarda override edilir)
        /// </summary>
        public virtual string GetSummary()
        {
            return $"[{EntityTitle} #{Id}] Oluşturulma: {CreatedAt:dd.MM.yyyy HH:mm}";
        }
    }
}
