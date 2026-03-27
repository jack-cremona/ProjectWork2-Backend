namespace PW2_Gruppo2.Dto
{
    public class MailAddressReadDto
    {
        public int Id { get; set; }
        public string Mail { get; set; } = string.Empty;
        public int IdType { get; set; }
        public string TypeDescription { get; set; } = string.Empty;
        public int Priority { get; set; }
    }
}