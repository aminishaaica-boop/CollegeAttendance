using CollegeAttendance.Domain.Entities;
using CollegeAttendance.Domain.Interfaces;
using CollegeAttendance.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CollegeAttendance.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _db;

    public UserRepository(AppDbContext db)
    {
        _db = db;
    }

    public List<User> GetAll()
    {
        return _db.Users
            .Include(u => u.Role)
            .Include(u => u.UserDetails)
            .ToList();
    }

    public User? GetById(int id)
    {
        return _db.Users
            .Include(u => u.Role)
            .Include(u => u.UserDetails)
            .FirstOrDefault(u => u.Id == id);
    }

    public User? GetByUserName(string userName)
    {
        return _db.Users
            .Include(u => u.Role)
            .Include(u => u.UserDetails)
            .FirstOrDefault(u => u.UserName == userName);
    }

    public bool AnyUsers()
    {
        return _db.Users.Any();
    }

    public bool UserNameExists(string userName, int? excludeId)
    {
        return _db.Users.Any(u => u.UserName == userName && (!excludeId.HasValue || u.Id != excludeId.Value));
    }

    public bool EmailExists(string email, int? excludeId)
    {
        return _db.Users.Any(u => u.Email == email && (!excludeId.HasValue || u.Id != excludeId.Value));
    }

    public bool HasAttendance(int userId)
    {
        return _db.Attendances.Any(a => a.UserId == userId || a.RecordedBy == userId);
    }

    public void Add(User user)
    {
        _db.Users.Add(user);
        _db.SaveChanges();      // saves User and UserDetails together
    }

    public void Update(User user)
    {
        _db.SaveChanges();
    }

    public void Delete(User user)
    {
        _db.Users.Remove(user);
        _db.SaveChanges();
    }
}