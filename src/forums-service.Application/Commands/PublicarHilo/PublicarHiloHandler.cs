using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Application.Common.Interfaces;
using forums_service.Domain.Entities;
using forums_service.Domain.Enums;

namespace Application.Commands.PublicarHilo
{
    public class PublicarHiloHandler : IRequestHandler<PublicarHiloCommand>
    {
        private readonly IApplicationDbContext _context;
        private readonly IMediator _mediator;

        public PublicarHiloHandler(IApplicationDbContext context, IMediator mediator)
        {
            _context = context;
            _mediator = mediator;
        }

        public async Task<Unit> Handle(PublicarHiloCommand request, CancellationToken cancellationToken)
        {
            var foro = await _context.FindForoByIdAsync(request.ForoId, cancellationToken);

            if (foro == null || foro.Estado != EstadoForo.Activo)
            {
                throw new InvalidOperationException("El foro no existe o no está activo.");
            }

            // Bug 6: HiloDiscusion tiene setters privados; se debe usar su constructor.
            var hilo = new HiloDiscusion(
                request.AutorId,
                request.Titulo,
                request.Contenido);

            foro.AgregarHilo(hilo);
            await _context.SaveChangesAsync(cancellationToken);

            // Publicación del evento HiloPublicado se delega a capa de infraestructura leyendo DomainEvents.
            return Unit.Value;
        }
    }
}