using System;
using System.Collections.Generic;
using forums_service.Application.Dto;
using MediatR;

namespace forums_service.Application.Queries.GetComentariosByHilo
{
    public class GetComentariosByHiloQuery : IRequest<List<ComentarioDto>>
    {
        public GetComentariosByHiloQuery(Guid hiloId, int page, int pageSize)
        {
            HiloId = hiloId;
            Page = page;
            PageSize = pageSize;
        }

        public Guid HiloId { get; }
        public int Page { get; }
        public int PageSize { get; }
    }
}
