public class HiloDto
{
    public Guid Id { get; set; }
    public Guid AutorId { get; set; }
    public string Titulo { get; set; }
    public string Contenido { get; set; }
    public DateTime FechaPublicacion { get; set; }
    public DateTime? FechaEdicion { get; set; }
    public bool Destacado { get; set; }
    public bool Bloqueado { get; set; }
    public IReadOnlyList<ComentarioDto> Comentarios { get; set; }
    public IReadOnlyList<Reaccion> Reacciones { get; set; }
}