using System.ComponentModel.DataAnnotations;

namespace Lab8.Models;

public class Product
{
    public int Id { get; set; }

    [Required, MinLength(3)]
    public string Name { get; set; } = null!;

    [Range(0.01, double.MaxValue)]
    public decimal Price { get; set; }
}

