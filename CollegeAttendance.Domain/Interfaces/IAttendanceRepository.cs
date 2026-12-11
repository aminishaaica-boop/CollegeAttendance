using CollegeAttendance.Domain.Entities;

namespace CollegeAttendance.Domain.Interfaces;

public interface IAttendanceRepository
{
    List<Attendance> GetAll();
    Attendance? GetById(int id);
    bool Exists(int userId, DateOnly date, string course, int? excludeId);
    void Add(Attendance attendance);
    void Update(Attendance attendance);
    void Delete(Attendance attendance);
}