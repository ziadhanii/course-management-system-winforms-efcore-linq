using DataAccess.Entities;
using DataAccess.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DataAccess.Context;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Student> Students { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<Instructor> Instructors { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<CourseStudent> CourseStudents { get; set; }
    public DbSet<CourseSession> CourseSessions { get; set; }
    public DbSet<CourseSessionAttendance> CourseSessionAttendances { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        ConfigureSoftDelete<Course>(modelBuilder);
        ConfigureSoftDelete<CourseSession>(modelBuilder);
        ConfigureSoftDelete<Department>(modelBuilder);
        ConfigureSoftDelete<Instructor>(modelBuilder);
        ConfigureSoftDelete<Student>(modelBuilder);
        ConfigureSoftDelete<CourseSessionAttendance>(modelBuilder);
        ConfigureSoftDelete<CourseStudent>(modelBuilder);
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        ApplySoftDeletes();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(bool acceptAllChangesOnSuccess, CancellationToken cancellationToken = default)
    {
        ApplySoftDeletes();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }

    private static void ConfigureSoftDelete<T>(ModelBuilder modelBuilder) where T : class, ISoftDeletable
    {
        var entity = modelBuilder.Entity<T>();
        entity.HasQueryFilter(x => !x.IsDeleted);
        entity.Property(x => x.IsDeleted).HasDefaultValue(false).IsConcurrencyToken();
    }

    private void ApplySoftDeletes()
    {
        foreach (var entry in ChangeTracker.Entries<ISoftDeletable>().Where(x => x.State == EntityState.Deleted).ToList())
        {
            entry.State = EntityState.Unchanged;
            entry.Property(x => x.IsDeleted).CurrentValue = true;
            entry.Property(x => x.IsDeleted).IsModified = true;
        }
    }
}
