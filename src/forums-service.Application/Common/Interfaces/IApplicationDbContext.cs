using System;
using System.Threading;
using System.Threading.Tasks;
using forums_service.Domain.Entities;

namespace forums_service.Application.Common.Interfaces
{
    public interface IApplicationDbContext
    {
        Task<Foro> FindForoByIdAsync(Guid foroId, CancellationToken cancellationToken);
        Task<HiloDiscusion> FindHiloByIdAsync(Guid hiloId, CancellationToken cancellationToken);
        Task<Comentario> FindComentarioByIdAsync(Guid comentarioId, CancellationToken cancellationToken);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}