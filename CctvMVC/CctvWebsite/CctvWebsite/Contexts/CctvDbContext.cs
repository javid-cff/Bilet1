using CctvWebsite.Models;
using Microsoft.EntityFrameworkCore;

namespace CctvWebsite.Contexts
{
    public class CctvDbContext : DbContext
    {
        public CctvDbContext(DbContextOptions<CctvDbContext> options) : base(options)
        {
        }
        public DbSet<TeamMember> TeamMembers { get; set; }
        public DbSet<Speciality> Specialities { get; set; }
    }
}
