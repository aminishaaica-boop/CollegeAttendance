using CollegeAttendance.Domain.Entities;

namespace CollegeAttendance.Domain.Interfaces;

public interface IRoleRepository
{
    List<Role> GetAll();
    Role? GetById(int id);
    Role? GetByName(string name);
    bool Any();
    bool NameExists(string name);
    void Add(Role role);
    void AddRange(List<Role> roles);
}