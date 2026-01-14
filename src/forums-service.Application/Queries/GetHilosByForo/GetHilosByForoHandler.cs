using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using forums_service.Application.Dto;
using forums_service.Domain.Ports;

namespace forums_service.Application.Queries.GetHilosByForo
{
    public class GetHilosByForoHandler : IRequestHandler<GetHilosByForoQuery, List<HiloDto>>
    {
        private readonly IForoRepository _foroRepository;

        public GetHilosByForoHandler(IForoRepository foroRepository)
        {
            _foroRepository = foroRepository ?? throw new ArgumentNullException(nameof(foroRepository));
        }

        public async Task<List<HiloDto>> Handle(GetHilosByForoQuery request, CancellationToken cancellationToken)
        {
            var foro = await _foroRepository.GetByIdAsync(request.ForoId, cancellationToken);

            if (foro == null)
            {
                return new List<HiloDto>();
            }

            var hilos = foro.Hilos;

            var hiloDtos = hilos.Select(hilo => new HiloDto
            {
                Id = hilo.Id,
                AutorId = hilo.AutorId,
                Titulo = hilo.Titulo,
                Contenido = hilo.Contenido,
                FechaPublicacion = hilo.FechaPublicacion,
                FechaEdicion = hilo.FechaEdicion,
                Destacado = hilo.Destacado,
                Bloqueado = hilo.Bloqueado,
                Comentarios = hilo.Comentarios.Select(c => new ComentarioDto
                {
                    Id = c.Id,
                    AutorId = c.AutorId,
                    Contenido = c.Contenido,
                    FechaPublicacion = c.FechaPublicacion,
                    FechaEdicion = c.FechaEdicion,
                    ComentarioPadreId = c.ComentarioPadreId,
                    Eliminado = c.Eliminado
                }).ToList(),
                Reacciones = hilo.Reacciones.ToList()
            }).ToList();

            return hiloDtos;
        }
    }
}