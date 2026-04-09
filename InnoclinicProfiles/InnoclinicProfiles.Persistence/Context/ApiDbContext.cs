using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InnoclinicProfiles.Persistence.Context;

public class ApiDbContext : DbContext, IApiDbContext
{
    public ApiDbContext() : base() { }
    public ApiDbContext(DbContextOptions<ApiDbContext> options) : base(options) { }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseNpgsql();
    }

    public DbSet<DoctorOffice> DoctorOffices { get; set; }
    public DbSet<DoctorProfile> DoctorProfiles { get; set; }
    public DbSet<DoctorSpecialization> DoctorSpecializations { get; set; }
    public DbSet<PatientProfile> PatientProfiles { get; set; }
    public DbSet<ProfileOffice> ProfileOffices { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<Role> Roles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<DoctorOffice>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(t => t.Office).WithMany(e => e.DoctorOffices).HasForeignKey(k => k.OfficeId);
            entity.HasOne(t => t.DoctorProfile).WithMany(e => e.DoctorOffices).HasForeignKey(k => k.DoctorProfileId);

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false);

            entity.Property(e => e.CreateDateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.Id)
                .IsUnique()
                .HasDatabaseName("IX_DoctorOffices_Id");
        });

        modelBuilder.Entity<DoctorProfile>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.MiddleName)
                .HasMaxLength(50);

            entity.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.PhoneNumber)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.DateOfBirth)
                .IsRequired();

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false);

            entity.Property(e => e.CreateDateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.Id)
                .IsUnique()
                .HasDatabaseName("IX_DoctorProfiles_Id");
        });

        modelBuilder.Entity<DoctorSpecialization>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Name)
                .HasMaxLength(150);

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false);

            entity.Property(e => e.CreateDateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.Id)
                .IsUnique()
                .HasDatabaseName("IX_DoctorSpecializations_Id");
        });

        modelBuilder.Entity<PatientProfile>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.MiddleName)
                .HasMaxLength(50);

            entity.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.PhoneNumber)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.DateOfBirth)
                .IsRequired();

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false);

            entity.Property(e => e.CreateDateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.Id)
                .IsUnique()
                .HasDatabaseName("IX_PatientProfiles_Id");
        });

        modelBuilder.Entity<ProfileOffice>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(60);

            entity.Property(x => x.Address)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.CreateDateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.Id)
                .IsUnique()
                .HasDatabaseName("IX_ProfileOffices_Id");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Email)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.FirstName)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.LastName)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.PasswordHash)
                .IsRequired();

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false);

            entity.Property(e => e.CreateDateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.Email)
                .IsUnique()
                .HasDatabaseName("IX_Users_Email");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.RoleName)
                .IsRequired()
                .HasMaxLength(20);

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false);

            entity.Property(e => e.CreateDateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.RoleName)
                .IsUnique()
                .HasDatabaseName("IX_Roles_Name");
        });

        modelBuilder.Entity<UserRole>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(t => t.User).WithMany(e => e.UserRoles).HasForeignKey(k => k.UserId);
            entity.HasOne(t => t.Role).WithMany(e => e.UserRoles).HasForeignKey(k => k.RoleId);

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false);

            entity.Property(e => e.CreateDateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.Id)
                .IsUnique()
                .HasDatabaseName("IX_UserRoles_Id");
        });

        modelBuilder.Entity<User>().ToTable(t => t.ExcludeFromMigrations());
        modelBuilder.Entity<Role>().ToTable(t => t.ExcludeFromMigrations());
        modelBuilder.Entity<UserRole>().ToTable(t => t.ExcludeFromMigrations());

        base.OnModelCreating(modelBuilder);
    }
}
