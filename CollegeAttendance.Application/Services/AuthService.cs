using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using AutoMapper;
using CollegeAttendance.Application.DTOs;
using CollegeAttendance.Application.Interfaces;
using CollegeAttendance.Domain.Entities;
using CollegeAttendance.Domain.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace CollegeAttendance.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _users;
    private readonly IRoleRepository _roles;
    private readonly IMapper _mapper;
    private readonly IConfiguration _config;

    public AuthService(IUserRepository users, IRoleRepository roles, IMapper mapper, IConfiguration config)
    {
        _users = users;
        _roles = roles;
        _mapper = mapper;
        _config = config;
    }

    public Result<LoginResponseDto> Login(LoginDto dto)
    {
        var user = _users.GetByUserName(dto.UserName);

        if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
            return Result<LoginResponseDto>.Fail(401, "Invalid user name or password");

        var response = new LoginResponseDto
        {
            Token = CreateToken(user),
            UserId = user.Id,
            UserName = user.UserName,
            FullName = user.UserDetails != null ? user.UserDetails.FullName : user.UserName,
            Role = user.Role.RoleName
        };

        return Result<LoginResponseDto>.Ok(response);
    }

    // One-time use: creates the 3 roles and the first Admin when there are no users
    public Result<string> SetupAdmin(CreateUserDto dto)
    {
        if (_users.AnyUsers())
            return Result<string>.Fail(400, "Setup already done");

        if (!_roles.Any())
        {
            _roles.AddRange(new List<Role>
            {
                new Role { RoleName = "Admin",   Description = "System administrator" },
                new Role { RoleName = "Faculty", Description = "Teaching staff" },
                new Role { RoleName = "Student", Description = "Enrolled student" }
            });
        }

        var adminRole = _roles.GetByName("Admin");
        if (adminRole == null)
            return Result<string>.Fail(400, "Admin role not found");

        dto.RoleId = adminRole.RoleId;

        var user = _mapper.Map<User>(dto);
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password);
        _users.Add(user);

        return Result<string>.Ok("Admin created. Now login.");
    }

    private string CreateToken(User user)
    {
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.UserName),
            new Claim(ClaimTypes.Role, user.Role.RoleName)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["Jwt:Key"]!));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}