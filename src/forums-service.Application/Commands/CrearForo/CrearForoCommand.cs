namespace Application.Commands.CrearForo
{
    public record CrearForoCommand
    {
        public Guid EventoId { get; init; }
        public string Titulo { get; init; }
        public string Descripcion { get; init; }
        public ConfiguracionForoDto Configuracion { get; init; }
    }

    public class ConfiguracionForoDto
    {
        public bool PermitirComentariosAnonimos { get; init; }
        public bool RequiereAprobacion { get; init; }
        public bool NotificarNuevosComentarios { get; init; }
        public int MaximoCaracteresComentario { get; init; }
    }
}