using System;
using forums_service.Domain.Events;

namespace forums_service.Domain.Events
{
    /// <summary>
    /// Evento de dominio que indica que se ha publicado un comentario en un hilo.
    /// </summary>
    public record ComentarioPublicado : DomainEvent
    {
        public Guid ComentarioId { get; init; }
        public Guid HiloId { get; init; }
        public Guid AutorId { get; init; }
        public Guid? ComentarioPadreId { get; init; }
        public DateTime FechaPublicacion { get; init; }
    }
}