namespace PW2_Gruppo2.Dto
{
    public class CompanyReadDto
    {
        public int Id { get; set; }
        public string Denomination { get; set; } = string.Empty;
        public int IdAddress { get; set; }
        public string Website { get; set; } = string.Empty;
        public string VatNumber { get; set; } = string.Empty;
        public int Size { get; set; }
        public string? Notes { get; set; }

        // Added: list of contact DTOs for GetAllWithDetails
        public List<ContactReadDto> Contacts { get; set; } = new();
    }
}
