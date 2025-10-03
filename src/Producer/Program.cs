using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Exceptions;

var rabbitHost = Environment.GetEnvironmentVariable("RABBIT_HOST") ?? "rabbitmq";
var queueName = Environment.GetEnvironmentVariable("RABBIT_QUEUE") ?? "demo-queue";

var factory = new ConnectionFactory() { HostName = rabbitHost };

async Task<IConnection> ConnectWithRetryAsync(ConnectionFactory f)
{
    while (true)
    {
        try
        {
            var conn = f.CreateConnection();
            Console.WriteLine($"Connected to RabbitMQ at {rabbitHost}");
            return conn;
        }
        catch (BrokerUnreachableException ex)
        {
            Console.WriteLine($"Cannot reach broker: {ex.Message}. Retrying in 3s...");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Connection error: {ex.Message}. Retrying in 3s...");
        }
        await Task.Delay(3000);
    }
}

using var connection = await ConnectWithRetryAsync(factory);
using var channel = connection.CreateModel();

channel.QueueDeclare(queue: queueName, durable: false, exclusive: false, autoDelete: false, arguments: null);

Console.WriteLine($"Producer ready, queue '{queueName}'");

int i = 1;
while (true)
{
    var message = $"Message #{i} at {DateTime.Now:O}";
    var body = Encoding.UTF8.GetBytes(message);
 // connect RBMQ
    channel.BasicPublish(exchange: "", routingKey: queueName, basicProperties: null, body: body);
    Console.WriteLine($"[x] Sent: {message}");
    i++;
    await Task.Delay(500);
}
