using System.ComponentModel.DataAnnotations;

namespace CctvWebsite.ViewModels.TeamMemberViewModels
{
    public class TeamMemberCreateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(50), MinLength(3)]
        public string FullName { get; set; } = null!;
        [Required]
        public IFormFile ImageFile { get; set; } = null!;
        [Required]
        public int SpecialityID { get; set; }
    }
}
