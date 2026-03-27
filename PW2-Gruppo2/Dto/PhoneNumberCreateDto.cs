using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Dto
{
    public class PhoneNumberCreateDto
    {
        [Required]
        [MaxLength(10)]
        public required string Number { get; set; } 

        [Required]
        [MinLength(2)]
        public required string Prefix { get; set; } 

        [Required]
        [MaxLength(100)]
        public required string Nationality { get; set; }

        [Required]
        [Range(1,int.MaxValue)]
        public required int Priority { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int IdType { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        public int IdContact {  get; set; }

    }
}
