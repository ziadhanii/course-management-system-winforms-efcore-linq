using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class CourseSessionConfiguration : IEntityTypeConfiguration<CourseSession>
{
    public void Configure(EntityTypeBuilder<CourseSession> builder)
    {
        builder.HasKey(cs => cs.Id);

        builder.Property(cs => cs.Title)
            .HasMaxLength(200)
            .IsRequired();

        builder.HasOne(cs => cs.Course)
            .WithMany(c => c.CourseSessions)
            .HasForeignKey(cs => cs.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cs => cs.Instructor)
            .WithMany(i => i.CourseSessions)
            .HasForeignKey(cs => cs.InstructorId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasData(

            new CourseSession { Id = 1, CourseId = 1, InstructorId = 1, Title = "Variables and Data Types", Date = new DateTime(2026, 1, 10) },
            new CourseSession { Id = 2, CourseId = 1, InstructorId = 1, Title = "Control Structures", Date = new DateTime(2026, 1, 17) },
            new CourseSession { Id = 3, CourseId = 1, InstructorId = 1, Title = "Functions and Methods", Date = new DateTime(2026, 1, 24) },

            new CourseSession { Id = 4, CourseId = 2, InstructorId = 1, Title = "Arrays and Lists", Date = new DateTime(2026, 1, 12) },
            new CourseSession { Id = 5, CourseId = 2, InstructorId = 1, Title = "Stacks and Queues", Date = new DateTime(2026, 1, 19) },

            new CourseSession { Id = 6, CourseId = 3, InstructorId = 2, Title = "Introduction to SQL", Date = new DateTime(2026, 1, 11) },
            new CourseSession { Id = 7, CourseId = 3, InstructorId = 2, Title = "Database Design", Date = new DateTime(2026, 1, 18) },

            new CourseSession { Id = 8, CourseId = 4, InstructorId = 2, Title = "HTML & CSS Basics", Date = new DateTime(2026, 1, 13) },
            new CourseSession { Id = 9, CourseId = 4, InstructorId = 2, Title = "JavaScript Fundamentals", Date = new DateTime(2026, 1, 20) },

            new CourseSession { Id = 10, CourseId = 5, InstructorId = 3, Title = "Limits and Continuity", Date = new DateTime(2026, 1, 14) },
            new CourseSession { Id = 11, CourseId = 5, InstructorId = 3, Title = "Derivatives", Date = new DateTime(2026, 1, 21) }
        );
    }
}
