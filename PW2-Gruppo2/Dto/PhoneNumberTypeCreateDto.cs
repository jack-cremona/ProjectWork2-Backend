using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Dto
{
    public class PhoneNumberTypeCreateDto
    {
        [Required]
        [MaxLength(50)]
        public required string Description { get; set; }
    }
}
