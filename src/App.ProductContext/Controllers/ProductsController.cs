using App.ProductContext.Models;
using App.ProductContext.Data;
using App.ProductContext.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace App.ProductContext.Controllers;

[ApiController]
[Route("/api/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpPost]
    public async Task<IResult> Post(
        [FromBody] CreateProductRequest request,
        [FromServices] AppDbContext context)
    {
        var product = new Product
        {
            Name = request.Name,
        };

        await context.Products.AddAsync(product);
        await context.SaveChangesAsync();

        return Results.Created(
            "/{id:guid}", new CreateProductResponse(
                product.Id, product.Name));
    }

    [HttpGet]
    public async Task<IResult> GetAll(
        [FromServices] AppDbContext context
    )
    {
        var products = await context.Products
            .AsNoTracking()
            .ToListAsync();

        return Results.Ok(products);
    }
}
