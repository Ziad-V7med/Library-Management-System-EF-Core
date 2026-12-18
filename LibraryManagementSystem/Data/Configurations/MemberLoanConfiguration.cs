using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Data.Configurations
{
    internal class MemberLoanConfiguration : IEntityTypeConfiguration<MemberLoan>
    {
        public void Configure(EntityTypeBuilder<MemberLoan> builder)
        {
            builder.HasKey(ml => new { ml.LoanId, ml.MemberId, ml.BookId });

            builder.HasOne(ml => ml.Loan)
                   .WithMany(l => l.MemberLoans)
                   .HasForeignKey(ml => ml.LoanId);

            builder.HasOne(ml => ml.Member)
                   .WithMany(m => m.MemberLoans)
                   .HasForeignKey(ml => ml.MemberId);

            builder.HasOne(ml => ml.Book)
                   .WithMany(b => b.MemberLoans)
                   .HasForeignKey(ml => ml.BookId);
        }
    }
}
