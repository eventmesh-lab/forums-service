using System;
using forums_service.Domain.Events;

namespace forums_service.Domain.Events
{
    /// <summary>
    /// Evento de dominio que indica que se ha creado un foro para un evento.
    /// </summary>
    public record ForoCreado : DomainEvent
    {
        public Guid ForoId { get; init; }
        public Guid EventoId { get; init; }
        public DateTime FechaCreacion { get; init; }
    }
}