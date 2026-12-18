using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Data.Configurations
{
    internal class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.Property(c => c.Title)
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(c => c.Description)
                   .HasColumnType("varchar")
                   .HasMaxLength(100);
        }
    }
}
