using System.ComponentModel.DataAnnotations;

namespace CctvWebsite.ViewModels.TeamMemberViewModels
{
    public class TeamMemberUpdateVM
    {
        public int Id { get; set; }
        [Required, MaxLength(50), MinLength(3)]
        public string FullName { get; set; } = null!;
        public IFormFile? ImageFile { get; set; }
        [Required]
        public int SpecialityID { get; set; }
    }
}
