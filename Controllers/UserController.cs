using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using backend.data;
using backend.models;
using System.Text.Json.Nodes;

[Route("api/[controller]")]
[ApiController]

public class UsersController : ControllerBase
{
    private readonly AppDbContext _context;

    public UsersController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet] 
    public async Task<IActionResult> GetUsers()
    {
        var users = await _context.User.ToListAsync();
        return Ok(users);
    }

    [HttpPost]

    public async Task<IActionResult> PostUsers(User newUser)
    {
        Console.WriteLine(newUser);
        _context.User.Add(newUser);
        await _context.SaveChangesAsync();
        return Ok();
    }

}