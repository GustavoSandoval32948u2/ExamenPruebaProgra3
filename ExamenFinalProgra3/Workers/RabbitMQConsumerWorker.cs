using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace ExamenFinalProgra3.Workers;

public class RabbitMQConsumerWorker : BackgroundService
{
    private const string QueueName = "paquetes";

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var factory = new ConnectionFactory()
        {
            HostName = "localhost",
            Port = 5673,
            UserName = "guest",
            Password = "guest"
        };

        var connection = factory.CreateConnection();
        var channel = connection.CreateModel();

        channel.QueueDeclare(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null);

        var consumer = new EventingBasicConsumer(channel);

        consumer.Received += async (model, ea) =>
        {
            var mensaje = Encoding.UTF8.GetString(ea.Body.ToArray());

            Console.WriteLine($"[WORKER] {mensaje}");

            // Simulación de lógica del examen:
            if (mensaje.Contains("Paquete creado"))
            {
                Console.WriteLine("[WORKER] Estado cambiado a: EN TRÁNSITO");
            }

            await Task.CompletedTask;
        };

        channel.BasicConsume(
            queue: QueueName,
            autoAck: true,
            consumer: consumer);

        return Task.CompletedTask;
    }
}