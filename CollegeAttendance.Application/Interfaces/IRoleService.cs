using CollegeAttendance.Application.DTOs;

namespace CollegeAttendance.Application.Interfaces;

public interface IRoleService
{
    Result<List<RoleDto>> GetAll();
    Result<RoleDto> Create(RoleDto dto);
}