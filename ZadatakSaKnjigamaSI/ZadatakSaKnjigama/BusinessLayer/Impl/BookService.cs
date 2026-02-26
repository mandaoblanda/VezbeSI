using BusinessLayer.Abstract;
using DataLayer;
using DataLayer.Abstract;
using DataLayer.Impl;
using Entiteti;
using System;
using System.Collections.Generic;
using System.Text;

namespace BusinessLayer.Impl
{
    public class BookService : IBookService
    {

        private readonly IBookRepository book_repo;

        public BookService(IBookRepository book_repoo)
        {
            this.book_repo = book_repoo;
        }

        public void AddBook(Book book)
        {
            book_repo.InsertBook(book);
        }

        public List<Book> GetAllBooksWidthPagesOver50()
        {
            return book_repo.GetAllBooks().Where(b => b.NumberOfPages > 50).ToList();
        }

        public List<Book> GetAllBooksWidthPagesOver502()
        {
            if (book_repo.GetAllBooks().Count == 0)
            {
                return new();
            }
            else
            {
                List<Book> NovaLista = new List<Book>();

                foreach (var book in book_repo.GetAllBooks())
                {
                    if (book.NumberOfPages > 50)
                    {
                        NovaLista.Add(book);
                    }
                }
                return NovaLista;
            }
        }
        public void DeleteBook(int bookId)
        {
            book_repo.DeleteBook(bookId);
        }
    }
}
