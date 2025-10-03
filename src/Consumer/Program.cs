using System.Text;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using RabbitMQ.Client.Exceptions;

var rabbitHost = Environment.GetEnvironmentVariable("RABBIT_HOST") ?? "rabbitmq";
var queueName = Environment.GetEnvironmentVariable("RABBIT_QUEUE") ?? "demo-queue";

var factory = new ConnectionFactory() { HostName = rabbitHost };

IConnection ConnectWithRetry(ConnectionFactory f)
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
            Console.WriteLine($"Cannot reach broker: {ex.Message}. Retrying in 2s...");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Connection error: {ex.Message}. Retrying in 2s...");
        }
        Task.Delay(2000).Wait();
    }
}

using var connection = ConnectWithRetry(factory);
using var channel = connection.CreateModel();

channel.QueueDeclare(queue: queueName, durable: false, exclusive: false, autoDelete: false, arguments: null);

Console.WriteLine($"Consumer ready, queue '{queueName}'");

var consumer = new EventingBasicConsumer(channel);
consumer.Received += (model, ea) =>
{
    var body = ea.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);
    Console.WriteLine($"[x] Received: {message}");
};

channel.BasicConsume(queue: queueName, autoAck: true, consumer: consumer);

Console.WriteLine("Press Ctrl+C to exit");
await Task.Delay(-1);
