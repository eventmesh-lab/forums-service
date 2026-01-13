namespace forums_service.Domain.Enums
{
    /// <summary>
    /// Estado de un foro en el ciclo de vida del evento.
    /// </summary>
    public enum EstadoForo
    {
        Activo,       // Foro abierto para publicaciones
        Cerrado,      // Solo lectura, no se permiten nuevas publicaciones
        Archivado     // Foro archivado tras finalizar el evento
    }
}