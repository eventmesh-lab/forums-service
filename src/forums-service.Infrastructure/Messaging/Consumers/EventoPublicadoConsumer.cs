using System;
using System.Threading;
using System.Threading.Tasks;
using MassTransit;
using Microsoft.Extensions.Logging;
using YourNamespace.Application.Commands.CrearForo;

namespace YourNamespace.Infrastructure.Messaging.Consumers
{
    public class EventoPublicadoConsumer : IConsumer<EventoPublicado>
    {
        private readonly ICommandHandler<CrearForoCommand> _crearForoHandler;
        private readonly ILogger<EventoPublicadoConsumer> _logger;

        public EventoPublicadoConsumer(ICommandHandler<CrearForoCommand> crearForoHandler, ILogger<EventoPublicadoConsumer> logger)
        {
            _crearForoHandler = crearForoHandler;
            _logger = logger;
        }

        public async Task Consume(ConsumeContext<EventoPublicado> context)
        {
            var evento = context.Message;

            var command = new CrearForoCommand
            {
                EventoId = evento.EventoId,
                Titulo = evento.Titulo,
                Descripcion = evento.Descripcion,
                Configuracion = new ConfiguracionForoDto
                {
                    PermitirComentariosAnonimos = false,
                    RequiereAprobacion = true,
                    NotificarNuevosComentarios = true,
                    MaximoCaracteresComentario = 2000
                }
            };

            try
            {
                await _crearForoHandler.Handle(command, CancellationToken.None);
                _logger.LogInformation($"Foro creado para el evento {evento.EventoId}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error al crear foro para el evento {evento.EventoId}");
                throw; // Rethrow to allow MassTransit to handle the error
            }
        }
    }
}