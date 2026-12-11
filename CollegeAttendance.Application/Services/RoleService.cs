using AutoMapper;
using CollegeAttendance.Application.DTOs;
using CollegeAttendance.Application.Interfaces;
using CollegeAttendance.Domain.Entities;
using CollegeAttendance.Domain.Interfaces;

namespace CollegeAttendance.Application.Services;

public class RoleService : IRoleService
{
    private readonly IRoleRepository _roles;
    private readonly IMapper _mapper;

    public RoleService(IRoleRepository roles, IMapper mapper)
    {
        _roles = roles;
        _mapper = mapper;
    }

    public Result<List<RoleDto>> GetAll()
    {
        return Result<List<RoleDto>>.Ok(_mapper.Map<List<RoleDto>>(_roles.GetAll()));
    }

    public Result<RoleDto> Create(RoleDto dto)
    {
        if (_roles.NameExists(dto.RoleName))
            return Result<RoleDto>.Fail(409, "Role already exists");

        var role = _mapper.Map<Role>(dto);
        role.RoleId = 0;
        _roles.Add(role);

        return Result<RoleDto>.Ok(_mapper.Map<RoleDto>(role));
    }
}