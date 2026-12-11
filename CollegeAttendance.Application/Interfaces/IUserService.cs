using CollegeAttendance.Application.DTOs;

namespace CollegeAttendance.Application.Interfaces;

public interface IUserService
{
    Result<List<UserListDto>> GetAll(int? roleId, string role);
    Result<UserDetailDto> GetById(int id, int currentUserId, string role);
    Result<UserDetailDto> Create(CreateUserDto dto, string role);
    Result<bool> Update(int id, UpdateUserDto dto);
    Result<bool> Delete(int id, int currentUserId);
}