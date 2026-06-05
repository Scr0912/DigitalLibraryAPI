namespace DigitalLibraryAPI.DTOs
{
    public class CreateBookDTO
    {
        public required string Title { get; set; }

        public required string Author { get; set; }

        public int PublicationYear { get; set; }

        public string? CoverImage { get; set; }

        public int UserId { get; set; }
    }
}