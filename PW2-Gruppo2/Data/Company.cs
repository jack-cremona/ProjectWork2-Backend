using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Data
{
    public class Company
    {
        [Key]
        public int Id { get; set; }
        public required string Denomination { get; set; }
        public required string Website { get; set; }
        public required string VatNumber { get; set; }
        public required int Size { get; set; }
        public string? Notes { get; set; }
        public int IdAddress { get; set; }
        public Address? Address { get; set; }
        public List<Contact>? Contacts { get; set; }
    }
}
