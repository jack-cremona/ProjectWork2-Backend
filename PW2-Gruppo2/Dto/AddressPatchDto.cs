using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Dto
{
    public class AddressPatchDto
    {
        [MaxLength(100)]
        public string? AddressName { get; set; }

        [MaxLength(50)]
        public string? City { get; set; }

        [MinLength(3)]
        public string? PostalCode { get; set; }

        [MaxLength(50)]
        public string? Country { get; set; }
    }
}
