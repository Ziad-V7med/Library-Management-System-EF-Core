using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Data.Configurations
{
    internal class BookConfiguration : IEntityTypeConfiguration<Book>
    {
        public void Configure(EntityTypeBuilder<Book> builder)
        {
            builder.Property(b => b.Title)
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(b => b.Price)
                   .HasPrecision(6, 2);

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint(
                    "CK_Book_PublicationYear",
                    "PublicationYear BETWEEN 1950 AND YEAR(GETDATE())");

                tb.HasCheckConstraint(
                    "CK_Book_AvailableCopies",
                    "AvailableCopies <= TotalCopies AND AvailableCopies >= 0");
            });

            builder.HasOne(b => b.Author)
                   .WithMany(a => a.Books)
                   .HasForeignKey(b => b.AuthorId);

            builder.HasOne(b => b.Category)
                   .WithMany(c => c.Books)
                   .HasForeignKey(b => b.CategoryId);
        }
    }
}
