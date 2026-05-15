using App.ProductContext.Models;
using Microsoft.EntityFrameworkCore;

namespace App.ProductContext.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<Product> Products { get; set; }
}
