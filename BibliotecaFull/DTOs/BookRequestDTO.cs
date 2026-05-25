using System.ComponentModel.DataAnnotations;

namespace BibliotecaFull.DTOs
{
    public class BookRequestDTO
    {
        [Required]
        public string Title { get; set; }

        [Required]
        public string Author { get; set; }

        [Range(1, int.MaxValue, ErrorMessage ="El stock debe ser mayor a 0")]
        public int Stock { get; set; }
    }
}
