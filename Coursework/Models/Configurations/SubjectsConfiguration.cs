// Models/Configurations/SubjectsConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coursework.Models.Configurations
{
    public class SubjectsConfiguration : IEntityTypeConfiguration<Subject>
    {
        public void Configure(EntityTypeBuilder<Subject> builder)
        {
            builder.HasIndex(subj => subj.Title);

            builder.Property(subj => subj.Title)
                   .IsRequired()
                   .HasMaxLength(256);

            builder.HasMany(subject => subject.Grades)
                   .WithOne(grade => grade.Subject)
                   .HasForeignKey(grade => grade.SubjectId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
