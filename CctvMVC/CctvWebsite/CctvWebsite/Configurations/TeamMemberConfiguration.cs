using CctvWebsite.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CctvWebsite.Configurations
{
    public class TeamMemberConfiguration : IEntityTypeConfiguration<TeamMember>
    {
        public void Configure(EntityTypeBuilder<TeamMember> builder)
        {
            builder.Property(t => t.FullName).IsRequired().HasMaxLength(50);
            builder.Property(t => t.ImagePath).IsRequired();

            builder.HasOne(t => t.Speciality).WithMany(s => s.TeamMembers).HasForeignKey(t => t.SpecialityID).OnDelete(DeleteBehavior.Cascade);
        }
    }
}
