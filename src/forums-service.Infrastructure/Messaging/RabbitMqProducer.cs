using System;
using System.Text;
using System.Text.Json;
using RabbitMQ.Client;

namespace forums_service.Infrastructure.Messaging
{
    /// <summary>
    /// Productor de mensajes RabbitMQ para publicar eventos de integración.
    /// </summary>
    public class RabbitMqProducer : IDisposable
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;
        private bool _disposed;

        public RabbitMqProducer(string hostName, string userName, string password)
        {
            var factory = new ConnectionFactory
            {
                HostName = hostName,
                UserName = userName,
                Password = password
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
        }

        /// <summary>
        /// Publica un mensaje en el exchange especificado.
        /// </summary>
        /// <typeparam name="T">Tipo del mensaje a publicar.</typeparam>
        /// <param name="exchange">Nombre del exchange.</param>
        /// <param name="routingKey">Routing key para el mensaje.</param>
        /// <param name="message">Mensaje a publicar.</param>
        public void Publish<T>(string exchange, string routingKey, T message)
        {
            var body = Encoding.UTF8.GetBytes(JsonSerializer.Serialize(message));

            var properties = _channel.CreateBasicProperties();
            properties.Persistent = true;
            properties.ContentType = "application/json";

            _channel.BasicPublish(
                exchange: exchange,
                routingKey: routingKey,
                basicProperties: properties,
                body: body);
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (_disposed) return;

            if (disposing)
            {
                _channel?.Close();
                _connection?.Close();
            }

            _disposed = true;
        }
    }
}
