using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Dto
{
    public class ContactCreateDto
    {
        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public required string Surname { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Title { get; set; }

        [Required]
        [MaxLength(100)]
        public required string WorkRole { get; set; }

        [Required]
        [RegularExpression("^[MF]$")]
        public required string Gender { get; set; }

        [Required]
        public required DateOnly Birthday { get; set; }

        public string? Notes { get; set; }

        public int? IdAddress { get; set; }
        public int? IdCompany { get; set; }
        [Required]
        [Range(1, int.MaxValue)]
        public int IdContactType { get; set; }
    }
}