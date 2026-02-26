using AuthApi.Data;
using Microsoft.AspNetCore.Mvc;
using AuthApi.Models;
using Microsoft.EntityFrameworkCore;

namespace AuthApi.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AccountController : ControllerBase
{
    private readonly AuthDbContext _db;

    public AccountController(AuthDbContext db)
    {
        _db = db;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(User newUser)
    {
        // Cek apakah username sudah ada (Flowchart Hal 3)
        if (await _db.Users.AnyAsync(u => u.Username == newUser.Username))
        {
            return BadRequest("Notification failed to register: Username exists.");
        }

        _db.Users.Add(newUser); // Insert data
        await _db.SaveChangesAsync();
        return Ok("Notification success to register");
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(User loginData)
    {
        // Cek user tersedia (Flowchart Hal 4)
        var user = await _db.Users.FirstOrDefaultAsync(u =>
            u.Username == loginData.Username && u.Password == loginData.Password);

        if (user == null)
        {
            return Unauthorized("Notification failed to login");
        }

        return Ok("Notification success to login");
    }
}
