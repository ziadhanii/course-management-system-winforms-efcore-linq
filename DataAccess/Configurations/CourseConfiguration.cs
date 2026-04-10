using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class CourseConfiguration : IEntityTypeConfiguration<Course>
{
    public void Configure(EntityTypeBuilder<Course> builder)
    {
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .HasMaxLength(200)
            .IsRequired();

        builder.HasOne(c => c.Department)
            .WithMany(d => d.Courses)
            .HasForeignKey(c => c.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(c => c.Instructor)
            .WithMany(i => i.Courses)
            .HasForeignKey(c => c.InstructorId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasData(
            new Course { Id = 1, Name = "Introduction to Programming", Duration = 40, DepartmentId = 1, InstructorId = 1 },
            new Course { Id = 2, Name = "Data Structures", Duration = 45, DepartmentId = 1, InstructorId = 1 },
            new Course { Id = 3, Name = "Database Systems", Duration = 50, DepartmentId = 1, InstructorId = 2 },
            new Course { Id = 4, Name = "Web Development", Duration = 60, DepartmentId = 1, InstructorId = 2 },
            new Course { Id = 5, Name = "Calculus I", Duration = 40, DepartmentId = 2, InstructorId = 3 },
            new Course { Id = 6, Name = "Linear Algebra", Duration = 35, DepartmentId = 2, InstructorId = 3 },
            new Course { Id = 7, Name = "Classical Mechanics", Duration = 45, DepartmentId = 3, InstructorId = 4 },
            new Course { Id = 8, Name = "Business Management", Duration = 50, DepartmentId = 4, InstructorId = 5 }
        );
    }
}
