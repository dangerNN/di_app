using di_app.Models;
using Microsoft.EntityFrameworkCore;

namespace di_app.Services
{
    public interface IBookService
    {
        public IEnumerable<Book> GetBooks();
        public Book? GetBookById(int id);
        public Book? AddBook(Book book);
        public Book? EditBook(int id, Book book);
        public Book? DeleteBook(int id);
    }

    public class BookService : IBookService
    {
        private readonly BooksContext _context;

        public BookService(BooksContext context)
        {
            _context = context;
        }

        public IEnumerable<Book> GetBooks()
        {
            return _context.Books.ToList();
        }

        public Book? GetBookById(int id)
        {
            return _context.Books.FirstOrDefault(x => x.Id == id);
        }

        public Book? AddBook(Book book)
        {
            if (book == null)
            {
                return null;
            }

            _context.Books.Add(book);
            _context.SaveChanges();

            return book;
        }

        public Book? EditBook(int id, Book book)
        {
            Book? oldBook = _context.Books.FirstOrDefault(x => x.Id == id);

            if (oldBook == null)
            {
                return null;
            }

            oldBook.Title = book.Title;
            oldBook.Author = book.Author;
            oldBook.Price = book.Price;

            _context.SaveChanges();

            return oldBook;
        }

        public Book? DeleteBook(int id)
        {
            Book? book = _context.Books.FirstOrDefault(x => x.Id == id);

            if (book == null)
            {
                return null;
            }

            _context.Books.Remove(book);
            _context.SaveChanges();

            return book;
        }
    }
}