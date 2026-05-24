// Models/Configurations/StudentsConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coursework.Models.Configurations
{
    public class StudentsConfiguration : IEntityTypeConfiguration<Student>
    {
        public void Configure(EntityTypeBuilder<Student> builder)
        {
            builder.HasIndex(student => student.Name);
            builder.HasIndex(student => student.MidName);

            builder.Property(student => student.Name)
                   .IsRequired()
                   .HasMaxLength(128);
            builder.Property(student => student.MidName)
                   .IsRequired()
                   .HasMaxLength(128);
            builder.Property(student => student.LastName)
                   .IsRequired()
                   .HasMaxLength(128);

            builder.HasMany(student => student.Grades)
                   .WithOne(grade => grade.Student)
                   .HasForeignKey(grade => grade.StudentId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
