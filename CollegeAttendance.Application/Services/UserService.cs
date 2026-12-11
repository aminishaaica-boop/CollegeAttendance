using AutoMapper;
using CollegeAttendance.Application.DTOs;
using CollegeAttendance.Application.Interfaces;
using CollegeAttendance.Domain.Entities;
using CollegeAttendance.Domain.Interfaces;

namespace CollegeAttendance.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly IMapper _mapper;

    public UserService(IUserRepository users, IRoleRepository roles, IMapper mapper)
    {
        _users = users;
        _roles = roles;
        _mapper = mapper;
    }

    // Admin: all users (optional roleId)   Faculty: students only
    public Result<List<UserListDto>> GetAll(int? roleId, string role)
    {
        var list = _users.GetAll();

        if (role == "Faculty")
            list = list.Where(u => u.Role.RoleName == "Student").ToList();
        else if (roleId.HasValue)
            list = list.Where(u => u.RoleId == roleId.Value).ToList();

        list = list.OrderBy(u => u.Id).ToList();
        return Result<List<UserListDto>>.Ok(_mapper.Map<List<UserListDto>>(list));
    }

    // Admin: anyone   Faculty: students   Student: only themselves
    public Result<UserDetailDto> GetById(int id, int currentUserId, string role)
    {
        var user = _users.GetById(id);
        if (user == null)
            return Result<UserDetailDto>.Fail(404, "User not found");

        if (role == "Student" && user.Id != currentUserId)
            return Result<UserDetailDto>.Fail(403, "You do not have permission");

        if (role == "Faculty" && user.Role.RoleName != "Student")
            return Result<UserDetailDto>.Fail(403, "You do not have permission");

        return Result<UserDetailDto>.Ok(_mapper.Map<UserDetailDto>(user));
    }

    // Admin: any role   Faculty: Student role only
    public Result<UserDetailDto> Create(CreateUserDto dto, string role)
    {
        var targetRole = _roles.GetById(dto.RoleId);
        if (targetRole == null)
            return Result<UserDetailDto>.Fail(400, "Invalid role");

        if (role == "Faculty" && targetRole.RoleName != "Student")
            return Result<UserDetailDto>.Fail(403, "Faculty can add students only");

        if (_users.UserNameExists(dto.UserName, null))
            return Result<UserDetailDto>.Fail(409, "User name already exists");

        if (_users.EmailExists(dto.Email, null))
            return Result<UserDetailDto>.Fail(409, "Email already exists");

        var user = _mapper.Map<User>(dto);
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        _users.Add(user);

        var saved = _users.GetById(user.Id);
        return Result<UserDetailDto>.Created(_mapper.Map<UserDetailDto>(saved));
    }

    public Result<bool> Update(int id, UpdateUserDto dto)
    {
        var user = _users.GetById(id);
        if (user == null)
            return Result<bool>.Fail(404, "User not found");

        if (_roles.GetById(dto.RoleId) == null)
            return Result<bool>.Fail(400, "Invalid role");

        if (_users.UserNameExists(dto.UserName, id))
            return Result<bool>.Fail(409, "User name already exists");

        if (_users.EmailExists(dto.Email, id))
            return Result<bool>.Fail(409, "Email already exists");

        _mapper.Map(dto, user);

        if (user.UserDetails == null)
            user.UserDetails = _mapper.Map<UserDetails>(dto);
        else
            _mapper.Map(dto, user.UserDetails);

        _users.Update(user);
        return Result<bool>.NoContent();
    }

    public Result<bool> Delete(int id, int currentUserId)
    {
        if (id == currentUserId)
            return Result<bool>.Fail(400, "You cannot delete your own account");

        var user = _users.GetById(id);
        if (user == null)
            return Result<bool>.Fail(404, "User not found");

        if (_users.HasAttendance(id))
            return Result<bool>.Fail(409, "User has attendance records and cannot be deleted");

        _users.Delete(user);
        return Result<bool>.NoContent();
    }
}