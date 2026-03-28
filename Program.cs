using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

// NEW async connection
var factory = new ConnectionFactory() { HostName = "localhost" };

var connection = await factory.CreateConnectionAsync();
var channel = await connection.CreateChannelAsync();

// Queue
await channel.QueueDeclareAsync(
    queue: "message",
    durable: true,
    exclusive: false,
    autoDelete: false,
    arguments: null
);

// 🔥 PRODUCER
for (int i = 0; i < 5; i++)
{
    var message = $"Message {i}";
    var body = Encoding.UTF8.GetBytes(message);

    await channel.BasicPublishAsync(
        exchange: "",
        routingKey: "message",
        body: body
    );

    Console.WriteLine($"Sent: {message}");
}

// 🔥 CONSUMER
var consumer = new AsyncEventingBasicConsumer(channel);

consumer.ReceivedAsync += async (model, ea) =>
{
    var body = ea.Body.ToArray();
    var message = Encoding.UTF8.GetString(body);

    Console.WriteLine($"Received: {message}");
    await Task.CompletedTask;
};

await channel.BasicConsumeAsync(
    queue: "message",
    autoAck: true,
    consumer: consumer
);

Console.WriteLine("Waiting...");
Console.ReadLine();