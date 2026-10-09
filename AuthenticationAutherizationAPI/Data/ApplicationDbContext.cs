using AuthenticationAutherizationAPI.Models;
using AuthenticationAutherizationAPI.Services.Interfaces;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AuthenticationAutherizationAPI.Data;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
{
    private readonly ITenantContext _tenantContext;

    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options, ITenantContext tenantContext) : base(options)
    {
        _tenantContext = tenantContext;
    }

    #region Database Sets
    public DbSet<RefreshToken> RefreshTokens { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Tenant> Tenants { get; set; }
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<StudentCourse> StudentCourses { get; set; }
    #endregion

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        #region RefreshToken
        builder.Entity<RefreshToken>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.TokenHash)
                .IsRequired()
                .HasMaxLength(64);

            entity.Property(x => x.UserId)
                .IsRequired();

            entity.Property(x => x.CreatedAtUtc)
                .IsRequired();

            entity.Property(x => x.ExpiresAtUtc)
                .IsRequired();

            entity.HasOne(x => x.User)
                .WithMany()
                .HasForeignKey(x => x.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        #endregion

        #region Tenant
        builder.Entity<Tenant>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(x => x.TenantKey)
                .IsRequired()
                .HasMaxLength(100);

            entity.HasIndex(x => x.TenantKey)
                .IsUnique();
        });
        #endregion

        #region ApplicationUser
        builder.Entity<ApplicationUser>(entity =>
        {
            entity.HasOne(x => x.Tenant)
                .WithMany(x => x.Users)
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);
        });
        #endregion

        #region Product
        builder.Entity<Product>(entity =>
        {
            entity.HasKey(x => x.Id);

            entity.Property(x => x.TenantId)
                .IsRequired();

            entity.Property(x => x.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(x => x.Price)
                .HasPrecision(18, 2);

            entity.Property(x => x.StockQuantity)
                .IsRequired();

            entity.Property(x => x.RowVersion)
                .IsRowVersion();

            entity.Property(x => x.UpdatedAt)
                .IsRequired();

            entity.HasOne(x => x.Tenant)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.TenantId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasIndex(x => x.TenantId);
            builder.Entity<Product>()
            .HasQueryFilter(x => x.TenantId == _tenantContext.TenantId);
        });
        #endregion

        #region Student
        builder.Entity<Student>(entity =>
        {
            entity.ToTable("Students");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.FullName)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(x => x.Email)
                .IsRequired()
                .HasMaxLength(256);

            entity.HasIndex(x => x.Email)
                .IsUnique();
        });
        #endregion

        #region Course
        builder.Entity<Course>(entity =>
        {
            entity.ToTable("Courses");

            entity.HasKey(x => x.Id);

            entity.Property(x => x.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(x => x.Credits)
                .IsRequired();

            entity.HasDiscriminator<string>("CourseType")
                .HasValue<OnlineCourse>("Online")
                .HasValue<OnCampusCourse>("OnCampus");

            entity.Property<string>("CourseType")
                .HasMaxLength(30)
                .IsRequired();
        });

        builder.Entity<OnlineCourse>(entity =>
        {
            entity.Property(x => x.PlatformName)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(x => x.MeetingLink)
                .IsRequired()
                .HasMaxLength(500);
        });

        builder.Entity<OnCampusCourse>(entity =>
        {
            entity.Property(x => x.RoomNumber)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(x => x.BuildingName)
                .IsRequired()
                .HasMaxLength(100);
        });
        #endregion

        #region StudentCourse
        builder.Entity<StudentCourse>(entity =>
        {
            entity.ToTable("StudentCourses");

            entity.HasKey(x => new { x.StudentId, x.CourseId });

            entity.Property(x => x.EnrolledAt)
                .IsRequired();

            entity.Property(x => x.Grade)
                .HasPrecision(5, 2);

            entity.HasOne(x => x.Student)
                .WithMany(x => x.StudentCourses)
                .HasForeignKey(x => x.StudentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(x => x.Course)
                .WithMany(x => x.StudentCourses)
                .HasForeignKey(x => x.CourseId)
                .OnDelete(DeleteBehavior.Cascade);
        });
        #endregion
    }
}