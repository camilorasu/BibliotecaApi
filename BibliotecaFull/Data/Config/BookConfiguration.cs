using BibliotecaFull.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace BibliotecaFull.Data.Config
{
    public class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.ToTable("Book", t =>
            {
                t.HasCheckConstraint(
                    "CK_Book_Stock",
                    "Stock >= 0");
            });

            builder.HasKey(b => b.Id);

            builder.Property(b => b.Title).IsRequired().HasMaxLength(100);

            builder.Property(b => b.Author).IsRequired().HasMaxLength(100);

            builder.Property(b => b.Stock).IsRequired();

        }
    }
}
