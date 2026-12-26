using System;
using System.Collections.Generic;

namespace TheraVet.Core.Entities
{
    /// <summary>
    /// Evcil Hayvan Sahibi (Hasta Sahibi / Müşteri) Varlığı
    /// </summary>
    public class Owner : BaseEntity
    {
        private string _firstName = string.Empty;
        private string _lastName = string.Empty;
        private string _phone = string.Empty;
        private string? _email;

        public override string EntityTitle => "Hasta Sahibi";

        public string FirstName
        {
            get => _firstName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Hasta sahibi adı boş bırakılamaz.");
                _firstName = value.Trim();
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Hasta sahibi soyadı boş bırakılamaz.");
                _lastName = value.Trim();
            }
        }

        public string FullName => $"{FirstName} {LastName}".Trim();

        public string Phone
        {
            get => _phone;
            set => _phone = value?.Trim() ?? string.Empty;
        }

        public string? Email
        {
            get => _email;
            set
            {
                var trimmed = value?.Trim();
                if (!string.IsNullOrEmpty(trimmed) && !trimmed.Contains('@'))
                    throw new ArgumentException("Geçerli bir e-posta adresi giriniz.");
                _email = string.IsNullOrEmpty(trimmed) ? null : trimmed;
            }
        }

        public string? Address { get; set; }
        public string? Notes { get; set; }

        public virtual ICollection<Pet> Pets { get; set; } = new List<Pet>();

        public override string GetSummary()
        {
            return $"{FullName} • Tel: {Phone} • Kayıtlı Hayvan: {Pets?.Count ?? 0}";
        }
    }
}
