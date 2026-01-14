namespace CctvWebsite.Models
{
    public class TeamMember : BaseEntity
    {
        public string FullName { get; set; } = null!;
        public string ImagePath { get; set; } = null!;
        public int SpecialityID { get; set; }
        public Speciality Speciality { get; set; } = null!;
    }
}
