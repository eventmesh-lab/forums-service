public class Foro : AggregateRoot
{
    public Guid Id { get; private set; }
    public Guid EventoId { get; private set; }
    public string Titulo { get; private set; }
    public string Descripcion { get; private set; }
    public EstadoForo Estado { get; private set; }
    public DateTime FechaCreacion { get; private set; }
    public IReadOnlyList<HiloDiscusion> Hilos { get; private set; }
    public ConfiguracionForo Configuracion { get; private set; }

    public Foro(Guid eventoId, string titulo, string descripcion, ConfiguracionForo configuracion)
    {
        Id = Guid.NewGuid();
        EventoId = eventoId;
        Titulo = titulo;
        Descripcion = descripcion;
        Estado = EstadoForo.Activo;
        FechaCreacion = DateTime.UtcNow;
        Configuracion = configuracion;
        Hilos = new List<HiloDiscusion>();
    }

    public void Cerrar()
    {
        Estado = EstadoForo.Cerrado;
    }

    public void Archivar()
    {
        Estado = EstadoForo.Archivado;
    }

    public void AgregarHilo(HiloDiscusion hilo)
    {
        if (Estado != EstadoForo.Activo)
        {
            throw new InvalidOperationException("No se pueden agregar hilos a un foro que no está activo.");
        }
        ((List<HiloDiscusion>)Hilos).Add(hilo);
    }
}