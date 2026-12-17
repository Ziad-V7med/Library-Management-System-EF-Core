using LibraryManagementSystem.Models.Enums;

namespace LibraryManagementSystem.Models
{
    public class Member : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string PhoneNumber { get; set; } = null!;
        public string Address { get; set; } = null!;
        public DateTime MembershipDate { get; set; }
        public MemberStatus Status { get; set; }

        public ICollection<MemberLoan> MemberLoans { get; set; } = new HashSet<MemberLoan>();
    }
}
