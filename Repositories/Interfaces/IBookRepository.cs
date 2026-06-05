using DigitalLibraryAPI.Models;

namespace DigitalLibraryAPI.Repositories.Interfaces
{
    public interface IBookRepository
    {
        Task<IEnumerable<Book>> GetAllAsync();

        Task<Book?> GetByIdAsync(int id);

        Task<Book> AddAsync(Book book);

        Task UpdateAsync(Book book);

        Task DeleteAsync(int id);
    }
}