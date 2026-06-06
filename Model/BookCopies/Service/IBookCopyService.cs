using Library.Model.BookCopies;

namespace BookLibrary.Model.BookCopies.Service
{
    public interface IBookCopyService
    {
        Task<List<BookCopy>> GetAllAsync();
        Task<BookCopy?> GetByIdAsync(int id);
        Task CreateAsync(BookCopy copy);
        Task UpdateAsync(BookCopy copy);
        Task DeleteAsync(int id);
        Task<List<BookCopy>> GetByBookIdAsync(int bookId);
    }
}
