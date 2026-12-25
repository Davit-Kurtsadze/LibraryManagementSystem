using Library.Application.Interfaces;
using Library.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Application.Services
{
    public class BookService : IBookService
    {
        private List<Book> _books = new List<Book>();

        public void AddBook(Book book)
        {
            // 🔴 ბიზნეს წესები

            if (string.IsNullOrWhiteSpace(book.Title))
                throw new Exception("სათაური სავალდებულოა");

            if (_books.Any(b => b.ISBN == book.ISBN))
                throw new Exception("ISBN უნდა იყოს უნიკალური");

            if (book.Year > DateTime.Now.Year)
                throw new Exception("გამოცემის წელი არასწორია");

            if (book.TotalQuantity < 1)
                throw new Exception("რაოდენობა უნდა იყოს მინიმუმ 1");

            if (book.AvailableQuantity > book.TotalQuantity)
                throw new Exception("ხელმისაწვდომი რაოდენობა არასწორია");

            _books.Add(book);
        }

        public void UpdateBook(Book book)
        {
            var existing = _books.FirstOrDefault(b => b.Id == book.Id);

            if (existing == null)
                throw new Exception("წიგნი ვერ მოიძებნა");

            existing.Title = book.Title;
            existing.Author = book.Author;
            existing.Category = book.Category;
            existing.Year = book.Year;
            existing.TotalQuantity = book.TotalQuantity;
            existing.AvailableQuantity = book.AvailableQuantity;
        }

        public void DeleteBook(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);

            if (book != null)
                _books.Remove(book);
        }

        public List<Book> GetAllBooks()
        {
            return _books;
        }

        public Book GetByISBN(string isbn)
        {
            return _books.FirstOrDefault(b => b.ISBN == isbn);
        }
    }
}
