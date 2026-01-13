using System;

public record Reaccion
{
    public Guid UsuarioId { get; init; }
    public TipoReaccion Tipo { get; init; }
    public DateTime Fecha { get; init; }
}