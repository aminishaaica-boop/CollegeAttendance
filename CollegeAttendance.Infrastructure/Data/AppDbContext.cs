using CollegeAttendance.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CollegeAttendance.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Role> Roles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserDetails> UserDetails { get; set; }
    public DbSet<Attendance> Attendances { get; set; }
}