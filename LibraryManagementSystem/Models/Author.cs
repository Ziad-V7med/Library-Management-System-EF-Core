namespace LibraryManagementSystem.Models
{
    public class Author : BaseEntity
    {
        public string FirstName { get; set; } = null!;
        public string LastName { get; set; } = null!;
        public DateTime DateOfBirth { get; set; }

        public ICollection<Book> Books { get; set; } = new HashSet<Book>();
    }
}
