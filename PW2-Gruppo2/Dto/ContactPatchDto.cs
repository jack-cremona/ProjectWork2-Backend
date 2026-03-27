namespace PW2_Gruppo2.Dto
{
    public class ContactPatchDto
    {
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? Title { get; set; }
        public string? WorkRole { get; set; }
        public string? Gender { get; set; }
        public DateOnly? Birthday { get; set; }
        public string? Notes { get; set; }
        public int? IdAddress { get; set; }
        public int? IdCompany { get; set; }
        public int? IdContactType { get; set; }
    }
}
