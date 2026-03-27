using Microsoft.EntityFrameworkCore.Metadata.Conventions;
using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Data
{
    public class PhoneNumber
    {
        [Key]
        public int Id { get; set; }
        public required string Number { get; set; }
        public required string Prefix { get; set; }
        public required string Nationality { get; set; }
        public required int Priority { get; set; }
        public int IdType { get; set; }
        public PhoneNumberType? Type { get; set; }
        public int IdContact { get; set; }
        public Contact? Contact { get; set; }
    }
}
