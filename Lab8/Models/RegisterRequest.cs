using System.ComponentModel.DataAnnotations;

namespace Lab8.Models;

public class RegisterRequest
{
    [Required, MinLength(3)]
    public string Name { get; set; } = null!;

    [Required, EmailAddress]
    public string Email { get; set; } = null!;

    [Range(18, 100)]
    public int Age { get; set; }
}

