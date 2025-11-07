using LibrarySystem.Domain.Entities;
using LibrarySystem.Repository.Repositories.Implementations;
using LibrarySystem.Service.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Service.Services.Implementations
{
    public class BookService : IBookService
    {
        private BookRepository _bookRepository;
        private LibraryRepository _libraryRepository;
        private int _count = 1;

        public BookService()
        {
            _bookRepository = new BookRepository();
            _libraryRepository = new LibraryRepository();
        }
        public Book Create(int libraryId, Book book)
        {
            var library = _libraryRepository.Get(l=>l.Id == libraryId);

            if (library is null) return null;

            book.Id = _count;

            book.Library = library;

            _bookRepository.Create(book);

            _count++;

            return book;
        }
    }
}
