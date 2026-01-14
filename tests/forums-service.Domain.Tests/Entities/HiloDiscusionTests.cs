using System;
using System.Linq;
using Xunit;
using forums_service.Domain.Entities;
using forums_service.Domain.ValueObjects;
using forums_service.Domain.Enums;

namespace forums_service.Domain.Tests.Entities
{
    public class HiloDiscusionTests
    {
        [Fact]
        public void Should_Create_HiloDiscusion_With_Valid_Parameters()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var titulo = "Título del hilo";
            var contenido = "Contenido del hilo de discusión";

            // Act
            var hilo = new HiloDiscusion(autorId, titulo, contenido);

            // Assert
            Assert.NotEqual(Guid.Empty, hilo.Id);
            Assert.Equal(autorId, hilo.AutorId);
            Assert.Equal(titulo, hilo.Titulo);
            Assert.Equal(contenido, hilo.Contenido);
            Assert.True(hilo.FechaPublicacion <= DateTime.UtcNow);
            Assert.Null(hilo.FechaEdicion);
            Assert.False(hilo.Destacado);
            Assert.False(hilo.Bloqueado);
            Assert.NotNull(hilo.Comentarios);
            Assert.Empty(hilo.Comentarios);
            Assert.NotNull(hilo.Reacciones);
            Assert.Empty(hilo.Reacciones);
        }

        [Fact]
        public void Should_Add_Comentario_Correctly()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var hilo = new HiloDiscusion(autorId, "Título", "Contenido");
            var comentarioAutorId = Guid.NewGuid();
            var comentario = new Comentario(comentarioAutorId, "Comentario de prueba");

            // Act
            hilo.AgregarComentario(comentario);

            // Assert
            Assert.Single(hilo.Comentarios);
            Assert.Equal(comentario.Id, hilo.Comentarios.First().Id);
            Assert.Equal(comentario.Contenido, hilo.Comentarios.First().Contenido);
        }

        [Fact]
        public void Should_Add_Multiple_Comentarios_Correctly()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var hilo = new HiloDiscusion(autorId, "Título", "Contenido");
            var comentario1 = new Comentario(Guid.NewGuid(), "Primer comentario");
            var comentario2 = new Comentario(Guid.NewGuid(), "Segundo comentario");

            // Act
            hilo.AgregarComentario(comentario1);
            hilo.AgregarComentario(comentario2);

            // Assert
            Assert.Equal(2, hilo.Comentarios.Count);
        }

        [Fact]
        public void Should_Support_Nested_Comentarios_With_ParentId()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var hilo = new HiloDiscusion(autorId, "Título", "Contenido");
            var comentarioPadreId = Guid.NewGuid();
            var comentarioPadre = new Comentario(Guid.NewGuid(), "Comentario padre");
            var comentarioHijo = new Comentario(Guid.NewGuid(), "Comentario hijo", comentarioPadreId);

            // Act
            hilo.AgregarComentario(comentarioPadre);
            hilo.AgregarComentario(comentarioHijo);

            // Assert
            Assert.Equal(2, hilo.Comentarios.Count);
            var hijo = hilo.Comentarios.First(c => c.Id == comentarioHijo.Id);
            Assert.Equal(comentarioPadreId, hijo.ComentarioPadreId);
            Assert.Null(hilo.Comentarios.First(c => c.Id == comentarioPadre.Id).ComentarioPadreId);
        }

        [Fact]
        public void Should_Edit_Contenido_And_Update_FechaEdicion()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var hilo = new HiloDiscusion(autorId, "Título", "Contenido original");
            var nuevoContenido = "Contenido editado";

            // Act
            hilo.Editar(autorId, nuevoContenido);

            // Assert
            Assert.Equal(nuevoContenido, hilo.Contenido);
            Assert.NotNull(hilo.FechaEdicion);
            Assert.True(hilo.FechaEdicion >= hilo.FechaPublicacion);
            Assert.True(hilo.FechaEdicion <= DateTime.UtcNow);
        }

        [Fact]
        public void Should_Allow_Only_Author_To_Edit()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var otroUsuarioId = Guid.NewGuid();
            var hilo = new HiloDiscusion(autorId, "Título", "Contenido original");

            // Act & Assert
            Assert.Equal(autorId, hilo.AutorId);
            Assert.NotEqual(otroUsuarioId, hilo.AutorId);
            
            // Validar que solo el autor puede editar
            var exception = Assert.Throws<UnauthorizedAccessException>(() => 
                hilo.Editar(otroUsuarioId, "Contenido modificado"));
            Assert.Equal("Solo el autor del hilo puede editarlo.", exception.Message);
        }

        [Fact]
        public void Should_Destacar_Hilo_Correctly()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var hilo = new HiloDiscusion(autorId, "Título", "Contenido");

            // Act
            hilo.Destacar();

            // Assert
            Assert.True(hilo.Destacado);
        }

        [Fact]
        public void Should_Bloquear_Hilo_Correctly()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var hilo = new HiloDiscusion(autorId, "Título", "Contenido");

            // Act
            hilo.Bloquear();

            // Assert
            Assert.True(hilo.Bloqueado);
        }

        [Fact]
        public void Should_Add_Reaccion_Correctly()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var hilo = new HiloDiscusion(autorId, "Título", "Contenido");
            var reaccion = new Reaccion
            {
                UsuarioId = Guid.NewGuid(),
                Tipo = TipoReaccion.MeGusta,
                Fecha = DateTime.UtcNow
            };

            // Act
            hilo.AgregarReaccion(reaccion);

            // Assert
            Assert.Single(hilo.Reacciones);
            Assert.Equal(reaccion.UsuarioId, hilo.Reacciones.First().UsuarioId);
            Assert.Equal(reaccion.Tipo, hilo.Reacciones.First().Tipo);
        }

        [Fact]
        public void Should_Not_Allow_Adding_Comentarios_When_Bloqueado()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var hilo = new HiloDiscusion(autorId, "Título", "Contenido");
            var comentario = new Comentario(Guid.NewGuid(), "Comentario");

            // Act
            hilo.Bloquear();

            // Assert
            Assert.True(hilo.Bloqueado);
            var exception = Assert.Throws<InvalidOperationException>(() => 
                hilo.AgregarComentario(comentario));
            Assert.Equal("No se pueden agregar comentarios a un hilo bloqueado.", exception.Message);
        }

        [Fact]
        public void Should_Not_Allow_Editing_When_Bloqueado()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var hilo = new HiloDiscusion(autorId, "Título", "Contenido original");

            // Act
            hilo.Bloquear();

            // Assert
            var exception = Assert.Throws<InvalidOperationException>(() => 
                hilo.Editar(autorId, "Contenido editado"));
            Assert.Equal("No se puede editar un hilo bloqueado.", exception.Message);
        }

        [Fact]
        public void Should_Desbloquear_Hilo_Correctly()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var hilo = new HiloDiscusion(autorId, "Título", "Contenido");

            // Act
            hilo.Bloquear();
            hilo.Desbloquear();

            // Assert
            Assert.False(hilo.Bloqueado);
        }

        [Fact]
        public void Should_QuitarDestacado_Hilo_Correctly()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var hilo = new HiloDiscusion(autorId, "Título", "Contenido");

            // Act
            hilo.Destacar();
            hilo.QuitarDestacado();

            // Assert
            Assert.False(hilo.Destacado);
        }
    }
}
