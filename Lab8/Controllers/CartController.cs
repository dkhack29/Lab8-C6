using Lab8.Data;
using Lab8.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Lab8.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CartController : ControllerBase
{
    private readonly ApplicationDbContext _dbContext;

    public CartController(ApplicationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<CartItemDto>>> Get()
    {
        var items = await BuildCartItemsAsync();
        return Ok(items);
    }

    [HttpPost]
    public async Task<ActionResult<IEnumerable<CartItemDto>>> Post(AddCartItemRequest request)
    {
        var product = await _dbContext.Products.FindAsync(request.ProductId);
        if (product == null)
        {
            return NotFound(new { Message = "Product not found" });
        }

        var cartItem = await _dbContext.CartItems
            .FirstOrDefaultAsync(item => item.ProductId == request.ProductId);

        if (cartItem == null)
        {
            cartItem = new CartItem
            {
                ProductId = request.ProductId,
                Quantity = request.Quantity
            };
            _dbContext.CartItems.Add(cartItem);
        }
        else
        {
            cartItem.Quantity += request.Quantity;
        }

        await _dbContext.SaveChangesAsync();

        return Ok(await BuildCartItemsAsync());
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<IEnumerable<CartItemDto>>> Delete(int id)
    {
        var cartItem = await _dbContext.CartItems.FindAsync(id);
        if (cartItem == null)
        {
            return NotFound();
        }

        _dbContext.CartItems.Remove(cartItem);
        await _dbContext.SaveChangesAsync();

        return Ok(await BuildCartItemsAsync());
    }

    private Task<List<CartItemDto>> BuildCartItemsAsync()
    {
        return _dbContext.CartItems
            .Include(item => item.Product)
            .AsNoTracking()
            .Select(item => new CartItemDto
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductName = item.Product.Name,
                UnitPrice = item.Product.Price,
                Quantity = item.Quantity
            })
            .ToListAsync();
    }
}

