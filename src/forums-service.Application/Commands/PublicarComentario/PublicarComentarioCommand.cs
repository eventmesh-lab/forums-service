public record PublicarComentarioCommand
{
    public Guid HiloId { get; init; }
    public Guid AutorId { get; init; }
    public string Contenido { get; init; }
    public Guid? ComentarioPadreId { get; init; }  // Para respuestas anidadas
}