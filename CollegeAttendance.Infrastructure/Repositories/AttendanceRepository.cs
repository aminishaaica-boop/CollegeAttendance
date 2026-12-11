using CollegeAttendance.Domain.Entities;
using CollegeAttendance.Domain.Interfaces;
using CollegeAttendance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CollegeAttendance.Infrastructure.Repositories;

public class AttendanceRepository : IAttendanceRepository
{
    private readonly AppDbContext _db;

    public AttendanceRepository(AppDbContext db)
    {
        _db = db;
    }

    private IQueryable<Attendance> WithDetails()
    {
        return _db.Attendances
            .Include(a => a.User).ThenInclude(u => u.UserDetails)
            .Include(a => a.User).ThenInclude(u => u.Role)
            .Include(a => a.Recorder);
    }

    public List<Attendance> GetAll()
    {
        return WithDetails().ToList();
    }

    public Attendance? GetById(int id)
    {
        return WithDetails().FirstOrDefault(a => a.AttendanceId == id);
    }

    public bool Exists(int userId, DateOnly date, string course, int? excludeId)
    {
        return _db.Attendances.Any(a => a.UserId == userId && a.Date == date && a.Course == course
                                        && (!excludeId.HasValue || a.AttendanceId != excludeId.Value));
    }

    public void Add(Attendance attendance)
    {
        _db.Attendances.Add(attendance);
        _db.SaveChanges();
    }

    public void Update(Attendance attendance)
    {
        _db.SaveChanges();
    }

    public void Delete(Attendance attendance)
    {
        _db.Attendances.Remove(attendance);
        _db.SaveChanges();
    }
}