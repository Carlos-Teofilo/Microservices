using App.UserContext.Data;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseNpgsql(connectionString);
});

builder.Services.AddHttpClient("ProductService", client =>
{
    client.BaseAddress = new Uri("http://productservice:8080/");
});

builder.Services.AddControllers();

var app = builder.Build();

app.MapControllers();
app.MapGet("/user/health", () => "User service is running!");

app.Run();
