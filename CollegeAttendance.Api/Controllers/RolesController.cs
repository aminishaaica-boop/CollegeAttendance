using CollegeAttendance.Application.DTOs;
using CollegeAttendance.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeAttendance.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RolesController : ApiControllerBase
{
    private readonly IRoleService _roles;

    public RolesController(IRoleService roles)
    {
        _roles = roles;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Faculty")]
    public IActionResult GetAll()
    {
        return ToResponse(_roles.GetAll());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public IActionResult Create(RoleDto dto)
    {
        return ToResponse(_roles.Create(dto));
    }
}