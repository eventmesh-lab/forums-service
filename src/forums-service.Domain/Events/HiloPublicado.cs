using System;
using forums_service.Domain.Events;

namespace forums_service.Domain.Events
{
    /// <summary>
    /// Evento de dominio que indica que se ha publicado un nuevo hilo en un foro.
    /// </summary>
    public record HiloPublicado : DomainEvent
    {
        public Guid HiloId { get; init; }
        public Guid ForoId { get; init; }
        public Guid AutorId { get; init; }
        public string Titulo { get; init; } = string.Empty;
        public DateTime FechaPublicacion { get; init; }
    }
}