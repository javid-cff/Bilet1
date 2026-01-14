namespace CctvWebsite.Models
{
    public class Speciality : BaseEntity
    {
        public string Name { get; set; } = null!;

        public ICollection<TeamMember> TeamMembers { get; set; } = new List<TeamMember>();
    }
}
