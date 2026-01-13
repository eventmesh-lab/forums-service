namespace forums_service.Infrastructure.Services
{
    /// <summary>
    /// Configuración para el cliente del tickets-service.
    /// </summary>
    public class TicketsServiceOptions
    {
        public const string SectionName = "TicketsService";
        public string? BaseUrl { get; set; }
    }
}
