using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Data.Configurations
{
    internal class AuthorConfiguration : IEntityTypeConfiguration<Author>
    {
        public void Configure(EntityTypeBuilder<Author> builder)
        {
            builder.Property(a => a.FirstName)
                   .HasColumnType("varchar")
                   .HasMaxLength(20);

            builder.Property(a => a.LastName)
                   .HasColumnType("varchar")
                   .HasMaxLength(20);
        }
    }
}
