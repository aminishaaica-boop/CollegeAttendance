using CollegeAttendance.Domain.Entities;

namespace CollegeAttendance.Domain.Interfaces;

public interface IUserRepository
{
    List<User> GetAll();
    User? GetById(int id);
    User? GetByUserName(string userName);
    bool AnyUsers();
    bool UserNameExists(string userName, int? excludeId);
    bool EmailExists(string email, int? excludeId);
    bool HasAttendance(int userId);
    void Add(User user);
    void Update(User user);
    void Delete(User user);
}