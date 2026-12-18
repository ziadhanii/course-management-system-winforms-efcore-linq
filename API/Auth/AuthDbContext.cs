using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace API.Auth;

public sealed class AppUser : IdentityUser
{
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;

    [MaxLength(254)]
    public string? ContactEmail { get; set; }

    public int? InstructorId { get; set; }
    public int? StudentId { get; set; }
}

public sealed class RefreshToken
{
    public required string Hash { get; init; }
    [MaxLength(128)]
    public string? SecurityStamp { get; init; }
    public required string UserId { get; init; }
    public AppUser User { get; init; } = null!;
    public DateTimeOffset ExpiresAt { get; init; }
    public DateTimeOffset? RevokedAt { get; set; }
}

public sealed class AuthDbContext(DbContextOptions<AuthDbContext> options) : IdentityDbContext<AppUser>(options)
{
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.HasDefaultSchema("auth");
        builder.Entity<AppUser>().HasIndex(x => x.InstructorId).IsUnique();
        builder.Entity<AppUser>().HasIndex(x => x.StudentId).IsUnique();
        builder.Entity<IdentityRole>().HasData(
            new IdentityRole { Id = "admin", Name = global::API.Auth.Roles.Admin, NormalizedName = "ADMIN", ConcurrencyStamp = "admin" },
            new IdentityRole { Id = "instructor", Name = global::API.Auth.Roles.Instructor, NormalizedName = "INSTRUCTOR", ConcurrencyStamp = "instructor" },
            new IdentityRole { Id = "student", Name = global::API.Auth.Roles.Student, NormalizedName = "STUDENT", ConcurrencyStamp = "student" });
        builder.Entity<RefreshToken>(x =>
        {
            x.HasKey(t => t.Hash);
            x.Property(t => t.Hash).HasMaxLength(64).IsUnicode(false);
            x.Property(t => t.RevokedAt).IsConcurrencyToken();
            x.HasOne(t => t.User).WithMany().HasForeignKey(t => t.UserId);
        });
    }
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string Instructor = "Instructor";
    public const string Student = "Student";
    public const string CourseStaff = Admin + "," + Instructor;
    public const string CourseMembers = CourseStaff + "," + Student;
}
