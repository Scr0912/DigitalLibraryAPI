using Microsoft.AspNetCore.Mvc;
using DigitalLibraryAPI.Models;
using DigitalLibraryAPI.DTOs;
using DigitalLibraryAPI.Repositories.Interfaces;

namespace DigitalLibraryAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsersController : ControllerBase
    {
        private readonly IUserRepository _repository;

        public UsersController(IUserRepository repository)
        {
            _repository = repository;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _repository.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _repository.GetByIdAsync(id);

            if (user == null)
            {
                return NotFound(new
                {
                    Message = "Usuario no encontrado"
                });
            }

            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = new User
            {
                Name = dto.Name,
                LastName = dto.LastName,
                Email = dto.Email,
                Password = dto.Password
            };

            var createdUser = await _repository.AddAsync(user);

            return CreatedAtAction(
                nameof(GetById),
                new { id = createdUser.Id },
                createdUser
            );
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] UpdateUserDTO dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await _repository.GetByIdAsync(id);

            if (user == null)
            {
                return NotFound(new
                {
                    Message = "Usuario no encontrado"
                });
            }

            user.Name = dto.Name;
            user.LastName = dto.LastName;
            user.Email = dto.Email;

            await _repository.UpdateAsync(user);

            return Ok(new
            {
                Message = "Usuario actualizado correctamente",
                User = user
            });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _repository.GetByIdAsync(id);

            if (user == null)
            {
                return NotFound(new
                {
                    Message = "Usuario no encontrado"
                });
            }

            await _repository.DeleteAsync(id);

            return Ok(new
            {
                Message = "Usuario eliminado correctamente"
            });
        }
    }
}