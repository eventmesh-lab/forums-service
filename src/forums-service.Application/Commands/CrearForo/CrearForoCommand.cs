using MediatR;
using System;

namespace forums_service.Application.Commands.CrearForo
{
    public record CrearForoCommand : IRequest<Guid>
    {
        public Guid EventoId { get; init; }
        public string Titulo { get; init; }
        public string Descripcion { get; init; }
        public ConfiguracionForoDto Configuracion { get; init; }
    }

    public record ConfiguracionForoDto
    {
        public bool PermitirComentariosAnonimos { get; init; }
        public bool RequiereAprobacion { get; init; }
        public bool NotificarNuevosComentarios { get; init; }
        public int MaximoCaracteresComentario { get; init; }
    }
}