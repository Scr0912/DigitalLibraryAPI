namespace DigitalLibraryAPI.DTOs
{
    public class UpdateBookDTO
    {
        public required string Title { get; set; }

        public required string Author { get; set; }

        public int PublicationYear { get; set; }

        public string? CoverImage { get; set; }
    }
}