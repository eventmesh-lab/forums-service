public record ConfiguracionForo
{
    public bool PermitirComentariosAnonimos { get; init; }
    public bool RequiereAprobacion { get; init; }
    public bool NotificarNuevosComentarios { get; init; }
    public int MaximoCaracteresComentario { get; init; }
}