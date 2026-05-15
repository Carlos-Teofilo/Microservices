using System.ComponentModel.DataAnnotations;

namespace App.ProductContext.DTOs;

public record CreateProductRequest(
    string Name);
