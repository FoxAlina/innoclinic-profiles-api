using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace InnoclinicProfiles.Application.Interfaces;

public interface IApiDbContext : IDisposable
{
    public DbSet<Office> Offices { get; set; }
    public DbSet<ProfileOffice> ProfileOffices { get; set; }
    public DbSet<Specialization> Specializations { get; set; }
    public DbSet<SpecializationDoctor> SpecializationDoctors { get; set; }
    public DbSet<DoctorProfile> DoctorProfiles { get; set; }
    public DbSet<GeneralProfile> GeneralProfiles { get; set; }
    public DbSet<PatientProfile> PatientProfiles { get; set; }
    public DbSet<ReceptionistProfile> ReceptionistProfiles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<Role> Roles { get; set; }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    public ChangeTracker ChangeTracker { get; }
}
