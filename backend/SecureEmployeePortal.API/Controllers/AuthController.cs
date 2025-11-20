using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IJwtService _jwt;
    public AuthController(IJwtService jwt) { _jwt = jwt; }

    [HttpPost("login")]
    public IActionResult Login([FromBody] LoginRequest req)
    {
        if (string.IsNullOrWhiteSpace(req.Username)) return BadRequest("username required");
        // Simple mock: 'admin' username gets Admin role
        var role = req.Username.ToLower() == "admin" ? "Admin" : "Employee";
        var token = _jwt.GenerateToken(req.Username, role);
        return Ok(new { token, role });
    }
}

public record LoginRequest(string Username, string Password);
