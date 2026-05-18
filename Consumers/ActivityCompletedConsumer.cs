
using AICoachService.BusinessLogic.Interface;
using Common.Shared.Event.Events;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace AiCoach.Consumers
{

    public class ActivityCompletedConsumer : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly IConfiguration _configuration;


        public ActivityCompletedConsumer(IServiceProvider serviceProvider, IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            _configuration = configuration;
        }


        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            string rabitMQ = _configuration.GetSection("RabbitMq")["Host"]!;

            var factory = new ConnectionFactory()
            {
                HostName = rabitMQ
            };

            IConnection? connection = null;
            while (connection == null)
            {
                try
                {
                    connection =
                        await factory.CreateConnectionAsync();
                }
                catch
                {
                    Console.WriteLine(
                        "RabbitMQ not ready. Retrying...");

                    await Task.Delay(5000);
                }
            }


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

                var activityEvent =
                    JsonSerializer.Deserialize<
                        ActivityCompletedEvent>(message);

                if (activityEvent is null)
                    return;

                // Build searchable content
                var content = BuildEmbeddingContent(activityEvent);

                using var scope = _serviceProvider.CreateScope();

                var vectorStoreService = scope.ServiceProvider
                        .GetRequiredService<
                            IVectorStoreService>();

                await vectorStoreService.StoreActivityLogAsync(activityEvent.UserId,
                        activityEvent.ActivityId,
                        content);

                Console.WriteLine(
                    $"Embedding stored for activity: " +
                    $"{activityEvent.ActivityTitle}");

                await Task.CompletedTask;
            };


            await channel.BasicConsumeAsync(
                 queue: "activity-completed",
                 autoAck: false,
                 consumer: consumer);

            await Task.Delay(
            Timeout.Infinite,
            stoppingToken);
        }

        private string BuildEmbeddingContent(
           ActivityCompletedEvent activityEvent)
        {
            return
                $"Activity '{activityEvent.ActivityTitle}' " +
                $"was marked as '{activityEvent.Status}' " +
                $"on {activityEvent.CompletedAt:dddd} " +
                $"calories burned {activityEvent.Calories} " +
                $"at {activityEvent.CompletedAt:hh:mm tt}";
        }
    }
}
