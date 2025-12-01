using System.ComponentModel.DataAnnotations;

namespace Lab8.Models;

public class CartItem
{
    public int Id { get; set; }

    [Required]
    public int ProductId { get; set; }

    [Range(1, 100)]
    public int Quantity { get; set; }

    public Product Product { get; set; } = null!;
}

