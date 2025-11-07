using LibrarySystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibrarySystem.Service.Services.Interfaces
{
    public interface IBookService
    {
        Book Create(int libraryId, Book book);
    }
}
