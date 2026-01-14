using System;
using Xunit;
using forums_service.Domain.ValueObjects;

namespace forums_service.Domain.Tests.ValueObjects
{
    public class ConfiguracionForoTests
    {
        [Fact]
        public void Should_Have_Correct_Default_Values()
        {
            // Arrange & Act
            var configuracion = ConfiguracionForo.Crear(
                permitirComentariosAnonimos: false,
                requiereAprobacion: false,
                notificarNuevosComentarios: false,
                maximoCaracteresComentario: 0);

            // Assert
            Assert.False(configuracion.PermitirComentariosAnonimos);
            Assert.False(configuracion.RequiereAprobacion);
            Assert.False(configuracion.NotificarNuevosComentarios);
            Assert.Equal(0, configuracion.MaximoCaracteresComentario);
        }

        [Fact]
        public void Should_Create_With_Valid_MaximoCaracteresComentario()
        {
            // Arrange
            const bool permitirComentariosAnonimos = false;
            const bool requiereAprobacion = false;
            const bool notificarNuevosComentarios = false;
            const int maximoCaracteresComentario = 500;

            // Act
            var configuracion = ConfiguracionForo.Crear(
                permitirComentariosAnonimos,
                requiereAprobacion,
                notificarNuevosComentarios,
                maximoCaracteresComentario);

            // Assert
            Assert.Equal(maximoCaracteresComentario, configuracion.MaximoCaracteresComentario);
            Assert.Equal(permitirComentariosAnonimos, configuracion.PermitirComentariosAnonimos);
            Assert.Equal(requiereAprobacion, configuracion.RequiereAprobacion);
            Assert.Equal(notificarNuevosComentarios, configuracion.NotificarNuevosComentarios);
        }

        [Fact]
        public void Should_Throw_When_MaximoCaracteresComentario_Is_Negative()
        {
            // Arrange
            const bool permitirComentariosAnonimos = false;
            const bool requiereAprobacion = false;
            const bool notificarNuevosComentarios = false;
            const int maximoCaracteresComentario = -1;

            // Act & Assert
            Assert.Throws<ArgumentOutOfRangeException>(() => ConfiguracionForo.Crear(
                permitirComentariosAnonimos,
                requiereAprobacion,
                notificarNuevosComentarios,
                maximoCaracteresComentario));
        }
    }
}
