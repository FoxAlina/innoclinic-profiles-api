
using InnoclinicProfiles.Application.Interfaces;
using InnoclinicProfiles.Domain.Common;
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
    public DbSet<Specialization> Specializations { get; set; }
    public DbSet<SpecializationDoctor> SpecializationDoctors { get; set; }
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
            entity.HasOne(t => t.GeneralProfile).WithMany(e => e.ProfileOffices).HasForeignKey(k => k.GeneralProfileId);

            entity.HasIndex(t => new { t.OfficeId, t.GeneralProfileId }).IsUnique(true);

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false);

            entity.Property(e => e.CreateDateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.Id)
                .IsUnique()
                .HasDatabaseName("IX_DoctorOffices_Id");
        });

        modelBuilder.Entity<GeneralProfile>().UseTphMappingStrategy();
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
        });

        modelBuilder.Entity<GeneralProfile>().HasDiscriminator<ProfileType>("ProfileType")
            .HasValue<GeneralProfile>(ProfileType.General)
            .HasValue<DoctorProfile>(ProfileType.Doctor)
            .HasValue<PatientProfile>(ProfileType.Patient)
            .HasValue<ReceptionistProfile>(ProfileType.Receptionist);

        modelBuilder.Entity<Specialization>(entity =>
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
            entity.Property(e => e.CareerStartYear)
                .IsRequired();
        });

        modelBuilder.Entity<PatientProfile>(entity =>
        {
            entity.Property(e => e.DateOfBirth)
                .IsRequired();
        });

        modelBuilder.Entity<SpecializationDoctor>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.HasOne(t => t.DoctorProfile).WithMany(e => e.SpecializationDoctors).HasForeignKey(k => k.DoctorProfileId);
            entity.HasOne(t => t.Specialization).WithMany(e => e.SpecializationDoctors).HasForeignKey(k => k.SpecializationId);

            entity.HasIndex(t => new { t.DoctorProfileId, t.SpecializationId }).IsUnique(true);

            entity.Property(e => e.IsDeleted)
                .HasDefaultValue(false);

            entity.Property(e => e.CreateDateTime)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.HasIndex(e => e.Id)
                .IsUnique()
                .HasDatabaseName("IX_SpecializationDoctors_Id");
        });

        modelBuilder.Entity<User>().ToTable(t => t.ExcludeFromMigrations());
        modelBuilder.Entity<Role>().ToTable(t => t.ExcludeFromMigrations());
        modelBuilder.Entity<UserRole>().ToTable(t => t.ExcludeFromMigrations());
        modelBuilder.Entity<Office>().ToTable(t => t.ExcludeFromMigrations());

        base.OnModelCreating(modelBuilder);
    }
}
