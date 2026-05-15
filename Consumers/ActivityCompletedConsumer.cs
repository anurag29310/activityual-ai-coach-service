
using Common.Shared.Event.Events;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace AiCoach.Consumers
{

    public class ActivityCompletedConsumer : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var factory = new ConnectionFactory()
            {
                HostName = "localhost"
            };

            var connection = await factory.CreateConnectionAsync();

            var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync(
                  queue: "activity-completed",
                  durable: false,
                  exclusive: false,
                  autoDelete: false,
                  arguments: null);

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async (model, ea) =>
            {
                var body = ea.Body.ToArray();

                var message =
                    Encoding.UTF8.GetString(body);

                Console.WriteLine($"Received: {message}");

                await Task.CompletedTask;
            };


            await channel.BasicConsumeAsync(
                 queue: "activity-completed",
                 autoAck: true,
                 consumer: consumer);

            await Task.Delay(
            Timeout.Infinite,
            stoppingToken);
        }
    }
}
