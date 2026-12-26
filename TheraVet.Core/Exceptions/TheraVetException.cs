using System;

namespace TheraVet.Core.Exceptions
{
    public class TheraVetException : Exception
    {
        public TheraVetException(string message) : base(message) { }
        public TheraVetException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class ValidationException : TheraVetException
    {
        public ValidationException(string message) : base(message) { }
    }

    public class EntityNotFoundException : TheraVetException
    {
        public EntityNotFoundException(string entityName, int id) 
            : base($"'{entityName}' varlığı (ID: {id}) veritabanında bulunamadı.") { }
    }
}
