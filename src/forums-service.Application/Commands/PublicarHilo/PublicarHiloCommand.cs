public record PublicarHiloCommand
{
    public Guid ForoId { get; init; }
    public Guid AutorId { get; init; }
    public string Titulo { get; init; }
    public string Contenido { get; init; }
}