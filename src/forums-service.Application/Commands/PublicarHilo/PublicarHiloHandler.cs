using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using YourNamespace.Application.Commands.PublicarHilo;
using YourNamespace.Domain.Entities;
using YourNamespace.Domain.Events;
using YourNamespace.Infrastructure.Persistence;

namespace YourNamespace.Application.Commands.PublicarHilo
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
            var foro = await _context.Foros.FindAsync(request.ForoId);

            if (foro == null || foro.Estado != EstadoForo.Activo)
            {
                throw new Exception("El foro no existe o no está activo.");
            }

            var hilo = new HiloDiscusion
            {
                Id = Guid.NewGuid(),
                AutorId = request.AutorId,
                Titulo = request.Titulo,
                Contenido = request.Contenido,
                FechaPublicacion = DateTime.UtcNow,
                Destacado = false,
                Bloqueado = false
            };

            foro.AgregarHilo(hilo);
            await _context.SaveChangesAsync(cancellationToken);

            await _mediator.Publish(new HiloPublicado
            {
                HiloId = hilo.Id,
                ForoId = foro.Id,
                AutorId = hilo.AutorId,
                Titulo = hilo.Titulo
            }, cancellationToken);

            return Unit.Value;
        }
    }
}