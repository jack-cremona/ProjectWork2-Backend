using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Data
{
    public class Address
    {
        [Key]
        public int Id { get; set; }
        public required string AddressName {  get; set; }
        public required string City { get; set; }
        public required string PostalCode { get; set; }
        public required string Country { get; set; }
    }
}
