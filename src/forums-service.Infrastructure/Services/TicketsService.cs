using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using forums_service.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace forums_service.Infrastructure.Services
{
    /// <summary>
    /// Implementación HTTP de ITicketsService que consulta tickets-service.
    /// </summary>
    public class TicketsService : ITicketsService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<TicketsService> _logger;

        public TicketsService(HttpClient httpClient, IOptions<TicketsServiceOptions> options, ILogger<TicketsService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;

            var baseUrl = options?.Value?.BaseUrl;
            if (string.IsNullOrWhiteSpace(baseUrl))
            {
                throw new ArgumentException("TicketsService:BaseUrl no está configurado.");
            }

            _httpClient.BaseAddress = new Uri(baseUrl);
        }

        public async Task<bool> VerificarTicketConfirmadoAsync(Guid usuarioId, Guid eventoId, CancellationToken cancellationToken)
        {
            var requestUri = $"api/tickets/check-access?eventId={eventoId}&userId={usuarioId}";

            using var response = await _httpClient.GetAsync(requestUri, cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return false; // No hay ticket para ese usuario/evento
            }

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("TicketsService devolvió estado {StatusCode} para usuario {UsuarioId} y evento {EventoId}", response.StatusCode, usuarioId, eventoId);
                return false;
            }

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            if (string.IsNullOrWhiteSpace(content))
            {
                return false;
            }

            try
            {
                var payload = JsonSerializer.Deserialize<TicketAccessResponse>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                return payload?.HasAccess == true;
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "No se pudo deserializar la respuesta de tickets-service");
                return false;
            }
        }

        private sealed class TicketAccessResponse
        {
            public bool HasAccess { get; set; }
            public string? Status { get; set; }
        }
    }
}
