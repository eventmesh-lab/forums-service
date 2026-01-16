using System;
using forums_service.Application.Common.Interfaces;
using forums_service.Domain.Ports;
using forums_service.Infrastructure.Persistence;
using forums_service.Infrastructure.Persistence.Mappings;
using forums_service.Infrastructure.Persistence.Repositories;
using forums_service.Infrastructure.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace forums_service.Infrastructure
{
    /// <summary>
    /// Extensiones para configurar la inyección de dependencias de la capa de infraestructura.
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// Registra todos los servicios de infraestructura en el contenedor de DI.
        /// </summary>
        /// <param name="services">Colección de servicios.</param>
        /// <param name="configuration">Configuración de la aplicación.</param>
        /// <returns>La colección de servicios para encadenamiento.</returns>
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Configurar los mapeos BSON una sola vez al inicio
            BsonClassMapConfiguration.Configure();

            // Registrar la configuración de MongoDB
            services.Configure<MongoDbSettings>(
                configuration.GetSection(MongoDbSettings.SectionName));

            // Registrar el contexto de MongoDB como Singleton
            // (el cliente de MongoDB maneja su propio pool de conexiones)
            services.AddSingleton<MongoDbContext>();
            services.AddScoped<IApplicationDbContext, ApplicationDbContext>();

            // Registrar los repositorios como Scoped
            services.AddScoped<IForoRepository, ForoRepository>();

            // Tickets-service HTTP client
            services.Configure<TicketsServiceOptions>(
                configuration.GetSection(TicketsServiceOptions.SectionName));

            services.AddHttpClient<ITicketsService, TicketsService>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<TicketsServiceOptions>>().Value;
                if (string.IsNullOrWhiteSpace(options.BaseUrl))
                {
                    throw new ArgumentException("TicketsService:BaseUrl no está configurado.");
                }

                client.BaseAddress = new Uri(options.BaseUrl);
            });

            return services;
        }
    }
}
