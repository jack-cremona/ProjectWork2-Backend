namespace PW2_Gruppo2.Dto
{
    public class ContactReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string WorkRole { get; set; } = string.Empty;
        public char Gender { get; set; }
        public DateOnly Birthday { get; set; }
        public string? Notes { get; set; }
        public DateTime? DateAdded { get; set; }
        public int IdContactType { get; set; }
        public string ContactTypeDescription { get; set; } = string.Empty;

        public int? IdCompany { get; set; }
        public string? CompanyName { get; set; }
        public int? IdAddress { get; set; }

        public string Categories { get; set; } = string.Empty;

        public List<MailAddressReadDto> MailAddresses { get; set; } = new();

        // Da popolare una volta creato il PhoneNumberReadDto
        public List<PhoneNumberReadDto> PhoneNumbers { get; set; } = new(); 
    }
}