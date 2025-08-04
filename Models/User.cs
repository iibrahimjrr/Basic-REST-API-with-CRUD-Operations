using System.ComponentModel.DataAnnotations;

namespace Basic.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        [Required]
        public string Name { get; set; }

        [Required]
        [EmailAddress] 
        public string Email { get; set; }

        [Range(0, 120)]
        public int Age { get; set; }
    }
}
