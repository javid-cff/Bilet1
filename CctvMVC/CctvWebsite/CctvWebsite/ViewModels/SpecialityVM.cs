using System.ComponentModel.DataAnnotations;

namespace CctvWebsite.ViewModels
{
    public class SpecialityVM
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "Speciality Name can not be empty!Please write name correctly!")]
        [MaxLength(50)]
        public string Name { get; set; } = null!;
    }
}
