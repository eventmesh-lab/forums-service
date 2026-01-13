using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using forums_service.Application.Common.Interfaces;
using forums_service.Domain.Entities;
using forums_service.Domain.Enums;
using forums_service.Domain.Ports;

namespace forums_service.Application.Commands.PublicarHilo
{
    public class PublicarHiloHandler : IRequestHandler<PublicarHiloCommand, Guid>
    {
        private readonly IForoRepository _repository;
        private readonly ITicketsService _ticketsService;

        public PublicarHiloHandler(IForoRepository repository, ITicketsService ticketsService)
        {
            _repository = repository;
            _ticketsService = ticketsService;
        }

        public async Task<Guid> Handle(PublicarHiloCommand request, CancellationToken cancellationToken)
        {
            var foro = await _repository.GetByIdAsync(request.ForoId, cancellationToken);
            if (foro == null)
            {
                throw new InvalidOperationException("El foro no existe.");
            }

            var hasTicket = await _ticketsService.VerificarTicketConfirmadoAsync(request.AutorId, foro.EventoId, cancellationToken);
            if (!hasTicket)
            {
                throw new UnauthorizedAccessException("El usuario no tiene un ticket confirmado para este evento.");
            }

            var hilo = new HiloDiscusion(
                request.AutorId,
                request.Titulo,
                request.Contenido);

            foro.AgregarHilo(hilo);

            await _repository.UpdateAsync(foro, cancellationToken);

            return hilo.Id;
        }
    }
}