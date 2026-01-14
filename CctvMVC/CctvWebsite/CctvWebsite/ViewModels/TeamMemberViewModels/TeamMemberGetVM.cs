using System.ComponentModel.DataAnnotations;

namespace CctvWebsite.ViewModels.TeamMemberViewModels
{
    public class TeamMemberGetVM
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string ImagePath { get; set; } = string.Empty;
        public string SpecialityName { get; set; } = string.Empty;
    }
}
