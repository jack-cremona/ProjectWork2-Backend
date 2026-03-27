using Microsoft.EntityFrameworkCore;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace PW2_Gruppo2.Data
{
    [PrimaryKey(nameof(IdCategory), nameof(IdContact))]
    public class Group
    {
        
        public int IdContact { get; set; }
        public Contact? Contact { get; set; }
        public int IdCategory { get; set; }
        public Category? Category { get; set; } 
    }
}
