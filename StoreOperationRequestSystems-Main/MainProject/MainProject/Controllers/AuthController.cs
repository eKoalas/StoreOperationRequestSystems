using MainProject.Service.Abstract;
using MainProject.Service.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace MainProject.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public IActionResult Login(LoginRequestDto request)
    {
        var token = _authService.Login(request.Username, request.Password);
        if (token == null)
            return Unauthorized("Kullanıcı adı veya şifre hatalı.");

        return Ok(new { token });
    }

    [HttpPost("register")]
    public IActionResult Register(RegisterRequestDto request)
    {
        var ok = _authService.Register(request.Username, request.Password);
        if (!ok)
            return BadRequest("Bu kullanıcı adı zaten alınmış.");

        return Ok("Kayıt başarılı.");
    }

    [Authorize]
    [HttpGet("users")]
    public IActionResult GetUsers()
    {
        return Ok(_authService.GetAllUsers());
    }
}
