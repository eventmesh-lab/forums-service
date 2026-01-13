using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using YourNamespace.Application.Common.Interfaces;
using YourNamespace.Domain.Entities;
using YourNamespace.Domain.Events;

namespace YourNamespace.Application.Commands.PublicarComentario
{
    public class PublicarComentarioHandler : IRequestHandler<PublicarComentarioCommand>
    {
        private readonly IApplicationDbContext _context;

        public PublicarComentarioHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(PublicarComentarioCommand request, CancellationToken cancellationToken)
        {
            var hilo = await _context.Hilos.FindAsync(request.HiloId);
            if (hilo == null || hilo.Bloqueado)
            {
                throw new Exception("Hilo no encontrado o bloqueado.");
            }

            var comentario = new Comentario
            {
                Id = Guid.NewGuid(),
                AutorId = request.AutorId,
                Contenido = request.Contenido,
                FechaPublicacion = DateTime.UtcNow,
                ComentarioPadreId = request.ComentarioPadreId,
                Eliminado = false
            };

            hilo.Comentarios.Add(comentario);
            await _context.SaveChangesAsync(cancellationToken);

            // Emitir evento de comentario publicado
            var comentarioPublicadoEvent = new ComentarioPublicado
            {
                ComentarioId = comentario.Id,
                HiloId = hilo.Id,
                AutorId = comentario.AutorId,
                ComentarioPadreId = comentario.ComentarioPadreId
            };

            // Aquí se debería publicar el evento a través de un bus de eventos

            return Unit.Value;
        }
    }
}