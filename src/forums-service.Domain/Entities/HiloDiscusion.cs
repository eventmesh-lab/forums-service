using System;
using System.Collections.Generic;
using System.Linq;
using forums_service.Domain.Common;
using forums_service.Domain.ValueObjects;
using forums_service.Domain.Enums;

namespace forums_service.Domain.Entities
{
    /// <summary>
    /// Hilo de discusión dentro de un foro. Contiene comentarios y reacciones.
    /// </summary>
    public class HiloDiscusion : Entity
    {
        private const int TITULO_MIN_LENGTH = 3;
        private const int TITULO_MAX_LENGTH = 200;
        private const int CONTENIDO_MIN_LENGTH = 10;

        public Guid AutorId { get; private set; }
        public string Titulo { get; private set; }
        public string Contenido { get; private set; }
        public DateTime FechaPublicacion { get; private set; }
        public DateTime? FechaEdicion { get; private set; }
        public bool Destacado { get; private set; }
        public bool Bloqueado { get; private set; }
        public IReadOnlyList<Comentario> Comentarios { get; private set; }
        public IReadOnlyList<Reaccion> Reacciones { get; private set; }

        public HiloDiscusion(Guid autorId, string titulo, string contenido)
        {
            if (autorId == Guid.Empty)
            {
                throw new ArgumentException("El ID del autor no puede estar vacío.", nameof(autorId));
            }

            if (string.IsNullOrWhiteSpace(titulo))
            {
                throw new ArgumentException("El título del hilo no puede estar vacío.", nameof(titulo));
            }

            if (titulo.Trim().Length < TITULO_MIN_LENGTH)
            {
                throw new ArgumentException($"El título del hilo debe tener al menos {TITULO_MIN_LENGTH} caracteres.", nameof(titulo));
            }

            if (titulo.Trim().Length > TITULO_MAX_LENGTH)
            {
                throw new ArgumentException($"El título del hilo no puede exceder {TITULO_MAX_LENGTH} caracteres.", nameof(titulo));
            }

            if (string.IsNullOrWhiteSpace(contenido))
            {
                throw new ArgumentException("El contenido del hilo no puede estar vacío.", nameof(contenido));
            }

            if (contenido.Trim().Length < CONTENIDO_MIN_LENGTH)
            {
                throw new ArgumentException($"El contenido del hilo debe tener al menos {CONTENIDO_MIN_LENGTH} caracteres.", nameof(contenido));
            }

            AutorId = autorId;
            Titulo = titulo.Trim();
            Contenido = contenido.Trim();
            FechaPublicacion = DateTime.UtcNow;
            Comentarios = new List<Comentario>();
            Reacciones = new List<Reaccion>();
            Destacado = false;
            Bloqueado = false;
        }

        public void Editar(Guid usuarioId, string nuevoContenido)
    {
        if (usuarioId == Guid.Empty)
        {
            throw new ArgumentException("El ID del usuario no puede estar vacío.", nameof(usuarioId));
        }

        if (usuarioId != AutorId)
        {
            throw new UnauthorizedAccessException("Solo el autor del hilo puede editarlo.");
        }

        if (Bloqueado)
        {
            throw new InvalidOperationException("No se puede editar un hilo bloqueado.");
        }

        if (string.IsNullOrWhiteSpace(nuevoContenido))
        {
            throw new ArgumentException("El contenido del hilo no puede estar vacío.", nameof(nuevoContenido));
        }

        if (nuevoContenido.Trim().Length < CONTENIDO_MIN_LENGTH)
        {
            throw new ArgumentException($"El contenido del hilo debe tener al menos {CONTENIDO_MIN_LENGTH} caracteres.", nameof(nuevoContenido));
        }

        Contenido = nuevoContenido.Trim();
        FechaEdicion = DateTime.UtcNow;
    }

        public void Destacar()
    {
        if (Destacado)
        {
            throw new InvalidOperationException("El hilo ya está destacado.");
        }

        Destacado = true;
    }

        public void QuitarDestacado()
    {
        if (!Destacado)
        {
            throw new InvalidOperationException("El hilo no está destacado.");
        }

        Destacado = false;
    }

        public void Bloquear()
    {
        if (Bloqueado)
        {
            throw new InvalidOperationException("El hilo ya está bloqueado.");
        }

        Bloqueado = true;
    }

        public void Desbloquear()
    {
        if (!Bloqueado)
        {
            throw new InvalidOperationException("El hilo no está bloqueado.");
        }

        Bloqueado = false;
    }

        public void AgregarComentario(Comentario comentario)
    {
        if (comentario == null)
        {
            throw new ArgumentNullException(nameof(comentario), "El comentario no puede ser nulo.");
        }

        if (Bloqueado)
        {
            throw new InvalidOperationException("No se pueden agregar comentarios a un hilo bloqueado.");
        }

        ((List<Comentario>)Comentarios).Add(comentario);
    }

        public void AgregarReaccion(Reaccion reaccion)
    {
        if (reaccion == null)
        {
            throw new ArgumentNullException(nameof(reaccion), "La reacción no puede ser nula.");
        }

        if (Bloqueado)
        {
            throw new InvalidOperationException("No se pueden agregar reacciones a un hilo bloqueado.");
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
            return !Bloqueado && AutorId == usuarioId;
        }

        public bool PuedeRecibirComentarios()
        {
            return !Bloqueado;
        }

        public int ObtenerCantidadComentarios()
        {
            return Comentarios.Count;
        }

        public int ObtenerCantidadReacciones()
        {
            return Reacciones.Count;
        }

        public bool TieneComentarios()
        {
            return Comentarios.Any();
        }

        public bool EsDelAutor(Guid usuarioId)
        {
            return AutorId == usuarioId;
        }
    }
}