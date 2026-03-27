using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Data
{
    public class Contact
    {
        [Key]
        public int Id { get; set; }
        public required string Name { get; set; }
        public required string Surname { get; set; }
        public required string Title { get; set; }
        public required string WorkRole { get; set; }
        public required char Gender { get; set; }
        public required DateOnly Birthday { get; set; }
        public int? IdAddress { get; set; }
        public Address? Address { get; set; }
        public int? IdCompany {  get; set; }
        public Company? Company { get; set; }
        public string? Notes { get; set; }
        public required DateOnly DateAdded { get; set; }
        public int IdContactType { get; set; }
        public ContactType? ContactType { get; set; }
        //necessario per la cancellazione logica
        public bool IsDeleted { get; set; } = false;

        public List<MailAddress>? MailAddresses { get; set; }
        public List<PhoneNumber>? PhoneNumbers { get; set; }
        public List<Group>? Groups { get; set; }
    }
}
