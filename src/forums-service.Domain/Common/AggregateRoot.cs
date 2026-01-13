using System;
using System.Collections.Generic;
using forums_service.Domain.Events;

namespace forums_service.Domain.Common
{
    /// <summary>
    /// Raíz de agregado base que soporta publicación de eventos de dominio.
    /// </summary>
    public abstract class AggregateRoot : Entity
    {
        private readonly List<IDomainEvent> _domainEvents = new();

        /// <summary>
        /// Eventos de dominio generados por este agregado durante la unidad de trabajo actual.
        /// </summary>
        public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();

        protected AggregateRoot()
        {
        }

        /// <summary>
        /// Registra un evento de dominio para ser publicado posteriormente por la capa de infraestructura.
        /// </summary>
        /// <param name="domainEvent">Evento de dominio a registrar.</param>
        protected void RaiseDomainEvent(IDomainEvent domainEvent)
        {
            if (domainEvent is null)
            {
                throw new ArgumentNullException(nameof(domainEvent));
            }

            _domainEvents.Add(domainEvent);
        }

        /// <summary>
        /// Limpia la lista de eventos de dominio registrados.
        /// </summary>
        public void ClearDomainEvents()
        {
            _domainEvents.Clear();
        }
    }
}