using ImportacaoClientes.Application.DTOs;
using ImportacaoClientes.Application.Interfaces;
using Newtonsoft.Json;
using RabbitMQ.Client;
using System.Text;

namespace ImportacaoClientes.Infrastructure.Messaging
{
    public class RabbitMQProducer(IConnectionFactory connectionFactory) : IRabbitMqProducer
    {
        private readonly IConnectionFactory _connectionFactory = connectionFactory;

        public Task PublicarMensagemAsync(ImportMessageDto mensagem)
        {
            if (!TestConnection())
            {
                throw new InvalidOperationException("Unable to establish a connection to Broker.");
            }

            try
            {
                using var connection = _connectionFactory.CreateConnection();
                using var channel = connection.CreateModel();
                string queueName = "import-cliente";
                channel.QueueDeclare(queue: queueName,
                                     durable: true,
                                     exclusive: false,
                                     autoDelete: false,
                                     arguments: null);

                var jsonMessage = JsonConvert.SerializeObject(
                    mensagem,
                    new JsonSerializerSettings
                    {
                        ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                        NullValueHandling = NullValueHandling.Ignore
                    }
                );

                var properties = channel.CreateBasicProperties();
                properties.Persistent = true;

                var body = Encoding.UTF8.GetBytes(jsonMessage);

                channel.BasicPublish(
                     exchange: "",
                     routingKey: queueName,
                     basicProperties: properties,
                     body: body);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Error sending message", ex);
            }

            return Task.CompletedTask;
        }
        public bool TestConnection()
        {
            using var connection = _connectionFactory.CreateConnection();
            return connection.IsOpen;
        }
    }
}
