using LibraryManagementSystem.Models.Enums;

namespace LibraryManagementSystem.Models
{
    public class Fine : BaseEntity
    {
        public decimal Amount { get; set; }
        public DateTime IssuedDate { get; set; }
        public DateTime? PaidDate { get; set; }
        public FineStatus Status { get; set; }

        public int LoanId { get; set; }
        public Loan Loan { get; set; } = null!;
    }
}
