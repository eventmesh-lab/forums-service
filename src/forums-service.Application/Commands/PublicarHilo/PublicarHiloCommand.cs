using MediatR;
using System;

namespace forums_service.Application.Commands.PublicarHilo
{
    public record PublicarHiloCommand : IRequest<Guid>
    {
        public Guid ForoId { get; init; }
        public Guid AutorId { get; init; }
        public string Titulo { get; init; }
        public string Contenido { get; init; }
    }
}