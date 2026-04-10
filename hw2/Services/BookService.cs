using hw2.Models;

namespace hw2.Services;

public class BookService : IBookService
{
    private static readonly List<Book> _books = new()
    {
        new Book { Id = 1, Title = "1984", Author = "George Orwell", Year = 1949 },
        new Book { Id = 2, Title = "The Hobbit", Author = "J.R.R. Tolkien", Year = 1937 }
    };

    public IEnumerable<Book> GetAll() => _books;
    public Book? GetById(int id) => _books.FirstOrDefault(b => b.Id == id);
    public void Add(Book book)
    {
        book.Id = _books.Max(b => b.Id) + 1;
        _books.Add(book);
    }
}