using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using YourNamespace.Application.Common.Interfaces;
using YourNamespace.Domain.Entities;
using YourNamespace.Domain.Events;

namespace YourNamespace.Application.Commands.CrearForo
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
            var foro = new Foro
            {
                Id = Guid.NewGuid(),
                EventoId = request.EventoId,
                Titulo = request.Titulo,
                Descripcion = request.Descripcion,
                Estado = EstadoForo.Activo,
                FechaCreacion = DateTime.UtcNow,
                Configuracion = new ConfiguracionForo
                {
                    PermitirComentariosAnonimos = request.Configuracion.PermitirComentariosAnonimos,
                    RequiereAprobacion = request.Configuracion.RequiereAprobacion,
                    NotificarNuevosComentarios = request.Configuracion.NotificarNuevosComentarios,
                    MaximoCaracteresComentario = request.Configuracion.MaximoCaracteresComentario
                }
            };

            _context.Foros.Add(foro);
            await _context.SaveChangesAsync(cancellationToken);

            // Emitir evento de dominio
            var foroCreadoEvent = new ForoCreado
            {
                ForoId = foro.Id,
                EventoId = foro.EventoId,
                FechaCreacion = foro.FechaCreacion
            };

            // Aquí se debería publicar el evento a través de un bus de eventos

            return Unit.Value;
        }
    }
}