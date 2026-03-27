using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Data
{
    public class MailAddress
    {
        [Key]
        public int Id { get; set; }
        public required string Mail {  get; set; }
        public required int Priority { get; set; }
        public int IdContact { get; set; }
        public Contact? Contact { get; set; }
        public int IdType { get; set; }
        public MailAddressType? Type { get; set;  }
    }
}
