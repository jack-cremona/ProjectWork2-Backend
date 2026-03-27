namespace PW2_Gruppo2.Dto
{
    public class PhoneNumberReadDto
    {
        public int Id { get; set; }
        public string Number { get; set; } = string.Empty;
        public string Prefix { get; set; } = string.Empty;
        public string Nationality { get; set; } = string.Empty;
        public int Priority { get; set; }
        public int IdType { get; set; }
        public int IdContact { get; set; }

    }
}
