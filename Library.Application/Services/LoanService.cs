using Library.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.Services
{
    public class LoanService
    {
        private List<Loan> _loans = new List<Loan>();

        public void GiveBook(Book book, Reader reader)
        {
            // ❗ წესები

            if (book.AvailableQuantity <= 0)
                throw new Exception("წიგნი არ არის ხელმისაწვდომი");

            if (reader.Status == "Blocked")
                throw new Exception("მკითხველი დაბლოკილია");

            var readerLoans = _loans.Where(l => l.ReaderId == reader.Id && l.ReturnDate == null).Count();

            if (readerLoans >= 3)
                throw new Exception("მკითხველს უკვე აქვს 3 დაუბრუნებელი წიგნი");

            var loan = new Loan
            {
                Id = new Random().Next(1, 10000),

                BookId = book.Id,
                ReaderId = reader.Id,
                LoanDate = DateTime.Now,
                DueDate = DateTime.Now.AddDays(14)
            };

            book.AvailableQuantity--;

            _loans.Add(loan);
        }

        public void ReturnBook(Loan loan, string condition)
        {
            if (loan.ReturnDate != null)
                throw new Exception("წიგნი უკვე დაბრუნებულია");

            loan.ReturnDate = DateTime.Now;
            loan.ReturnStatus = condition;

            if (condition == "Good")
            {
                // წიგნი დაბრუნდა ნორმალურად
            }
            else if (condition == "Lost")
            {
                // საერთო რაოდენობა მცირდება (Domain-ში რეალურად უნდა იყოს BookService)
            }
        }

        public List<Loan> GetAll()
        {
            return _loans;
        }
    }
}
