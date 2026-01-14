using System;
using MediatR;

namespace forums_service.Application.Commands.PublicarComentario
{
    public record PublicarComentarioCommand : IRequest<Unit>
    {
        public Guid HiloId { get; init; }
        public Guid AutorId { get; init; }
        public string Contenido { get; init; }
        public Guid? ComentarioPadreId { get; init; }  // Para respuestas anidadas
    }
}