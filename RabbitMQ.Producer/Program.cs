using System.Text;
using RabbitMQ.Client;

var host = Environment.GetEnvironmentVariable("RABBITMQ_HOST") ?? "localhost";
var port = int.Parse(Environment.GetEnvironmentVariable("RABBITMQ_PORT") ?? "5672");
var user = Environment.GetEnvironmentVariable("RABBITMQ_USER") ?? "guest";
var pass = Environment.GetEnvironmentVariable("RABBITMQ_PASS") ?? "guest";

var factory = new ConnectionFactory
{ 
    HostName = host,
    Port = port,
    UserName = user,
    Password = pass
};

using var connection = await factory.CreateConnectionAsync();
using var channel = await connection.CreateChannelAsync();

await channel.QueueDeclareAsync(
    queue: "message",
    durable: true,
    exclusive: false,
    autoDelete: false,
    arguments: null);

for (var i = 0; i < 10; i++)
{
    string message = $"{DateTime.UtcNow:HH:mm:ss} - {Guid.NewGuid()}";
    byte[] body = Encoding.UTF8.GetBytes(message);
    
    await channel.BasicPublishAsync(
        exchange: string.Empty,
        routingKey: "message",
        mandatory: true,
        basicProperties: new BasicProperties{ Persistent = true},
        body: body);
    
    Console.WriteLine($"Sent: {message}");
    
    await Task.Delay(1000);
}