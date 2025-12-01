using System.ComponentModel.DataAnnotations;

namespace Lab8.Models;

public class CreateProductRequest
{
    [Required, MinLength(3)]
    public string Name { get; set; } = null!;

    [Range(0.01, 10000)]
    public decimal Price { get; set; }
}

public class AddCartItemRequest
{
    [Required]
    public int ProductId { get; set; }

    [Required]
    [Range(1, 100)]
    public int Quantity { get; set; }
}

