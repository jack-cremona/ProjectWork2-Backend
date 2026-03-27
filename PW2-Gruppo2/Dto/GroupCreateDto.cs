using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Dto
{
    public class GroupCreateDto
    {
        [Required]
        [Range(1, int.MaxValue)]
        public required int IdContact { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public required int IdCategory { get; set; }

    }
}
