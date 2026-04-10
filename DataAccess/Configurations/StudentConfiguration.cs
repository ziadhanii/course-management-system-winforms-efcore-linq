using DataAccess.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccess.Configurations;

public class StudentConfiguration : IEntityTypeConfiguration<Student>
{
    public void Configure(EntityTypeBuilder<Student> builder)
    {
        builder.HasKey(s => s.Id);

        builder.Property(s => s.FirstName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.LastName)
            .HasMaxLength(100)
            .IsRequired();

        builder.Property(s => s.Phone)
            .HasMaxLength(20);


        builder.HasData(
            new Student { Id = 1, FirstName = "Ziad", LastName = "Hany", Phone = "01554530991" },
            new Student { Id = 2, FirstName = "Nour", LastName = "Mohamed", Phone = "01022222222" },
            new Student { Id = 3, FirstName = "Omar", LastName = "Khaled", Phone = "01033333333" },
            new Student { Id = 4, FirstName = "Laila", LastName = "Hassan", Phone = "01044444444" },
            new Student { Id = 5, FirstName = "Amr", LastName = "Samir", Phone = "01055555555" },
            new Student { Id = 6, FirstName = "Hana", LastName = "Tarek", Phone = "01066666666" },
            new Student { Id = 7, FirstName = "Kareem", LastName = "Adel", Phone = "01077777777" },
            new Student { Id = 8, FirstName = "Mariam", LastName = "Fathy", Phone = "01088888888" },
            new Student { Id = 9, FirstName = "Ali", LastName = "Mostafa", Phone = "01099999999" },
            new Student { Id = 10, FirstName = "Salma", LastName = "Yasser", Phone = "01100000000" }
        );
    }
}
