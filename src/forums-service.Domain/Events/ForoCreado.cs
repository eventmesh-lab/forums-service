public record ForoCreado : DomainEvent
{
    public Guid ForoId { get; init; }
    public Guid EventoId { get; init; }
    public DateTime FechaCreacion { get; init; }
}