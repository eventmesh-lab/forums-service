using System;
using forums_service.Domain.Entities;
using forums_service.Infrastructure.Persistence.Mappings;
using Microsoft.Extensions.Options;
using MongoDB.Driver;

namespace forums_service.Infrastructure.Persistence
{
    /// <summary>
    /// Contexto de MongoDB que proporciona acceso a las colecciones de la base de datos.
    /// Inicializa los mapeos de clases al momento de construcción para mantener el dominio limpio.
    /// </summary>
    public class MongoDbContext
    {
        private readonly IMongoDatabase _database;

        /// <summary>
        /// Inicializa el contexto de MongoDB con la configuración proporcionada.
        /// </summary>
        /// <param name="settings">Configuración de conexión a MongoDB.</param>
        public MongoDbContext(IOptions<MongoDbSettings> settings)
        {
            if (settings?.Value == null)
            {
                throw new ArgumentNullException(nameof(settings), "La configuración de MongoDB es requerida.");
            }

            var mongoSettings = settings.Value;

            if (string.IsNullOrWhiteSpace(mongoSettings.ConnectionString))
            {
                throw new ArgumentException("La cadena de conexión de MongoDB no puede estar vacía.");
            }

            if (string.IsNullOrWhiteSpace(mongoSettings.DatabaseName))
            {
                throw new ArgumentException("El nombre de la base de datos de MongoDB no puede estar vacío.");
            }

            // Configurar los mapeos BSON antes de crear cualquier conexión
            BsonClassMapConfiguration.Configure();

            var client = new MongoClient(mongoSettings.ConnectionString);
            _database = client.GetDatabase(mongoSettings.DatabaseName);
        }

        /// <summary>
        /// Constructor alternativo que acepta la configuración directamente (útil para tests).
        /// </summary>
        /// <param name="connectionString">Cadena de conexión a MongoDB.</param>
        /// <param name="databaseName">Nombre de la base de datos.</param>
        public MongoDbContext(string connectionString, string databaseName)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new ArgumentException("La cadena de conexión de MongoDB no puede estar vacía.", nameof(connectionString));
            }

            if (string.IsNullOrWhiteSpace(databaseName))
            {
                throw new ArgumentException("El nombre de la base de datos de MongoDB no puede estar vacío.", nameof(databaseName));
            }

            // Configurar los mapeos BSON antes de crear cualquier conexión
            BsonClassMapConfiguration.Configure();

            var client = new MongoClient(connectionString);
            _database = client.GetDatabase(databaseName);
        }

        /// <summary>
        /// Colección de Foros.
        /// </summary>
        public IMongoCollection<Foro> Foros => _database.GetCollection<Foro>("foros");

        /// <summary>
        /// Colección de Hilos de Discusión.
        /// </summary>
        public IMongoCollection<HiloDiscusion> Hilos => _database.GetCollection<HiloDiscusion>("hilos");

        /// <summary>
        /// Colección de Comentarios.
        /// </summary>
        public IMongoCollection<Comentario> Comentarios => _database.GetCollection<Comentario>("comentarios");

        /// <summary>
        /// Proporciona acceso directo a la base de datos para operaciones avanzadas.
        /// </summary>
        public IMongoDatabase Database => _database;
    }
}
