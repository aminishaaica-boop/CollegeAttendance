using System.ComponentModel.DataAnnotations;

namespace CollegeAttendance.Application.DTOs;

public class RoleDto
{
    public int RoleId { get; set; }
    [Required, StringLength(50)] public string RoleName { get; set; } = string.Empty;
    public string? Description { get; set; }
}