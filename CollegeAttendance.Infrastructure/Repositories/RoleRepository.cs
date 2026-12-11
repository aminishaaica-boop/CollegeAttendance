using CollegeAttendance.Domain.Entities;
using CollegeAttendance.Domain.Interfaces;
using CollegeAttendance.Infrastructure.Data;

namespace CollegeAttendance.Infrastructure.Repositories;

public class RoleRepository : IRoleRepository
{
    private readonly AppDbContext _db;

    public RoleRepository(AppDbContext db)
    {
        _db = db;
    }

    public List<Role> GetAll()
    {
        return _db.Roles.OrderBy(r => r.RoleId).ToList();
    }

    public Role? GetById(int id)
    {
        return _db.Roles.FirstOrDefault(r => r.RoleId == id);
    }

    public Role? GetByName(string name)
    {
        return _db.Roles.FirstOrDefault(r => r.RoleName == name);
    }

    public bool Any()
    {
        return _db.Roles.Any();
    }

    public bool NameExists(string name)
    {
        return _db.Roles.Any(r => r.RoleName == name);
    }

    public void Add(Role role)
    {
        _db.Roles.Add(role);
        _db.SaveChanges();
    }

    public void AddRange(List<Role> roles)
    {
        _db.Roles.AddRange(roles);
        _db.SaveChanges();
    }
}