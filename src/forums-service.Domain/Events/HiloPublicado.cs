using System;

public record HiloPublicado : IDomainEvent
{
    public Guid HiloId { get; init; }
    public Guid ForoId { get; init; }
    public Guid AutorId { get; init; }
    public string Titulo { get; init; }
    public DateTime FechaPublicacion { get; init; }
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;

    public HiloPublicado(Guid hiloId, Guid foroId, Guid autorId, string titulo)
    {
        HiloId = hiloId;
        ForoId = foroId;
        AutorId = autorId;
        Titulo = titulo;
        FechaPublicacion = DateTime.UtcNow;
    }
}