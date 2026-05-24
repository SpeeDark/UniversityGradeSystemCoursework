// Models/Configurations/GroupsConfiguration.cs
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Coursework.Models.Configurations
{
    public class GroupsConfiguration : IEntityTypeConfiguration<Group>
    {
        public void Configure(EntityTypeBuilder<Group> builder)
        {
            builder.HasIndex(group => group.CourseNumber);
            builder.HasIndex(group => group.GroupDesignation);

            builder.Property(group => group.GroupDesignation)
                   .IsRequired()
                   .HasMaxLength(64);

            builder.HasMany(group => group.Students)
                   .WithOne(student => student.Group)
                   .HasForeignKey(student => student.GroupId)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
