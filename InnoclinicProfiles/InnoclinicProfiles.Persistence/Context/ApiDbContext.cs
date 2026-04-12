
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

    public DbSet<Office> Offices { get; set; }
    public DbSet<ProfileOffice> ProfileOffices { get; set; }
    public DbSet<DoctorSpecialization> DoctorSpecializations { get; set; }
    public DbSet<GeneralProfile> GeneralProfiles { get; set; }
    public DbSet<DoctorProfile> DoctorProfiles { get; set; }
    public DbSet<PatientProfile> PatientProfiles { get; set; }
    public DbSet<ReceptionistProfile> ReceptionistProfiles { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<Role> Roles { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProfileOffice>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(t => t.Office).WithMany(e => e.ProfileOffices).HasForeignKey(k => k.OfficeId);
            entity.HasOne(t => t.GeneralProfile).WithMany(e => e.Offices).HasForeignKey(k => k.GeneralProfileId);

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false);

            entity.Property(e => e.CreateDateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.Id)
                .IsUnique()
                .HasDatabaseName("IX_DoctorOffices_Id");
        });

        modelBuilder.Entity<GeneralProfile>(entity =>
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

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false);

            entity.Property(e => e.CreateDateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.Id)
                .IsUnique()
                .HasDatabaseName("IX_GeneralProfiles_Id");

            entity.HasOne(d => d.DoctorProfile).WithOne(g => g.GeneralProfile).HasForeignKey<DoctorProfile>(d => d.GeneralProfileId);
            entity.HasOne(d => d.PatientProfile).WithOne(g => g.GeneralProfile).HasForeignKey<PatientProfile>(d => d.GeneralProfileId);
            entity.HasOne(d => d.ReceptionistProfile).WithOne(g => g.GeneralProfile).HasForeignKey<ReceptionistProfile>(d => d.GeneralProfileId);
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

        modelBuilder.Entity<DoctorProfile>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.CareerStartYear)
                .IsRequired();

            entity.HasMany(d => d.Specializations).WithOne(s => s.DoctorProfile).HasForeignKey(s => s.DoctorProfileId);
        });

        modelBuilder.Entity<ReceptionistProfile>(entity =>
        {
            entity.HasKey(e => e.Id);
        });

        modelBuilder.Entity<PatientProfile>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.DateOfBirth)
                .IsRequired();
        });

        modelBuilder.Entity<User>().ToTable(t => t.ExcludeFromMigrations());
        modelBuilder.Entity<Role>().ToTable(t => t.ExcludeFromMigrations());
        modelBuilder.Entity<UserRole>().ToTable(t => t.ExcludeFromMigrations());
        modelBuilder.Entity<Office>().ToTable(t => t.ExcludeFromMigrations());

        base.OnModelCreating(modelBuilder);
    }
}
