using System.ComponentModel.DataAnnotations;

namespace App.UserContext.DTOs;

public record CreateUserRequest(
    string Name,
    [EmailAddress] string Email
);
