using System;

namespace forums_service.Infrastructure.Messaging.Messages
{
    /// <summary>
    /// Mensaje de integración que indica que se ha publicado un nuevo evento.
    /// Este mensaje es consumido desde el bus de mensajes para crear un foro asociado.
    /// </summary>
    public record EventoPublicado
    {
        /// <summary>
        /// Identificador único del evento publicado.
        /// </summary>
        public Guid EventoId { get; init; }

        /// <summary>
        /// Título del evento.
        /// </summary>
        public string Titulo { get; init; } = string.Empty;

        /// <summary>
        /// Descripción del evento.
        /// </summary>
        public string? Descripcion { get; init; }

        /// <summary>
        /// Fecha y hora de publicación del evento.
        /// </summary>
        public DateTime FechaPublicacion { get; init; }
    }
}
