using Microsoft.EntityFrameworkCore;
using BibliotecaFull.Entities;


namespace BibliotecaFull.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; } 

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
