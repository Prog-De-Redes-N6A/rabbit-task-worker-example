using RabbitMQ.Client;
using System.Text;

namespace NewTask
{
    internal class NewTask
    {
        static async Task Main(string[] args)
        {
            var factory = new ConnectionFactory() { HostName = "localhost" };
            using var connection = await factory.CreateConnectionAsync();
            using var channel = await connection.CreateChannelAsync();

            await channel.QueueDeclareAsync("task_queue", false, false, false, null);

            Console.WriteLine(" [*] Waiting for messages...");
            while (true)
            {
                string message = GetMessage();
                if (message == "exit")
                {
                    break;
                }

                byte[] body = Encoding.UTF8.GetBytes(message);
                await channel.BasicPublishAsync(String.Empty, "task_queue", body);
                Console.WriteLine($" [x] Sent {message}");
            }

            static string GetMessage()
            {
                Console.Write("Please input a message: ");
                string message = Console.ReadLine();
                return (message.Length > 0) ? string.Join(" ", message) : "Hello world!";
            }
        }
    }
}
