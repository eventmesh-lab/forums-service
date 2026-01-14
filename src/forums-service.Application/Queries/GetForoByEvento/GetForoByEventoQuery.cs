using System;
using MediatR;
using forums_service.Application.Dto;

namespace forums_service.Application.Queries.GetForoByEvento
{
    public class GetForoByEventoQuery : IRequest<ForoDto?>
    {
        public Guid EventoId { get; }

        public GetForoByEventoQuery(Guid eventoId)
        {
            EventoId = eventoId;
        }
    }
}