using CollegeAttendance.Application.DTOs;

namespace CollegeAttendance.Application.Interfaces;

public interface IAttendanceService
{
    Result<List<AttendanceDto>> GetAll(int? userId, string? course, int currentUserId, string role);
    Result<AttendanceDto> GetById(int id, int currentUserId, string role);
    Result<AttendanceDto> Create(CreateAttendanceDto dto, int currentUserId);
    Result<bool> Update(int id, UpdateAttendanceDto dto, int currentUserId, string role);
    Result<bool> Delete(int id);
}