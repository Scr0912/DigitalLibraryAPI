using Microsoft.AspNetCore.Mvc;
using DigitalLibraryAPI.Models;
using DigitalLibraryAPI.DTOs;
using DigitalLibraryAPI.Repositories.Interfaces;

namespace DigitalLibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReviewsController : ControllerBase
    {
        private readonly IReviewRepository _repository;
        private readonly IBookRepository _bookRepository;

        public ReviewsController(
            IReviewRepository repository,
            IBookRepository bookRepository)
        {
            _repository = repository;
            _bookRepository = bookRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var reviews = await _repository.GetAllAsync();
            return Ok(reviews);
        }

        [HttpGet("book/{bookId}")]
        public async Task<IActionResult> GetReviewsByBook(int bookId)
        {
            var book = await _bookRepository.GetByIdAsync(bookId);

            if (book == null)
            {
                return NotFound(new
                {
                    Message = "Libro no encontrado"
                });
            }

            return Ok(book.Reviews);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateReviewDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.Rating < 1 || dto.Rating > 5)
            {
                return BadRequest(new
                {
                    Message = "La calificación debe ser entre 1 y 5"
                });
            }

            var bookExists =
                await _bookRepository.GetByIdAsync(dto.BookId);

            if (bookExists == null)
            {
                return BadRequest(new
                {
                    Message = "El libro no existe"
                });
            }

            var review = new Review
            {
                Rating = dto.Rating,
                Comment = dto.Comment,
                BookId = dto.BookId
            };

            var createdReview =
                await _repository.AddAsync(review);

            return Ok(new
            {
                Message = "Review creada correctamente",
                Review = createdReview
            });
            
        }
        [HttpGet("{id}")]
public async Task<IActionResult> GetById(int id)
{
    var review = await _repository.GetByIdAsync(id);

    if (review == null)
    {
        return NotFound(new
        {
            Message = "Review no encontrada"
        });
    }

    return Ok(review);
}

[HttpPut("{id}")]
public async Task<IActionResult> Update(
    int id,
    [FromBody] CreateReviewDTO dto)
{
    var review = await _repository.GetByIdAsync(id);

    if (review == null)
    {
        return NotFound(new
        {
            Message = "Review no encontrada"
        });
    }

    review.Rating = dto.Rating;
    review.Comment = dto.Comment;

    await _repository.UpdateAsync(review);

    return Ok(new
    {
        Message = "Review actualizada correctamente",
        Review = review
    });
}

[HttpDelete("{id}")]
public async Task<IActionResult> Delete(int id)
{
    var review = await _repository.GetByIdAsync(id);

    if (review == null)
    {
        return NotFound(new
        {
            Message = "Review no encontrada"
        });
    }

    await _repository.DeleteAsync(id);

    return Ok(new
    {
        Message = "Review eliminada correctamente"
    });
}
    }
}