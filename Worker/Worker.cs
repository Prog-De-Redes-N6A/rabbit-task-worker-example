using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace Worker
{
    internal class Worker
    {
        static async Task Main(string[] args)
        {
            var factory = new ConnectionFactory() { HostName = "localhost" };
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync("task_queue", false, false, false, null);

            Console.WriteLine(" [*] Waiting for messages...");

            var consumer = new AsyncEventingBasicConsumer(channel);

            consumer.ReceivedAsync += async Task (model, ea) =>
            {
                var body = ea.Body.ToArray();
                var message = Encoding.UTF8.GetString(body);
                Console.WriteLine($" [x] Received {message}");
                int dots = message.Split('.').Length - 1;
                await Task.Delay(dots*1000);
                Console.WriteLine(" [x] Done");
            };

            await channel.BasicConsumeAsync("task_queue", true, consumer);
            Console.WriteLine("Press [enter] to exit...");
            Console.ReadLine();
        }
    }
}
