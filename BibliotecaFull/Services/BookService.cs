using BibliotecaFull.Repositories;
using BibliotecaFull.DTOs;
using BibliotecaFull.Entities;

namespace BibliotecaFull.Services
{
    public class BookService : IBookService
    {
        private readonly IBookRepository _repo;

        public BookService(IBookRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<BookResponseDTO>> GetBooksAsync()
        {
           
                var books = await _repo.GetBooksAsync();

                var response = books.Select(book => new BookResponseDTO
                {
                    Id = book.Id,
                    Title = book.Title,
                    Author = book.Author,
                    Stock = book.Stock
                }).ToList();
            
            return response;
        }

        public async Task<BookResponseDTO> GetBookAsync(int id)
        {
            var book = await this.GetBookOrThrow(id);

            var response = new BookResponseDTO
            {
                Id = book.Id,
                Title= book.Title,
                Author= book.Author,
                Stock= book.Stock
            };

            return response;

        }

        public async Task<BookResponseDTO> CreateBookAsync(BookRequestDTO dto)
        {
            bool existe = await _repo.ExistsByTitleAsync(dto.Title);
            if (existe)
            {
                throw new InvalidOperationException("El libro ya existe");
            }
            var book = await _repo.CreateBookAsync(new Book(dto.Title, dto.Author, dto.Stock));

            var response = new BookResponseDTO
            {
                Id = book.Id,
                Title = book.Title,
                Author = book.Author,
                Stock = book.Stock
            };

            return response;
        }

        public async Task UpdateBookAsync(int id, BookRequestDTO dto)
        {
            var book = await this.GetBookOrThrow(id);
            book.UpdateInfo(dto.Title,dto.Author,dto.Stock);
            await _repo.UpdateBookAsync(book);
        }

        public async Task DeleteBookAsync(int id)
        {
            await this.GetBookOrThrow(id);
            await _repo.DeleteBookAsync(id);
        }

        public async Task ReturnBookAsync(int id)
        {
            var book = await this.GetBookOrThrow(id);
            book.Devolver();
            await _repo.UpdateBookAsync(book);
        }

        public async Task LoanBookAsync(int id)
        {
            var book = await this.GetBookOrThrow(id);
            book.Prestar();
            await _repo.UpdateBookAsync(book);
        }

        private async Task<Book> GetBookOrThrow(int id)
        {
            var book = await _repo.GetBookAsync(id);
            if (book == null)
            {
                throw new InvalidOperationException("El libro no existe");
            }
            return book;
        }
    }
}
