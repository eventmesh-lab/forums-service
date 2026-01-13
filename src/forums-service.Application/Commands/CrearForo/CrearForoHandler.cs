using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using forums_service.Domain.Entities;
using forums_service.Domain.Enums;
using forums_service.Domain.Ports;
using forums_service.Domain.ValueObjects;

namespace forums_service.Application.Commands.CrearForo
{
    public class CrearForoHandler : IRequestHandler<CrearForoCommand, Guid>
    {
        private readonly IForoRepository _repository;

        public CrearForoHandler(IForoRepository repository)
        {
            _repository = repository;
        }

        public async Task<Guid> Handle(CrearForoCommand request, CancellationToken cancellationToken)
        {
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

            await _repository.AddAsync(foro, cancellationToken);

            return foro.Id;
        }
    }
}