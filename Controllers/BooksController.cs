using Microsoft.AspNetCore.Mvc;
using DigitalLibraryAPI.Models;
using DigitalLibraryAPI.DTOs;
using DigitalLibraryAPI.Repositories.Interfaces;

namespace DigitalLibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BooksController : ControllerBase
    {
        private readonly IBookRepository _repository;
        private readonly IUserRepository _userRepository;

        public BooksController(
            IBookRepository repository,
            IUserRepository userRepository)
        {
            _repository = repository;
            _userRepository = userRepository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var books = await _repository.GetAllAsync();
            return Ok(books);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var book = await _repository.GetByIdAsync(id);

            if (book == null)
            {
                return NotFound(new
                {
                    Message = "Libro no encontrado"
                });
            }

            return Ok(book);
        }

        [HttpPost]
        public async Task<IActionResult> Create(
            [FromBody] CreateBookDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userExists =
                await _userRepository.GetByIdAsync(dto.UserId);

            if (userExists == null)
            {
                return BadRequest(new
                {
                    Message = "El usuario no existe"
                });
            }

            var book = new Book
            {
                Title = dto.Title,
                Author = dto.Author,
                PublicationYear = dto.PublicationYear,
                CoverImage = dto.CoverImage,
                UserId = dto.UserId
            };

            var createdBook = await _repository.AddAsync(book);

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdBook.Id },
                createdBook
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateBookDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var book = await _repository.GetByIdAsync(id);

            if (book == null)
            {
                return NotFound(new
                {
                    Message = "Libro no encontrado"
                });
            }

            book.Title = dto.Title;
            book.Author = dto.Author;
            book.PublicationYear = dto.PublicationYear;
            book.CoverImage = dto.CoverImage;

            await _repository.UpdateAsync(book);

            return Ok(new
            {
                Message = "Libro actualizado correctamente",
                Book = book
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var book = await _repository.GetByIdAsync(id);

            if (book == null)
            {
                return NotFound(new
                {
                    Message = "Libro no encontrado"
                });
            }

            await _repository.DeleteAsync(id);

            return Ok(new
            {
                Message = "Libro eliminado correctamente"
            });
        }
    }
}