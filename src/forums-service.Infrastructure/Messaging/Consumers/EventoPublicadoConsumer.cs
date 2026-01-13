using System;
using System.Threading.Tasks;
using forums_service.Domain.Entities;
using forums_service.Domain.Ports;
using forums_service.Domain.ValueObjects;
using forums_service.Infrastructure.Messaging.Messages;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace forums_service.Infrastructure.Messaging.Consumers
{
    /// <summary>
    /// Consumer de MassTransit que maneja la creación de foros cuando se publica un nuevo evento.
    /// </summary>
    public class EventoPublicadoConsumer : IConsumer<EventoPublicado>
    {
        private readonly IForoRepository _foroRepository;
        private readonly ILogger<EventoPublicadoConsumer> _logger;

        public EventoPublicadoConsumer(
            IForoRepository foroRepository,
            ILogger<EventoPublicadoConsumer> logger)
        {
            _foroRepository = foroRepository ?? throw new ArgumentNullException(nameof(foroRepository));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public async Task Consume(ConsumeContext<EventoPublicado> context)
        {
            var evento = context.Message;

            _logger.LogInformation("Procesando evento publicado: {EventoId} - {Titulo}", evento.EventoId, evento.Titulo);

            // Verificar si ya existe un foro para este evento
            var existeForo = await _foroRepository.ExistsByEventoIdAsync(evento.EventoId, context.CancellationToken);
            if (existeForo)
            {
                _logger.LogWarning("Ya existe un foro para el evento {EventoId}", evento.EventoId);
                return;
            }

            // Crear configuración por defecto para el foro
            var configuracion = ConfiguracionForo.Crear(
                permitirComentariosAnonimos: false,
                requiereAprobacion: false,
                notificarNuevosComentarios: true,
                maximoCaracteresComentario: 2000);

            // Crear el foro
            var foro = new Foro(
                evento.EventoId,
                $"Foro: {evento.Titulo}",
                evento.Descripcion ?? $"Foro de discusión para el evento {evento.Titulo}",
                configuracion);

            await _foroRepository.AddAsync(foro, context.CancellationToken);

            _logger.LogInformation("Foro {ForoId} creado para el evento {EventoId}", foro.Id, evento.EventoId);
        }
    }
}
