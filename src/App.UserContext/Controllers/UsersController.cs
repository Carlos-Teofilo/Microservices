using System.Text;
using System.Text.Json;
using App.UserContext.Data;
using App.UserContext.DTOs;
using App.UserContext.Models;
using Microsoft.AspNetCore.Mvc;
using RabbitMQ.Client;

namespace App.UserContext.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class UsersController(
    IConnectionFactory connectionFactory
) : ControllerBase
{
    private readonly IConnectionFactory _connectionFactory = connectionFactory;

    [HttpPost]
    public async Task<IResult> CreateUserAsync(
        [FromBody] CreateUserRequest request,
        [FromServices] AppDbContext context)
    {
        var user = new User
        {
            Name = request.Name,
            Email = request.Email
        };

        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();

        return Results.Created(
            "/{id:guid}", new CreateUserResponse(
                user.Id, user.Name, user.Email));
    }

    [HttpPost("new-product")]
    public async Task<IResult> CreateProductAsync(
        [FromBody] CreateProductRequest request
    )
    {
        using var connection = await _connectionFactory.CreateConnectionAsync();
        using var channel = await connection.CreateChannelAsync();

        await channel.QueueDeclareAsync(
            queue: "product-created",
            durable: true,
            exclusive: false,
            autoDelete: false);

        var serialized = JsonSerializer.Serialize(request);
        var body = Encoding.UTF8.GetBytes(serialized);

        await channel.BasicPublishAsync(
            exchange: string.Empty,
            routingKey: "product-created",
            body: body);

        return Results.Accepted("", new { Message = "Produto criado com sucesso" });
    }
}
