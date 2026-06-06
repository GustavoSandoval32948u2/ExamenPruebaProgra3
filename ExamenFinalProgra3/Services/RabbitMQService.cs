using RabbitMQ.Client;
using System.Text;

namespace ExamenFinalProgra3.Services;

public class RabbitMQService
{
    private const string QueueName = "paquetes";

    public void EnviarMensaje(string mensaje)
    {
        try
        {
            var factory = new ConnectionFactory()
            {
                HostName = "localhost",
                Port = 5673,
                UserName = "guest",
                Password = "guest"
            };

            using var connection = factory.CreateConnection();
            using var channel = connection.CreateModel();

            channel.QueueDeclare(
                queue: QueueName,
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null);

            var body = Encoding.UTF8.GetBytes(mensaje);

            channel.BasicPublish(
                exchange: "",
                routingKey: QueueName,
                basicProperties: null,
                body: body);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[RabbitMQ ERROR] {ex.Message}");
        }
    }
}