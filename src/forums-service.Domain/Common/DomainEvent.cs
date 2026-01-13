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
    /// Los eventos concretos deben ser records que hereden de este.
    /// </summary>
    public abstract record DomainEvent : IDomainEvent
    {
        /// <summary>
        /// Momento en que ocurrió el evento en el dominio.
        /// Se inicializa automáticamente con la fecha/hora UTC actual.
        /// </summary>
        public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
    }
}