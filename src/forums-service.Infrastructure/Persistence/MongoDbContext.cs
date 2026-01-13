using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MongoDB.Driver;

namespace Infrastructure.Persistence
{
    public class MongoDbContext : IApplicationDbContext
    {
        private readonly IMongoDatabase _database;

        public MongoDbContext(IConfiguration configuration)
        {
            var client = new MongoClient(configuration.GetConnectionString("MongoDb"));
            _database = client.GetDatabase(configuration["MongoDbSettings:DatabaseName"]);
        }

        public IMongoCollection<Foro> Foros => _database.GetCollection<Foro>("foros");
        public IMongoCollection<HiloDiscusion> Hilos => _database.GetCollection<HiloDiscusion>("hilos");
        public IMongoCollection<Comentario> Comentarios => _database.GetCollection<Comentario>("comentarios");
    }
}