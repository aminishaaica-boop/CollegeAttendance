using CollegeAttendance.Application.DTOs;

namespace CollegeAttendance.Application.Interfaces;

public interface IAuthService
{
    Result<LoginResponseDto> Login(LoginDto dto);
    Result<string> SetupAdmin(CreateUserDto dto);
}