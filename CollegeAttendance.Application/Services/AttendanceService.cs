using AutoMapper;
using CollegeAttendance.Application.DTOs;
using CollegeAttendance.Application.Interfaces;
using CollegeAttendance.Domain.Entities;
using CollegeAttendance.Domain.Interfaces;

namespace CollegeAttendance.Application.Services;

public class AttendanceService : IAttendanceService
{
    private readonly IAttendanceRepository _attendance;
    private readonly IUserRepository _users;
    private readonly IMapper _mapper;

    public AttendanceService(IAttendanceRepository attendance, IUserRepository users, IMapper mapper)
    {
        _attendance = attendance;
        _users = users;
        _mapper = mapper;
    }

    // Admin: all   Faculty: students only   Student: own records only
    public Result<List<AttendanceDto>> GetAll(int? userId, string? course, int currentUserId, string role)
    {
        var list = _attendance.GetAll();

        if (role == "Student")
            list = list.Where(a => a.UserId == currentUserId).ToList();
        else if (role == "Faculty")
            list = list.Where(a => a.User.Role.RoleName == "Student").ToList();

        if (userId.HasValue && role != "Student")
            list = list.Where(a => a.UserId == userId.Value).ToList();

        if (!string.IsNullOrWhiteSpace(course))
            list = list.Where(a => a.Course == course).ToList();

        list = list.OrderByDescending(a => a.Date).ThenBy(a => a.UserId).ToList();
        return Result<List<AttendanceDto>>.Ok(_mapper.Map<List<AttendanceDto>>(list));
    }

    public Result<AttendanceDto> GetById(int id, int currentUserId, string role)
    {
        var item = _attendance.GetById(id);
        if (item == null)
            return Result<AttendanceDto>.Fail(404, "Attendance not found");

        if (role == "Student" && item.UserId != currentUserId)
            return Result<AttendanceDto>.Fail(403, "You do not have permission");

        if (role == "Faculty" && item.User.Role.RoleName != "Student")
            return Result<AttendanceDto>.Fail(403, "You do not have permission");

        return Result<AttendanceDto>.Ok(_mapper.Map<AttendanceDto>(item));
    }

    // Admin and Faculty add attendance for students only
    public Result<AttendanceDto> Create(CreateAttendanceDto dto, int currentUserId)
    {
        var student = _users.GetById(dto.UserId);
        if (student == null || student.Role.RoleName != "Student")
            return Result<AttendanceDto>.Fail(400, "Attendance can only be recorded for a student");

        if (_attendance.Exists(dto.UserId, dto.Date, dto.Course, null))
            return Result<AttendanceDto>.Fail(409, "Attendance already recorded for this student, date and course");

        var attendance = _mapper.Map<Attendance>(dto);
        attendance.RecordedBy = currentUserId;
        _attendance.Add(attendance);

        var saved = _attendance.GetById(attendance.AttendanceId);
        return Result<AttendanceDto>.Created(_mapper.Map<AttendanceDto>(saved));
    }

    public Result<bool> Update(int id, UpdateAttendanceDto dto, int currentUserId, string role)
    {
        var item = _attendance.GetById(id);
        if (item == null)
            return Result<bool>.Fail(404, "Attendance not found");

        if (role == "Faculty" && item.User.Role.RoleName != "Student")
            return Result<bool>.Fail(403, "You do not have permission");

        if (_attendance.Exists(item.UserId, dto.Date, dto.Course, id))
            return Result<bool>.Fail(409, "Attendance already recorded for this student, date and course");

        item.Date = dto.Date;
        item.Status = dto.Status;
        item.Course = dto.Course;
        item.RecordedBy = currentUserId;

        _attendance.Update(item);
        return Result<bool>.NoContent();
    }

    public Result<bool> Delete(int id)
    {
        var item = _attendance.GetById(id);
        if (item == null)
            return Result<bool>.Fail(404, "Attendance not found");

        _attendance.Delete(item);
        return Result<bool>.NoContent();
    }
}