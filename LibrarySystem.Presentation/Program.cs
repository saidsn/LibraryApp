using LibrarySystem.Domain.Entities;
using LibrarySystem.Presentation.Controllers;
using LibrarySystem.Presentation.Helpers;
using LibrarySystem.Service.Services.Implementations;

namespace LibrarySystem.Presentation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            LibraryController libraryController = new();
            BookController bookController = new();

            Helper.PrintConsole(ConsoleColor.Blue, "Select one option!");

            GetMenus();

            while (true)
            {
            SelectOption: string selectOption = Console.ReadLine();

                int selectTrueOption;

                bool isSelectOption = int.TryParse(selectOption, out selectTrueOption);

                if (isSelectOption)
                {
                    switch (selectTrueOption)
                    {
                        case (int)Menus.CreateLibrary:
                            libraryController.Create();
                            break;
                        case (int)Menus.GetLibrary:
                            libraryController.GetById();
                            break;
                        case (int)Menus.GetAllLibraries:
                            libraryController.GetAll();
                            break;
                        case (int)Menus.DeleteLibrary:
                            libraryController.Delete();
                            break;
                        case (int)Menus.UpdateLibrary:
                            libraryController.Update();
                            break;
                        case (int)Menus.SearchLibrary:
                            libraryController.Search();
                            break;
                        case (int)Menus.CreateBook:
                            bookController.Create();
                            break;
                    }
                }
                else
                {
                    Helper.PrintConsole(ConsoleColor.Red, "select correct option type!");
                    goto SelectOption;
                }
            }
        }

        private static void GetMenus()
        {
            Helper.PrintConsole(ConsoleColor.Yellow, "1 - Create Library, 2 - Get Library, 3 - GetAll Libraries, 4 - Delete Library, 5 - Update Library, 6 - Search Library, 7 - Book Create");
        }
    }
}
