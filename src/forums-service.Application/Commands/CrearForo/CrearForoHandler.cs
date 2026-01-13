using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Application.Common.Interfaces;
using forums_service.Domain.Entities;
using forums_service.Domain.Enums;
using forums_service.Domain.ValueObjects;

namespace Application.Commands.CrearForo
{
    public class CrearForoHandler : IRequestHandler<CrearForoCommand>
    {
        private readonly IApplicationDbContext _context;

        public CrearForoHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Unit> Handle(CrearForoCommand request, CancellationToken cancellationToken)
        {
            // Bug 5: Foro tiene setters privados; se debe usar su constructor.
            var configuracion = ConfiguracionForo.Crear(
                request.Configuracion.PermitirComentariosAnonimos,
                request.Configuracion.RequiereAprobacion,
                request.Configuracion.NotificarNuevosComentarios,
                request.Configuracion.MaximoCaracteresComentario);

            var foro = new Foro(
                request.EventoId,
                request.Titulo,
                request.Descripcion,
                configuracion);

            await _context.AddForoAsync(foro, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return Unit.Value;
        }
    }
}