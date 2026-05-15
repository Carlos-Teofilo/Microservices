using System.Text;
using System.Text.Json;
using App.UserContext.Data;
using App.UserContext.DTOs;
using App.UserContext.Models;
using Microsoft.AspNetCore.Mvc;

namespace App.UserContext.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class UsersController(IHttpClientFactory clientFactory) : ControllerBase
{
    private readonly IHttpClientFactory _clientFactory = clientFactory;

    [HttpPost]
    public async Task<IResult> Post(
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
    public async Task<IResult> PostProduct(
        [FromBody] CreateProductRequest request)
    {
        var jsonPayload = JsonSerializer.Serialize(new CreateProductRequest(request.Name));
        var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");
        var httpClient = _clientFactory.CreateClient("ProductService");
        var response = await httpClient.PostAsync("api/products", content);

        if (!response.IsSuccessStatusCode)
            return Results.BadRequest("Erro ao criar produto");

        var result = await response.Content.ReadAsStringAsync();

        var product = JsonSerializer.Deserialize<CreateProductResponse>(
            result, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        return Results.Created("", product);
    }
}
