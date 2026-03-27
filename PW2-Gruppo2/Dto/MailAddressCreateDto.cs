using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Dto
{
    public class MailAddressCreateDto
    {
        [EmailAddress(ErrorMessage = "Formato email non valido")]
        public required string Mail { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int IdType { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int IdContact { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int Priority { get; set; }
    }
}