using System;
using System.Threading;
using System.Threading.Tasks;

namespace forums_service.Application.Common.Interfaces
{
    public interface ITicketsService
    {
        Task<bool> VerificarTicketConfirmadoAsync(Guid usuarioId, Guid eventoId, CancellationToken cancellationToken);
    }
}
