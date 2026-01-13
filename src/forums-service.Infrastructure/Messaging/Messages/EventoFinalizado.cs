using System;

namespace forums_service.Infrastructure.Messaging.Messages
{
    /// <summary>
    /// Mensaje de integración que indica que un evento externo ha finalizado.
    /// Este mensaje es consumido desde el bus de mensajes para cerrar el foro asociado.
    /// </summary>
    public record EventoFinalizado
    {
        /// <summary>
        /// Identificador del evento que ha finalizado.
        /// </summary>
        public Guid EventoId { get; init; }

        /// <summary>
        /// Fecha y hora en que finalizó el evento.
        /// </summary>
        public DateTime FechaFinalizacion { get; init; }
    }
}
