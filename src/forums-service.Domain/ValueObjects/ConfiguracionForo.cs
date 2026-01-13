using System;

namespace forums_service.Domain.ValueObjects
{
    /// <summary>
    /// Configuración de comportamiento de un foro (moderación, notificaciones, límites, etc.).
    /// </summary>
    public record ConfiguracionForo
    {
        public bool PermitirComentariosAnonimos { get; init; }
        public bool RequiereAprobacion { get; init; }
        public bool NotificarNuevosComentarios { get; init; }
        public int MaximoCaracteresComentario { get; init; }

        /// <summary>
        /// Crea una nueva instancia de ConfiguracionForo con validación de reglas de negocio.
        /// </summary>
        /// <param name="permitirComentariosAnonimos">Indica si se permiten comentarios anónimos.</param>
        /// <param name="requiereAprobacion">Indica si los comentarios requieren aprobación.</param>
        /// <param name="notificarNuevosComentarios">Indica si se deben notificar nuevos comentarios.</param>
        /// <param name="maximoCaracteresComentario">Máximo de caracteres permitidos en un comentario. No puede ser negativo.</param>
        /// <returns>Una instancia de ConfiguracionForo con los valores especificados.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Se lanza cuando maximoCaracteresComentario es negativo.</exception>
        public static ConfiguracionForo Crear(
            bool permitirComentariosAnonimos,
            bool requiereAprobacion,
            bool notificarNuevosComentarios,
            int maximoCaracteresComentario)
        {
            if (maximoCaracteresComentario < 0)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(maximoCaracteresComentario),
                    maximoCaracteresComentario,
                    "El máximo de caracteres para comentarios no puede ser negativo.");
            }

            return new ConfiguracionForo
            {
                PermitirComentariosAnonimos = permitirComentariosAnonimos,
                RequiereAprobacion = requiereAprobacion,
                NotificarNuevosComentarios = notificarNuevosComentarios,
                MaximoCaracteresComentario = maximoCaracteresComentario
            };
        }
    }
}