using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using forums_service.Application.Common.Interfaces;
using forums_service.Domain.Entities;

namespace forums_service.Application.Commands.PublicarComentario
{
    public class PublicarComentarioHandler : IRequestHandler<PublicarComentarioCommand, Unit>
    {
        private readonly IApplicationDbContext _context;

        public PublicarComentarioHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(PublicarComentarioCommand request, CancellationToken cancellationToken)
        {
            var hilo = await _context.FindHiloByIdAsync(request.HiloId, cancellationToken);
            if (hilo == null || hilo.Bloqueado)
            {
                throw new InvalidOperationException("Hilo no encontrado o bloqueado.");
            }

            // Bug 7: Comentario tiene setters privados; se debe usar su constructor.
            var comentario = new Comentario(
                request.AutorId,
                request.Contenido,
                request.ComentarioPadreId);

            hilo.AgregarComentario(comentario);
            await _context.SaveChangesAsync(cancellationToken);

            // Publicación de ComentarioPublicado se delega a DomainEvents/infraestructura.
            return Unit.Value;
        }
    }
}