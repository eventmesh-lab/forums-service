using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using YourNamespace.Application.Dto;
using YourNamespace.Application.Common.Interfaces;

namespace YourNamespace.Application.Queries.GetHilosByForo
{
    public class GetHilosByForoHandler : IRequestHandler<GetHilosByForoQuery, List<HiloDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetHilosByForoHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<HiloDto>> Handle(GetHilosByForoQuery request, CancellationToken cancellationToken)
        {
            var foro = await _context.Foros.FindAsync(request.ForoId);

            if (foro == null)
            {
                return new List<HiloDto>();
            }

            var hilos = foro.Hilos;

            var hiloDtos = new List<HiloDto>();
            foreach (var hilo in hilos)
            {
                hiloDtos.Add(new HiloDto
                {
                    Id = hilo.Id,
                    AutorId = hilo.AutorId,
                    Titulo = hilo.Titulo,
                    Contenido = hilo.Contenido,
                    FechaPublicacion = hilo.FechaPublicacion,
                    FechaEdicion = hilo.FechaEdicion,
                    Destacado = hilo.Destacado,
                    Bloqueado = hilo.Bloqueado
                });
            }

            return hiloDtos;
        }
    }
}