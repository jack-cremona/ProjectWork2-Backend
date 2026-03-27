using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Dto
{
    public class CompanyCreateDto
    {
        [Required]
        [MaxLength(100)]
        public required string Denomination { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Website { get; set; }

        [Required]
        [MaxLength(100)]
        public required string VatNumber { get; set; }

        [Required]
        public required int Size { get; set; }

        public string? Notes { get; set; }

        
        public int? IdAddress { get; set; }

    }
}
