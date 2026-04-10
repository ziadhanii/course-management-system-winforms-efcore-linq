using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class CourseStudentConfiguration : IEntityTypeConfiguration<CourseStudent>
{
    public void Configure(EntityTypeBuilder<CourseStudent> builder)
    {
        builder.HasKey(cs => new { cs.CourseId, cs.StudentId });

        builder.HasOne(cs => cs.Course)
            .WithMany(c => c.CourseStudents)
            .HasForeignKey(cs => cs.CourseId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(cs => cs.Student)
            .WithMany(s => s.CourseStudents)
            .HasForeignKey(cs => cs.StudentId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasData(

            new CourseStudent { CourseId = 1, StudentId = 1 },
            new CourseStudent { CourseId = 1, StudentId = 2 },
            new CourseStudent { CourseId = 1, StudentId = 3 },
            new CourseStudent { CourseId = 1, StudentId = 4 },

            new CourseStudent { CourseId = 2, StudentId = 1 },
            new CourseStudent { CourseId = 2, StudentId = 2 },
            new CourseStudent { CourseId = 2, StudentId = 5 },

            new CourseStudent { CourseId = 3, StudentId = 3 },
            new CourseStudent { CourseId = 3, StudentId = 4 },
            new CourseStudent { CourseId = 3, StudentId = 6 },

            new CourseStudent { CourseId = 4, StudentId = 1 },
            new CourseStudent { CourseId = 4, StudentId = 5 },
            new CourseStudent { CourseId = 4, StudentId = 7 },

            new CourseStudent { CourseId = 5, StudentId = 2 },
            new CourseStudent { CourseId = 5, StudentId = 8 },
            new CourseStudent { CourseId = 5, StudentId = 9 },

            new CourseStudent { CourseId = 6, StudentId = 8 },
            new CourseStudent { CourseId = 6, StudentId = 9 },
            new CourseStudent { CourseId = 6, StudentId = 10 },

            new CourseStudent { CourseId = 7, StudentId = 6 },
            new CourseStudent { CourseId = 7, StudentId = 10 },

            new CourseStudent { CourseId = 8, StudentId = 7 },
            new CourseStudent { CourseId = 8, StudentId = 9 },
            new CourseStudent { CourseId = 8, StudentId = 10 }
        );
    }
}
