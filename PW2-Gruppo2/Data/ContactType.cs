using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Data
{
    public class ContactType
    {
        [Key]
        public int Id { get; set; }
        public required string Description { get; set; }
        public List<Contact>? Contacts { get; set; }
    }
}
