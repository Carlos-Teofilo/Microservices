using System.ComponentModel.DataAnnotations;

namespace App.UserContext.DTOs;

public record CreateProductResponse(Guid Id, string Name);
