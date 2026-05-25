using BibliotecaFull.Entities;

namespace BibliotecaFull.Repositories
{
    public interface IBookRepository
    {
        Task<List<Book>> GetBooksAsync();

        Task<Book?> GetBookAsync(int id);

        Task<Book> CreateBookAsync(Book book);

        Task DeleteBookAsync(int id);

        Task UpdateBookAsync(Book book);

        Task <bool> ExistsByTitleAsync(string title);
    }

}
