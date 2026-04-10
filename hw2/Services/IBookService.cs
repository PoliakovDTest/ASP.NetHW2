using hw2.Models;

namespace hw2.Services;

public interface IBookService
{
    IEnumerable<Book> GetAll();
    Book? GetById(int id);
    void Add(Book book);
}