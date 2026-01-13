using System.Threading;
using System.Threading.Tasks;
using MediatR;
using Application.Common.Interfaces;
using Application.Dto;

namespace Application.Queries.GetForoByEvento
{
    public class GetForoByEventoHandler : IRequestHandler<GetForoByEventoQuery, ForoDto>
    {
        private readonly IApplicationDbContext _context;

        public GetForoByEventoHandler(IApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<ForoDto> Handle(GetForoByEventoQuery request, CancellationToken cancellationToken)
        {
            var foro = await _context.Foros
                .FindAsync(new object[] { request.EventoId }, cancellationToken);

            if (foro == null)
            {
                return null; // Or throw an exception if preferred
            }

            return new ForoDto
            {
                Id = foro.Id,
                EventoId = foro.EventoId,
                Titulo = foro.Titulo,
                Descripcion = foro.Descripcion,
                Estado = foro.Estado.ToString(),
                FechaCreacion = foro.FechaCreacion,
                Configuracion = foro.Configuracion
            };
        }
    }
}