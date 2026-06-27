using System.ComponentModel.DataAnnotations;

namespace StudentHub.Models
{
    public class User
    {
        [Key]
        public int id { get; set; } 
        public string name { get; set; } = null!;
        public string email { get; set; } = null!;
        public string password { get; set; } = null!;
        public String number { get; set; } = null!;

    }
}
