public class Comentario : Entity
{
    public Guid Id { get; private set; }
    public Guid AutorId { get; private set; }
    public string Contenido { get; private set; }
    public DateTime FechaPublicacion { get; private set; }
    public DateTime? FechaEdicion { get; private set; }
    public Guid? ComentarioPadreId { get; private set; }
    public bool Eliminado { get; private set; }
    public IReadOnlyList<Reaccion> Reacciones { get; private set; }

    public Comentario(Guid autorId, string contenido, Guid? comentarioPadreId = null)
    {
        Id = Guid.NewGuid();
        AutorId = autorId;
        Contenido = contenido;
        FechaPublicacion = DateTime.UtcNow;
        ComentarioPadreId = comentarioPadreId;
        Eliminado = false;
        Reacciones = new List<Reaccion>();
    }

    public void Editar(string nuevoContenido)
    {
        Contenido = nuevoContenido;
        FechaEdicion = DateTime.UtcNow;
    }

    public void Eliminar()
    {
        Eliminado = true;
    }

    public void AgregarReaccion(Reaccion reaccion)
    {
        ((List<Reaccion>)Reacciones).Add(reaccion);
    }
}