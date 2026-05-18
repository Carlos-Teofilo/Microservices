using App.UserContext.Data;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

builder.Services.AddSingleton<IConnectionFactory>(sp =>
{
    return new ConnectionFactory()
    {
        HostName = "rabbitmq_broker",
        Port = 5672,
        UserName = "guest",
        Password = "guest",
        ConsumerDispatchConcurrency = 1
    };
});

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();
app.MapGet("/user/health", () => "User service is running!");

app.Run();
