using LibraryManagementSystem.Models.Enums;

namespace LibraryManagementSystem.Models
{
    public class Loan : BaseEntity
    {
        public DateTime LoanDate { get; set; }
        public LoanStatus Status { get; set; }

        public Fine? Fine { get; set; }
        public ICollection<MemberLoan> MemberLoans { get; set; } = new HashSet<MemberLoan>();
    }
}
