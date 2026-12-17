namespace LibraryManagementSystem.Models
{
    public class MemberLoan
    {
        public int LoanId { get; set; }
        public Loan Loan { get; set; } = null!;

        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;

        public int BookId { get; set; }
        public Book Book { get; set; } = null!;

        public DateTime DueDate { get; set; }
        public DateTime? ReturnDate { get; set; }
    }
}
