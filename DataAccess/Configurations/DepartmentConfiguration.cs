using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.HasKey(d => d.Id);

        builder.Property(d => d.Name)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(d => d.Location)
            .HasMaxLength(200);

        builder.HasOne(d => d.Manager)
            .WithMany()
            .HasForeignKey(d => d.ManagerId)
            .OnDelete(DeleteBehavior.ClientNoAction);


        builder.HasData(
            new Department { Id = 1, Name = "Computer Science", Location = "Building A - Floor 1", ManagerId = null },
            new Department { Id = 2, Name = "Mathematics", Location = "Building A - Floor 2", ManagerId = null },
            new Department { Id = 3, Name = "Physics", Location = "Building B - Floor 1", ManagerId = null },
            new Department { Id = 4, Name = "Business Administration", Location = "Building C - Floor 1", ManagerId = null }
        );
    }
}
