using CollegeAttendance.Application.DTOs;
using CollegeAttendance.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeAttendance.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UsersController : ApiControllerBase
{
    private readonly IUserService _users;

    public UsersController(IUserService users)
    {
        _users = users;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Faculty")]
    public IActionResult GetAll([FromQuery] int? roleId)
    {
        return ToResponse(_users.GetAll(roleId, CurrentRole));
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        return ToResponse(_users.GetById(id, CurrentUserId, CurrentRole));
    }

    // Only Admin and Faculty can add users. Student is blocked here.
    [HttpPost]
    [Authorize(Roles = "Admin,Faculty")]
    public IActionResult Create(CreateUserDto dto)
    {
        return ToResponse(_users.Create(dto, CurrentRole));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Update(int id, UpdateUserDto dto)
    {
        return ToResponse(_users.Update(id, dto));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        return ToResponse(_users.Delete(id, CurrentUserId));
    }
}