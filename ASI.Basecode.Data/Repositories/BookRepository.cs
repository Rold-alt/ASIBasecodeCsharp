using ASI.Basecode.Data.Interfaces;
using ASI.Basecode.Data.Models;
using System.Collections.Generic;
using System.Linq;

namespace ASI.Basecode.Data.Repositories
{
    public class BookRepository : IBookRepository
    {
        private readonly AsiBasecodeDBContext _dbContext;

        public BookRepository(AsiBasecodeDBContext dbContext)
        {
            _dbContext = dbContext;
        }

        public List<Book> ViewBooks()
        {
            return _dbContext.Book.ToList();
        }

        public void AddBook(Book book)
        {
            _dbContext.Book.Add(book);
            _dbContext.SaveChanges();
        }

        // ✅ Get Book by Id
        public Book GetBookById(int id)
        {
            return _dbContext.Book.FirstOrDefault(b => b.Id == id);
        }

        // ✅ Update Book
        public void UpdateBook(Book book)
        {
            var existingBook = _dbContext.Book.FirstOrDefault(b => b.Id == book.Id);
            if (existingBook != null)
            {
                existingBook.Title = book.Title;
                existingBook.Description = book.Description;
                existingBook.Author = book.Author;
                existingBook.CreatedBy = book.CreatedBy ?? existingBook.CreatedBy;
                existingBook.CreatedTime = System.DateTime.Now;

                _dbContext.SaveChanges();
            }
        }

        // ✅ Delete Book
        public void DeleteBook(int id)
        {
            var book = _dbContext.Book.FirstOrDefault(b => b.Id == id);
            if (book != null)
            {
                _dbContext.Book.Remove(book);
                _dbContext.SaveChanges();
            }
        }
    }
}
