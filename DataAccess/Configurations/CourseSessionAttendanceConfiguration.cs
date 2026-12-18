using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class CourseSessionAttendanceConfiguration : IEntityTypeConfiguration<CourseSessionAttendance>
{
    public void Configure(EntityTypeBuilder<CourseSessionAttendance> builder)
    {
        builder.HasKey(csa => csa.Id);

        builder.Property(csa => csa.Notes)
            .HasMaxLength(500);

        builder.HasOne(csa => csa.CourseSession)
            .WithMany(cs => cs.CourseSessionAttendances)
            .HasForeignKey(csa => csa.CourseSessionId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(csa => csa.Student)
            .WithMany(s => s.CourseSessionAttendances)
            .HasForeignKey(csa => csa.StudentId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasData(

            new CourseSessionAttendance { Id = 1, CourseSessionId = 1, StudentId = 1, Grade = 85, Notes = "Good participation" },
            new CourseSessionAttendance { Id = 2, CourseSessionId = 1, StudentId = 2, Grade = 90, Notes = "Excellent work" },
            new CourseSessionAttendance { Id = 3, CourseSessionId = 1, StudentId = 3, Grade = 78, Notes = null },
            new CourseSessionAttendance { Id = 4, CourseSessionId = 1, StudentId = 4, Grade = 82, Notes = "Needs improvement in practice" },

            new CourseSessionAttendance { Id = 5, CourseSessionId = 2, StudentId = 1, Grade = 88, Notes = null },
            new CourseSessionAttendance { Id = 6, CourseSessionId = 2, StudentId = 2, Grade = 92, Notes = "Outstanding performance" },
            new CourseSessionAttendance { Id = 7, CourseSessionId = 2, StudentId = 3, Grade = 75, Notes = "Absent for first half" },

            new CourseSessionAttendance { Id = 8, CourseSessionId = 4, StudentId = 1, Grade = 80, Notes = null },
            new CourseSessionAttendance { Id = 9, CourseSessionId = 4, StudentId = 2, Grade = 87, Notes = "Good understanding" },
            new CourseSessionAttendance { Id = 10, CourseSessionId = 4, StudentId = 5, Grade = 91, Notes = "Excellent problem solving" },

            new CourseSessionAttendance { Id = 11, CourseSessionId = 6, StudentId = 3, Grade = 85, Notes = null },
            new CourseSessionAttendance { Id = 12, CourseSessionId = 6, StudentId = 4, Grade = 79, Notes = null },
            new CourseSessionAttendance { Id = 13, CourseSessionId = 6, StudentId = 6, Grade = 88, Notes = "Very engaged" },

            new CourseSessionAttendance { Id = 14, CourseSessionId = 10, StudentId = 2, Grade = 95, Notes = "Top performer" },
            new CourseSessionAttendance { Id = 15, CourseSessionId = 10, StudentId = 8, Grade = 72, Notes = "Needs more practice" },
            new CourseSessionAttendance { Id = 16, CourseSessionId = 10, StudentId = 9, Grade = 83, Notes = null }
        );
    }
}
