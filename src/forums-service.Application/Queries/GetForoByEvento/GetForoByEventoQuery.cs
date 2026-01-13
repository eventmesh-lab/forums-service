namespace Application.Queries.GetForoByEvento
{
    using System;
    using MediatR;

    public class GetForoByEventoQuery : IRequest<ForoDto>
    {
        public Guid EventoId { get; }

        public GetForoByEventoQuery(Guid eventoId)
        {
            EventoId = eventoId;
        }
    }
}