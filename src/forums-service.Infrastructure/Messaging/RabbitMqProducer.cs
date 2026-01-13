using System;
using System.Text;
using System.Threading.Tasks;
using RabbitMQ.Client;

namespace ForumsService.Infrastructure.Messaging
{
    public class RabbitMqProducer
    {
        private readonly IConnection _connection;
        private readonly IModel _channel;

        public RabbitMqProducer(string hostName, string userName, string password)
        {
            var factory = new ConnectionFactory()
            {
                HostName = hostName,
                UserName = userName,
                Password = password
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();
        }

        public void Publish<T>(string exchange, string routingKey, T message)
        {
            var body = Encoding.UTF8.GetBytes(System.Text.Json.JsonSerializer.Serialize(message));

            _channel.BasicPublish(exchange: exchange,
                                   routingKey: routingKey,
                                   basicProperties: null,
                                   body: body);
        }

        public void Dispose()
        {
            _channel.Close();
            _connection.Close();
        }
    }
}