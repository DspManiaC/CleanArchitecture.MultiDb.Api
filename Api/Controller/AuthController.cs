using Application.Interfaces;
using Azure.Core;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
  private readonly ITokenService _tokenService;

  public AuthController(ITokenService tokenService)
  {
    _tokenService = tokenService;
  }

  public record LoginRequest(string Username, string Password);

  [AllowAnonymous] // <--- Critical: Allows access without a token
  [HttpPost("login")]
  public IActionResult Login([FromBody] LoginRequest request)
  {
    // 1. Validate User (Hardcoded for demo purposes)
    // In real life, check database: _userRepo.Validate(request.Username, request.Password)
    if (request.Username == "admin" && request.Password == "password")
    {
      // 2. Generate Token
      var token = _tokenService.GenerateToken(request.Username, "Admin");
      return Ok(new { Token = token });
    }

    return Unauthorized("Invalid credentials");
  }

  [AllowAnonymous]
  [HttpGet("token")]
  public IActionResult Token()
  {
    var token = _tokenService.GenerateToken("Test", "Admin");
    return Ok(new { Token = token });
  }
}