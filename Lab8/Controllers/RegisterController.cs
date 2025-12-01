using Lab8.Models;
using Microsoft.AspNetCore.Mvc;

namespace Lab8.Controllers;

[ApiController]
[Route("api/register")]
public class RegisterController : ControllerBase
{
    [HttpPost]
    public IActionResult Post(RegisterRequest request)
    {
        return Ok(new
        {
            Message = "Registration received",
            User = new { request.Name, request.Email, request.Age }
        });
    }
}

