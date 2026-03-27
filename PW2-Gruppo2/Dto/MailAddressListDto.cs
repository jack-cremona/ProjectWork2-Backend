namespace PW2_Gruppo2.Dto
{
    public class MailAddressListDto
    {
        public int Id { get; set; }
        public string Mail { get; set; } = string.Empty;
        public int Priority { get; set; }
        public int IdContact { get; set; }
        public int IdType { get; set; }
    }
}