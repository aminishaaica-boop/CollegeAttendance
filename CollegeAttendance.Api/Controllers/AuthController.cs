using CollegeAttendance.Application.DTOs;
using CollegeAttendance.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeAttendance.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ApiControllerBase
{
    private readonly IAuthService _auth;

    public AuthController(IAuthService auth)
    {
        _auth = auth;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public IActionResult Login(LoginDto dto)
    {
        return ToResponse(_auth.Login(dto));
    }

    [AllowAnonymous]
    [HttpPost("setup-admin")]
    public IActionResult SetupAdmin(CreateUserDto dto)
    {
        return ToResponse(_auth.SetupAdmin(dto));
    }
}