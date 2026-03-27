namespace PW2_Gruppo2.Dto
{
    public class CompanyListDto
    {
        public int Id { get; set; }
        public string Denomination { get; set; } = string.Empty;
        public string Website { get; set; } = string.Empty;
        public string VatNumber { get; set; } = string.Empty;
        public int Size { get; set; }
        public string? Notes { get; set; }
        public int ContactCount { get; set; }
    }
}