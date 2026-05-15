namespace App.UserContext.DTOs;

public record CreateUserResponse(
    Guid Id,
    string Name,
    string Email
);
