using System;
using forums_service.Domain.Enums;

namespace forums_service.Domain.ValueObjects
{
    /// <summary>
    /// Representa una reacción (Me gusta, Me encanta, etc.) realizada por un usuario sobre contenido del foro.
    /// </summary>
    public record Reaccion
    {
        public Guid UsuarioId { get; init; }
        public TipoReaccion Tipo { get; init; }
        public DateTime Fecha { get; init; }
    }
}