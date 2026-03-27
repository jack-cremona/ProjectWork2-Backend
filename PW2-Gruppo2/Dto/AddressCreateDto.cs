using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Dto
{
    public class AddressCreateDto
    {
        [Required]
        [MaxLength(100)]
        public required string AddressName { get; set; }

        [Required]
        [MaxLength(50)]
        public required string City { get; set; }

        [Required]
        [MinLength(3)]
        public required string PostalCode { get; set; }

        [Required]
        [MaxLength(50)]
        public required string Country { get; set; }
        

    }
}
