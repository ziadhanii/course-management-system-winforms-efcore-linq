using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class InstructorConfiguration : IEntityTypeConfiguration<Instructor>
{
    public void Configure(EntityTypeBuilder<Instructor> builder)
    {
        builder.HasKey(i => i.Id);

        builder.Property(i => i.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(i => i.LastName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(i => i.Phone)
            .HasMaxLength(20);

        builder.HasOne(i => i.Department)
            .WithMany(d => d.Instructors)
            .HasForeignKey(i => i.DepartmentId)
            .OnDelete(DeleteBehavior.Restrict);


        builder.HasData(
            new Instructor { Id = 1, FirstName = "Ziad", LastName = "Hany", Phone = "01554530991", DepartmentId = 1 },
            new Instructor { Id = 2, FirstName = "Nour", LastName = "Mohammed", Phone = "01123456789", DepartmentId = 1 },
            new Instructor { Id = 3, FirstName = "Sara", LastName = "Ibrahim", Phone = "01234567890", DepartmentId = 2 },
            new Instructor { Id = 4, FirstName = "Fatma", LastName = "Mahmoud", Phone = "01098765432", DepartmentId = 3 },
            new Instructor { Id = 5, FirstName = "Khaled", LastName = "Omar", Phone = "01187654321", DepartmentId = 4 }
        );
    }
}
