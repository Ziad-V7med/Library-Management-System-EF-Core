using LibraryManagementSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Data.Configurations
{
    internal class MemberConfiguration : IEntityTypeConfiguration<Member>
    {
        public void Configure(EntityTypeBuilder<Member> builder)
        {
            builder.Property(m => m.Name)
                   .HasColumnType("varchar")
                   .HasMaxLength(50);

            builder.Property(m => m.Email)
                   .HasColumnType("varchar")
                   .HasMaxLength(100);

            builder.Property(m => m.PhoneNumber)
                   .HasColumnType("varchar")
                   .HasMaxLength(11);

            builder.Property(m => m.Address)
                   .HasColumnType("varchar")
                   .HasMaxLength(100);

            builder.Property(m => m.MembershipDate)
                   .HasDefaultValueSql("GETDATE()");

            builder.Property(m => m.Status)
                   .HasConversion<string>();

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint(
                    "CK_Member_Email",
                    "Email LIKE '_%@_%._%'");

                tb.HasCheckConstraint(
                    "CK_Member_PhoneNumber",
                    "PhoneNumber LIKE '01[0125][0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9]'");
            });
        }
    }
}
