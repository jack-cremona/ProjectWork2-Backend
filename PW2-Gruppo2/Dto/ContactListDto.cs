namespace PW2_Gruppo2.Dto
{
    public class ContactListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Surname { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string WorkRole { get; set; } = string.Empty;
        public char Gender { get; set; }
        public DateOnly Birthday { get; set; }
        public string? Notes { get; set; }
        public DateOnly DateAdded { get; set; }
    }
}