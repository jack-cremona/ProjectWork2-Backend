namespace PW2_Gruppo2.Dto
{
    public class GroupReadDto
    {
        public int IdContact { get; set; }
        public string ContactName { get; set; } = string.Empty;
        public int IdCategory { get; set; }
        public string CategoryDescription { get; set; } = string.Empty;
    }
}
