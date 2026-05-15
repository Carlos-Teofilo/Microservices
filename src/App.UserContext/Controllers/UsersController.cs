using App.UserContext.Data;
using App.UserContext.DTOs;
using App.UserContext.Models;
using Microsoft.AspNetCore.Mvc;

namespace App.UserContext.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class UsersController : ControllerBase
{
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
}
