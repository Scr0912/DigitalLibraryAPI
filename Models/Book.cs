using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DigitalLibraryAPI.Models
{
    public class Book
    {
        public int Id { get; set; }

        [Required]
        public  required string Title { get; set; }

        [Required]
        public required string Author { get; set; }

        public int PublicationYear { get; set; }

        public string? CoverImage { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        public User? User { get; set; }

        public ICollection<Review>? Reviews { get; set; }
    }
}