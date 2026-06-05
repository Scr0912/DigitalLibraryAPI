using System.ComponentModel.DataAnnotations;

namespace DigitalLibraryAPI.Models
{
    public class User
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public required string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public required string LastName { get; set; }

        [Required]
        [EmailAddress]
        public  required string Email { get; set; }

        [Required]
        public required string Password { get; set; }

        public ICollection<Book>? Books { get; set; }
    }
}