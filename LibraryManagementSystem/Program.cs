using LibraryManagementSystem.Data.Contexts;
using LibraryManagementSystem.Data.DataSeeding;
using LibraryManagementSystem.Helpers;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new LibraryDbContext();

            LibraryDbContextSeed.Seed(context);

            Console.WriteLine("=== 1. Books with Price > 300 ===");
            var expensiveBooks = context.Books
                .Where(b => b.Price > 300)
                .Select(b => new
                {
                    BookTitle = b.Title,
                    CategoryTitle = b.Category.Title,
                    AuthorFullName = b.Author.FirstName + " " + b.Author.LastName
                })
                .ToList();

            foreach (var item in expensiveBooks)
            {
                Console.WriteLine($"Book: {item.BookTitle} | Category: {item.CategoryTitle} | Author: {item.AuthorFullName}");
            }

            Console.WriteLine("\n=== 2. All Authors and Their Books ===");
            var authorsWithBooks = context.Authors
                .Include(a => a.Books)
                .ToList();

            foreach (var author in authorsWithBooks)
            {
                Console.WriteLine($"Author: {author.FirstName} {author.LastName}");
                if (author.Books.Any())
                {
                    foreach (var book in author.Books)
                    {
                        Console.WriteLine($"   - {book.Title}");
                    }
                }
                else
                {
                    Console.WriteLine("   - No Books");
                }
            }

            Console.WriteLine("\n=== 3. Member 1 Borrows Book 2 (Due in 5 Days) ===");
            LoanManagement.BorrowBook(context, memberId: 1, bookId: 2, borrowDays: 5);

            Console.WriteLine("\n=== 4. Member 1 Returns Book 2 After 10 Days ===");
            LoanManagement.ReturnBook(context, memberId: 1, bookId: 2, returnedAfterDays: 10);

            Console.WriteLine("\n=== 5. Members With Active Loans ===");
            var membersWithActiveLoans = context.Members
                .Where(m => m.MemberLoans.Any(ml => ml.ReturnDate == null))
                .ToList();

            if (membersWithActiveLoans.Any())
            {
                foreach (var member in membersWithActiveLoans)
                {
                    Console.WriteLine($"Id: {member.Id} | Name: {member.Name} | Email: {member.Email}");
                }
            }
            else
            {
                Console.WriteLine("No members currently have active loans.");
            }
        }
    }
}