using System;

public record ForoCreado : IDomainEvent
{
    public Guid ForoId { get; init; }
    public Guid EventoId { get; init; }
    public DateTime FechaCreacion { get; init; }
    public DateTime OccurredOn { get; init; } = DateTime.UtcNow;
}