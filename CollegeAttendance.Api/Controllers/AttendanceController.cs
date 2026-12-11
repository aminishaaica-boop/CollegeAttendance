using CollegeAttendance.Application.DTOs;
using CollegeAttendance.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CollegeAttendance.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AttendanceController : ApiControllerBase
{
    private readonly IAttendanceService _attendance;

    public AttendanceController(IAttendanceService attendance)
    {
        _attendance = attendance;
    }

    [HttpGet]
    public IActionResult GetAll([FromQuery] int? userId, [FromQuery] string? course)
    {
        return ToResponse(_attendance.GetAll(userId, course, CurrentUserId, CurrentRole));
    }

    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        return ToResponse(_attendance.GetById(id, CurrentUserId, CurrentRole));
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Faculty")]
    public IActionResult Create(CreateAttendanceDto dto)
    {
        return ToResponse(_attendance.Create(dto, CurrentUserId));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Faculty")]
    public IActionResult Update(int id, UpdateAttendanceDto dto)
    {
        return ToResponse(_attendance.Update(id, dto, CurrentUserId, CurrentRole));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public IActionResult Delete(int id)
    {
        return ToResponse(_attendance.Delete(id));
    }
}