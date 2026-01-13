public class HiloDiscusion : Entity
{
    public Guid Id { get; private set; }
    public Guid AutorId { get; private set; }
    public string Titulo { get; private set; }
    public string Contenido { get; private set; }
    public DateTime FechaPublicacion { get; private set; }
    public DateTime? FechaEdicion { get; private set; }
    public bool Destacado { get; private set; }
    public bool Bloqueado { get; private set; }
    public IReadOnlyList<Comentario> Comentarios { get; private set; }
    public IReadOnlyList<Reaccion> Reacciones { get; private set; }

    public HiloDiscusion(Guid autorId, string titulo, string contenido)
    {
        Id = Guid.NewGuid();
        AutorId = autorId;
        Titulo = titulo;
        Contenido = contenido;
        FechaPublicacion = DateTime.UtcNow;
        Comentarios = new List<Comentario>();
        Reacciones = new List<Reaccion>();
        Destacado = false;
        Bloqueado = false;
    }

    public void Editar(string nuevoContenido)
    {
        Contenido = nuevoContenido;
        FechaEdicion = DateTime.UtcNow;
    }

    public void Destacar()
    {
        Destacado = true;
    }

    public void Bloquear()
    {
        Bloqueado = true;
    }

    public void AgregarComentario(Comentario comentario)
    {
        ((List<Comentario>)Comentarios).Add(comentario);
    }

    public void AgregarReaccion(Reaccion reaccion)
    {
        ((List<Reaccion>)Reacciones).Add(reaccion);
    }
}