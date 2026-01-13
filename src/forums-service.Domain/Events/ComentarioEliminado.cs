using System;
using forums_service.Domain.Events;

namespace forums_service.Domain.Events
{
    /// <summary>
    /// Evento de dominio que representa la eliminación (suave) de un comentario.
    /// No implica borrado físico, solo marca el comentario como eliminado para efectos de auditoría y notificaciones.
    /// </summary>
    public record ComentarioEliminado : DomainEvent
    {
        /// <summary>
        /// Identificador del comentario eliminado.
        /// </summary>
        public Guid ComentarioId { get; init; }

        /// <summary>
        /// Identificador del usuario que originó la eliminación.
        /// Puede ser el autor o un moderador.
        /// </summary>
        public Guid UsuarioId { get; init; }

        /// <summary>
        /// Razón de la eliminación, útil para auditoría y moderación.
        /// </summary>
        public string Razon { get; init; } = string.Empty;

        /// <summary>
        /// Indica si la eliminación fue realizada por un moderador.
        /// </summary>
        public bool EliminadoPorModerador { get; init; }
    }
}


