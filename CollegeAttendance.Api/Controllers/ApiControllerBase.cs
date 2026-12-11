using System.Security.Claims;
using CollegeAttendance.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace CollegeAttendance.Api.Controllers;

public abstract class ApiControllerBase : ControllerBase
{
    protected int CurrentUserId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    protected string CurrentRole => User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

    protected IActionResult ToResponse<T>(Result<T> result)
    {
        if (!result.Success)
            return StatusCode(result.StatusCode, new { message = result.Message });

        return StatusCode(result.StatusCode, result.Data);
    }
}