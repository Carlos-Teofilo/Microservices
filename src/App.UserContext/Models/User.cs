using System.ComponentModel.DataAnnotations;

namespace App.UserContext.Models;

public class User
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    [EmailAddress]
    public string Email { get; set; }
}
