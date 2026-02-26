using System;
using System.Collections.Generic;
using System.Text;
using Entiteti;

namespace BusinessLayer.Abstract
{
    public interface IBookService
    {
        void AddBook(Book book);
        List<Book> GetAllBooksWidthPagesOver50();
        List<Book> GetAllBooksWidthPagesOver502();
        void DeleteBook(int bookId);
    }
}
