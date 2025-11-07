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
    public class LibraryController
    {

        LibraryService _libraryService = new();

        public void Create()
        {
            Helper.PrintConsole(ConsoleColor.Blue, "Add Library Name");

            string libraryName = Console.ReadLine();

        SeatCount: Helper.PrintConsole(ConsoleColor.Blue, "Add Library SeatCount");

            string librarySeatCount = Console.ReadLine();

            int seatCount;

            bool isSeatCount = int.TryParse(librarySeatCount, out seatCount);

            if (isSeatCount)
            {
                Library library = new Library { Name = libraryName, SeatCount = seatCount };

                var result = _libraryService.Create(library);

                Helper.PrintConsole(ConsoleColor.Green, $"Library Id : {library.Id}, Name : {library.Name}, Seat Count : {library.SeatCount}");
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct seat count type");
                goto SeatCount;
            }
        }
        public void GetById()
        {
        LibraryId: Helper.PrintConsole(ConsoleColor.Blue, "Add Library Id");

            string libraryId = Console.ReadLine();

            int id;

            bool isLibraryId = int.TryParse(libraryId, out id);

            if (isLibraryId)
            {
                Library library = _libraryService.GetById(id);

                if (library != null)
                {
                    Helper.PrintConsole(ConsoleColor.Green, $"Library Id : {library.Id}, Name : {library.Name}, Seat Count : {library.SeatCount}");
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Library not found!");
                    goto LibraryId;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct LibraryId type");
                goto LibraryId;
            }
        }
        public void GetAll()
        {
            List<Library> libraries = _libraryService.GetAll();

            if (libraries.Count != 0)
            {
                foreach (var library in libraries)
                {
                    Helper.PrintConsole(ConsoleColor.Green, $"Library Id : {library.Id}, Name : {library.Name}, Seat Count : {library.SeatCount}");
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Please Create Library!");
            }
        }
        public void Delete()
        {
        LibraryId: Helper.PrintConsole(ConsoleColor.Blue, "Add Library Id");

            string libraryId = Console.ReadLine();

            int id;

            bool isLibraryId = int.TryParse(libraryId, out id);

            if (isLibraryId)
            {
                _libraryService.Delete(id);
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct LibraryId type");
                goto LibraryId;
            }
        }
        public void Search()
        {
        SearchText: Helper.PrintConsole(ConsoleColor.Blue, "Add Library search text");

            string searchName = Console.ReadLine();

            List<Library> libraries = _libraryService.Search(searchName);

            if (libraries.Count != 0)
            {
                foreach (var library in libraries)
                {
                    Helper.PrintConsole(ConsoleColor.Green, $"Library Id : {library.Id}, Name : {library.Name}, Seat Count : {library.SeatCount}");
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Libraries not found for search text!");
                goto SearchText;
            }
        }
        public void Update()
        {
        LibraryId: Helper.PrintConsole(ConsoleColor.Blue, "Add Library Id (or press Enter to cancel)");

            string libraryId = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(libraryId))
            {
                Helper.PrintConsole(ConsoleColor.Red, "Update operation cancelled.");
                return;
            }

            int id;

            bool isLibraryId = int.TryParse(libraryId, out id);

            if (isLibraryId)
            {
                var findLibrary = _libraryService.GetById(id);

                if (findLibrary != null)
                {
                    Helper.PrintConsole(ConsoleColor.Blue, $"Current Name: {findLibrary.Name}. Add Library new name (or press Enter to keep current)");

                    string libraryNewName = Console.ReadLine();

                SeatCount: Helper.PrintConsole(ConsoleColor.Blue, $"Current Seat Count: {findLibrary.SeatCount}. Add Library new seat count (or press Enter to keep current)");

                    string libraryNewSeatCount = Console.ReadLine();

                    int seatCount = findLibrary.SeatCount;

                    if (!string.IsNullOrWhiteSpace(libraryNewSeatCount))
                    {
                        bool isSeatCount = int.TryParse(libraryNewSeatCount, out seatCount);

                        if (!isSeatCount)
                        {
                            Helper.PrintConsole(ConsoleColor.Red, "Add correct seat count type");
                            goto SeatCount;
                        }
                    }

                    if (string.IsNullOrWhiteSpace(libraryNewName))
                    {
                        libraryNewName = findLibrary.Name;
                    }

                    Library library = new Library { Name = libraryNewName, SeatCount = seatCount };

                    var updatedLibrary = _libraryService.Update(id, library);

                    if (updatedLibrary == null)
                    {
                        Helper.PrintConsole(ConsoleColor.Red, "Library not Updated, please try again");
                        goto LibraryId;
                    }
                    else
                    {
                        Helper.PrintConsole(ConsoleColor.Green, $"Library Id: {updatedLibrary.Id}, Name: {updatedLibrary.Name}, Seat Count: {updatedLibrary.SeatCount}");
                    }
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "Library not found");
                    goto LibraryId;
                }
            }
            else
            {
                Helper.PrintConsole(ConsoleColor.Red, "Add correct LibraryId type");
                goto LibraryId;
            }
        }
    }
}
