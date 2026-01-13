using System;

namespace forums_service.Domain.Events
{
    /// <summary>
    /// Contrato base para todos los eventos de dominio.
    /// </summary>
    public interface IDomainEvent
    {
        /// <summary>
        /// Momento en que ocurrió el evento en el dominio.
        /// </summary>
        DateTime OccurredOn { get; }
    }

    /// <summary>
    /// Implementación base de un evento de dominio, inicializa automáticamente la marca de tiempo.
    /// </summary>
    public abstract class DomainEvent : IDomainEvent
    {
        public DateTime OccurredOn { get; }

        protected DomainEvent()
        {
            OccurredOn = DateTime.UtcNow;
        }
    }
}