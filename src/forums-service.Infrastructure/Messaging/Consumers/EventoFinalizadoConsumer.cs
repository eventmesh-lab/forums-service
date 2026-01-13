using System;
using System.Threading.Tasks;
using forums_service.Domain.Ports;
using forums_service.Infrastructure.Messaging.Messages;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace forums_service.Infrastructure.Messaging.Consumers
{
    /// <summary>
    /// Consumer de MassTransit que maneja el evento cuando un evento externo finaliza.
    /// Cierra el foro asociado al evento.
    /// </summary>
    public class EventoFinalizadoConsumer : IConsumer<EventoFinalizado>
    {
        private readonly IForoRepository _foroRepository;
        private readonly ILogger<EventoFinalizadoConsumer> _logger;

        public EventoFinalizadoConsumer(
            IForoRepository foroRepository,
            ILogger<EventoFinalizadoConsumer> logger)
        {
            _foroRepository = foroRepository ?? throw new ArgumentNullException(nameof(foroRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task Consume(ConsumeContext<EventoFinalizado> context)
        {
            var message = context.Message;

            _logger.LogInformation("Procesando evento finalizado: {EventoId}", message.EventoId);

            var foro = await _foroRepository.GetByEventoIdAsync(message.EventoId, context.CancellationToken);

            if (foro != null)
            {
                foro.Cerrar();
                await _foroRepository.UpdateAsync(foro, context.CancellationToken);
                _logger.LogInformation("Foro {ForoId} cerrado tras finalizar evento {EventoId}", foro.Id, message.EventoId);
            }
            else
            {
                _logger.LogWarning("No se encontró foro para el evento {EventoId}", message.EventoId);
            }
        }
    }
}
