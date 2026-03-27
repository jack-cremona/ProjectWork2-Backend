namespace PW2_Gruppo2.Dto
{
    public class AddressReadDto
    {
        public int Id {  get; set; }
        public string AddressName { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string PostalCode {  get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
    }
}
