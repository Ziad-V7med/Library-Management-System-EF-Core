using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Data.Configurations
{
    internal class FineConfiguration : IEntityTypeConfiguration<Fine>
    {
        public void Configure(EntityTypeBuilder<Fine> builder)
        {
            builder.Property(f => f.Amount)
                   .HasPrecision(6, 2);

            builder.Property(f => f.IssuedDate)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(f => f.Status)
                   .HasConversion<string>();

            builder.HasOne(f => f.Loan)
                   .WithOne(l => l.Fine)
                   .HasForeignKey<Fine>(f => f.LoanId);
        }
    }
}
