using System;
using System.Collections.Generic;
using System.Linq;
using forums_service.Domain.Common;
using forums_service.Domain.Enums;
using forums_service.Domain.Events;
using forums_service.Domain.ValueObjects;

namespace forums_service.Domain.Entities
{
    /// <summary>
    /// Agregado raíz que representa el foro asociado a un evento.
    /// Gestiona hilos, configuración y estado de publicación.
    /// </summary>
    public class Foro : AggregateRoot
    {
        public Guid EventoId { get; private set; }
        public string Titulo { get; private set; }
        public string Descripcion { get; private set; }
        public EstadoForo Estado { get; private set; }
        public DateTime FechaCreacion { get; private set; }
        public IReadOnlyList<HiloDiscusion> Hilos { get; private set; }
        public ConfiguracionForo Configuracion { get; private set; }

        public Foro(Guid eventoId, string titulo, string descripcion, ConfiguracionForo configuracion)
        {
            if (eventoId == Guid.Empty)
            {
                throw new ArgumentException("El ID del evento no puede estar vacío.", nameof(eventoId));
            }

            if (string.IsNullOrWhiteSpace(titulo))
            {
                throw new ArgumentException("El título del foro no puede estar vacío.", nameof(titulo));
            }

            if (string.IsNullOrWhiteSpace(descripcion))
            {
                throw new ArgumentException("La descripción del foro no puede estar vacía.", nameof(descripcion));
            }

            if (configuracion == null)
            {
                throw new ArgumentNullException(nameof(configuracion), "La configuración del foro es requerida.");
            }

            EventoId = eventoId;
            Titulo = titulo.Trim();
            Descripcion = descripcion.Trim();
            Estado = EstadoForo.Activo;
            FechaCreacion = DateTime.UtcNow;
            Configuracion = configuracion;
            Hilos = new List<HiloDiscusion>();

            RaiseDomainEvent(new ForoCreado
            {
                ForoId = Id,
                EventoId = eventoId,
                FechaCreacion = FechaCreacion
            });
        }

        public void Cerrar()
        {
            if (Estado == EstadoForo.Cerrado)
            {
                throw new InvalidOperationException("El foro ya está cerrado.");
            }

            if (Estado == EstadoForo.Archivado)
            {
                throw new InvalidOperationException("No se puede cerrar un foro que está archivado.");
            }

            Estado = EstadoForo.Cerrado;
        }

        public void Archivar()
        {
            if (Estado == EstadoForo.Archivado)
            {
                throw new InvalidOperationException("El foro ya está archivado.");
            }

            Estado = EstadoForo.Archivado;
        }

        public void Reactivar()
        {
            if (Estado == EstadoForo.Activo)
            {
                throw new InvalidOperationException("El foro ya está activo.");
            }

            Estado = EstadoForo.Activo;
        }

        public void AgregarHilo(HiloDiscusion hilo)
        {
            if (hilo == null)
            {
                throw new ArgumentNullException(nameof(hilo), "El hilo no puede ser nulo.");
            }

            if (Estado != EstadoForo.Activo)
            {
                throw new InvalidOperationException("No se pueden agregar hilos a un foro que no está activo.");
            }

            ((List<HiloDiscusion>)Hilos).Add(hilo);
        }

        public bool PuedePublicarHilos()
        {
            return Estado == EstadoForo.Activo;
        }

        public int ObtenerCantidadHilos()
        {
            return Hilos.Count;
        }

        public int ObtenerCantidadComentarios()
        {
            return Hilos.Sum(h => h.Comentarios.Count);
        }

        public bool TieneHilos()
        {
            return Hilos.Any();
        }
    }
}