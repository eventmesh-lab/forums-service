using System;

public record ComentarioPublicado : IDomainEvent
{
    public Guid ComentarioId { get; init; }
    public Guid HiloId { get; init; }
    public Guid AutorId { get; init; }
    public Guid? ComentarioPadreId { get; init; }
    public DateTime FechaPublicacion { get; init; }
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}