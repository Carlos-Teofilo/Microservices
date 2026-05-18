using System.Text;
using System.Text.Json;
using App.ProductContext.Data;
using App.ProductContext.DTOs;
using App.ProductContext.Models;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;

namespace App.ProductContext.Consumer;

public class ProductCreatedConsumer(
    ConnectionFactory connectionFactory,
    IServiceProvider serviceProvider) : BackgroundService
{
    private readonly IConnectionFactory _connectionFactory = connectionFactory;
    private readonly IServiceProvider _serviceProvider = serviceProvider;
    private const string QueueName = "product-created";

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var connection = await _connectionFactory.CreateConnectionAsync(stoppingToken);
        using var channel = await connection.CreateChannelAsync(cancellationToken: stoppingToken);

        await channel.QueueDeclareAsync(
            queue: QueueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            cancellationToken: stoppingToken);

        var consumer = new AsyncEventingBasicConsumer(channel);

        consumer.ReceivedAsync += async (model, ea) =>
        {
            var body = ea.Body.ToArray();
            var message = Encoding.UTF8.GetString(body);

            var productRequest = JsonSerializer.Deserialize<CreateProductRequest>(message);

            if (productRequest != null)
                try
                {
                    using (var scope = _serviceProvider.CreateAsyncScope())
                    {
                        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();

                        var product = new Product
                        {
                            Name = productRequest.Name
                        };

                        await dbContext.Products.AddAsync(product);
                        await dbContext.SaveChangesAsync();

                        await channel.BasicAckAsync(ea.DeliveryTag, multiple: false);
                    }
                }
                catch (Exception ex)
                {
                    await channel.BasicNackAsync(ea.DeliveryTag, multiple: false, requeue: true);
                }
        };

        await channel.BasicConsumeAsync(queue: QueueName, autoAck: false, consumer: consumer, cancellationToken: stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
            await Task.Delay(1000, stoppingToken);
    }
}
