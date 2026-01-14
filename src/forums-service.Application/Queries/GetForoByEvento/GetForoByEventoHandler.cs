using System;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using forums_service.Application.Dto;
using forums_service.Domain.Ports;

namespace forums_service.Application.Queries.GetForoByEvento
{
    public class GetForoByEventoHandler : IRequestHandler<GetForoByEventoQuery, ForoDto?>
    {
        private readonly IForoRepository _foroRepository;

        public GetForoByEventoHandler(IForoRepository foroRepository)
        {
            _foroRepository = foroRepository ?? throw new ArgumentNullException(nameof(foroRepository));
        }

        public async Task<ForoDto?> Handle(GetForoByEventoQuery request, CancellationToken cancellationToken)
        {
            var foro = await _foroRepository.GetByEventoIdAsync(request.EventoId, cancellationToken);

            if (foro == null)
            {
                return null;
            }

            return new ForoDto
            {
                Id = foro.Id,
                EventoId = foro.EventoId,
                Titulo = foro.Titulo,
                Descripcion = foro.Descripcion,
                Estado = foro.Estado.ToString(),
                FechaCreacion = foro.FechaCreacion,
                Configuracion = new ConfiguracionForoDto
                {
                    PermitirComentariosAnonimos = foro.Configuracion.PermitirComentariosAnonimos,
                    RequiereAprobacion = foro.Configuracion.RequiereAprobacion,
                    NotificarNuevosComentarios = foro.Configuracion.NotificarNuevosComentarios,
                    MaximoCaracteresComentario = foro.Configuracion.MaximoCaracteresComentario
                }
            };
        }
    }
}