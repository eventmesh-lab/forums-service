using System;
using System.Threading;
using System.Threading.Tasks;
using forums_service.Application.Commands.CrearForo;
using forums_service.Domain.Entities;
using forums_service.Domain.Ports;
using Moq;
using Xunit;

namespace forums_service.Application.Tests.Commands.CrearForo
{
    public class CrearForoCommandHandlerTests
    {
        private readonly Mock<IForoRepository> _mockRepo;
        private readonly CrearForoHandler _handler;

        public CrearForoCommandHandlerTests()
        {
            _mockRepo = new Mock<IForoRepository>();
            _handler = new CrearForoHandler(_mockRepo.Object);
        }

        [Fact]
        public async Task Handle_ShouldCreateForoAndReturnId_WhenCommandIsValid()
        {
            // Arrange
            var command = new CrearForoCommand
            {
                EventoId = Guid.NewGuid(),
                Titulo = "Test Forum",
                Descripcion = "Description for test forum",
                Configuracion = new ConfiguracionForoDto
                {
                    PermitirComentariosAnonimos = false,
                    RequiereAprobacion = true,
                    NotificarNuevosComentarios = false,
                    MaximoCaracteresComentario = 500
                }
            };

            _mockRepo.Setup(r => r.AddAsync(It.IsAny<Foro>(), It.IsAny<CancellationToken>()))
                     .ReturnsAsync((Foro f, CancellationToken ct) => f);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotEqual(Guid.Empty, result);
            _mockRepo.Verify(r => r.AddAsync(It.Is<Foro>(f => 
                f.EventoId == command.EventoId && 
                f.Titulo == command.Titulo), It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
