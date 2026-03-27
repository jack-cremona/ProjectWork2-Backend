using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Data
{
    public class MailAddressType
    {
        [Key]
        public int Id { get; set; }
        public required string Description { get; set; }
    }
}
