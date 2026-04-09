using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace InnoclinicProfiles.Application.Interfaces;

public interface IApiDbContext : IDisposable
{
    public DbSet<DoctorOffice> DoctorOffices { get; }
    public DbSet<DoctorProfile> DoctorProfiles { get; }
    public DbSet<DoctorSpecialization> DoctorSpecializations { get; }
    public DbSet<PatientProfile> PatientProfiles { get; }
    public DbSet<ProfileOffice> ProfileOffices { get; }
    public DbSet<User> Users { get; }
    public DbSet<UserRole> UserRoles { get; }
    public DbSet<Role> Roles { get; }
    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    public ChangeTracker ChangeTracker { get; }
}
