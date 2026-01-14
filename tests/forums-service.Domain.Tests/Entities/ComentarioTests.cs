using System;
using System.Linq;
using Xunit;
using forums_service.Domain.Entities;
using forums_service.Domain.ValueObjects;
using forums_service.Domain.Enums;

namespace forums_service.Domain.Tests.Entities
{
    public class ComentarioTests
    {
        [Fact]
        public void Should_Create_Comentario_With_Valid_Parameters()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var contenido = "Este es un comentario de prueba";

            // Act
            var comentario = new Comentario(autorId, contenido);

            // Assert
            Assert.NotEqual(Guid.Empty, comentario.Id);
            Assert.Equal(autorId, comentario.AutorId);
            Assert.Equal(contenido, comentario.Contenido);
            Assert.True(comentario.FechaPublicacion <= DateTime.UtcNow);
            Assert.Null(comentario.FechaEdicion);
            Assert.Null(comentario.ComentarioPadreId);
            Assert.False(comentario.Eliminado);
            Assert.NotNull(comentario.Reacciones);
            Assert.Empty(comentario.Reacciones);
        }

        [Fact]
        public void Should_Create_Comentario_With_ParentId_For_Nested_Comments()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var contenido = "Este es un comentario de respuesta";
            var comentarioPadreId = Guid.NewGuid();

            // Act
            var comentario = new Comentario(autorId, contenido, comentarioPadreId);

            // Assert
            Assert.Equal(comentarioPadreId, comentario.ComentarioPadreId);
            Assert.Equal(autorId, comentario.AutorId);
            Assert.Equal(contenido, comentario.Contenido);
        }

        [Fact]
        public void Should_Support_Nested_Comment_Hierarchy()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var comentarioPadreId = Guid.NewGuid();
            var comentarioAbueloId = Guid.NewGuid();

            // Act
            var comentarioPadre = new Comentario(autorId, "Comentario padre", comentarioAbueloId);
            var comentarioHijo = new Comentario(autorId, "Comentario hijo", comentarioPadreId);

            // Assert
            Assert.Equal(comentarioAbueloId, comentarioPadre.ComentarioPadreId);
            Assert.Equal(comentarioPadreId, comentarioHijo.ComentarioPadreId);
        }

        [Fact]
        public void Should_Edit_Contenido_And_Update_FechaEdicion()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var comentario = new Comentario(autorId, "Contenido original");
            var nuevoContenido = "Contenido editado";

            // Act
            comentario.Editar(autorId, nuevoContenido);

            // Assert
            Assert.Equal(nuevoContenido, comentario.Contenido);
            Assert.NotNull(comentario.FechaEdicion);
            Assert.True(comentario.FechaEdicion >= comentario.FechaPublicacion);
            Assert.True(comentario.FechaEdicion <= DateTime.UtcNow);
        }

        [Fact]
        public void Should_Allow_Multiple_Edits()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var comentario = new Comentario(autorId, "Contenido original");

            // Act
            comentario.Editar(autorId, "Primera edición");
            var primeraFechaEdicion = comentario.FechaEdicion;
            System.Threading.Thread.Sleep(10); // Pequeña pausa para asegurar diferencia de tiempo
            comentario.Editar(autorId, "Segunda edición");

            // Assert
            Assert.Equal("Segunda edición", comentario.Contenido);
            Assert.NotNull(comentario.FechaEdicion);
            Assert.True(comentario.FechaEdicion >= primeraFechaEdicion);
        }

        [Fact]
        public void Should_Allow_Only_Author_To_Edit()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var otroUsuarioId = Guid.NewGuid();
            var comentario = new Comentario(autorId, "Contenido original");

            // Act & Assert
            Assert.Equal(autorId, comentario.AutorId);
            Assert.NotEqual(otroUsuarioId, comentario.AutorId);
            
            // Validar que solo el autor puede editar
            var exception = Assert.Throws<UnauthorizedAccessException>(() => 
                comentario.Editar(otroUsuarioId, "Contenido modificado"));
            Assert.Equal("Solo el autor del comentario puede editarlo.", exception.Message);
        }

        [Fact]
        public void Should_Not_Allow_Editing_Deleted_Comentario()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var comentario = new Comentario(autorId, "Contenido original");

            // Act
            comentario.Eliminar();

            // Assert
            var exception = Assert.Throws<InvalidOperationException>(() => 
                comentario.Editar(autorId, "Contenido editado"));
            Assert.Equal("No se puede editar un comentario eliminado.", exception.Message);
        }

        [Fact]
        public void Should_Eliminar_Comentario_Correctly()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var comentario = new Comentario(autorId, "Contenido");

            // Act
            comentario.Eliminar();

            // Assert
            Assert.True(comentario.Eliminado);
        }

        [Fact]
        public void Should_Add_Reaccion_Correctly()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var comentario = new Comentario(autorId, "Contenido");
            var reaccion = new Reaccion
            {
                UsuarioId = Guid.NewGuid(),
                Tipo = TipoReaccion.MeGusta,
                Fecha = DateTime.UtcNow
            };

            // Act
            comentario.AgregarReaccion(reaccion);

            // Assert
            Assert.Single(comentario.Reacciones);
            Assert.Equal(reaccion.UsuarioId, comentario.Reacciones.First().UsuarioId);
            Assert.Equal(reaccion.Tipo, comentario.Reacciones.First().Tipo);
        }

        [Fact]
        public void Should_Add_Multiple_Reacciones_Correctly()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var comentario = new Comentario(autorId, "Contenido");
            var reaccion1 = new Reaccion
            {
                UsuarioId = Guid.NewGuid(),
                Tipo = TipoReaccion.MeGusta,
                Fecha = DateTime.UtcNow
            };
            var reaccion2 = new Reaccion
            {
                UsuarioId = Guid.NewGuid(),
                Tipo = TipoReaccion.MeEncanta,
                Fecha = DateTime.UtcNow
            };

            // Act
            comentario.AgregarReaccion(reaccion1);
            comentario.AgregarReaccion(reaccion2);

            // Assert
            Assert.Equal(2, comentario.Reacciones.Count);
        }

        [Fact]
        public void Should_Maintain_Original_Contenido_When_Not_Edited()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var contenidoOriginal = "Contenido original";
            var comentario = new Comentario(autorId, contenidoOriginal);

            // Act & Assert
            Assert.Equal(contenidoOriginal, comentario.Contenido);
            Assert.Null(comentario.FechaEdicion);
        }

        [Fact]
        public void Should_Create_Comentario_Without_Parent_As_Root_Comment()
        {
            // Arrange
            var autorId = Guid.NewGuid();
            var contenido = "Comentario raíz";

            // Act
            var comentario = new Comentario(autorId, contenido);

            // Assert
            Assert.Null(comentario.ComentarioPadreId);
            Assert.Equal(contenido, comentario.Contenido);
        }
    }
}
