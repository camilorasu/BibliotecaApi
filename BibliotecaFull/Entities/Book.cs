namespace BibliotecaFull.Entities
{
    public class Book
    {
        public int Id { get; private set; }

        public string Title { get; private set; }
        public string Author { get; private set; }
        public int Stock {  get; private set; }

        private Book() { }

        public Book(string title, string author, int stock) { 
            
            if(string.IsNullOrWhiteSpace(title))
                throw new ArgumentNullException(nameof(title));
            if(string.IsNullOrWhiteSpace(author))
                throw new ArgumentNullException(nameof(author));
            if(stock <= 0)
                throw new ArgumentOutOfRangeException(nameof(stock), "El stock debe ser mayor a 0");
            this.Title = title;
            this.Author = author;
            this.Stock = stock;
        }

        public void UpdateInfo(String title, string author, int stock ) {

            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentNullException(nameof(title));
            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentNullException(nameof(author));
            if (stock <= 0)
                throw new ArgumentOutOfRangeException(nameof(stock), "El stock debe ser mayor a 0");
            this.Title = title;
            this.Author = author;
            this.Stock = stock;

        }

        public void Prestar()
        {
            if(this.Stock <= 0)
                throw new InvalidOperationException( "No hay stock disponible");   
            this.Stock -= 1;
        }

        public void Devolver()
        {
           this.Stock += 1;
        }

    }
}
