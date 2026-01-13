using System;
using System.Threading;
using System.Threading.Tasks;
using forums_service.Application.Commands.PublicarHilo;
using forums_service.Application.Common.Interfaces;
using forums_service.Domain.Entities;
using forums_service.Domain.Enums;
using forums_service.Domain.Ports;
using forums_service.Domain.ValueObjects;
using Moq;
using Xunit;

namespace forums_service.Application.Tests.Commands.PublicarHilo
{
    public class PublicarHiloCommandHandlerTests
    {
        private readonly Mock<IForoRepository> _mockRepo;
        private readonly Mock<ITicketsService> _mockTicketsService;
        private readonly PublicarHiloHandler _handler;

        public PublicarHiloCommandHandlerTests()
        {
            _mockRepo = new Mock<IForoRepository>();
            _mockTicketsService = new Mock<ITicketsService>();
            _handler = new PublicarHiloHandler(_mockRepo.Object, _mockTicketsService.Object);
        }

        [Fact]
        public async Task Handle_ShouldThrowException_WhenUserHasNoTicket()
        {
            // Arrange
            var command = new PublicarHiloCommand
            {
                ForoId = Guid.NewGuid(),
                AutorId = Guid.NewGuid(),
                Titulo = "Test Hilo",
                Contenido = "Contenido"
            };

            var foro = new Foro(Guid.NewGuid(), "Foro Test", "Desc", ConfiguracionForo.Crear(false, false, false, 500));
            _mockRepo.Setup(r => r.GetByIdAsync(command.ForoId, It.IsAny<CancellationToken>()))
                     .ReturnsAsync(foro);

            _mockTicketsService.Setup(t => t.VerificarTicketConfirmadoAsync(command.AutorId, foro.EventoId, It.IsAny<CancellationToken>()))
                               .ReturnsAsync(false);

            // Act & Assert
            await Assert.ThrowsAsync<UnauthorizedAccessException>(() => _handler.Handle(command, CancellationToken.None));
        }

        [Fact]
        public async Task Handle_ShouldPublishHilo_WhenUserHasTicket()
        {
            // Arrange
            var command = new PublicarHiloCommand
            {
                ForoId = Guid.NewGuid(),
                AutorId = Guid.NewGuid(),
                Titulo = "Test Hilo",
                Contenido = "Contenido"
            };

            var foro = new Foro(Guid.NewGuid(), "Foro Test", "Desc", ConfiguracionForo.Crear(false, false, false, 500));
            _mockRepo.Setup(r => r.GetByIdAsync(command.ForoId, It.IsAny<CancellationToken>()))
                     .ReturnsAsync(foro);

            _mockTicketsService.Setup(t => t.VerificarTicketConfirmadoAsync(command.AutorId, foro.EventoId, It.IsAny<CancellationToken>()))
                               .ReturnsAsync(true);

            _mockRepo.Setup(r => r.UpdateAsync(foro, It.IsAny<CancellationToken>()))
                     .Returns(Task.CompletedTask);

            // Act
            var result = await _handler.Handle(command, CancellationToken.None);

            // Assert
            Assert.NotEqual(Guid.Empty, result);
            _mockRepo.Verify(r => r.UpdateAsync(foro, It.IsAny<CancellationToken>()), Times.Once);
        }
    }
}
