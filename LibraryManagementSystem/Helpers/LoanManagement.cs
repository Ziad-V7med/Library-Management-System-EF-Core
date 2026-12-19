using LibraryManagementSystem.Data.Contexts;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Helpers
{
    public static class LoanManagement
    {
        private const decimal DailyFineAmount = 10m;

        public static bool BorrowBook(LibraryDbContext context, int memberId, int bookId, int borrowDays)
        {
            var member = context.Members.Find(memberId);

            if (member is null)
            {
                Console.WriteLine($"Member with Id {memberId} not found.");
                return false;
            }

            if (member.Status == MemberStatus.Suspended)
            {
                Console.WriteLine($"Member '{member.Name}' is Suspended and cannot borrow books.");
                return false;
            }

            var book = context.Books.Find(bookId);
            if (book is null)
            {
                Console.WriteLine($"Book with Id {bookId} not found.");
                return false;
            }

            if (book.AvailableCopies <= 0)
            {
                Console.WriteLine($"No available copies for '{book.Title}'.");
                return false;
            }

            var loan = new Loan
            {
                LoanDate = DateTime.Now,
                Status = LoanStatus.Borrowed
            };

            var memberLoan = new MemberLoan
            {
                Loan = loan,
                MemberId = memberId,
                BookId = bookId,
                DueDate = loan.LoanDate.AddDays(borrowDays),
                ReturnDate = null
            };

            book.AvailableCopies -= 1;

            context.Loans.Add(loan);
            context.MemberLoans.Add(memberLoan);
            context.SaveChanges();

            Console.WriteLine($"'{member.Name}' borrowed '{book.Title}' successfully. Due Date: {memberLoan.DueDate:yyyy-MM-dd}");
            return true;
        }

        public static bool ReturnBook(LibraryDbContext context, int memberId, int bookId, int returnedAfterDays)
        {
            var memberLoan = context.MemberLoans
                .Include(ml => ml.Loan)
                .Include(ml => ml.Book)
                .Include(ml => ml.Member)
                .FirstOrDefault(ml => ml.MemberId == memberId
                                   && ml.BookId == bookId
                                   && ml.ReturnDate == null);

            if (memberLoan is null)
            {
                Console.WriteLine($"No active loan found for Member {memberId} and Book {bookId}.");
                return false;
            }

            DateTime actualReturnDate = memberLoan.Loan.LoanDate.AddDays(returnedAfterDays);
            memberLoan.ReturnDate = actualReturnDate;
            memberLoan.Book.AvailableCopies += 1;

            if (actualReturnDate.Date > memberLoan.DueDate.Date)
            {
                int overdueDays = (actualReturnDate.Date - memberLoan.DueDate.Date).Days;
                decimal fineAmount = overdueDays * DailyFineAmount;

                var fine = new Fine
                {
                    LoanId = memberLoan.LoanId,
                    Amount = fineAmount,
                    IssuedDate = actualReturnDate,
                    PaidDate = null,
                    Status = FineStatus.Pending
                };

                context.Fines.Add(fine);
                memberLoan.Loan.Status = LoanStatus.Overdue;
                memberLoan.Member.Status = MemberStatus.Suspended;

                Console.WriteLine($"Book returned late by {overdueDays} days. Fine issued: {fineAmount:0.00} EGP (Status: Pending). Member status set to Suspended.");
            }
            else
            {
                memberLoan.Loan.Status = LoanStatus.Returned;
                Console.WriteLine($"Book '{memberLoan.Book.Title}' returned on time. No fine applied.");
            }

            context.SaveChanges();
            return true;
        }
    }
}
