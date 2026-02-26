using Entiteti;
using System.Collections.Generic;

namespace DataLayer.Abstract
{
    public interface IBookRepository
    {
        void InsertBook(Book book);
        List<Book> GetAllBooks();
        void DeleteBook(int bookId);
    }
}