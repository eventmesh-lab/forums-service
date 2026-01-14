using System;
using System.Linq;
using Xunit;
using forums_service.Domain.Entities;
using forums_service.Domain.ValueObjects;
using forums_service.Domain.Enums;
using forums_service.Domain.Events;

namespace forums_service.Domain.Tests.Entities
{
    public class ForoTests
    {
        [Fact]
        public void Should_Create_Foro_With_Valid_Parameters()
        {
            // Arrange
            var eventoId = Guid.NewGuid();
            var titulo = "Foro de Discusión";
            var descripcion = "Este es un foro de prueba";
            var configuracion = ConfiguracionForo.Crear(
                permitirComentariosAnonimos: false,
                requiereAprobacion: false,
                notificarNuevosComentarios: true,
                maximoCaracteresComentario: 2000);

            // Act
            var foro = new Foro(eventoId, titulo, descripcion, configuracion);

            // Assert
            Assert.NotEqual(Guid.Empty, foro.Id);
            Assert.Equal(eventoId, foro.EventoId);
            Assert.Equal(titulo, foro.Titulo);
            Assert.Equal(descripcion, foro.Descripcion);
            Assert.Equal(EstadoForo.Activo, foro.Estado);
            Assert.True(foro.FechaCreacion <= DateTime.UtcNow);
            Assert.NotNull(foro.Configuracion);
            Assert.Equal(configuracion, foro.Configuracion);
            Assert.NotNull(foro.Hilos);
            Assert.Empty(foro.Hilos);
        }

        [Fact]
        public void Should_Not_Allow_Adding_Hilo_When_Foro_Is_Closed()
        {
            // Arrange
            var eventoId = Guid.NewGuid();
            var configuracion = ConfiguracionForo.Crear(
                permitirComentariosAnonimos: false,
                requiereAprobacion: false,
                notificarNuevosComentarios: true,
                maximoCaracteresComentario: 2000);
            var foro = new Foro(eventoId, "Foro", "Descripción", configuracion);
            var autorId = Guid.NewGuid();
            var hilo = new HiloDiscusion(autorId, "Título del hilo", "Contenido del hilo");

            // Act
            foro.Cerrar();

            // Assert
            Assert.Equal(EstadoForo.Cerrado, foro.Estado);
            var exception = Assert.Throws<InvalidOperationException>(() => foro.AgregarHilo(hilo));
            Assert.Equal("No se pueden agregar hilos a un foro que no está activo.", exception.Message);
        }

        [Fact]
        public void Should_Not_Allow_Adding_Hilo_When_Foro_Is_Archived()
        {
            // Arrange
            var eventoId = Guid.NewGuid();
            var configuracion = ConfiguracionForo.Crear(
                permitirComentariosAnonimos: false,
                requiereAprobacion: false,
                notificarNuevosComentarios: true,
                maximoCaracteresComentario: 2000);
            var foro = new Foro(eventoId, "Foro", "Descripción", configuracion);
            var autorId = Guid.NewGuid();
            var hilo = new HiloDiscusion(autorId, "Título del hilo", "Contenido del hilo");

            // Act
            foro.Archivar();

            // Assert
            Assert.Equal(EstadoForo.Archivado, foro.Estado);
            var exception = Assert.Throws<InvalidOperationException>(() => foro.AgregarHilo(hilo));
            Assert.Equal("No se pueden agregar hilos a un foro que no está activo.", exception.Message);
        }

        [Fact]
        public void Should_Allow_Adding_Hilo_When_Foro_Is_Active()
        {
            // Arrange
            var eventoId = Guid.NewGuid();
            var configuracion = ConfiguracionForo.Crear(
                permitirComentariosAnonimos: false,
                requiereAprobacion: false,
                notificarNuevosComentarios: true,
                maximoCaracteresComentario: 2000);
            var foro = new Foro(eventoId, "Foro", "Descripción", configuracion);
            var autorId = Guid.NewGuid();
            var hilo = new HiloDiscusion(autorId, "Título del hilo", "Contenido del hilo");

            // Act
            foro.AgregarHilo(hilo);

            // Assert
            Assert.Equal(EstadoForo.Activo, foro.Estado);
            Assert.Single(foro.Hilos);
            Assert.Equal(hilo.Id, foro.Hilos.First().Id);
        }

        [Fact]
        public void Should_Raise_ForoCreado_Domain_Event_When_Created()
        {
            // Arrange
            var eventoId = Guid.NewGuid();
            var configuracion = ConfiguracionForo.Crear(
                permitirComentariosAnonimos: false,
                requiereAprobacion: false,
                notificarNuevosComentarios: true,
                maximoCaracteresComentario: 2000);

            // Act
            var foro = new Foro(eventoId, "Foro", "Descripción", configuracion);

            // Assert
            Assert.Single(foro.DomainEvents);
            var evento = foro.DomainEvents.First() as ForoCreado;
            Assert.NotNull(evento);
            Assert.Equal(foro.Id, evento.ForoId);
            Assert.Equal(eventoId, evento.EventoId);
            Assert.Equal(foro.FechaCreacion, evento.FechaCreacion);
            Assert.True(evento.OccurredOn <= DateTime.UtcNow);
        }

        [Fact]
        public void Should_Close_Foro_Correctly()
        {
            // Arrange
            var eventoId = Guid.NewGuid();
            var configuracion = ConfiguracionForo.Crear(
                permitirComentariosAnonimos: false,
                requiereAprobacion: false,
                notificarNuevosComentarios: true,
                maximoCaracteresComentario: 2000);
            var foro = new Foro(eventoId, "Foro", "Descripción", configuracion);

            // Act
            foro.Cerrar();

            // Assert
            Assert.Equal(EstadoForo.Cerrado, foro.Estado);
        }

        [Fact]
        public void Should_Archive_Foro_Correctly()
        {
            // Arrange
            var eventoId = Guid.NewGuid();
            var configuracion = ConfiguracionForo.Crear(
                permitirComentariosAnonimos: false,
                requiereAprobacion: false,
                notificarNuevosComentarios: true,
                maximoCaracteresComentario: 2000);
            var foro = new Foro(eventoId, "Foro", "Descripción", configuracion);

            // Act
            foro.Archivar();

            // Assert
            Assert.Equal(EstadoForo.Archivado, foro.Estado);
        }
    }
}
