using BibliotecaFull.DTOs;

namespace BibliotecaFull.Services
{
    public interface IBookService
    {
        Task <List<BookResponseDTO>> GetBooksAsync ();

        Task <BookResponseDTO> GetBookAsync (int id);

        Task<BookResponseDTO> CreateBookAsync(BookRequestDTO dto);

        Task UpdateBookAsync(int id,BookRequestDTO dto);

        Task DeleteBookAsync(int id);

        Task ReturnBookAsync(int id);

        Task LoanBookAsync(int id);
    }
}
