using LibrarySystem.Domain.Entities;
using LibrarySystem.Presentation.Helpers;
using LibrarySystem.Service.Services.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Presentation.Controllers
{
    public class BookController
    {
        BookService _bookService = new();
        public void Create()
        {
        LibraryId: Helper.PrintConsole(ConsoleColor.Blue, "Add Library Id");

            string libraryId = Console.ReadLine();

            int selectedIdLibraryId;

            bool isSelectedId = int.TryParse(libraryId, out selectedIdLibraryId);

            if (isSelectedId)
            {

                Helper.PrintConsole(ConsoleColor.Blue, "Add Book Name");

                string bookName = Console.ReadLine();

                Helper.PrintConsole(ConsoleColor.Blue, "Add Book Athor Name");

                string authorName = Console.ReadLine();

                Book book = new Book { Name = bookName, Author = authorName };

                var result = _bookService.Create(selectedIdLibraryId, book);

                if (result != null)
                {
                    Helper.PrintConsole(ConsoleColor.Green, $"Book Id : {book.Id}, Name : {book.Name}, Author : {book.Author}, Library : {book.Library.Name}");
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Library Not found, please add correct library id!");
                    goto LibraryId;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct Library type");
                goto LibraryId;
            }
        }
    }
}
