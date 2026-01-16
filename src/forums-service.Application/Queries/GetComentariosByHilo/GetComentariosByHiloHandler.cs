using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using forums_service.Application.Common.Interfaces;
using forums_service.Application.Dto;
using MediatR;

namespace forums_service.Application.Queries.GetComentariosByHilo
{
    public class GetComentariosByHiloHandler : IRequestHandler<GetComentariosByHiloQuery, List<ComentarioDto>>
    {
        private readonly IApplicationDbContext _context;

        public GetComentariosByHiloHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ComentarioDto>> Handle(GetComentariosByHiloQuery request, CancellationToken cancellationToken)
        {
            var hilo = await _context.FindHiloByIdAsync(request.HiloId, cancellationToken);
            if (hilo == null)
            {
                return new List<ComentarioDto>();
            }

            var page = Math.Max(1, request.Page);
            var pageSize = Math.Clamp(request.PageSize, 1, 100);
            var skip = (page - 1) * pageSize;

            return hilo.Comentarios
                .OrderBy(c => c.FechaPublicacion)
                .Skip(skip)
                .Take(pageSize)
                .Select(c => new ComentarioDto
                {
                    Id = c.Id,
                    AutorId = c.AutorId,
                    Contenido = c.Contenido,
                    FechaPublicacion = c.FechaPublicacion,
                    FechaEdicion = c.FechaEdicion,
                    ComentarioPadreId = c.ComentarioPadreId,
                    Eliminado = c.Eliminado
                })
                .ToList();
        }
    }
}
