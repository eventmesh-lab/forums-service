using System;
using System.Collections.Generic;
using System.Linq;
using forums_service.Domain.Common;
using forums_service.Domain.Enums;
using forums_service.Domain.ValueObjects;

namespace forums_service.Domain.Entities
{
    /// <summary>
    /// Comentario dentro de un hilo de discusión. Soporta respuestas anidadas y reacciones.
    /// </summary>
    public class Comentario : Entity
    {
        private const int CONTENIDO_MIN_LENGTH = 1;

        public Guid AutorId { get; private set; }
        public string Contenido { get; private set; }
        public DateTime FechaPublicacion { get; private set; }
        public DateTime? FechaEdicion { get; private set; }
        public Guid? ComentarioPadreId { get; private set; }
        public bool Eliminado { get; private set; }
        public IReadOnlyList<Reaccion> Reacciones { get; private set; }

        public Comentario(Guid autorId, string contenido, Guid? comentarioPadreId = null)
        {
            if (autorId == Guid.Empty)
            {
                throw new ArgumentException("El ID del autor no puede estar vacío.", nameof(autorId));
            }

            if (string.IsNullOrWhiteSpace(contenido))
            {
                throw new ArgumentException("El contenido del comentario no puede estar vacío.", nameof(contenido));
            }

            if (contenido.Trim().Length < CONTENIDO_MIN_LENGTH)
            {
                throw new ArgumentException($"El contenido del comentario debe tener al menos {CONTENIDO_MIN_LENGTH} carácter.", nameof(contenido));
            }

            AutorId = autorId;
            Contenido = contenido.Trim();
            FechaPublicacion = DateTime.UtcNow;
            ComentarioPadreId = comentarioPadreId;
            Eliminado = false;
            Reacciones = new List<Reaccion>();
        }

        public void Editar(Guid usuarioId, string nuevoContenido)
    {
        if (usuarioId == Guid.Empty)
        {
            throw new ArgumentException("El ID del usuario no puede estar vacío.", nameof(usuarioId));
        }

        if (usuarioId != AutorId)
        {
            throw new UnauthorizedAccessException("Solo el autor del comentario puede editarlo.");
        }

        if (Eliminado)
        {
            throw new InvalidOperationException("No se puede editar un comentario eliminado.");
        }

        if (string.IsNullOrWhiteSpace(nuevoContenido))
        {
            throw new ArgumentException("El contenido del comentario no puede estar vacío.", nameof(nuevoContenido));
        }

        if (nuevoContenido.Trim().Length < CONTENIDO_MIN_LENGTH)
        {
            throw new ArgumentException($"El contenido del comentario debe tener al menos {CONTENIDO_MIN_LENGTH} carácter.", nameof(nuevoContenido));
        }

        Contenido = nuevoContenido.Trim();
        FechaEdicion = DateTime.UtcNow;
    }

        public void Eliminar()
        {
            if (Eliminado)
            {
                throw new InvalidOperationException("El comentario ya está eliminado.");
            }

            Eliminado = true;
        }

        public void Restaurar()
        {
            if (!Eliminado)
            {
                throw new InvalidOperationException("El comentario no está eliminado.");
            }

            Eliminado = false;
        }

        public void AgregarReaccion(Reaccion reaccion)
        {
            if (reaccion == null)
            {
                throw new ArgumentNullException(nameof(reaccion), "La reacción no puede ser nula.");
            }

            if (Eliminado)
            {
                throw new InvalidOperationException("No se pueden agregar reacciones a un comentario eliminado.");
            }

            // Validar que el usuario no haya reaccionado ya con el mismo tipo
            var reaccionExistente = Reacciones.FirstOrDefault(r =>
                r.UsuarioId == reaccion.UsuarioId && r.Tipo == reaccion.Tipo);

            if (reaccionExistente != null)
            {
                throw new InvalidOperationException("El usuario ya ha reaccionado con este tipo de reacción.");
            }

            ((List<Reaccion>)Reacciones).Add(reaccion);
        }

        public void RemoverReaccion(Guid usuarioId, TipoReaccion tipo)
        {
            if (usuarioId == Guid.Empty)
            {
                throw new ArgumentException("El ID del usuario no puede estar vacío.", nameof(usuarioId));
            }

            var reaccion = Reacciones.FirstOrDefault(r => r.UsuarioId == usuarioId && r.Tipo == tipo);

            if (reaccion == null)
            {
                throw new InvalidOperationException("No se encontró la reacción especificada.");
            }

            ((List<Reaccion>)Reacciones).Remove(reaccion);
        }

        public bool PuedeSerEditadoPor(Guid usuarioId)
        {
            return !Eliminado && AutorId == usuarioId;
        }

        public bool EsRespuesta()
        {
            return ComentarioPadreId.HasValue;
        }

        public bool EsComentarioRaiz()
        {
            return !ComentarioPadreId.HasValue;
        }

        public int ObtenerCantidadReacciones()
        {
            return Reacciones.Count;
        }

        public bool EsDelAutor(Guid usuarioId)
        {
            return AutorId == usuarioId;
        }
    }
}