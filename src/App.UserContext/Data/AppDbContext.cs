using App.UserContext.Models;
using Microsoft.EntityFrameworkCore;

namespace App.UserContext.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options)
    : DbContext(options)
{
    public DbSet<User> Users { get; set; }
}
