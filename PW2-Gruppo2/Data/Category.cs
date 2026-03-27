using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Data
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        public required string Description { get; set; }
        
        public List<Group>? Groups { get; set; }
    }
}
