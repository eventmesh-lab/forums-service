namespace forums_service.Infrastructure.Persistence
{
    /// <summary>
    /// Configuración para la conexión a MongoDB.
    /// Estas propiedades se enlazan desde la sección "MongoDbSettings" de appsettings.json.
    /// </summary>
    public class MongoDbSettings
    {
        /// <summary>
        /// Nombre de la sección de configuración en appsettings.json.
        /// </summary>
        public const string SectionName = "MongoDbSettings";

        /// <summary>
        /// Cadena de conexión a MongoDB.
        /// Ejemplo: "mongodb://usuario:contraseña@localhost:27017"
        /// </summary>
        public string ConnectionString { get; set; } = string.Empty;

        /// <summary>
        /// Nombre de la base de datos a utilizar.
        /// </summary>
        public string DatabaseName { get; set; } = string.Empty;
    }
}
