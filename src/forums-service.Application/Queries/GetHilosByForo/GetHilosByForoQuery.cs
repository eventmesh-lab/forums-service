using System;
using System.Collections.Generic;
using MediatR;
using forums_service.Application.Dto;

namespace forums_service.Application.Queries.GetHilosByForo
{
    public class GetHilosByForoQuery : IRequest<List<HiloDto>>
    {
        public Guid ForoId { get; }

        public GetHilosByForoQuery(Guid foroId)
        {
            ForoId = foroId;
        }
    }
}