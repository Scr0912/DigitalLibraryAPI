namespace DigitalLibraryAPI.DTOs
{
    public class CreateReviewDTO
    {
        public int Rating { get; set; }

        public required string Comment { get; set; }

        public int BookId { get; set; }
    }
}